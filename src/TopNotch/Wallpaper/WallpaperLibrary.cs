using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace NotchPixel.Wallpaper;

internal sealed class WallpaperLibraryItem
{
	public string Id { get; init; } = "";

	public string Path { get; init; } = "";

	public string Name { get; init; } = "";
}

/// <summary>
/// Persistent static wallpaper library. Wallpapers are added by picking a folder;
/// the library stores the image files found in that folder in library.json.
/// </summary>
internal static class WallpaperLibrary
{
	private sealed class UserEntry
	{
		public string Path { get; set; } = "";

		public string Name { get; set; } = "";
	}

	private sealed class LibraryDocument
	{
		public int Version { get; set; } = 1;

		public List<UserEntry> User { get; set; } = new();
	}

	private static readonly object Gate = new();

	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true
	};

	private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
	{
		".jpg",
		".jpeg",
		".jfif",
		".png",
		".bmp",
		".webp"
	};

	public static string LibraryDirectory => Path.Combine(WallpaperPaths.Root, "library");

	public static string LibraryFile => Path.Combine(LibraryDirectory, "library.json");

	public static List<WallpaperLibraryItem> Load()
	{
		List<WallpaperLibraryItem> items = new();
		lock (Gate)
		{
			try
			{
				LibraryDocument document = ReadDocument();
				foreach (UserEntry entry in document.User)
				{
					string? full = TryFullPath(entry.Path);
					if (full == null || !File.Exists(full))
					{
						continue;
					}
					// Only image files are shown; legacy non-image entries (GIF, video) are ignored.
					string extension = Path.GetExtension(full);
					if (string.IsNullOrEmpty(extension) || !ImageExtensions.Contains(extension))
					{
						continue;
					}
					string name = string.IsNullOrWhiteSpace(entry.Name) ? FriendlyName(full) : entry.Name.Trim();
					items.Add(new WallpaperLibraryItem
					{
						Id = "user:" + full.ToLowerInvariant(),
						Path = full,
						Name = name
					});
				}
			}
			catch (Exception ex)
			{
				WallpaperDiagnostics.Log("Loading wallpaper library failed: " + ex.Message);
			}
		}
		return items;
	}

	/// <summary>
	/// Scans a folder for image files and adds them to the library.
	/// Returns the number of images that were newly added.
	/// </summary>
	public static int AddFolder(string folderPath)
	{
		int added = 0;
		try
		{
			string? folder = TryFullPath(folderPath);
			if (folder == null || !Directory.Exists(folder))
			{
				return 0;
			}
			lock (Gate)
			{
				LibraryDocument document = ReadDocument();
				HashSet<string> existing = new(StringComparer.OrdinalIgnoreCase);
				foreach (UserEntry entry in document.User)
				{
					string? full = TryFullPath(entry.Path);
					if (full != null)
					{
						existing.Add(full);
					}
				}
				foreach (string file in Directory.EnumerateFiles(folder, "*", SearchOption.TopDirectoryOnly))
				{
					string ext = Path.GetExtension(file);
					if (string.IsNullOrEmpty(ext) || !ImageExtensions.Contains(ext))
					{
						continue;
					}
					string? full = TryFullPath(file);
					if (full == null || !existing.Add(full))
					{
						continue;
					}
					document.User.Add(new UserEntry
					{
						Path = full,
						Name = FriendlyName(full)
					});
					added++;
				}
				if (added > 0)
				{
					WriteDocument(document);
				}
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Adding wallpaper folder failed: " + ex.Message);
		}
		return added;
	}

	public static bool Remove(string path)
	{
		try
		{
			string? full = TryFullPath(path);
			if (full == null)
			{
				return false;
			}
			lock (Gate)
			{
				LibraryDocument document = ReadDocument();
				int removed = document.User.RemoveAll(entry =>
				{
					string? existing = TryFullPath(entry.Path);
					return existing != null && PathEquals(existing, full);
				});
				if (removed <= 0)
				{
					return false;
				}
				WriteDocument(document);
				return true;
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Removing wallpaper from library failed: " + ex.Message);
			return false;
		}
	}

	private static LibraryDocument ReadDocument()
	{
		try
		{
			if (!File.Exists(LibraryFile))
			{
				return new LibraryDocument();
			}
			string json = File.ReadAllText(LibraryFile);
			LibraryDocument? document = JsonSerializer.Deserialize<LibraryDocument>(json, JsonOptions);
			if (document == null)
			{
				return new LibraryDocument();
			}
			document.User ??= new List<UserEntry>();
			document.User.RemoveAll(entry => entry == null);
			return document;
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Reading wallpaper library failed: " + ex.Message);
			return new LibraryDocument();
		}
	}

	private static void WriteDocument(LibraryDocument document)
	{
		try
		{
			Directory.CreateDirectory(LibraryDirectory);
			string json = JsonSerializer.Serialize(document, JsonOptions);
			string temp = LibraryFile + ".tmp";
			File.WriteAllText(temp, json);
			File.Move(temp, LibraryFile, overwrite: true);
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Saving wallpaper library failed: " + ex.Message);
		}
	}

	private static string? TryFullPath(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		try
		{
			return Path.GetFullPath(path.Trim().Trim('"'));
		}
		catch
		{
			return null;
		}
	}

	private static bool PathEquals(string? a, string? b)
	{
		if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b))
		{
			return false;
		}
		return string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	private static string FriendlyName(string path)
	{
		string name = Path.GetFileNameWithoutExtension(path);
		if (string.IsNullOrWhiteSpace(name))
		{
			return "Wallpaper";
		}
		name = name.Replace('_', ' ').Replace('.', ' ').Trim();
		while (name.Contains("  ", StringComparison.Ordinal))
		{
			name = name.Replace("  ", " ", StringComparison.Ordinal);
		}
		if (name.Length > 44)
		{
			name = name.Substring(0, 43).TrimEnd() + "…";
		}
		return name;
	}
}
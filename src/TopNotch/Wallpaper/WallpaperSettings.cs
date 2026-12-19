using System;
using System.IO;
using System.Text.Json;

namespace NotchPixel.Wallpaper;

internal enum WallpaperMode
{
	None,
	Static
}

internal sealed class WallpaperSettings
{
	public WallpaperMode Mode { get; set; } = WallpaperMode.None;

	public string? StaticSourcePath { get; set; }

	public string? StaticOptimizedPath { get; set; }

	public int StaticSourceWidth { get; set; }

	public int StaticSourceHeight { get; set; }

	public int StaticOptimizedWidth { get; set; }

	public int StaticOptimizedHeight { get; set; }

	public long StaticSourceBytes { get; set; }

	public long StaticOptimizedBytes { get; set; }

	public int StaticQuality { get; set; } = 88;
}

internal static class WallpaperPaths
{
	public static string Root { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TopNotch", "Wallpaper");

	public static string Cache { get; } = Path.Combine(Root, "cache");

	public static string SettingsFile { get; } = Path.Combine(Root, "settings.json");

	public static void EnsureDirectories()
	{
		try
		{
			Directory.CreateDirectory(Root);
			Directory.CreateDirectory(Cache);
		}
		catch
		{
		}
	}
}

internal static class WallpaperStore
{
	private static readonly object Gate = new();

	private static readonly JsonSerializerOptions Options = new()
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true
	};

	public static WallpaperSettings Load()
	{
		lock (Gate)
		{
			try
			{
				if (File.Exists(WallpaperPaths.SettingsFile))
				{
					string json = File.ReadAllText(WallpaperPaths.SettingsFile);
					WallpaperSettings? loaded = JsonSerializer.Deserialize<WallpaperSettings>(json, Options);
					if (loaded != null)
					{
						loaded.StaticQuality = Math.Clamp(loaded.StaticQuality, 60, 95);
						if (loaded.Mode != WallpaperMode.Static)
						{
							loaded.Mode = WallpaperMode.None;
						}
						return loaded;
					}
				}
			}
			catch
			{
			}
		}
		return new WallpaperSettings();
	}

	public static void Save(WallpaperSettings settings)
	{
		lock (Gate)
		{
			try
			{
				WallpaperPaths.EnsureDirectories();
				settings.StaticQuality = Math.Clamp(settings.StaticQuality, 60, 95);
				string json = JsonSerializer.Serialize(settings, Options);
				string temp = WallpaperPaths.SettingsFile + ".tmp";
				File.WriteAllText(temp, json);
				File.Move(temp, WallpaperPaths.SettingsFile, overwrite: true);
			}
			catch
			{
			}
		}
	}
}
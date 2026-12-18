using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NotchPixel.Wallpaper;

internal enum WallpaperMode
{
	None,
	Static,
	Live
}

internal enum LiveWallpaperKind
{
	Gif,
	Video
}

internal sealed class WallpaperSettings
{
	public WallpaperMode Mode { get; set; } = WallpaperMode.None;

	public bool LiveEnabled { get; set; }

	public string? StaticSourcePath { get; set; }

	public string? StaticOptimizedPath { get; set; }

	public int StaticSourceWidth { get; set; }

	public int StaticSourceHeight { get; set; }

	public int StaticOptimizedWidth { get; set; }

	public int StaticOptimizedHeight { get; set; }

	public long StaticSourceBytes { get; set; }

	public long StaticOptimizedBytes { get; set; }

	public int StaticQuality { get; set; } = 88;

	public string? LiveSourcePath { get; set; }

	public LiveWallpaperKind LiveKind { get; set; } = LiveWallpaperKind.Gif;

	public int LiveFps { get; set; } = 15;

	public int LiveOptimizedWidth { get; set; }

	public int LiveOptimizedHeight { get; set; }

	public int LiveOptimizedFrames { get; set; }

	public long LiveOptimizedBytes { get; set; }

	public bool PauseWhenCovered { get; set; } = true;

	public bool PauseOnBattery { get; set; } = true;

	public bool RestoreOnExit { get; set; } = true;

	public string? PreviousWallpaperPath { get; set; }

	public WallpaperSettings Clone()
	{
		return (WallpaperSettings)MemberwiseClone();
	}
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
		Converters = { new JsonStringEnumConverter() }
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
						Normalize(loaded);
						return loaded;
					}
				}
			}
			catch (Exception ex)
			{
				WallpaperDiagnostics.Log("Failed to load wallpaper settings: " + ex.Message);
			}
			WallpaperSettings defaults = new();
			Normalize(defaults);
			return defaults;
		}
	}

	public static void Save(WallpaperSettings settings)
	{
		lock (Gate)
		{
			try
			{
				WallpaperPaths.EnsureDirectories();
				Normalize(settings);
				string json = JsonSerializer.Serialize(settings, Options);
				string temp = WallpaperPaths.SettingsFile + ".tmp";
				File.WriteAllText(temp, json);
				File.Move(temp, WallpaperPaths.SettingsFile, overwrite: true);
			}
			catch (Exception ex)
			{
				WallpaperDiagnostics.Log("Failed to save wallpaper settings: " + ex.Message);
			}
		}
	}

	private static void Normalize(WallpaperSettings settings)
	{
		settings.StaticQuality = Math.Clamp(settings.StaticQuality <= 0 ? 88 : settings.StaticQuality, 60, 95);
		settings.LiveFps = NormalizeFps(settings.LiveFps);
		if (!Enum.IsDefined(settings.LiveKind))
		{
			settings.LiveKind = LiveWallpaperKind.Gif;
		}
		if (!Enum.IsDefined(settings.Mode))
		{
			settings.Mode = WallpaperMode.None;
		}
	}

	public static int NormalizeFps(int fps)
	{
		return fps switch
		{
			12 or 15 or 24 or 30 => fps,
			< 13 => 12,
			< 19 => 15,
			< 26 => 24,
			_ => 30,
		};
	}
}

internal static class WallpaperDiagnostics
{
	public static void Log(string message)
	{
		try
		{
			global::W.WA.o__dup100001(message);
		}
		catch
		{
		}
	}
}

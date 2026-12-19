using System;
using System.IO;
using System.Text;

namespace NotchPixel.Wallpaper;

/// <summary>
/// Lightweight file logger for the wallpaper subsystem.
/// Writes to %LocalAppData%\TopNotch\Wallpaper\wallpaper.log.
/// </summary>
internal static class WallpaperDiagnostics
{
	private static readonly object Gate = new();

	private static string LogFile => Path.Combine(WallpaperPaths.Root, "wallpaper.log");

	public static void Log(string message)
	{
		if (string.IsNullOrWhiteSpace(message))
		{
			return;
		}
		lock (Gate)
		{
			try
			{
				Directory.CreateDirectory(WallpaperPaths.Root);
				string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {message}{Environment.NewLine}";
				File.AppendAllText(LogFile, line, Encoding.UTF8);
			}
			catch
			{
			}
		}
	}
}

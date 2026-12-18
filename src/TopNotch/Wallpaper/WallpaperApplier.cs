using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;

namespace NotchPixel.Wallpaper;

internal static class WallpaperApplier
{
	private const uint SPI_SETDESKWALLPAPER = 20u;

	private const uint SPI_GETDESKWALLPAPER = 115u;

	private const uint SPIF_UPDATEINIFILE = 1u;

	private const uint SPIF_SENDWININICHANGE = 2u;

	private const string DesktopKey = "Control Panel\\Desktop";

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool SystemParametersInfoW(uint uiAction, uint uiParam, string pvParam, uint fWinIni);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool SystemParametersInfoW(uint uiAction, uint uiParam, StringBuilder pvParam, uint fWinIni);

	public static bool Apply(string path)
	{
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
		{
			return false;
		}
		try
		{
			using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(DesktopKey, writable: true))
			{
				if (key != null)
				{
					key.SetValue("WallpaperStyle", "10", RegistryValueKind.String);
					key.SetValue("TileWallpaper", "0", RegistryValueKind.String);
				}
			}
			bool ok = SystemParametersInfoW(SPI_SETDESKWALLPAPER, 0u, Path.GetFullPath(path), SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE);
			if (!ok)
			{
				int err = Marshal.GetLastWin32Error();
				WallpaperDiagnostics.Log($"Wallpaper apply failed for '{Path.GetFileName(path)}' (Win32 {err}).");
			}
			return ok;
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper apply error: " + ex.Message);
			return false;
		}
	}

	public static string? GetCurrentWallpaper()
	{
		try
		{
			using (RegistryKey? key = Registry.CurrentUser.OpenSubKey(DesktopKey, writable: false))
			{
				if (key?.GetValue("WallPaper") is string value && !string.IsNullOrWhiteSpace(value))
				{
					return value;
				}
			}
		}
		catch
		{
		}
		try
		{
			StringBuilder sb = new(1024);
			if (SystemParametersInfoW(SPI_GETDESKWALLPAPER, (uint)sb.Capacity, sb, 0u))
			{
				string value = sb.ToString();
				if (!string.IsNullOrWhiteSpace(value))
				{
					return value;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool Restore(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return false;
		}
		if (!File.Exists(path))
		{
			return false;
		}
		return Apply(path);
	}
}

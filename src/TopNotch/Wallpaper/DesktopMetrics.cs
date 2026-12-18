using System;
using System.Runtime.InteropServices;
using System.Text;

namespace NotchPixel.Wallpaper;

internal readonly record struct DesktopBounds(int Left, int Top, int Width, int Height);

internal readonly record struct DesktopMetricsSnapshot(DesktopBounds Virtual, DesktopBounds Primary);

internal static class DesktopMetrics
{
	private const int SM_CXSCREEN = 0;

	private const int SM_CYSCREEN = 1;

	private const int SM_XVIRTUALSCREEN = 76;

	private const int SM_YVIRTUALSCREEN = 77;

	private const int SM_CXVIRTUALSCREEN = 78;

	private const int SM_CYVIRTUALSCREEN = 79;

	private const uint MONITOR_DEFAULTTOPRIMARY = 1u;

	private const uint MONITOR_DEFAULTTONEAREST = 2u;

	[StructLayout(LayoutKind.Sequential)]
	private struct POINT
	{
		public int X;

		public int Y;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct MONITORINFO
	{
		public int cbSize;

		public RECT rcMonitor;

		public RECT rcWork;

		public uint dwFlags;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct SYSTEM_POWER_STATUS
	{
		public byte ACLineStatus;

		public byte BatteryFlag;

		public byte BatteryLifePercent;

		public byte SystemStatusFlag;

		public int BatteryLifeTime;

		public int BatteryFullLifeTime;
	}

	[DllImport("user32.dll")]
	private static extern int GetSystemMetrics(int nIndex);

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern IntPtr GetDesktopWindow();

	[DllImport("user32.dll")]
	private static extern IntPtr GetShellWindow();

	[DllImport("user32.dll")]
	private static extern bool IsIconic(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll")]
	private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

	[DllImport("user32.dll")]
	private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern bool GetMonitorInfoW(IntPtr hMonitor, ref MONITORINFO lpmi);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassNameW(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

	[DllImport("kernel32.dll")]
	private static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS lpSystemPowerStatus);

	public static DesktopMetricsSnapshot Get()
	{
		int sw = Math.Max(1, GetSystemMetrics(SM_CXSCREEN));
		int sh = Math.Max(1, GetSystemMetrics(SM_CYSCREEN));
		DesktopBounds primary = new(0, 0, sw, sh);
		try
		{
			IntPtr mon = MonitorFromPoint(new POINT { X = 0, Y = 0 }, MONITOR_DEFAULTTOPRIMARY);
			MONITORINFO info = new() { cbSize = Marshal.SizeOf<MONITORINFO>() };
			if (mon != IntPtr.Zero && GetMonitorInfoW(mon, ref info))
			{
				RECT r = info.rcMonitor;
				if (r.Right > r.Left && r.Bottom > r.Top)
				{
					primary = new DesktopBounds(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
				}
			}
		}
		catch
		{
		}
		int vx = GetSystemMetrics(SM_XVIRTUALSCREEN);
		int vy = GetSystemMetrics(SM_YVIRTUALSCREEN);
		int vw = GetSystemMetrics(SM_CXVIRTUALSCREEN);
		int vh = GetSystemMetrics(SM_CYVIRTUALSCREEN);
		DesktopBounds virtualBounds = ((vw > 0 && vh > 0) ? new DesktopBounds(vx, vy, vw, vh) : primary);
		if (sw <= 1 && sh <= 1)
		{
			primary = new DesktopBounds(0, 0, 1920, 1080);
			virtualBounds = primary;
		}
		return new DesktopMetricsSnapshot(virtualBounds, primary);
	}

	public static bool IsOnBattery()
	{
		try
		{
			if (!GetSystemPowerStatus(out SYSTEM_POWER_STATUS status))
			{
				return false;
			}
			return status.ACLineStatus == 0;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsFullscreenForeground()
	{
		try
		{
			IntPtr fg = GetForegroundWindow();
			if (fg == IntPtr.Zero || fg == GetDesktopWindow() || fg == GetShellWindow() || IsIconic(fg))
			{
				return false;
			}
			StringBuilder sb = new(64);
			GetClassNameW(fg, sb, sb.Capacity);
			string cls = sb.ToString();
			if (cls.Equals("Progman", StringComparison.OrdinalIgnoreCase) || cls.Equals("WorkerW", StringComparison.OrdinalIgnoreCase) || cls.Equals("Shell_TrayWnd", StringComparison.OrdinalIgnoreCase) || cls.Equals("Shell_SecondaryTrayWnd", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (!GetWindowRect(fg, out RECT rect))
			{
				return false;
			}
			IntPtr mon = MonitorFromWindow(fg, MONITOR_DEFAULTTONEAREST);
			if (mon == IntPtr.Zero)
			{
				return false;
			}
			MONITORINFO info = new() { cbSize = Marshal.SizeOf<MONITORINFO>() };
			if (!GetMonitorInfoW(mon, ref info))
			{
				return false;
			}
			RECT m = info.rcMonitor;
			return rect.Left <= m.Left && rect.Top <= m.Top && rect.Right >= m.Right && rect.Bottom >= m.Bottom;
		}
		catch
		{
			return false;
		}
	}
}

internal static class DesktopWindowHost
{
	private const int GWL_EXSTYLE = -20;

	private const int WS_EX_TRANSPARENT = 32;

	private const int WS_EX_TOOLWINDOW = 128;

	private const int WS_EX_APPWINDOW = 262144;

	private const int WS_EX_NOACTIVATE = 134217728;

	private const uint SWP_NOSIZE = 1u;

	private const uint SWP_NOMOVE = 2u;

	private const uint SWP_NOZORDER = 4u;

	private const uint SWP_NOACTIVATE = 16u;

	private const uint SWP_FRAMECHANGED = 32u;

	private const uint SWP_SHOWWINDOW = 64u;

	private const uint SMTO_NORMAL = 0u;

	private const uint SMTO_ABORTIFHUNG = 2u;

	private const uint WM_SPAWN_WORKER = 1324u;

	private const int GWL_STYLE = -16;

	private const int WS_VISIBLE = 0x10000000;

	private const int WS_CLIPSIBLINGS = 0x04000000;

	private const int WS_CLIPCHILDREN = 0x02000000;

	private const int WS_CHILD = 0x40000000;

	private const int WS_POPUP = unchecked((int)0x80000000);

	private const int WS_CAPTION = 0x00C00000;

	private const int WS_THICKFRAME = 0x00040000;

	private const int WS_MINIMIZEBOX = 0x00020000;

	private const int WS_MAXIMIZEBOX = 0x00010000;

	private const int WS_SYSMENU = 0x00080000;

	private const int WS_BORDER = 0x00800000;

	private const int WS_DLGFRAME = 0x00400000;

	private const int FrameStyleMask = WS_CAPTION | WS_THICKFRAME | WS_MINIMIZEBOX | WS_MAXIMIZEBOX | WS_SYSMENU | WS_BORDER | WS_DLGFRAME;

	private const uint GA_PARENT = 1u;

	private static readonly IntPtr HwndBottom = new(1);

	[StructLayout(LayoutKind.Sequential)]
	private struct POINT
	{
		public int X;

		public int Y;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct RECT
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr FindWindowW(string? lpClassName, string? lpWindowName);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr FindWindowExW(IntPtr hWndParent, IntPtr hWndChildAfter, string? lpszClass, string? lpszWindow);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr SendMessageTimeoutW(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

	[DllImport("user32.dll")]
	private static extern IntPtr GetParent(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassNameW(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(IntPtr hWnd);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
	private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongW")]
	private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

	[DllImport("user32.dll")]
	private static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, ref POINT lpPoints, uint cPoints);

	public static IntPtr FindDesktopHost()
	{
		try
		{
			IntPtr progman = FindWindowW("Progman", null);
			if (progman == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			IntPtr host = FindWorkerUnderProgman(progman);
			if (host != IntPtr.Zero)
			{
				return host;
			}
			host = FindClassicWorkerW();
			if (host != IntPtr.Zero)
			{
				return host;
			}
			SendMessageTimeoutW(progman, WM_SPAWN_WORKER, new IntPtr(13), new IntPtr(1), SMTO_NORMAL | SMTO_ABORTIFHUNG, 1500u, out _);
			SendMessageTimeoutW(progman, WM_SPAWN_WORKER, IntPtr.Zero, IntPtr.Zero, SMTO_NORMAL | SMTO_ABORTIFHUNG, 1500u, out _);
			host = FindWorkerUnderProgman(progman);
			if (host != IntPtr.Zero)
			{
				return host;
			}
			host = FindClassicWorkerW();
			if (host != IntPtr.Zero)
			{
				return host;
			}
			return progman;
		}
		catch
		{
			return IntPtr.Zero;
		}
	}

	private static IntPtr FindWorkerUnderProgman(IntPtr progman)
	{
		IntPtr best = IntPtr.Zero;
		long bestArea = 0L;
		IntPtr child = IntPtr.Zero;
		int guard = 0;
		while (guard++ < 64 && (child = FindWindowExW(progman, child, null, null)) != IntPtr.Zero)
		{
			if (GetParent(child) != progman || !IsWindowVisible(child))
			{
				continue;
			}
			StringBuilder cls = new(64);
			GetClassNameW(child, cls, cls.Capacity);
			if (!cls.ToString().Equals("WorkerW", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			if (!GetWindowRect(child, out RECT rect))
			{
				continue;
			}
			long area = (long)Math.Max(0, rect.Right - rect.Left) * Math.Max(0, rect.Bottom - rect.Top);
			if (area > bestArea)
			{
				bestArea = area;
				best = child;
			}
		}
		return best;
	}

	private static IntPtr FindClassicWorkerW()
	{
		DesktopMetricsSnapshot metrics = DesktopMetrics.Get();
		long minArea = (long)Math.Max(1, metrics.Primary.Width) * Math.Max(1, metrics.Primary.Height);
		IntPtr best = IntPtr.Zero;
		long bestArea = 0L;
		EnumWindows((hWnd, _) =>
		{
			if (!IsWindowVisible(hWnd))
			{
				return true;
			}
			StringBuilder cls = new(64);
			GetClassNameW(hWnd, cls, cls.Capacity);
			if (!cls.ToString().Equals("WorkerW", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (!GetWindowRect(hWnd, out RECT rect))
			{
				return true;
			}
			long area = (long)Math.Max(0, rect.Right - rect.Left) * Math.Max(0, rect.Bottom - rect.Top);
			if (area < minArea)
			{
				return true;
			}
			if (area > bestArea)
			{
				bestArea = area;
				best = hWnd;
			}
			return true;
		}, IntPtr.Zero);
		return best;
	}

	public static IntPtr Attach(IntPtr hwnd)
	{
		if (hwnd == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		IntPtr host = FindDesktopHost();
		if (host == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		try
		{
			int style = GetWindowLong(hwnd, GWL_STYLE);
			int childStyle = (style & ~WS_POPUP & ~FrameStyleMask) | WS_CHILD | WS_VISIBLE | WS_CLIPSIBLINGS | WS_CLIPCHILDREN;
			if (childStyle != style)
			{
				SetWindowLong(hwnd, GWL_STYLE, childStyle);
			}
			int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
			exStyle = (exStyle | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TRANSPARENT) & ~WS_EX_APPWINDOW;
			SetWindowLong(hwnd, GWL_EXSTYLE, exStyle);
			SetParent(hwnd, host);
			IntPtr parent = GetParent(hwnd);
			IntPtr ancestor = GetAncestor(hwnd, GA_PARENT);
			if (parent != host && ancestor != host)
			{
				WallpaperDiagnostics.Log($"Live wallpaper attach failed: hwnd=0x{hwnd.ToInt64():X} host=0x{host.ToInt64():X} parent=0x{parent.ToInt64():X} ancestor=0x{ancestor.ToInt64():X} error={Marshal.GetLastWin32Error()}.");
				return IntPtr.Zero;
			}
			PositionOnHost(hwnd, host);
			return host;
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Live wallpaper attach error: " + ex.Message);
			return IntPtr.Zero;
		}
	}

	public static void PositionOnHost(IntPtr hwnd, IntPtr host)
	{
		DesktopMetricsSnapshot metrics = DesktopMetrics.Get();
		POINT pt = new() { X = metrics.Virtual.Left, Y = metrics.Virtual.Top };
		MapWindowPoints(IntPtr.Zero, host, ref pt, 1u);
		SetWindowPos(hwnd, HwndBottom, pt.X, pt.Y, metrics.Virtual.Width, metrics.Virtual.Height, SWP_NOACTIVATE | SWP_FRAMECHANGED | SWP_SHOWWINDOW);
	}

	public static bool IsAttached(IntPtr hwnd, IntPtr host)
	{
		try
		{
			if (hwnd == IntPtr.Zero || host == IntPtr.Zero || !IsWindow(hwnd) || !IsWindow(host) || !IsWindowVisible(host))
			{
				return false;
			}
			if (GetParent(hwnd) == host)
			{
				return true;
			}
			return GetAncestor(hwnd, GA_PARENT) == host;
		}
		catch
		{
			return false;
		}
	}

	public static bool IsWindowAlive(IntPtr hwnd)
	{
		try
		{
			return hwnd != IntPtr.Zero && IsWindow(hwnd);
		}
		catch
		{
			return false;
		}
	}
}

using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace NotchPixel.Wallpaper;

internal sealed class WallpaperStatus
{
	public WallpaperMode Mode { get; init; }

	public string? StaticSourcePath { get; init; }

	public string? StaticOptimizedPath { get; init; }

	public int StaticWidth { get; init; }

	public int StaticHeight { get; init; }

	public long StaticBytes { get; init; }

	public int StaticQuality { get; init; }

	public bool StaticAvailable => !string.IsNullOrWhiteSpace(StaticOptimizedPath) && File.Exists(StaticOptimizedPath);

	public bool Busy { get; init; }

	public string? BusyMessage { get; init; }

	public string? StatusMessage { get; init; }
}

/// <summary>
/// Static-only wallpaper manager: optimizes a chosen image for the primary display
/// and applies it directly as the Windows desktop wallpaper.
/// </summary>
internal static class WallpaperManager
{
	private static readonly object Sync = new();

	private static readonly ManualResetEventSlim DispatcherReady = new(false);

	private static WallpaperSettings _settings = new();

	private static bool _initialized;

	private static bool _shuttingDown;

	private static bool _busy;

	private static string? _busyMessage;

	private static string? _statusMessage;

	private static int _operationVersion;

	private static Thread? _thread;

	private static Dispatcher? _dispatcher;

	private static WallpaperGalleryWindow? _gallery;

	public static event Action? StateChanged;

	public static void Initialize()
	{
		lock (Sync)
		{
			if (_initialized)
			{
				return;
			}
			_initialized = true;
		}
		try
		{
			_settings = WallpaperStore.Load();
			EnsureDispatcher();
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper manager initialization failed: " + ex.Message);
		}
	}

	public static void OpenGallery()
	{
		if (!_initialized)
		{
			Initialize();
		}
		Post(ShowGalleryOnDispatcher);
	}

	public static void Shutdown()
	{
		_shuttingDown = true;
		_operationVersion++;
		Dispatcher? dispatcher = _dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		try
		{
			if (dispatcher.CheckAccess())
			{
				ShutdownOnDispatcher();
			}
			else
			{
				dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(ShutdownOnDispatcher));
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper manager shutdown request failed: " + ex.Message);
		}
	}

	public static WallpaperStatus GetStatus()
	{
		return new WallpaperStatus
		{
			Mode = _settings.Mode,
			StaticSourcePath = _settings.StaticSourcePath,
			StaticOptimizedPath = _settings.StaticOptimizedPath,
			StaticWidth = _settings.StaticOptimizedWidth,
			StaticHeight = _settings.StaticOptimizedHeight,
			StaticBytes = _settings.StaticOptimizedBytes,
			StaticQuality = _settings.StaticQuality,
			Busy = _busy,
			BusyMessage = _busyMessage,
			StatusMessage = _statusMessage
		};
	}

	public static void SetStaticQuality(int quality)
	{
		quality = Math.Clamp(quality, 60, 95);
		if (_settings.StaticQuality == quality)
		{
			return;
		}
		_settings.StaticQuality = quality;
		WallpaperStore.Save(_settings);
		NotifyStateChanged();
	}

	public static async Task<bool> ApplyStaticAsync(string sourcePath)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
		{
			_statusMessage = "The selected image file could not be found.";
			NotifyStateChanged();
			return false;
		}
		int version = ++_operationVersion;
		_busy = true;
		_busyMessage = "Optimizing wallpaper...";
		_statusMessage = _busyMessage;
		NotifyStateChanged();
		try
		{
			DesktopMetricsSnapshot metrics = DesktopMetrics.Get();
			int targetWidth = Math.Max(1, metrics.Primary.Width);
			int targetHeight = Math.Max(1, metrics.Primary.Height);
			int quality = Math.Clamp(_settings.StaticQuality, 60, 95);
			WallpaperPaths.EnsureDirectories();
			string fullSource = Path.GetFullPath(sourcePath);
			string outputPath = Path.Combine(WallpaperPaths.Cache, $"static-{BuildStaticCacheKey(fullSource, targetWidth, targetHeight, quality)}.jpg");
			StaticOptimizeResult result = await WallpaperOptimizer.OptimizeStaticImageAsync(fullSource, targetWidth, targetHeight, quality, outputPath);
			if (version != _operationVersion || _shuttingDown)
			{
				DeleteIfUnreferenced(result.OutputPath);
				return false;
			}
			if (!WallpaperApplier.Apply(result.OutputPath))
			{
				throw new InvalidOperationException("Windows could not apply the optimized wallpaper.");
			}
			_settings.Mode = WallpaperMode.Static;
			_settings.StaticSourcePath = fullSource;
			_settings.StaticOptimizedPath = result.OutputPath;
			_settings.StaticSourceWidth = result.SourceWidth;
			_settings.StaticSourceHeight = result.SourceHeight;
			_settings.StaticOptimizedWidth = result.Width;
			_settings.StaticOptimizedHeight = result.Height;
			_settings.StaticSourceBytes = result.SourceBytes;
			_settings.StaticOptimizedBytes = result.OutputBytes;
			_settings.StaticQuality = quality;
			WallpaperStore.Save(_settings);
			CleanupStaticCache(result.OutputPath);
			_busy = false;
			_busyMessage = null;
			_statusMessage = $"Wallpaper applied ({result.Width} × {result.Height}, {FormatBytes(result.OutputBytes)}).";
			NotifyStateChanged();
			return true;
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Static wallpaper apply failed: " + ex.Message);
			if (version == _operationVersion)
			{
				_busy = false;
				_busyMessage = null;
				_statusMessage = "Could not apply wallpaper: " + ex.Message;
				NotifyStateChanged();
			}
			return false;
		}
	}

	private static void EnsureDispatcher()
	{
		lock (Sync)
		{
			if (_dispatcher != null && _dispatcher.CheckAccess())
			{
				return;
			}
			DispatcherReady.Reset();
			Thread thread = new(DispatcherThreadMain)
			{
				IsBackground = true,
				Name = "TopNotch Wallpaper Dispatcher"
			};
			_thread = thread;
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			if (!DispatcherReady.Wait(4000))
			{
				WallpaperDiagnostics.Log("Wallpaper dispatcher thread did not signal readiness in time.");
			}
		}
	}

	private static void DispatcherThreadMain()
	{
		try
		{
			_dispatcher = Dispatcher.CurrentDispatcher;
			DispatcherReady.Set();
			Dispatcher.Run();
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper dispatcher terminated unexpectedly: " + ex.Message);
			DispatcherReady.Set();
		}
	}

	private static void Post(Action action)
	{
		Dispatcher? dispatcher = _dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		try
		{
			if (dispatcher.CheckAccess())
			{
				action();
			}
			else
			{
				dispatcher.BeginInvoke(DispatcherPriority.Normal, action);
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper action dispatch failed: " + ex.Message);
		}
	}

	private static void NotifyStateChanged()
	{
		try
		{
			StateChanged?.Invoke();
		}
		catch
		{
		}
	}

	private static void ShowGalleryOnDispatcher()
	{
		if (_shuttingDown)
		{
			return;
		}
		try
		{
			if (_gallery != null)
			{
				if (!_gallery.IsVisible)
				{
					_gallery.Show();
				}
				if (_gallery.WindowState == System.Windows.WindowState.Minimized)
				{
					_gallery.WindowState = System.Windows.WindowState.Normal;
				}
				_gallery.Activate();
				return;
			}
			WallpaperGalleryWindow gallery = new();
			_gallery = gallery;
			gallery.Closed += (_, _) =>
			{
				if (ReferenceEquals(_gallery, gallery))
				{
					_gallery = null;
				}
			};
			gallery.Show();
			gallery.Activate();
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Could not open wallpaper gallery: " + ex.Message);
			_statusMessage = "Could not open the wallpaper gallery: " + ex.Message;
			NotifyStateChanged();
		}
	}

	private static void ShutdownOnDispatcher()
	{
		_shuttingDown = true;
		_operationVersion++;
		WallpaperGalleryWindow? gallery = _gallery;
		_gallery = null;
		if (gallery != null)
		{
			try
			{
				gallery.Close();
			}
			catch
			{
			}
		}
		_busy = false;
		_busyMessage = null;
		try
		{
			Dispatcher.CurrentDispatcher.BeginInvokeShutdown(DispatcherPriority.Send);
		}
		catch
		{
		}
	}

	private static string BuildStaticCacheKey(string sourcePath, int width, int height, int quality)
	{
		FileInfo info = new(sourcePath);
		string seed = $"{sourcePath}|{info.Length}|{info.LastWriteTimeUtc.Ticks}|{width}x{height}|q{quality}";
		byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
		return Convert.ToHexString(hash.AsSpan(0, 8)).ToLowerInvariant();
	}

	private static void CleanupStaticCache(string keepPath)
	{
		try
		{
			if (!Directory.Exists(WallpaperPaths.Cache))
			{
				return;
			}
			string keepFull = Path.GetFullPath(keepPath);
			foreach (string file in Directory.EnumerateFiles(WallpaperPaths.Cache, "static-*"))
			{
				string full = Path.GetFullPath(file);
				if (string.Equals(full, keepFull, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				try
				{
					File.Delete(file);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static void DeleteIfUnreferenced(string path)
	{
		try
		{
			string full = Path.GetFullPath(path);
			string? current = string.IsNullOrWhiteSpace(_settings.StaticOptimizedPath) ? null : Path.GetFullPath(_settings.StaticOptimizedPath);
			if (current != null && string.Equals(full, current, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}

	public static string FormatBytes(long bytes)
	{
		if (bytes < 0L)
		{
			bytes = 0L;
		}
		if (bytes < 1024L)
		{
			return bytes + " B";
		}
		if (bytes < 1048576L)
		{
			return (bytes / 1024.0).ToString("0.0") + " KB";
		}
		return (bytes / 1048576.0).ToString("0.0") + " MB";
	}
}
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

	public bool LiveActive { get; init; }

	public bool LiveEnabled { get; init; }

	public LiveWallpaperKind LiveKind { get; init; }

	public int LiveFps { get; init; }

	public string? LiveSourcePath { get; init; }

	public int LiveWidth { get; init; }

	public int LiveHeight { get; init; }

	public int LiveFrames { get; init; }

	public long LiveBytes { get; init; }

	public string? StaticSourcePath { get; init; }

	public string? StaticOptimizedPath { get; init; }

	public int StaticWidth { get; init; }

	public int StaticHeight { get; init; }

	public long StaticBytes { get; init; }

	public bool Busy { get; init; }

	public string? BusyMessage { get; init; }

	public string? StatusMessage { get; init; }

	public bool LivePaused { get; init; }

	public string? LivePauseReason { get; init; }

	public bool UserPaused { get; init; }

	public bool PauseWhenCovered { get; init; }

	public bool PauseOnBattery { get; init; }

	public bool RestoreOnExit { get; init; }

	public int StaticQuality { get; init; }

	public bool LiveConfigured => LiveEnabled && !string.IsNullOrWhiteSpace(LiveSourcePath);

	public bool StaticAvailable => !string.IsNullOrWhiteSpace(StaticOptimizedPath);
}

internal static class WallpaperManager
{
	private static readonly object Sync = new();

	private static readonly ManualResetEventSlim DispatcherReady = new(false);

	private static WallpaperSettings _settings = new();

	private static Thread? _thread;

	private static Dispatcher? _dispatcher;

	private static LiveWallpaperHost? _host;

	private static WallpaperPickerWindow? _picker;

	private static bool _initialized;

	private static bool _shuttingDown;

	private static bool _userPaused;

	private static bool _busy;

	private static string? _busyMessage;

	private static string? _statusMessage;

	private static int _operationVersion;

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
			Post(ResumeIfNeeded);
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper manager initialization failed: " + ex.Message);
		}
	}

	public static void OpenPicker()
	{
		if (!_initialized)
		{
			Initialize();
		}
		Post(ShowPickerOnDispatcher);
	}

	public static void Shutdown()
	{
		Thread? thread = _thread;
		Dispatcher? dispatcher = _dispatcher;
		if (thread == null || dispatcher == null)
		{
			return;
		}
		try
		{
			if (dispatcher.CheckAccess())
			{
				ShutdownOnDispatcher();
				return;
			}
			if (!thread.IsAlive)
			{
				return;
			}
			using ManualResetEventSlim done = new(false);
			dispatcher.BeginInvoke(DispatcherPriority.Send, (Action)(() =>
			{
				try
				{
					ShutdownOnDispatcher();
				}
				finally
				{
					done.Set();
				}
			}));
			done.Wait(4000);
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper manager shutdown request failed: " + ex.Message);
		}
	}

	public static WallpaperStatus GetStatus()
	{
		LiveWallpaperHost? host = _host;
		return new WallpaperStatus
		{
			Mode = _settings.Mode,
			LiveActive = host != null,
			LiveEnabled = _settings.LiveEnabled,
			LiveKind = _settings.LiveKind,
			LiveFps = _settings.LiveFps,
			LiveSourcePath = _settings.LiveSourcePath,
			LiveWidth = _settings.LiveOptimizedWidth,
			LiveHeight = _settings.LiveOptimizedHeight,
			LiveFrames = _settings.LiveOptimizedFrames,
			LiveBytes = _settings.LiveOptimizedBytes,
			StaticSourcePath = _settings.StaticSourcePath,
			StaticOptimizedPath = _settings.StaticOptimizedPath,
			StaticWidth = _settings.StaticOptimizedWidth,
			StaticHeight = _settings.StaticOptimizedHeight,
			StaticBytes = _settings.StaticOptimizedBytes,
			Busy = _busy,
			BusyMessage = _busyMessage,
			StatusMessage = _statusMessage,
			LivePaused = host?.Paused ?? false,
			LivePauseReason = host?.PauseReason,
			UserPaused = _userPaused,
			PauseWhenCovered = _settings.PauseWhenCovered,
			PauseOnBattery = _settings.PauseOnBattery,
			RestoreOnExit = _settings.RestoreOnExit,
			StaticQuality = _settings.StaticQuality
		};
	}

	public static async Task<bool> ApplyStaticAsync(string sourcePath)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
		{
			SetStatusError("The selected image file could not be found.");
			return false;
		}
		int version = ++_operationVersion;
		_busy = true;
		_busyMessage = "Optimizing image for the display...";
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

			// Switching from live to static: drop the overlay without restoring the old wallpaper,
			// because the new static wallpaper has already been applied underneath it.
			DisposeHostOnly();
			_userPaused = false;
			_settings.Mode = WallpaperMode.Static;
			_settings.LiveEnabled = false;
			_settings.StaticSourcePath = fullSource;
			_settings.StaticOptimizedPath = result.OutputPath;
			_settings.StaticSourceWidth = result.SourceWidth;
			_settings.StaticSourceHeight = result.SourceHeight;
			_settings.StaticOptimizedWidth = result.Width;
			_settings.StaticOptimizedHeight = result.Height;
			_settings.StaticSourceBytes = result.SourceBytes;
			_settings.StaticOptimizedBytes = result.OutputBytes;
			_settings.StaticQuality = quality;
			_settings.PreviousWallpaperPath = null;
			WallpaperStore.Save(_settings);
			CleanupStaticCache(result.OutputPath, _settings.PreviousWallpaperPath);
			_busy = false;
			_busyMessage = null;
			_statusMessage = $"Optimized and applied static wallpaper ({result.Width} × {result.Height}, {FormatBytes(result.OutputBytes)}).";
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

	public static async Task<bool> StartLiveAsync(string sourcePath)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
		{
			SetStatusError("The selected live wallpaper file could not be found.");
			return false;
		}
		LiveWallpaperKind? kind = LiveAssetOptimizer.Classify(sourcePath);
		if (!kind.HasValue)
		{
			SetStatusError("Choose a GIF or a supported video file (MP4, WMV, AVI, MOV, M4V, MPG).");
			return false;
		}
		return await StartLiveFlowAsync(Path.GetFullPath(sourcePath), kind.Value);
	}

	public static async Task<bool> SetLiveFpsAsync(int fps)
	{
		int normalized = WallpaperStore.NormalizeFps(fps);
		bool changed = _settings.LiveFps != normalized;
		_settings.LiveFps = normalized;
		WallpaperStore.Save(_settings);
		if (changed && _host != null && _settings.Mode == WallpaperMode.Live && _settings.LiveKind == LiveWallpaperKind.Gif && !string.IsNullOrWhiteSpace(_settings.LiveSourcePath) && File.Exists(_settings.LiveSourcePath))
		{
			return await StartLiveFlowAsync(_settings.LiveSourcePath, LiveWallpaperKind.Gif);
		}
		if (changed)
		{
			_statusMessage = $"Live wallpaper frame rate set to {normalized} fps.";
		}
		NotifyStateChanged();
		return true;
	}

	public static void StopLive()
	{
		Post(StopLiveOnDispatcher);
	}

	public static void ToggleUserPause()
	{
		Post(() =>
		{
			if (_host == null)
			{
				return;
			}
			_userPaused = !_userPaused;
			_host.SetUserPaused(_userPaused);
			NotifyStateChanged();
		});
	}

	public static void SetOptions(bool pauseWhenCovered, bool pauseOnBattery, bool restoreOnExit)
	{
		Post(() =>
		{
			_settings.PauseWhenCovered = pauseWhenCovered;
			_settings.PauseOnBattery = pauseOnBattery;
			_settings.RestoreOnExit = restoreOnExit;
			WallpaperStore.Save(_settings);
			_host?.UpdateOptions(_settings);
			NotifyStateChanged();
		});
	}

	public static string FormatBytes(long bytes)
	{
		if (bytes < 0)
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

	private static void EnsureDispatcher()
	{
		lock (Sync)
		{
			if (_thread != null && _thread.IsAlive)
			{
				return;
			}
			DispatcherReady.Reset();
			Thread thread = new(DispatcherThreadMain)
			{
				IsBackground = true,
				Name = "TopNotch Wallpaper Dispatcher"
			};
			thread.SetApartmentState(ApartmentState.STA);
			_thread = thread;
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
			DispatcherReady.Set();
			WallpaperDiagnostics.Log("Wallpaper dispatcher terminated unexpectedly: " + ex.Message);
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
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper state listener error: " + ex.Message);
		}
	}

	private static void SetStatusError(string message)
	{
		_statusMessage = message;
		WallpaperDiagnostics.Log("Wallpaper: " + message);
		NotifyStateChanged();
	}

	private static void ShowPickerOnDispatcher()
	{
		if (_shuttingDown)
		{
			return;
		}
		try
		{
			if (_picker != null)
			{
				if (!_picker.IsVisible)
				{
					_picker.Show();
				}
				if (_picker.WindowState == System.Windows.WindowState.Minimized)
				{
					_picker.WindowState = System.Windows.WindowState.Normal;
				}
				_picker.Activate();
				return;
			}
			WallpaperPickerWindow picker = new();
			_picker = picker;
			picker.Closed += (_, _) =>
			{
				if (ReferenceEquals(_picker, picker))
				{
					_picker = null;
				}
			};
			picker.Show();
			picker.Activate();
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Could not open wallpaper picker: " + ex.Message);
			_statusMessage = "Could not open the wallpaper picker: " + ex.Message;
			NotifyStateChanged();
		}
	}

	private static void ShutdownOnDispatcher()
	{
		if (_shuttingDown)
		{
			return;
		}
		_shuttingDown = true;
		_operationVersion++;
		DisposePickerOnly();
		try
		{
			if (_host != null)
			{
				bool restore = _settings.RestoreOnExit;
				string? previous = _settings.PreviousWallpaperPath;
				DisposeHostOnly();
				if (restore && !string.IsNullOrWhiteSpace(previous) && File.Exists(previous))
				{
					WallpaperApplier.Restore(previous);
				}
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Wallpaper shutdown cleanup failed: " + ex.Message);
		}
		_userPaused = false;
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

	private static void DisposePickerOnly()
	{
		WallpaperPickerWindow? picker = _picker;
		_picker = null;
		if (picker != null)
		{
			try
			{
				picker.Close();
			}
			catch
			{
			}
		}
	}

	private static void ResumeIfNeeded()
	{
		if (_shuttingDown || _settings.Mode != WallpaperMode.Live || !_settings.LiveEnabled)
		{
			return;
		}
		string? source = _settings.LiveSourcePath;
		if (string.IsNullOrWhiteSpace(source) || !File.Exists(source))
		{
			WallpaperDiagnostics.Log("Live wallpaper source is missing; disabling live wallpaper.");
			_settings.LiveEnabled = false;
			_settings.Mode = HasUsableStaticCache() ? WallpaperMode.Static : WallpaperMode.None;
			WallpaperStore.Save(_settings);
			NotifyStateChanged();
			return;
		}
		LiveWallpaperKind? kind = LiveAssetOptimizer.Classify(source);
		if (!kind.HasValue)
		{
			WallpaperDiagnostics.Log("Live wallpaper source has an unsupported format; disabling live wallpaper.");
			_settings.LiveEnabled = false;
			_settings.Mode = HasUsableStaticCache() ? WallpaperMode.Static : WallpaperMode.None;
			WallpaperStore.Save(_settings);
			NotifyStateChanged();
			return;
		}
		_ = StartLiveFlowAsync(Path.GetFullPath(source), kind.Value);
	}

	private static async Task<bool> StartLiveFlowAsync(string sourcePath, LiveWallpaperKind kind)
	{
		int version = ++_operationVersion;
		bool wasLive = _host != null || _settings.Mode == WallpaperMode.Live;
		string? previous = (wasLive && !string.IsNullOrWhiteSpace(_settings.PreviousWallpaperPath))
			? _settings.PreviousWallpaperPath
			: WallpaperApplier.GetCurrentWallpaper();
		int fps = WallpaperStore.NormalizeFps(_settings.LiveFps);
		_busy = true;
		_busyMessage = (kind == LiveWallpaperKind.Gif)
			? $"Optimizing GIF for live wallpaper ({fps} fps)..."
			: "Starting live video wallpaper...";
		_statusMessage = _busyMessage;
		NotifyStateChanged();

		LiveOptimizeResult? gifResult = null;
		bool hostDisposed = false;
		try
		{
			DesktopMetricsSnapshot metrics = DesktopMetrics.Get();
			int targetWidth = Math.Max(1, metrics.Virtual.Width);
			int targetHeight = Math.Max(1, metrics.Virtual.Height);
			if (kind == LiveWallpaperKind.Gif)
			{
				gifResult = await LiveAssetOptimizer.OptimizeGifAsync(sourcePath, targetWidth, targetHeight, fps);
			}
			if (version != _operationVersion || _shuttingDown)
			{
				return false;
			}

			int liveWidth = gifResult?.Width ?? targetWidth;
			int liveHeight = gifResult?.Height ?? targetHeight;
			int liveFrames = gifResult?.Frames.Count ?? 0;
			long liveBytes = gifResult?.MemoryBytes ?? new FileInfo(sourcePath).Length;

			DisposeHostOnly();
			hostDisposed = true;
			LiveWallpaperHost host = new(
				gifResult?.Frames,
				gifResult?.DelaysMs,
				(kind == LiveWallpaperKind.Video) ? sourcePath : null,
				_settings.Clone(),
				_userPaused,
				OnHostPlaybackFailed);
			_host = host;
			try
			{
				host.Start();
			}
			catch
			{
				if (ReferenceEquals(_host, host))
				{
					_host = null;
				}
				try
				{
					host.Dispose();
				}
				catch
				{
				}
				throw;
			}

			_settings.Mode = WallpaperMode.Live;
			_settings.LiveEnabled = true;
			_settings.LiveSourcePath = sourcePath;
			_settings.LiveKind = kind;
			_settings.LiveFps = fps;
			_settings.LiveOptimizedWidth = liveWidth;
			_settings.LiveOptimizedHeight = liveHeight;
			_settings.LiveOptimizedFrames = liveFrames;
			_settings.LiveOptimizedBytes = liveBytes;
			_settings.PreviousWallpaperPath = previous;
			WallpaperStore.Save(_settings);

			_busy = false;
			_busyMessage = null;
			_statusMessage = (kind == LiveWallpaperKind.Gif)
				? $"Live GIF wallpaper running ({liveWidth} × {liveHeight}, {liveFrames} frames at {fps} fps, {FormatBytes(liveBytes)})."
				: $"Live video wallpaper running ({Path.GetFileName(sourcePath)}, muted, matched to {liveWidth} × {liveHeight}).";
			NotifyStateChanged();
			return true;
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Live wallpaper start failed: " + ex.Message);
			if (version == _operationVersion && !_shuttingDown)
			{
				_busy = false;
				_busyMessage = null;
				if (_host == null && (hostDisposed || _settings.Mode == WallpaperMode.Live || _settings.LiveEnabled))
				{
					RestoreAfterLiveFailure(previous);
				}
				_statusMessage = "Could not start live wallpaper: " + ex.Message;
				NotifyStateChanged();
			}
			return false;
		}
	}

	private static void StopLiveOnDispatcher()
	{
		if (_shuttingDown)
		{
			return;
		}
		_operationVersion++;
		_busy = false;
		_busyMessage = null;
		string? previous = _settings.PreviousWallpaperPath;
		DisposeHostOnly();
		_userPaused = false;
		bool appliedStatic = false;
		string? staticPath = _settings.StaticOptimizedPath;
		if (!string.IsNullOrWhiteSpace(staticPath) && File.Exists(staticPath))
		{
			appliedStatic = WallpaperApplier.Apply(staticPath);
		}
		if (!appliedStatic && !string.IsNullOrWhiteSpace(previous) && File.Exists(previous))
		{
			WallpaperApplier.Restore(previous);
		}
		_settings.Mode = appliedStatic ? WallpaperMode.Static : WallpaperMode.None;
		_settings.LiveEnabled = false;
		_settings.PreviousWallpaperPath = null;
		WallpaperStore.Save(_settings);
		_statusMessage = appliedStatic
			? "Live wallpaper stopped. Static wallpaper restored."
			: "Live wallpaper stopped. Previous wallpaper restored.";
		NotifyStateChanged();
	}

	private static void OnHostPlaybackFailed()
	{
		Post(() =>
		{
			if (_shuttingDown || _host == null)
			{
				return;
			}
			_operationVersion++;
			_busy = false;
			_busyMessage = null;
			string? previous = _settings.PreviousWallpaperPath;
			DisposeHostOnly();
			_userPaused = false;
			RestoreAfterLiveFailure(previous);
			_statusMessage = "Live video playback failed. Previous wallpaper restored.";
			NotifyStateChanged();
		});
	}

	private static void RestoreAfterLiveFailure(string? previous)
	{
		bool appliedStatic = false;
		string? staticPath = _settings.StaticOptimizedPath;
		if (!string.IsNullOrWhiteSpace(staticPath) && File.Exists(staticPath))
		{
			appliedStatic = WallpaperApplier.Apply(staticPath);
		}
		if (!appliedStatic && !string.IsNullOrWhiteSpace(previous) && File.Exists(previous))
		{
			WallpaperApplier.Restore(previous);
		}
		_settings.Mode = appliedStatic ? WallpaperMode.Static : WallpaperMode.None;
		_settings.LiveEnabled = false;
		_settings.PreviousWallpaperPath = null;
		WallpaperStore.Save(_settings);
	}

	private static void DisposeHostOnly()
	{
		LiveWallpaperHost? host = _host;
		_host = null;
		if (host != null)
		{
			try
			{
				host.Dispose();
			}
			catch (Exception ex)
			{
				WallpaperDiagnostics.Log("Live wallpaper host dispose error: " + ex.Message);
			}
		}
	}

	private static bool HasUsableStaticCache()
	{
		return !string.IsNullOrWhiteSpace(_settings.StaticOptimizedPath) && File.Exists(_settings.StaticOptimizedPath);
	}

	private static string BuildStaticCacheKey(string sourcePath, int width, int height, int quality)
	{
		FileInfo info = new(sourcePath);
		string seed = $"{sourcePath}|{info.Length}|{info.LastWriteTimeUtc.Ticks}|{width}x{height}|q{quality}";
		byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(seed));
		return Convert.ToHexString(hash.AsSpan(0, 8)).ToLowerInvariant();
	}

	private static void CleanupStaticCache(string keepPath, string? alsoKeepPath)
	{
		try
		{
			if (!Directory.Exists(WallpaperPaths.Cache))
			{
				return;
			}
			string keepFull = Path.GetFullPath(keepPath);
			string? alsoFull = ((!string.IsNullOrWhiteSpace(alsoKeepPath) && File.Exists(alsoKeepPath)) ? Path.GetFullPath(alsoKeepPath) : null);
			foreach (string file in Directory.EnumerateFiles(WallpaperPaths.Cache, "static-*"))
			{
				string full = Path.GetFullPath(file);
				if (string.Equals(full, keepFull, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (alsoFull != null && string.Equals(full, alsoFull, StringComparison.OrdinalIgnoreCase))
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
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Static cache cleanup error: " + ex.Message);
		}
	}

	private static void DeleteIfUnreferenced(string path)
	{
		try
		{
			string full = Path.GetFullPath(path);
			string? current = string.IsNullOrWhiteSpace(_settings.StaticOptimizedPath) ? null : Path.GetFullPath(_settings.StaticOptimizedPath);
			string? previous = string.IsNullOrWhiteSpace(_settings.PreviousWallpaperPath) ? null : Path.GetFullPath(_settings.PreviousWallpaperPath);
			if (string.Equals(full, current, StringComparison.OrdinalIgnoreCase) || (previous != null && string.Equals(full, previous, StringComparison.OrdinalIgnoreCase)))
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
}

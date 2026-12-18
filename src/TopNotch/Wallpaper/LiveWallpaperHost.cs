using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace NotchPixel.Wallpaper;

internal sealed class LiveWallpaperHost : IDisposable
{
	private const int WatchdogIntervalMs = 1000;

	private const int GifTickIntervalMs = 15;

	private const int LiveWindowStyle = 0x56000000;

	private const int LiveWindowExStyle = 0x080000A0;

	private readonly IReadOnlyList<BitmapSource>? _gifFrames;

	private readonly IReadOnlyList<int>? _gifDelaysMs;

	private readonly string? _videoPath;

	private readonly Action _playbackFailed;

	private WallpaperSettings _options;

	private Dispatcher? _dispatcher;

	private HwndSource? _source;

	private Grid? _root;

	private Image? _gifImage;

	private MediaElement? _media;

	private DispatcherTimer? _frameTimer;

	private DispatcherTimer? _watchdogTimer;

	private IntPtr _hwnd;

	private IntPtr _host;

	private DesktopBounds _lastBounds;

	private int _frameIndex;

	private double _frameAccumMs;

	private long _lastTickTimestamp;

	private bool _userPaused;

	private bool _covered;

	private bool _batteryPaused;

	private bool _locked;

	private bool _playbackPaused;

	private bool _videoStarted;

	private bool _videoFailed;

	private bool _sessionHooked;

	private bool _disposed;

	private string? _pauseReason;

	public bool UserPaused => _userPaused;

	public bool Paused => _playbackPaused;

	public string? PauseReason => _pauseReason;

	public bool IsAlive => !_disposed && _source != null && _hwnd != IntPtr.Zero && DesktopWindowHost.IsWindowAlive(_hwnd);

	public LiveWallpaperHost(IReadOnlyList<BitmapSource>? gifFrames, IReadOnlyList<int>? gifDelaysMs, string? videoPath, WallpaperSettings options, bool userPaused, Action playbackFailed)
	{
		_gifFrames = ((gifFrames != null && gifFrames.Count > 0) ? gifFrames : null);
		_gifDelaysMs = ((gifFrames != null && gifFrames.Count > 0) ? gifDelaysMs : null);
		_videoPath = videoPath;
		_options = options.Clone();
		_userPaused = userPaused;
		_playbackFailed = playbackFailed;
		if (_gifFrames == null && string.IsNullOrWhiteSpace(_videoPath))
		{
			throw new ArgumentException("A GIF frame set or video path is required.");
		}
		if (_gifFrames != null && (_gifDelaysMs == null || _gifDelaysMs.Count != _gifFrames.Count))
		{
			throw new ArgumentException("GIF frame delays must match the frame count.");
		}
	}

	public void Start()
	{
		if (_disposed)
		{
			return;
		}
		_dispatcher = Dispatcher.CurrentDispatcher;
		DesktopMetricsSnapshot metrics = DesktopMetrics.Get();
		_lastBounds = metrics.Virtual;
		CreateWindow(metrics.Virtual);
		_frameTimer = new DispatcherTimer(DispatcherPriority.Render, _dispatcher)
		{
			Interval = TimeSpan.FromMilliseconds(GifTickIntervalMs)
		};
		_frameTimer.Tick += OnFrameTick;
		_watchdogTimer = new DispatcherTimer(DispatcherPriority.Normal, _dispatcher)
		{
			Interval = TimeSpan.FromMilliseconds(WatchdogIntervalMs)
		};
		_watchdogTimer.Tick += OnWatchdogTick;
		_watchdogTimer.Start();
		SystemEvents.SessionSwitch += OnSessionSwitch;
		_sessionHooked = true;
		_covered = _options.PauseWhenCovered && DesktopMetrics.IsFullscreenForeground();
		_batteryPaused = _options.PauseOnBattery && DesktopMetrics.IsOnBattery();
		EvaluatePause(force: true);
	}

	public void UpdateOptions(WallpaperSettings options)
	{
		_options = options.Clone();
		if (_disposed)
		{
			return;
		}
		_covered = _options.PauseWhenCovered && DesktopMetrics.IsFullscreenForeground();
		_batteryPaused = _options.PauseOnBattery && DesktopMetrics.IsOnBattery();
		EvaluatePause(force: false);
	}

	public void SetUserPaused(bool paused)
	{
		_userPaused = paused;
		if (!_disposed)
		{
			EvaluatePause(force: false);
		}
	}

	private void CreateWindow(DesktopBounds bounds)
	{
		bool isGif = _gifFrames != null;
		_root = new Grid
		{
			Background = Brushes.Black,
			ClipToBounds = true,
			IsHitTestVisible = false
		};
		if (isGif)
		{
			_gifImage = new Image
			{
				Stretch = Stretch.UniformToFill,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch,
				IsHitTestVisible = false,
				SnapsToDevicePixels = true,
				Source = _gifFrames![_frameIndex % _gifFrames.Count]
			};
			RenderOptions.SetBitmapScalingMode(_gifImage, BitmapScalingMode.Linear);
			_root.Children.Add(_gifImage);
		}
		else
		{
			_media = new MediaElement
			{
				LoadedBehavior = MediaState.Manual,
				UnloadedBehavior = MediaState.Manual,
				Stretch = Stretch.UniformToFill,
				IsMuted = true,
				Volume = 0.0,
				ScrubbingEnabled = false,
				IsHitTestVisible = false,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				VerticalAlignment = VerticalAlignment.Stretch
			};
			_media.MediaOpened += OnMediaOpened;
			_media.MediaEnded += OnMediaEnded;
			_media.MediaFailed += OnMediaFailed;
			_root.Children.Add(_media);
		}

		IntPtr host = DesktopWindowHost.FindDesktopHost();
		if (host == IntPtr.Zero)
		{
			throw new InvalidOperationException("The desktop wallpaper host window could not be found.");
		}
		HwndSourceParameters parameters = new("TopNotch Live Wallpaper", Math.Max(1, bounds.Width), Math.Max(1, bounds.Height))
		{
			WindowStyle = LiveWindowStyle,
			ExtendedWindowStyle = LiveWindowExStyle,
			ParentWindow = host,
			PositionX = 0,
			PositionY = 0,
			UsesPerPixelOpacity = false
		};
		HwndSource source = new(parameters);
		source.RootVisual = _root;
		_source = source;
		_hwnd = source.Handle;
		_host = host;
		_lastBounds = DesktopMetrics.Get().Virtual;
		DesktopWindowHost.PositionOnHost(_hwnd, _host);
		StartMediaAfterCreate();
	}

	private void StartMediaAfterCreate()
	{
		_videoStarted = false;
		_videoFailed = false;
		if (_gifFrames != null)
		{
			if (_gifImage != null)
			{
				_gifImage.Source = _gifFrames[_frameIndex % _gifFrames.Count];
			}
			_frameAccumMs = 0.0;
			if (!_playbackPaused && _frameTimer != null)
			{
				_lastTickTimestamp = Stopwatch.GetTimestamp();
				_frameTimer.Start();
			}
			return;
		}
		if (_media != null && !string.IsNullOrWhiteSpace(_videoPath) && File.Exists(_videoPath))
		{
			try
			{
				_media.Source = new Uri(Path.GetFullPath(_videoPath), UriKind.Absolute);
				_videoStarted = true;
				if (!_playbackPaused)
				{
					_media.Play();
				}
			}
			catch (Exception ex)
			{
				HandleVideoFailure("Could not start video playback: " + ex.Message);
			}
		}
		else if (_media != null)
		{
			HandleVideoFailure("The live wallpaper video file could not be found.");
		}
	}

	private void DestroyWindow()
	{
		if (_frameTimer != null)
		{
			_frameTimer.Stop();
		}
		if (_media != null)
		{
			_media.MediaOpened -= OnMediaOpened;
			_media.MediaEnded -= OnMediaEnded;
			_media.MediaFailed -= OnMediaFailed;
			try
			{
				_media.Stop();
				_media.Close();
				_media.Source = null;
			}
			catch
			{
			}
			_media = null;
		}
		if (_gifImage != null)
		{
			_gifImage.Source = null;
			_gifImage = null;
		}
		_root = null;
		HwndSource? source = _source;
		_source = null;
		_hwnd = IntPtr.Zero;
		_host = IntPtr.Zero;
		_videoStarted = false;
		if (source != null)
		{
			try
			{
				source.RootVisual = null;
			}
			catch
			{
			}
			try
			{
				source.Dispose();
			}
			catch
			{
			}
		}
	}

	private void RebuildWindow()
	{
		try
		{
			DesktopBounds bounds = DesktopMetrics.Get().Virtual;
			DestroyWindow();
			CreateWindow(bounds);
			_lastBounds = bounds;
			EvaluatePause(force: true);
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Failed to rebuild live wallpaper window: " + ex.Message);
		}
	}

	private void OnFrameTick(object? sender, EventArgs e)
	{
		if (_disposed || _playbackPaused || _gifFrames == null || _gifDelaysMs == null || _gifImage == null)
		{
			return;
		}
		long now = Stopwatch.GetTimestamp();
		double deltaMs = (now - _lastTickTimestamp) * 1000.0 / Stopwatch.Frequency;
		_lastTickTimestamp = now;
		if (deltaMs <= 0.0)
		{
			return;
		}
		_frameAccumMs += Math.Min(deltaMs, 250.0);
		int count = _gifFrames.Count;
		int guard = 0;
		while (guard++ < count && _frameAccumMs >= Math.Max(1, _gifDelaysMs[_frameIndex]))
		{
			_frameAccumMs -= Math.Max(1, _gifDelaysMs[_frameIndex]);
			_frameIndex = (_frameIndex + 1) % count;
		}
		if (_frameIndex >= count)
		{
			_frameIndex = 0;
		}
		BitmapSource next = _gifFrames[_frameIndex];
		if (!ReferenceEquals(_gifImage.Source, next))
		{
			_gifImage.Source = next;
		}
	}

	private void OnMediaOpened(object? sender, RoutedEventArgs e)
	{
		if (_disposed || _media == null || _videoFailed)
		{
			return;
		}
		if (!_playbackPaused)
		{
			try
			{
				_media.Play();
			}
			catch (Exception ex)
			{
				HandleVideoFailure("Could not play video: " + ex.Message);
			}
		}
	}

	private void OnMediaEnded(object? sender, RoutedEventArgs e)
	{
		if (_disposed || _media == null || _videoFailed)
		{
			return;
		}
		try
		{
			_media.Position = TimeSpan.Zero;
			if (!_playbackPaused)
			{
				_media.Play();
			}
		}
		catch (Exception ex)
		{
			HandleVideoFailure("Could not loop video: " + ex.Message);
		}
	}

	private void OnMediaFailed(object? sender, ExceptionRoutedEventArgs e)
	{
		HandleVideoFailure("Video playback failed: " + (e.ErrorException?.Message ?? "unsupported format or codec"));
	}

	private void HandleVideoFailure(string message)
	{
		if (_disposed || _videoFailed)
		{
			return;
		}
		_videoFailed = true;
		WallpaperDiagnostics.Log("Live wallpaper " + message);
		try
		{
			_media?.Stop();
		}
		catch
		{
		}
		try
		{
			_playbackFailed();
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Live wallpaper failure handler error: " + ex.Message);
		}
	}

	private void OnWatchdogTick(object? sender, EventArgs e)
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			if (_source == null || _hwnd == IntPtr.Zero || !DesktopWindowHost.IsWindowAlive(_hwnd))
			{
				RebuildWindow();
				return;
			}
			if (_host == IntPtr.Zero || !DesktopWindowHost.IsAttached(_hwnd, _host))
			{
				IntPtr attached = DesktopWindowHost.Attach(_hwnd);
				if (attached != IntPtr.Zero)
				{
					_host = attached;
					_lastBounds = DesktopMetrics.Get().Virtual;
					DesktopWindowHost.PositionOnHost(_hwnd, _host);
				}
			}
			else
			{
				DesktopBounds current = DesktopMetrics.Get().Virtual;
				if (!current.Equals(_lastBounds))
				{
					_lastBounds = current;
					DesktopWindowHost.PositionOnHost(_hwnd, _host);
				}
			}
			_covered = _options.PauseWhenCovered && DesktopMetrics.IsFullscreenForeground();
			_batteryPaused = _options.PauseOnBattery && DesktopMetrics.IsOnBattery();
			EvaluatePause(force: false);
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Live wallpaper watchdog error: " + ex.Message);
		}
	}

	private void OnSessionSwitch(object sender, SessionSwitchEventArgs e)
	{
		bool? locked = e.Reason switch
		{
			SessionSwitchReason.SessionLock or SessionSwitchReason.ConsoleDisconnect or SessionSwitchReason.RemoteDisconnect or SessionSwitchReason.SessionLogoff => true,
			SessionSwitchReason.SessionUnlock or SessionSwitchReason.ConsoleConnect or SessionSwitchReason.RemoteConnect or SessionSwitchReason.SessionLogon => false,
			_ => null
		};
		if (!locked.HasValue || _disposed)
		{
			return;
		}
		bool value = locked.Value;
		Dispatcher? dispatcher = _dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		try
		{
			dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
			{
				_locked = value;
				EvaluatePause(force: false);
			}));
		}
		catch
		{
		}
	}

	private string? ComputePauseReason()
	{
		if (_userPaused)
		{
			return "Paused";
		}
		if (_locked)
		{
			return "Paused while locked";
		}
		if (_covered && _options.PauseWhenCovered)
		{
			return "Paused while covered";
		}
		if (_batteryPaused && _options.PauseOnBattery)
		{
			return "Paused on battery";
		}
		return null;
	}

	private void EvaluatePause(bool force)
	{
		if (_disposed)
		{
			return;
		}
		string? reason = ComputePauseReason();
		bool shouldPause = reason != null;
		_pauseReason = reason;
		if (!force && shouldPause == _playbackPaused)
		{
			return;
		}
		_playbackPaused = shouldPause;
		if (_gifFrames != null)
		{
			if (_frameTimer != null)
			{
				if (shouldPause)
				{
					_frameTimer.Stop();
				}
				else if (!_frameTimer.IsEnabled)
				{
					_lastTickTimestamp = Stopwatch.GetTimestamp();
					_frameTimer.Start();
				}
			}
		}
		else if (_media != null && !_videoFailed)
		{
			try
			{
				if (shouldPause)
				{
					_media.Pause();
				}
				else if (_videoStarted)
				{
					_media.Play();
				}
			}
			catch (Exception ex)
			{
				WallpaperDiagnostics.Log("Live wallpaper pause/resume error: " + ex.Message);
			}
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		_disposed = true;
		if (_watchdogTimer != null)
		{
			_watchdogTimer.Stop();
			_watchdogTimer.Tick -= OnWatchdogTick;
			_watchdogTimer = null;
		}
		if (_frameTimer != null)
		{
			_frameTimer.Stop();
			_frameTimer.Tick -= OnFrameTick;
			_frameTimer = null;
		}
		if (_sessionHooked)
		{
			_sessionHooked = false;
			try
			{
				SystemEvents.SessionSwitch -= OnSessionSwitch;
			}
			catch
			{
			}
		}
		DestroyWindow();
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace NotchPixel.Wallpaper;

internal sealed class WallpaperPickerWindow : Window
{
	private static readonly SolidColorBrush BgBrush = MakeBrush(15, 15, 17);

	private static readonly SolidColorBrush CardBrush = MakeBrush(23, 23, 26);

	private static readonly SolidColorBrush CardBorderBrush = MakeBrush(42, 42, 49);

	private static readonly SolidColorBrush PreviewBgBrush = MakeBrush(10, 10, 12);

	private static readonly SolidColorBrush ControlBgBrush = MakeBrush(32, 32, 38);

	private static readonly SolidColorBrush ControlBorderBrush = MakeBrush(48, 48, 56);

	private static readonly SolidColorBrush ControlHoverBrush = MakeBrush(43, 43, 51);

	private static readonly SolidColorBrush AccentBrush = MakeBrush(10, 132, 255);

	private static readonly SolidColorBrush AccentHoverBrush = MakeBrush(43, 149, 255);

	private static readonly SolidColorBrush TextPrimaryBrush = MakeBrush(242, 242, 245);

	private static readonly SolidColorBrush TextSecondaryBrush = MakeBrush(155, 155, 166);

	private static readonly SolidColorBrush TextMutedBrush = MakeBrush(110, 110, 120);

	private static readonly SolidColorBrush SuccessBrush = MakeBrush(91, 214, 138);

	private static readonly SolidColorBrush SuccessBgBrush = MakeBrush(19, 38, 27);

	private static readonly SolidColorBrush WarningBrush = MakeBrush(255, 179, 64);

	private static readonly SolidColorBrush WarningBgBrush = MakeBrush(42, 33, 20);

	private static readonly SolidColorBrush InfoBrush = MakeBrush(111, 182, 255);

	private static readonly SolidColorBrush InfoBgBrush = MakeBrush(18, 35, 56);

	private static readonly SolidColorBrush NeutralBgBrush = MakeBrush(32, 32, 38);

	private static readonly SolidColorBrush DangerBrush = MakeBrush(255, 138, 130);

	private readonly DispatcherTimer _pollTimer;

	private readonly TextBlock _statusText;

	private readonly ProgressBar _busyBar;

	private readonly Border _statusChip;

	private readonly TextBlock _statusChipText;

	private readonly RadioButton _staticModePill;

	private readonly RadioButton _liveModePill;

	private readonly Button _chooseButton;

	private readonly Button _staticPrimaryButton;

	private readonly Button _livePrimaryButton;

	private readonly Button _stopButton;

	private readonly Button _pauseButton;

	private readonly StackPanel _staticContent;

	private readonly StackPanel _staticActionPanel;

	private readonly StackPanel _liveContent;

	private readonly StackPanel _liveActionPanel;

	private readonly Grid _liveButtonsRow;

	private readonly Image _previewImage;

	private readonly StackPanel _previewPlaceholder;

	private readonly TextBlock _previewPlaceholderTitle;

	private readonly TextBlock _previewPlaceholderText;

	private readonly Border _videoBadge;

	private readonly TextBlock _fileNameText;

	private readonly TextBlock _fileMetaText;

	private readonly TextBlock _staticResolutionText;

	private readonly TextBlock _staticSizeText;

	private readonly TextBlock _staticSourceText;

	private readonly TextBlock _fpsNoteText;

	private readonly CheckBox _pauseCoveredCheck;

	private readonly CheckBox _pauseBatteryCheck;

	private readonly CheckBox _restoreExitCheck;

	private readonly List<RadioButton> _fpsPills = new();

	private readonly bool _initialLiveMode;

	private bool _isLiveMode;

	private bool _suppressEvents;

	private bool _closed;

	private bool _busy;

	private string? _pendingStaticPath;

	private string? _pendingLivePath;

	private string _previewKey = "";

	private int _previewVersion;

	private WallpaperStatus _status;

	public WallpaperPickerWindow()
	{
		_status = WallpaperManager.GetStatus();
		bool liveMode = _status.LiveActive || _status.Mode == WallpaperMode.Live || (_status.Mode == WallpaperMode.None && !string.IsNullOrWhiteSpace(_status.LiveSourcePath));
		_initialLiveMode = liveMode;
		_isLiveMode = liveMode;

		Title = "TopNotch Wallpaper";
		Width = 900.0;
		Height = 700.0;
		WindowStyle = WindowStyle.None;
		AllowsTransparency = true;
		Background = Brushes.Transparent;
		ResizeMode = ResizeMode.NoResize;
		ShowInTaskbar = true;
		WindowStartupLocation = WindowStartupLocation.CenterScreen;
		FontFamily = new FontFamily("Segoe UI");
		Foreground = TextPrimaryBrush;
		TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
		try
		{
			Icon = LoadAppIcon();
		}
		catch
		{
		}

		Border shell = new()
		{
			Margin = new Thickness(12.0),
			CornerRadius = new CornerRadius(16.0),
			Background = BgBrush,
			BorderBrush = CardBorderBrush,
			BorderThickness = new Thickness(1.0),
			Effect = new DropShadowEffect
			{
				Color = Colors.Black,
				BlurRadius = 20.0,
				ShadowDepth = 4.0,
				Opacity = 0.5,
				Direction = 270.0
			}
		};
		Grid root = new();
		shell.Child = root;
		Content = shell;

		root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(54.0) });
		root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		BuildTitleBar(root);
		BuildBody(root, out _staticModePill, out _liveModePill, out _chooseButton, out _staticPrimaryButton, out _livePrimaryButton, out _stopButton, out _pauseButton, out _staticContent, out _staticActionPanel, out _liveContent, out _liveActionPanel, out _liveButtonsRow, out _previewImage, out _previewPlaceholder, out _previewPlaceholderTitle, out _previewPlaceholderText, out _videoBadge, out _fileNameText, out _fileMetaText, out _staticResolutionText, out _staticSizeText, out _staticSourceText, out _fpsNoteText, out _pauseCoveredCheck, out _pauseBatteryCheck, out _restoreExitCheck);
		BuildStatusBar(root, out _busyBar, out _statusText);
		BuildStatusChip(out _statusChip, out _statusChipText);

		// The chip lives in the mode row, created during BuildBody; attach it there.
		AttachStatusChip();

		_pollTimer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromSeconds(1.0)
		};
		_pollTimer.Tick += OnPollTick;

		_suppressEvents = true;
		_staticModePill.IsChecked = !_isLiveMode;
		_liveModePill.IsChecked = _isLiveMode;
		_suppressEvents = false;

		_staticModePill.Checked += OnModeChecked;
		_liveModePill.Checked += OnModeChecked;
		_chooseButton.Click += OnChooseClick;
		_staticPrimaryButton.Click += OnPrimaryClick;
		_livePrimaryButton.Click += OnPrimaryClick;
		_stopButton.Click += OnStopClick;
		_pauseButton.Click += OnPauseClick;
		_pauseCoveredCheck.Checked += OnOptionsChanged;
		_pauseCoveredCheck.Unchecked += OnOptionsChanged;
		_pauseBatteryCheck.Checked += OnOptionsChanged;
		_pauseBatteryCheck.Unchecked += OnOptionsChanged;
		_restoreExitCheck.Checked += OnOptionsChanged;
		_restoreExitCheck.Unchecked += OnOptionsChanged;
		foreach (RadioButton pill in _fpsPills)
		{
			pill.Checked += OnFpsChecked;
		}
		Loaded += OnLoaded;
		Closed += OnClosed;
		PreviewKeyDown += OnPreviewKeyDown;

		ApplyModeVisibility();
		RefreshFromManager(forcePreview: true);
	}

	private static SolidColorBrush MakeBrush(byte r, byte g, byte b)
	{
		SolidColorBrush brush = new(Color.FromRgb(r, g, b));
		brush.Freeze();
		return brush;
	}

	private static ImageSource? LoadAppIcon()
	{
		try
		{
			string? processPath = Environment.ProcessPath;
			if (string.IsNullOrWhiteSpace(processPath))
			{
				return null;
			}
			using System.Drawing.Icon? icon = System.Drawing.Icon.ExtractAssociatedIcon(processPath);
			if (icon == null)
			{
				return null;
			}
			BitmapSource source = System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			source.Freeze();
			return source;
		}
		catch
		{
			return null;
		}
	}

	private void BuildTitleBar(Grid root)
	{
		Grid bar = new()
		{
			Background = Brushes.Transparent
		};
		bar.MouseLeftButtonDown += OnTitleBarMouseDown;
		Grid.SetRow(bar, 0);
		root.Children.Add(bar);

		StackPanel left = new()
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(20.0, 0.0, 0.0, 0.0)
		};
		Image icon = new()
		{
			Width = 26.0,
			Height = 26.0,
			Margin = new Thickness(0.0, 0.0, 11.0, 0.0),
			Source = LoadAppIcon(),
			VerticalAlignment = VerticalAlignment.Center
		};
		RenderOptions.SetBitmapScalingMode(icon, BitmapScalingMode.HighQuality);
		left.Children.Add(icon);
		StackPanel titles = new()
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		titles.Children.Add(new TextBlock
		{
			Text = "Wallpaper Studio",
			FontSize = 15.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush
		});
		titles.Children.Add(new TextBlock
		{
			Text = "TopNotch · static and live desktop backgrounds",
			FontSize = 11.5,
			Foreground = TextSecondaryBrush,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		});
		left.Children.Add(titles);
		bar.Children.Add(left);

		Button close = CreateButton("✕", primary: false, 34.0);
		close.Width = 34.0;
		close.Padding = new Thickness(0.0);
		close.FontSize = 13.0;
		close.HorizontalAlignment = HorizontalAlignment.Right;
		close.VerticalAlignment = VerticalAlignment.Center;
		close.Margin = new Thickness(0.0, 0.0, 16.0, 0.0);
		close.ToolTip = "Close";
		close.Click += (_, _) => Close();
		bar.Children.Add(close);
	}

	private void BuildBody(
		Grid root,
		out RadioButton staticModePill,
		out RadioButton liveModePill,
		out Button chooseButton,
		out Button staticPrimaryButton,
		out Button livePrimaryButton,
		out Button stopButton,
		out Button pauseButton,
		out StackPanel staticContent,
		out StackPanel staticActionPanel,
		out StackPanel liveContent,
		out StackPanel liveActionPanel,
		out Grid liveButtonsRow,
		out Image previewImage,
		out StackPanel previewPlaceholder,
		out TextBlock previewPlaceholderTitle,
		out TextBlock previewPlaceholderText,
		out Border videoBadge,
		out TextBlock fileNameText,
		out TextBlock fileMetaText,
		out TextBlock staticResolutionText,
		out TextBlock staticSizeText,
		out TextBlock staticSourceText,
		out TextBlock fpsNoteText,
		out CheckBox pauseCoveredCheck,
		out CheckBox pauseBatteryCheck,
		out CheckBox restoreExitCheck)
	{
		Grid body = new()
		{
			Margin = new Thickness(24.0, 0.0, 24.0, 10.0)
		};
		Grid.SetRow(body, 1);
		root.Children.Add(body);
		body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });

		Grid modeRow = new()
		{
			Height = 36.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0)
		};
		Grid.SetRow(modeRow, 0);
		body.Children.Add(modeRow);
		modeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		modeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		modeRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

		StackPanel modePills = new()
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		staticModePill = CreatePillRadio("Static image", "TopNotchWallpaperMode", 13.0, 17.0, 144.0, 36.0);
		liveModePill = CreatePillRadio("Live wallpaper", "TopNotchWallpaperMode", 13.0, 17.0, 144.0, 36.0);
		liveModePill.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		modePills.Children.Add(staticModePill);
		modePills.Children.Add(liveModePill);
		Grid.SetColumn(modePills, 0);
		modeRow.Children.Add(modePills);

		// Status chip container (content added by AttachStatusChip).
		Grid chipHost = new()
		{
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		chipHost.Name = "StatusChipHost";
		Grid.SetColumn(chipHost, 2);
		modeRow.Children.Add(chipHost);

		Grid main = new();
		Grid.SetRow(main, 1);
		body.Children.Add(main);
		main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(430.0) });
		main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16.0) });
		main.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

		// Left preview card.
		Border previewCard = new()
		{
			Background = CardBrush,
			BorderBrush = CardBorderBrush,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(14.0),
			Padding = new Thickness(16.0)
		};
		Grid.SetColumn(previewCard, 0);
		main.Children.Add(previewCard);
		Grid previewLayout = new();
		previewCard.Child = previewLayout;
		previewLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		previewLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		previewLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		previewLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		Border previewHost = new()
		{
			Background = PreviewBgBrush,
			BorderBrush = MakeBrush(32, 32, 39),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			ClipToBounds = true
		};
		Grid.SetRow(previewHost, 0);
		previewLayout.Children.Add(previewHost);
		Grid previewGrid = new();
		previewHost.Child = previewGrid;

		previewImage = new Image
		{
			Stretch = Stretch.Uniform,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			VerticalAlignment = VerticalAlignment.Stretch,
			Margin = new Thickness(6.0),
			Visibility = Visibility.Collapsed
		};
		RenderOptions.SetBitmapScalingMode(previewImage, BitmapScalingMode.HighQuality);
		previewGrid.Children.Add(previewImage);

		previewPlaceholder = new StackPanel
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(20.0)
		};
		previewPlaceholderTitle = new TextBlock
		{
			Text = "No preview yet",
			FontSize = 15.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextSecondaryBrush,
			HorizontalAlignment = HorizontalAlignment.Center,
			TextAlignment = TextAlignment.Center
		};
		previewPlaceholderText = new TextBlock
		{
			Text = "Choose a wallpaper to see it here.",
			FontSize = 12.0,
			Foreground = TextMutedBrush,
			HorizontalAlignment = HorizontalAlignment.Center,
			TextAlignment = TextAlignment.Center,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0),
			MaxWidth = 280.0
		};
		previewPlaceholder.Children.Add(previewPlaceholderTitle);
		previewPlaceholder.Children.Add(previewPlaceholderText);
		previewGrid.Children.Add(previewPlaceholder);

		videoBadge = new Border
		{
			Background = MakeBrush(0, 0, 0),
			Opacity = 0.82,
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(8.0, 3.0, 8.0, 3.0),
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(10.0),
			Visibility = Visibility.Collapsed,
			Child = new TextBlock
			{
				Text = "VIDEO",
				FontSize = 10.0,
				FontWeight = FontWeights.Bold,
				Foreground = Brushes.White
			}
		};
		previewGrid.Children.Add(videoBadge);

		fileNameText = new TextBlock
		{
			FontSize = 15.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush,
			TextTrimming = TextTrimming.CharacterEllipsis,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Grid.SetRow(fileNameText, 1);
		previewLayout.Children.Add(fileNameText);

		fileMetaText = new TextBlock
		{
			FontSize = 12.0,
			Foreground = TextSecondaryBrush,
			TextWrapping = TextWrapping.Wrap,
			TextTrimming = TextTrimming.CharacterEllipsis,
			LineHeight = 17.0,
			MaxHeight = 36.0,
			Margin = new Thickness(0.0, 3.0, 0.0, 0.0)
		};
		Grid.SetRow(fileMetaText, 2);
		previewLayout.Children.Add(fileMetaText);

		chooseButton = CreateButton("Choose static image...", primary: false, 40.0);
		chooseButton.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		chooseButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		Grid.SetRow(chooseButton, 3);
		previewLayout.Children.Add(chooseButton);

		// Right options card.
		Border optionsCard = new()
		{
			Background = CardBrush,
			BorderBrush = CardBorderBrush,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(14.0),
			Padding = new Thickness(18.0)
		};
		Grid.SetColumn(optionsCard, 2);
		main.Children.Add(optionsCard);
		Grid optionsLayout = new();
		optionsCard.Child = optionsLayout;
		optionsLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		optionsLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1.0, GridUnitType.Star) });
		optionsLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		StackPanel panelTop = new();
		Grid.SetRow(panelTop, 0);
		optionsLayout.Children.Add(panelTop);

		TextBlock staticHeading = new()
		{
			Text = "Static wallpaper",
			FontSize = 18.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush
		};
		TextBlock staticSubtitle = new()
		{
			Text = "Choose a photo or illustration. TopNotch crops it for your primary display and compresses it as an optimized JPEG.",
			FontSize = 12.0,
			Foreground = TextSecondaryBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 17.5,
			Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
		};

		staticContent = new StackPanel();
		staticContent.Children.Add(staticHeading);
		staticContent.Children.Add(staticSubtitle);

		Border staticInfo = new()
		{
			Background = MakeBrush(17, 17, 20),
			BorderBrush = MakeBrush(36, 36, 43),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(12.0),
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		StackPanel staticInfoStack = new();
		staticResolutionText = new TextBlock
		{
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush
		};
		staticSizeText = new TextBlock
		{
			FontSize = 11.5,
			Foreground = TextSecondaryBrush,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap
		};
		staticSourceText = new TextBlock
		{
			FontSize = 11.5,
			Foreground = TextMutedBrush,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0),
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		staticInfoStack.Children.Add(staticResolutionText);
		staticInfoStack.Children.Add(staticSizeText);
		staticInfoStack.Children.Add(staticSourceText);
		staticInfo.Child = staticInfoStack;
		staticContent.Children.Add(staticInfo);

		StackPanel staticBullets = new()
		{
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		staticBullets.Children.Add(CreateBulletRow("Center-cropped and resized for your primary monitor so the image stays sharp without wasting memory."));
		staticBullets.Children.Add(CreateBulletRow("Re-encoded as JPEG at quality 88 (adjustable in settings storage) to keep the file small."));
		staticBullets.Children.Add(CreateBulletRow("Applied directly as the Windows desktop wallpaper; any live wallpaper is stopped."));
		staticContent.Children.Add(staticBullets);
		panelTop.Children.Add(staticContent);

		liveContent = new StackPanel
		{
			Visibility = Visibility.Collapsed
		};
		liveContent.Children.Add(new TextBlock
		{
			Text = "Live wallpaper",
			FontSize = 18.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush
		});
		liveContent.Children.Add(new TextBlock
		{
			Text = "Play an animated GIF or video behind your desktop icons with bounded memory and automatic pausing.",
			FontSize = 12.0,
			Foreground = TextSecondaryBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 17.5,
			Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
		});

		Grid fpsHeader = new()
		{
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		fpsHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		fpsHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		fpsHeader.Children.Add(new TextBlock
		{
			Text = "Frame rate cap",
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush,
			VerticalAlignment = VerticalAlignment.Center
		});
		TextBlock fpsHint = new()
		{
			Text = "GIF playback",
			FontSize = 11.0,
			Foreground = TextMutedBrush,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(fpsHint, 1);
		fpsHeader.Children.Add(fpsHint);
		liveContent.Children.Add(fpsHeader);

		StackPanel fpsRow = new()
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 9.0, 0.0, 0.0)
		};
		int initialFps = _status.LiveFps;
		foreach (int fps in new[] { 12, 15, 24, 30 })
		{
			RadioButton pill = CreatePillRadio(fps + " fps", "TopNotchWallpaperFps", 12.0, 14.0, 0.0, 32.0);
			pill.Tag = fps;
			pill.MinWidth = 70.0;
			pill.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
			pill.IsChecked = fps == initialFps;
			_fpsPills.Add(pill);
			fpsRow.Children.Add(pill);
		}
		liveContent.Children.Add(fpsRow);

		fpsNoteText = new TextBlock
		{
			FontSize = 11.0,
			Foreground = TextMutedBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		liveContent.Children.Add(fpsNoteText);

		liveContent.Children.Add(new TextBlock
		{
			Text = "Playback options",
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush,
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		});

		StackPanel optionStack = new()
		{
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		pauseCoveredCheck = CreateOptionCheckBox("Pause when a fullscreen app covers the desktop", _status.PauseWhenCovered);
		pauseBatteryCheck = CreateOptionCheckBox("Pause while running on battery power", _status.PauseOnBattery);
		restoreExitCheck = CreateOptionCheckBox("Restore previous wallpaper when TopNotch exits", _status.RestoreOnExit);
		optionStack.Children.Add(pauseCoveredCheck);
		optionStack.Children.Add(pauseBatteryCheck);
		optionStack.Children.Add(restoreExitCheck);
		liveContent.Children.Add(optionStack);

		liveContent.Children.Add(new TextBlock
		{
			Text = "GIF frames are sampled and merged to fit the frame-rate cap and a 128 MB frame budget. Videos play muted, loop automatically, and scale to the desktop.",
			FontSize = 11.0,
			Foreground = TextMutedBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		});
		panelTop.Children.Add(liveContent);

		// Static action area.
		staticActionPanel = new StackPanel();
		Grid.SetRow(staticActionPanel, 2);
		optionsLayout.Children.Add(staticActionPanel);
		staticActionPanel.Children.Add(new TextBlock
		{
			Text = "Applying an image stops any active live wallpaper and replaces the current desktop background.",
			FontSize = 11.0,
			Foreground = TextMutedBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
		});
		staticPrimaryButton = CreateButton("Apply optimized wallpaper", primary: true, 44.0);
		staticPrimaryButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		staticActionPanel.Children.Add(staticPrimaryButton);

		// Live action area.
		liveActionPanel = new StackPanel
		{
			Visibility = Visibility.Collapsed
		};
		Grid.SetRow(liveActionPanel, 2);
		optionsLayout.Children.Add(liveActionPanel);

		liveButtonsRow = new Grid
		{
			Visibility = Visibility.Collapsed
		};
		liveButtonsRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		liveButtonsRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8.0) });
		liveButtonsRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		pauseButton = CreateButton("Pause", primary: false, 38.0);
		pauseButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		Grid.SetColumn(pauseButton, 0);
		liveButtonsRow.Children.Add(pauseButton);
		stopButton = CreateButton("Stop live", primary: false, 38.0);
		stopButton.Foreground = DangerBrush;
		stopButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		Grid.SetColumn(stopButton, 2);
		liveButtonsRow.Children.Add(stopButton);
		liveActionPanel.Children.Add(liveButtonsRow);

		livePrimaryButton = CreateButton("Start live wallpaper", primary: true, 44.0);
		livePrimaryButton.HorizontalAlignment = HorizontalAlignment.Stretch;
		liveActionPanel.Children.Add(livePrimaryButton);
	}

	private void BuildStatusBar(Grid root, out ProgressBar busyBar, out TextBlock statusText)
	{
		Border statusBorder = new()
		{
			Margin = new Thickness(24.0, 0.0, 24.0, 12.0),
			Height = 40.0,
			Background = MakeBrush(19, 19, 22),
			BorderBrush = MakeBrush(36, 36, 43),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(12.0, 0.0, 12.0, 0.0)
		};
		Grid.SetRow(statusBorder, 2);
		root.Children.Add(statusBorder);
		Grid statusGrid = new();
		statusBorder.Child = statusGrid;
		statusGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		statusGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

		busyBar = new ProgressBar
		{
			Width = 72.0,
			Height = 4.0,
			IsIndeterminate = true,
			Foreground = AccentBrush,
			Background = ControlBgBrush,
			BorderThickness = new Thickness(0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0),
			Visibility = Visibility.Collapsed
		};
		Grid.SetColumn(busyBar, 0);
		statusGrid.Children.Add(busyBar);

		statusText = new TextBlock
		{
			FontSize = 12.0,
			Foreground = TextSecondaryBrush,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			TextWrapping = TextWrapping.NoWrap
		};
		Grid.SetColumn(statusText, 1);
		statusGrid.Children.Add(statusText);
	}

	private void BuildStatusChip(out Border statusChip, out TextBlock statusChipText)
	{
		statusChipText = new TextBlock
		{
			Text = "No wallpaper applied",
			FontSize = 11.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextSecondaryBrush
		};
		statusChip = new Border
		{
			Background = NeutralBgBrush,
			CornerRadius = new CornerRadius(13.0),
			Padding = new Thickness(12.0, 5.0, 12.0, 5.0),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right,
			Child = statusChipText
		};
	}

	private void AttachStatusChip()
	{
		if (Content is Border shell && shell.Child is Grid root)
		{
			foreach (UIElement child in root.Children)
			{
				if (child is Grid body)
				{
					foreach (UIElement bodyChild in body.Children)
					{
						if (bodyChild is Grid modeRow)
						{
							foreach (UIElement modeChild in modeRow.Children)
							{
								if (modeChild is Grid { Name: "StatusChipHost" } host)
								{
									host.Children.Add(_statusChip);
								}
							}
						}
					}
				}
			}
		}
	}

	private static ControlTemplate BuildPillRadioTemplate()
	{
		FrameworkElementFactory border = new(typeof(Border));
		border.SetValue(Border.CornerRadiusProperty, new CornerRadius(18.0));
		border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
		border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
		border.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory presenter = new(typeof(ContentPresenter));
		presenter.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		presenter.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		border.AppendChild(presenter);
		ControlTemplate template = new(typeof(RadioButton))
		{
			VisualTree = border
		};
		Trigger hover = new()
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		hover.Setters.Add(new Setter(Control.BackgroundProperty, ControlHoverBrush));
		hover.Setters.Add(new Setter(Control.ForegroundProperty, TextPrimaryBrush));
		template.Triggers.Add(hover);
		Trigger selected = new()
		{
			Property = ToggleButton.IsCheckedProperty,
			Value = true
		};
		selected.Setters.Add(new Setter(Control.BackgroundProperty, AccentBrush));
		selected.Setters.Add(new Setter(Control.BorderBrushProperty, AccentBrush));
		selected.Setters.Add(new Setter(Control.ForegroundProperty, Brushes.White));
		template.Triggers.Add(selected);
		Trigger disabled = new()
		{
			Property = UIElement.IsEnabledProperty,
			Value = false
		};
		disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.4));
		template.Triggers.Add(disabled);
		return template;
	}

	private static RadioButton CreatePillRadio(string text, string groupName, double fontSize, double horizontalPadding, double minWidth, double height)
	{
		// Keep the default brushes in style setters (not local values) so the template triggers
		// for hover and selection can override them.
		Style pillStyle = new(typeof(RadioButton));
		pillStyle.Setters.Add(new Setter(Control.BackgroundProperty, ControlBgBrush));
		pillStyle.Setters.Add(new Setter(Control.BorderBrushProperty, ControlBorderBrush));
		pillStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(1.0)));
		pillStyle.Setters.Add(new Setter(Control.ForegroundProperty, TextPrimaryBrush));
		return new RadioButton
		{
			Content = text,
			GroupName = groupName,
			Template = BuildPillRadioTemplate(),
			Style = pillStyle,
			FontSize = fontSize,
			FontWeight = FontWeights.SemiBold,
			Padding = new Thickness(horizontalPadding, 0.0, horizontalPadding, 0.0),
			MinWidth = minWidth,
			Height = height,
			VerticalAlignment = VerticalAlignment.Center,
			Cursor = Cursors.Hand,
			FocusVisualStyle = null
		};
	}

	private static ControlTemplate BuildButtonTemplate(bool primary)
	{
		FrameworkElementFactory border = new(typeof(Border));
		border.SetValue(Border.CornerRadiusProperty, new CornerRadius(9.0));
		border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
		border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
		border.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory presenter = new(typeof(ContentPresenter));
		presenter.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		presenter.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		border.AppendChild(presenter);
		ControlTemplate template = new(typeof(Button))
		{
			VisualTree = border
		};
		Trigger hover = new()
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		hover.Setters.Add(new Setter(Control.BackgroundProperty, primary ? AccentHoverBrush : ControlHoverBrush));
		template.Triggers.Add(hover);
		Trigger disabled = new()
		{
			Property = UIElement.IsEnabledProperty,
			Value = false
		};
		disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.42));
		template.Triggers.Add(disabled);
		return template;
	}

	private static Button CreateButton(string text, bool primary, double height)
	{
		// Keep the default brushes in style setters so the hover/disabled template triggers win.
		Style buttonStyle = new(typeof(Button));
		buttonStyle.Setters.Add(new Setter(Control.BackgroundProperty, primary ? AccentBrush : ControlBgBrush));
		buttonStyle.Setters.Add(new Setter(Control.BorderBrushProperty, primary ? AccentBrush : ControlBorderBrush));
		buttonStyle.Setters.Add(new Setter(Control.BorderThicknessProperty, primary ? new Thickness(0.0) : new Thickness(1.0)));
		buttonStyle.Setters.Add(new Setter(Control.ForegroundProperty, primary ? Brushes.White : TextPrimaryBrush));
		return new Button
		{
			Content = text,
			Template = BuildButtonTemplate(primary),
			Style = buttonStyle,
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			Height = height,
			Cursor = Cursors.Hand,
			FocusVisualStyle = null,
			Padding = new Thickness(14.0, 0.0, 14.0, 0.0)
		};
	}

	private static CheckBox CreateOptionCheckBox(string text, bool isChecked)
	{
		TextBlock label = new()
		{
			Text = text,
			FontSize = 12.0,
			Foreground = TextPrimaryBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 17.0,
			MaxWidth = 300.0
		};
		return new CheckBox
		{
			Content = label,
			IsChecked = isChecked,
			Foreground = TextPrimaryBrush,
			VerticalContentAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0),
			Cursor = Cursors.Hand,
			FocusVisualStyle = null
		};
	}

	private static Grid CreateBulletRow(string text)
	{
		Grid row = new()
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0)
		};
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });
		TextBlock dot = new()
		{
			Text = "•",
			FontSize = 14.0,
			Foreground = AccentBrush,
			Width = 14.0,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(0.0, -1.0, 0.0, 0.0)
		};
		Grid.SetColumn(dot, 0);
		row.Children.Add(dot);
		TextBlock label = new()
		{
			Text = text,
			FontSize = 12.0,
			Foreground = TextSecondaryBrush,
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 17.5
		};
		Grid.SetColumn(label, 1);
		row.Children.Add(label);
		return row;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (_closed)
		{
			return;
		}
		WallpaperManager.StateChanged += OnManagerStateChanged;
		_pollTimer.Start();
		RefreshFromManager(forcePreview: false);
		Activate();
	}

	private void OnClosed(object? sender, EventArgs e)
	{
		_closed = true;
		_previewVersion++;
		_pollTimer.Stop();
		WallpaperManager.StateChanged -= OnManagerStateChanged;
	}

	private void OnPreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			Close();
		}
	}

	private void OnTitleBarMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton != MouseButton.Left)
		{
			return;
		}
		try
		{
			DragMove();
		}
		catch
		{
		}
	}

	private void OnPollTick(object? sender, EventArgs e)
	{
		if (!_closed)
		{
			RefreshFromManager(forcePreview: false);
		}
	}

	private void OnManagerStateChanged()
	{
		if (_closed)
		{
			return;
		}
		if (Dispatcher.CheckAccess())
		{
			RefreshFromManager(forcePreview: false);
		}
		else
		{
			try
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
				{
					if (!_closed)
					{
						RefreshFromManager(forcePreview: false);
					}
				}));
			}
			catch
			{
			}
		}
	}

	private void OnModeChecked(object sender, RoutedEventArgs e)
	{
		if (_suppressEvents || _busy)
		{
			return;
		}
		bool live = _liveModePill.IsChecked == true;
		if (live == _isLiveMode)
		{
			return;
		}
		_isLiveMode = live;
		ApplyModeVisibility();
		RefreshFromManager(forcePreview: true);
	}

	private async void OnChooseClick(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		try
		{
			if (_isLiveMode)
			{
				OpenFileDialog dialog = new()
				{
					Title = "Choose a live wallpaper",
					Filter = "Live wallpaper files|*.gif;*.mp4;*.wmv;*.avi;*.mov;*.m4v;*.mpg;*.mpeg|GIF animations|*.gif|Video files|*.mp4;*.wmv;*.avi;*.mov;*.m4v;*.mpg;*.mpeg|All files|*.*",
					CheckFileExists = true,
					Multiselect = false
				};
				if (dialog.ShowDialog(this) == true)
				{
					_pendingLivePath = dialog.FileName;
					RefreshFromManager(forcePreview: true);
				}
			}
			else
			{
				OpenFileDialog dialog = new()
				{
					Title = "Choose a wallpaper image",
					Filter = "Image files|*.jpg;*.jpeg;*.jfif;*.png;*.bmp;*.webp;*.tif;*.tiff|All files|*.*",
					CheckFileExists = true,
					Multiselect = false
				};
				if (dialog.ShowDialog(this) == true)
				{
					_pendingStaticPath = dialog.FileName;
					RefreshFromManager(forcePreview: true);
				}
			}
		}
		catch (Exception ex)
		{
			_statusText.Text = "Could not open the file picker: " + ex.Message;
		}
	}

	private async void OnPrimaryClick(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		try
		{
			if (_isLiveMode)
			{
				string? pending = _pendingLivePath;
				string? selected = pending ?? _status.LiveSourcePath;
				if (string.IsNullOrWhiteSpace(selected))
				{
					return;
				}
				bool wasPending = pending != null;
				bool ok = await WallpaperManager.StartLiveAsync(selected);
				if (_closed)
				{
					return;
				}
				if (ok && wasPending)
				{
					_pendingLivePath = null;
				}
				RefreshFromManager(forcePreview: true);
			}
			else
			{
				string? pending = _pendingStaticPath;
				string? selected = pending ?? _status.StaticSourcePath;
				if (string.IsNullOrWhiteSpace(selected))
				{
					return;
				}
				bool wasPending = pending != null;
				bool ok = await WallpaperManager.ApplyStaticAsync(selected);
				if (_closed)
				{
					return;
				}
				if (ok && wasPending)
				{
					_pendingStaticPath = null;
				}
				RefreshFromManager(forcePreview: true);
			}
		}
		catch (Exception ex)
		{
			if (!_closed)
			{
				_statusText.Text = "Wallpaper action failed: " + ex.Message;
			}
		}
	}

	private void OnStopClick(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		WallpaperManager.StopLive();
		RefreshFromManager(forcePreview: false);
	}

	private void OnPauseClick(object sender, RoutedEventArgs e)
	{
		if (_busy)
		{
			return;
		}
		WallpaperManager.ToggleUserPause();
		RefreshFromManager(forcePreview: false);
	}

	private async void OnFpsChecked(object sender, RoutedEventArgs e)
	{
		if (_suppressEvents || _busy)
		{
			return;
		}
		if (sender is RadioButton { Tag: int fps })
		{
			try
			{
				await WallpaperManager.SetLiveFpsAsync(fps);
			}
			catch (Exception ex)
			{
				WallpaperDiagnostics.Log("FPS change failed: " + ex.Message);
			}
			if (!_closed)
			{
				RefreshFromManager(forcePreview: false);
			}
		}
	}

	private void OnOptionsChanged(object sender, RoutedEventArgs e)
	{
		if (_suppressEvents)
		{
			return;
		}
		WallpaperManager.SetOptions(_pauseCoveredCheck.IsChecked == true, _pauseBatteryCheck.IsChecked == true, _restoreExitCheck.IsChecked == true);
	}

	private void ApplyModeVisibility()
	{
		_staticContent.Visibility = _isLiveMode ? Visibility.Collapsed : Visibility.Visible;
		_staticActionPanel.Visibility = _isLiveMode ? Visibility.Collapsed : Visibility.Visible;
		_liveContent.Visibility = _isLiveMode ? Visibility.Visible : Visibility.Collapsed;
		_liveActionPanel.Visibility = _isLiveMode ? Visibility.Visible : Visibility.Collapsed;
		_chooseButton.Content = _isLiveMode ? "Choose GIF or video..." : "Choose static image...";
	}

	private void RefreshFromManager(bool forcePreview)
	{
		if (_closed)
		{
			return;
		}
		WallpaperStatus status = WallpaperManager.GetStatus();
		_status = status;
		_suppressEvents = true;
		_pauseCoveredCheck.IsChecked = status.PauseWhenCovered;
		_pauseBatteryCheck.IsChecked = status.PauseOnBattery;
		_restoreExitCheck.IsChecked = status.RestoreOnExit;
		foreach (RadioButton pill in _fpsPills)
		{
			if (pill.Tag is int fps)
			{
				pill.IsChecked = fps == status.LiveFps;
			}
		}
		_suppressEvents = false;

		_busy = status.Busy;
		int primaryW = 1920;
		int primaryH = 1080;
		try
		{
			DesktopBounds primary = DesktopMetrics.Get().Primary;
			if (primary.Width > 0 && primary.Height > 0)
			{
				primaryW = primary.Width;
				primaryH = primary.Height;
			}
		}
		catch
		{
		}

		string? selectedLivePath = _pendingLivePath ?? status.LiveSourcePath;
		LiveWallpaperKind? selectedLiveKind = _isLiveMode ? (LiveAssetOptimizer.Classify(selectedLivePath) ?? status.LiveKind) : null;
		bool selectedVideo = _isLiveMode && selectedLiveKind == LiveWallpaperKind.Video;

		_staticModePill.IsEnabled = !status.Busy;
		_liveModePill.IsEnabled = !status.Busy;
		_chooseButton.IsEnabled = !status.Busy;
		_pauseCoveredCheck.IsEnabled = !status.Busy;
		_pauseBatteryCheck.IsEnabled = !status.Busy;
		_restoreExitCheck.IsEnabled = !status.Busy;
		foreach (RadioButton pill in _fpsPills)
		{
			pill.IsEnabled = !status.Busy && !selectedVideo;
		}

		string? selectedStaticPath = _pendingStaticPath ?? status.StaticSourcePath;
		bool hasStaticSelection = !string.IsNullOrWhiteSpace(selectedStaticPath) && File.Exists(selectedStaticPath);
		bool hasLiveSelection = !string.IsNullOrWhiteSpace(selectedLivePath) && File.Exists(selectedLivePath);
		_staticPrimaryButton.IsEnabled = !status.Busy && hasStaticSelection;
		_livePrimaryButton.IsEnabled = !status.Busy && hasLiveSelection;

		_staticPrimaryButton.Content = "Apply optimized wallpaper";
		if (_pendingLivePath != null && !string.Equals(_pendingLivePath, status.LiveSourcePath, StringComparison.OrdinalIgnoreCase))
		{
			_livePrimaryButton.Content = "Start live wallpaper";
		}
		else if (status.LiveActive)
		{
			_livePrimaryButton.Content = "Restart live wallpaper";
		}
		else
		{
			_livePrimaryButton.Content = "Start live wallpaper";
		}

		bool showLiveButtons = _isLiveMode && status.LiveActive;
		_liveButtonsRow.Visibility = showLiveButtons ? Visibility.Visible : Visibility.Collapsed;
		_livePrimaryButton.Margin = showLiveButtons ? new Thickness(0.0, 10.0, 0.0, 0.0) : new Thickness(0.0);
		_pauseButton.Content = status.UserPaused ? "Resume" : "Pause";
		_pauseButton.IsEnabled = !status.Busy;
		_stopButton.IsEnabled = !status.Busy;

		_busyBar.Visibility = status.Busy ? Visibility.Visible : Visibility.Collapsed;
		if (status.Busy)
		{
			_statusText.Text = status.BusyMessage ?? "Working on wallpaper...";
		}
		else if (!string.IsNullOrWhiteSpace(status.StatusMessage))
		{
			_statusText.Text = status.StatusMessage;
		}
		else
		{
			_statusText.Text = "Choose a wallpaper and apply it to the desktop.";
		}

		UpdateChip(status);
		UpdatePanelTexts(status, selectedLiveKind, primaryW, primaryH);
		UpdatePreview(status, forcePreview, selectedLiveKind);
	}

	private void UpdateChip(WallpaperStatus status)
	{
		if (status.LiveActive && status.LivePaused)
		{
			_statusChip.Background = WarningBgBrush;
			_statusChipText.Foreground = WarningBrush;
			_statusChipText.Text = status.LivePauseReason ?? "Live paused";
		}
		else if (status.LiveActive)
		{
			_statusChip.Background = SuccessBgBrush;
			_statusChipText.Foreground = SuccessBrush;
			_statusChipText.Text = "Live running";
		}
		else if (status.Mode == WallpaperMode.Static)
		{
			_statusChip.Background = InfoBgBrush;
			_statusChipText.Foreground = InfoBrush;
			_statusChipText.Text = "Static active";
		}
		else
		{
			_statusChip.Background = NeutralBgBrush;
			_statusChipText.Foreground = TextSecondaryBrush;
			_statusChipText.Text = status.Busy ? "Working..." : "No wallpaper applied";
		}
	}

	private void UpdatePanelTexts(WallpaperStatus status, LiveWallpaperKind? selectedLiveKind, int primaryW, int primaryH)
	{
		if (_pendingStaticPath != null)
		{
			_staticResolutionText.Text = "New image ready to optimize";
			_staticSizeText.Text = $"Target: {primaryW} × {primaryH} · JPEG quality {status.StaticQuality}";
			_staticSourceText.Text = Path.GetFileName(_pendingStaticPath);
		}
		else if (status.StaticAvailable)
		{
			_staticResolutionText.Text = $"{status.StaticWidth} × {status.StaticHeight} optimized";
			_staticSizeText.Text = $"{WallpaperManager.FormatBytes(status.StaticBytes)} JPEG · quality {status.StaticQuality}";
			_staticSourceText.Text = string.IsNullOrWhiteSpace(status.StaticOptimizedPath) ? "" : ("Cache: " + Path.GetFileName(status.StaticOptimizedPath));
		}
		else
		{
			_staticResolutionText.Text = "No optimized image yet";
			_staticSizeText.Text = "Choose an image to optimize and apply it to the desktop.";
			_staticSourceText.Text = "";
		}

		if (selectedLiveKind == LiveWallpaperKind.Video)
		{
			_fpsNoteText.Text = "Video plays at its native frame rate. The frame-rate cap applies to GIF live wallpapers.";
		}
		else
		{
			_fpsNoteText.Text = "GIFs are sampled, merged to this frame rate, and kept under a 128 MB frame budget.";
		}
	}

	private void UpdatePreview(WallpaperStatus status, bool force, LiveWallpaperKind? selectedLiveKind)
	{
		string? staticPath = _pendingStaticPath ?? status.StaticOptimizedPath ?? status.StaticSourcePath;
		string? livePath = _pendingLivePath ?? status.LiveSourcePath;
		string? displayPath = _isLiveMode ? livePath : staticPath;
		bool isVideo = _isLiveMode && selectedLiveKind == LiveWallpaperKind.Video;
		bool pendingState = _isLiveMode ? (_pendingLivePath != null) : (_pendingStaticPath != null);
		string key = $"{(_isLiveMode ? "L" : "S")}|{displayPath ?? ""}|{(isVideo ? "V" : "I")}|{(pendingState ? "P" : "A")}";
		if (!force && string.Equals(key, _previewKey, StringComparison.Ordinal))
		{
			return;
		}
		_previewKey = key;
		int version = ++_previewVersion;

		if (string.IsNullOrWhiteSpace(displayPath) || !File.Exists(displayPath))
		{
			_previewImage.Source = null;
			_previewImage.Visibility = Visibility.Collapsed;
			_previewPlaceholder.Visibility = Visibility.Visible;
			_videoBadge.Visibility = Visibility.Collapsed;
			if (string.IsNullOrWhiteSpace(displayPath))
			{
				_fileNameText.Text = _isLiveMode ? "No live wallpaper selected" : "No image selected";
				_fileMetaText.Text = _isLiveMode ? "Choose a GIF or video to start a live wallpaper." : "Choose an image to optimize it for your display.";
				_previewPlaceholderTitle.Text = _isLiveMode ? "Live wallpaper" : "Static wallpaper";
				_previewPlaceholderText.Text = _isLiveMode ? "Pick an animated GIF or a video file to see its first frame here." : "Pick a photo or illustration to preview the optimized desktop background.";
			}
			else
			{
				_fileNameText.Text = Path.GetFileName(displayPath);
				_fileMetaText.Text = "File not found: " + displayPath;
				_previewPlaceholderTitle.Text = "File unavailable";
				_previewPlaceholderText.Text = "The selected wallpaper file could not be found. Choose another file.";
			}
			return;
		}

		_fileNameText.Text = Path.GetFileName(displayPath);
		_fileNameText.ToolTip = displayPath;
		if (_isLiveMode)
		{
			bool usingPending = _pendingLivePath != null;
			if (isVideo)
			{
				_fileMetaText.Text = usingPending
					? $"{WallpaperManager.FormatBytes(SafeFileLength(displayPath))} · video · muted loop · {Path.GetDirectoryName(displayPath)}"
					: $"Video · muted loop · matched to {status.LiveWidth} × {status.LiveHeight} · {Path.GetDirectoryName(displayPath)}";
				_previewImage.Source = null;
				_previewImage.Visibility = Visibility.Collapsed;
				_previewPlaceholder.Visibility = Visibility.Visible;
				_previewPlaceholderTitle.Text = "Video live wallpaper";
				_previewPlaceholderText.Text = Path.GetFileName(displayPath) + "\nPlays muted behind your desktop icons and loops automatically.";
				_videoBadge.Visibility = Visibility.Visible;
				return;
			}
			_videoBadge.Visibility = Visibility.Collapsed;
			if (usingPending)
			{
				_fileMetaText.Text = $"{WallpaperManager.FormatBytes(SafeFileLength(displayPath))} · GIF · {status.LiveFps} fps target · {Path.GetDirectoryName(displayPath)}";
			}
			else if (status.LiveActive)
			{
				_fileMetaText.Text = $"{status.LiveWidth} × {status.LiveHeight} · {status.LiveFrames} frames · {WallpaperManager.FormatBytes(status.LiveBytes)} in memory · {status.LiveFps} fps";
			}
			else
			{
				_fileMetaText.Text = $"GIF · {status.LiveFps} fps target · {WallpaperManager.FormatBytes(SafeFileLength(displayPath))} · {Path.GetDirectoryName(displayPath)}";
			}
		}
		else
		{
			_videoBadge.Visibility = Visibility.Collapsed;
			if (_pendingStaticPath != null)
			{
				_fileMetaText.Text = $"{WallpaperManager.FormatBytes(SafeFileLength(displayPath))} · source image · {Path.GetDirectoryName(displayPath)}";
			}
			else if (status.StaticAvailable)
			{
				_fileMetaText.Text = $"{status.StaticWidth} × {status.StaticHeight} · {WallpaperManager.FormatBytes(status.StaticBytes)} optimized · {Path.GetDirectoryName(displayPath)}";
			}
			else
			{
				_fileMetaText.Text = $"{WallpaperManager.FormatBytes(SafeFileLength(displayPath))} · {Path.GetDirectoryName(displayPath)}";
			}
		}

		_previewImage.Source = null;
		_previewImage.Visibility = Visibility.Collapsed;
		_previewPlaceholder.Visibility = Visibility.Visible;
		_previewPlaceholderTitle.Text = "Loading preview...";
		_previewPlaceholderText.Text = Path.GetFileName(displayPath);
		_ = LoadPreviewImageAsync(version, displayPath);
	}

	private async Task LoadPreviewImageAsync(int version, string path)
	{
		BitmapSource? image = null;
		try
		{
			image = await LiveAssetOptimizer.LoadPreviewAsync(path, 820, 620);
		}
		catch
		{
		}
		if (_closed || version != _previewVersion)
		{
			return;
		}
		if (image != null)
		{
			_previewImage.Source = image;
			_previewImage.Visibility = Visibility.Visible;
			_previewPlaceholder.Visibility = Visibility.Collapsed;
		}
		else
		{
			_previewImage.Source = null;
			_previewImage.Visibility = Visibility.Collapsed;
			_previewPlaceholder.Visibility = Visibility.Visible;
			_previewPlaceholderTitle.Text = "Preview unavailable";
			_previewPlaceholderText.Text = "This file format could not be decoded for preview.";
		}
	}

	private static long SafeFileLength(string path)
	{
		try
		{
			return new FileInfo(path).Length;
		}
		catch
		{
			return 0L;
		}
	}
}

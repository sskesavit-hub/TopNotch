using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace NotchPixel.Wallpaper;

/// <summary>
/// Simple static-only wallpaper settings card embedded into the TopNotch Settings window.
/// Add wallpaper folders, open the gallery, and tune the JPEG quality used when applying.
/// Colors follow the live TopNotch theme and no folder or file names are shown.
/// </summary>
internal sealed class WallpaperSettingsPage : UserControl
{
	private const double TrackWidth = 200.0;

	private const double ThumbSize = 16.0;

	private const int MinQuality = 60;

	private const int MaxQuality = 95;

	private const string ApplyFailedMessage = "Could not apply that wallpaper. Try another image.";

	private static readonly FontFamily BodyFont = new("Segoe UI Variable Text, Segoe UI");

	private readonly TextBlock _libraryText;

	private readonly TextBlock _statusText;

	private readonly TextBlock _qualityValueText;

	private readonly Border _staticPill;

	private Border _qualityFill = null!;

	private Border _qualityThumb = null!;

	private readonly DispatcherTimer _stateTimer;

	private readonly DispatcherTimer _localStatusTimer;

	private int _quality = 88;

	private bool _dragging;

	private bool _closed;

	private long _libraryStamp;

	private int _libraryCount = -1;

	private string _localStatusMessage = "";

	private DateTime _localStatusUntilUtc;

	public WallpaperSettingsPage()
	{
		_quality = Math.Clamp(WallpaperManager.GetStatus().StaticQuality, MinQuality, MaxQuality);

		Focusable = false;
		Margin = new Thickness(0.0, 8.0, 0.0, 12.0);
		FontFamily = BodyFont;
		TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
		SetResourceReference(Control.ForegroundProperty, "WpPrimary");
		ApplyTheme();

		StackPanel root = new()
		{
			Background = Brushes.Transparent
		};
		Content = root;

		// Mode row: static only.
		StackPanel modeRow = new()
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		_staticPill = new Border
		{
			CornerRadius = new CornerRadius(14.0),
			Padding = new Thickness(16.0, 5.0, 16.0, 5.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		_staticPill.SetResourceReference(Border.BackgroundProperty, "WpAccent");
		TextBlock staticText = new()
		{
			Text = "Static",
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold
		};
		staticText.SetResourceReference(TextBlock.ForegroundProperty, "WpOnAccent");
		_staticPill.Child = staticText;
		modeRow.Children.Add(_staticPill);
		TextBlock modeHint = new()
		{
			Text = "Static wallpaper only",
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(12.0, 0.0, 0.0, 0.0)
		};
		modeHint.SetResourceReference(TextBlock.ForegroundProperty, "WpMuted");
		modeRow.Children.Add(modeHint);
		root.Children.Add(modeRow);

		// Folder library card.
		StackPanel folderContent = new();

		TextBlock folderTitle = new()
		{
			Text = "Wallpaper folders",
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold
		};
		folderTitle.SetResourceReference(TextBlock.ForegroundProperty, "WpPrimary");
		folderContent.Children.Add(folderTitle);

		TextBlock folderDescription = new()
		{
			Text = "Pick a folder of images. The gallery shows only the images from your added folders.",
			FontSize = 11.5,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0
		};
		folderDescription.SetResourceReference(TextBlock.ForegroundProperty, "WpMuted");
		folderContent.Children.Add(folderDescription);

		_libraryText = new TextBlock
		{
			FontSize = 11.5,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			Text = "No images yet \u2014 add a folder to get started."
		};
		_libraryText.SetResourceReference(TextBlock.ForegroundProperty, "WpSecondary");
		folderContent.Children.Add(_libraryText);

		StackPanel buttonRow = new()
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Button addButton = CreateButton("Add folder\u2026", primary: true);
		addButton.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		addButton.Click += OnAddFolderClick;
		buttonRow.Children.Add(addButton);
		Button galleryButton = CreateButton("Open gallery", primary: false);
		galleryButton.Click += OnOpenGalleryClick;
		buttonRow.Children.Add(galleryButton);
		folderContent.Children.Add(buttonRow);

		_statusText = new TextBlock
		{
			FontSize = 11.5,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0,
			Text = "Pick a folder of images, then choose a wallpaper in the gallery."
		};
		_statusText.SetResourceReference(TextBlock.ForegroundProperty, "WpMuted");
		folderContent.Children.Add(_statusText);

		Border folderCard = new()
		{
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(16.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0),
			Child = folderContent
		};
		folderCard.SetResourceReference(Border.BackgroundProperty, "WpCard");
		folderCard.SetResourceReference(Border.BorderBrushProperty, "WpCardBorder");
		root.Children.Add(folderCard);

		// Quality card.
		StackPanel qualityContent = new();

		TextBlock qualityTitle = new()
		{
			Text = "Image quality",
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold
		};
		qualityTitle.SetResourceReference(TextBlock.ForegroundProperty, "WpPrimary");
		qualityContent.Children.Add(qualityTitle);

		_qualityValueText = new TextBlock
		{
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(12.0, 0.0, 0.0, 0.0),
			MinWidth = 36.0
		};
		_qualityValueText.SetResourceReference(TextBlock.ForegroundProperty, "WpPrimary");

		StackPanel qualityRow = new()
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		qualityRow.Children.Add(CreateQualityBar());
		qualityRow.Children.Add(_qualityValueText);
		qualityContent.Children.Add(qualityRow);

		TextBlock qualityNote = new()
		{
			Text = "60% is smallest, 95% is sharpest. Re-apply a wallpaper to use a new value.",
			FontSize = 11.5,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0
		};
		qualityNote.SetResourceReference(TextBlock.ForegroundProperty, "WpMuted");
		qualityContent.Children.Add(qualityNote);

		Border qualityCard = new()
		{
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(16.0),
			Child = qualityContent
		};
		qualityCard.SetResourceReference(Border.BackgroundProperty, "WpCard");
		qualityCard.SetResourceReference(Border.BorderBrushProperty, "WpCardBorder");
		root.Children.Add(qualityCard);

		SetQualitySlider(_quality, persist: false);

		_stateTimer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromSeconds(1.0)
		};
		_stateTimer.Tick += OnStateTick;

		_localStatusTimer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromMilliseconds(500.0)
		};
		_localStatusTimer.Tick += OnLocalStatusTick;

		Loaded += OnLoaded;
		Unloaded += OnUnloaded;
	}

	private static SolidColorBrush Frozen(Color color)
	{
		SolidColorBrush brush = new(color);
		brush.Freeze();
		return brush;
	}

	private void ApplyTheme()
	{
		WallpaperTheme theme = WallpaperManager.GetTheme();
		Color surface = theme.Surface;
		Color primary = theme.TextPrimary;
		Color secondary = theme.TextSecondary;
		Color muted = theme.TextMuted;
		Color accent = theme.Accent;
		Resources["WpPrimary"] = Frozen(primary);
		Resources["WpSecondary"] = Frozen(secondary);
		Resources["WpMuted"] = Frozen(muted);
		Resources["WpCard"] = Frozen(theme.Blend(surface, primary, 0.045));
		Resources["WpCardBorder"] = Frozen(Color.FromArgb(26, 255, 255, 255));
		Resources["WpFill"] = Frozen(Color.FromArgb(12, 255, 255, 255));
		Resources["WpHoverFill"] = Frozen(Color.FromArgb(28, 255, 255, 255));
		Resources["WpControlBorder"] = Frozen(Color.FromArgb(38, 255, 255, 255));
		Resources["WpAccent"] = Frozen(accent);
		Resources["WpAccentHover"] = Frozen(theme.Blend(accent, Colors.White, 0.16));
		Resources["WpOnAccent"] = Frozen(theme.OnAccent);
		Resources["WpTrack"] = Frozen(Color.FromArgb(22, 255, 255, 255));
		Resources["WpThumb"] = Frozen(primary);
	}

	private void OnThemeChanged()
	{
		try
		{
			if (Dispatcher.CheckAccess())
			{
				if (!_closed)
				{
					ApplyTheme();
				}
			}
			else
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
				{
					if (!_closed)
					{
						ApplyTheme();
					}
				}));
			}
		}
		catch
		{
		}
	}

	private Grid CreateQualityBar()
	{
		Grid hit = new()
		{
			Width = TrackWidth,
			Height = 26.0,
			Background = Brushes.Transparent,
			Cursor = Cursors.Hand,
			VerticalAlignment = VerticalAlignment.Center
		};

		Border track = new()
		{
			Height = 4.0,
			CornerRadius = new CornerRadius(2.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		track.SetResourceReference(Border.BackgroundProperty, "WpTrack");
		hit.Children.Add(track);

		_qualityFill = new Border
		{
			Height = 4.0,
			CornerRadius = new CornerRadius(2.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center
		};
		_qualityFill.SetResourceReference(Border.BackgroundProperty, "WpAccent");
		hit.Children.Add(_qualityFill);

		_qualityThumb = new Border
		{
			Width = ThumbSize,
			Height = ThumbSize,
			CornerRadius = new CornerRadius(ThumbSize / 2.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		_qualityThumb.SetResourceReference(Border.BackgroundProperty, "WpThumb");
		hit.Children.Add(_qualityThumb);

		hit.MouseLeftButtonDown += (_, e) =>
		{
			_dragging = true;
			hit.CaptureMouse();
			UpdateQualityFromPointer(hit, e.GetPosition(hit).X);
			e.Handled = true;
		};
		hit.MouseMove += (_, e) =>
		{
			if (_dragging)
			{
				UpdateQualityFromPointer(hit, e.GetPosition(hit).X);
			}
		};
		hit.MouseLeftButtonUp += (_, e) =>
		{
			if (!_dragging)
			{
				return;
			}
			_dragging = false;
			hit.ReleaseMouseCapture();
			WallpaperManager.SetStaticQuality(_quality);
			e.Handled = true;
		};
		hit.LostMouseCapture += (_, _) =>
		{
			if (_dragging)
			{
				_dragging = false;
				WallpaperManager.SetStaticQuality(_quality);
			}
		};

		return hit;
	}

	private void UpdateQualityFromPointer(Grid track, double x)
	{
		double width = Math.Max(1.0, track.ActualWidth);
		double ratio = Math.Clamp(x / width, 0.0, 1.0);
		int quality = (int)Math.Round(MinQuality + ratio * (MaxQuality - MinQuality));
		SetQualitySlider(quality, persist: false);
	}

	private void SetQualitySlider(int quality, bool persist)
	{
		_quality = Math.Clamp(quality, MinQuality, MaxQuality);
		double ratio = (double)(_quality - MinQuality) / (MaxQuality - MinQuality);
		double thumbX = ratio * (TrackWidth - ThumbSize);
		_qualityThumb.Margin = new Thickness(thumbX, 0.0, 0.0, 0.0);
		_qualityFill.Width = thumbX + ThumbSize / 2.0;
		_qualityValueText.Text = _quality + "%";
		if (persist)
		{
			WallpaperManager.SetStaticQuality(_quality);
		}
	}

	private void OnAddFolderClick(object sender, RoutedEventArgs e)
	{
		try
		{
			using System.Windows.Forms.FolderBrowserDialog dialog = new()
			{
				Description = "Choose a folder of wallpaper images",
				UseDescriptionForTitle = true
			};
			if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
			{
				return;
			}
			string folder = dialog.SelectedPath;
			if (string.IsNullOrWhiteSpace(folder))
			{
				return;
			}
			int added = WallpaperLibrary.AddFolder(folder);
			UpdateLibraryInfo(force: true);
			if (added > 0)
			{
				SetLocalStatus("Added " + added + (added == 1 ? " image." : " images.") + " Open the gallery to apply one.");
			}
			else
			{
				SetLocalStatus("No new images found in that folder.");
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Folder picker failed: " + ex.Message);
			SetLocalStatus("Could not open the folder picker.");
		}
	}

	private void OnOpenGalleryClick(object sender, RoutedEventArgs e)
	{
		WallpaperManager.Initialize();
		WallpaperManager.OpenGallery();
	}

	private void OnStateTick(object? sender, EventArgs e)
	{
		if (_closed)
		{
			return;
		}
		RefreshStatus();
		UpdateLibraryInfo(force: false);
	}

	private void OnLocalStatusTick(object? sender, EventArgs e)
	{
		if (_closed)
		{
			return;
		}
		if (_localStatusUntilUtc != default && DateTime.UtcNow >= _localStatusUntilUtc)
		{
			_localStatusUntilUtc = default;
			_localStatusMessage = "";
			_localStatusTimer.Stop();
			RefreshStatus();
		}
	}

	private void SetLocalStatus(string message)
	{
		_localStatusMessage = message;
		_localStatusUntilUtc = DateTime.UtcNow.AddSeconds(8.0);
		_statusText.Text = message;
		if (!_localStatusTimer.IsEnabled)
		{
			_localStatusTimer.Start();
		}
	}

	internal static string SanitizeStatusMessage(string? message)
	{
		if (string.IsNullOrWhiteSpace(message))
		{
			return "";
		}
		string trimmed = message.Trim();
		if (trimmed.StartsWith("Could not apply wallpaper", StringComparison.OrdinalIgnoreCase)
			|| trimmed.StartsWith("The selected image file could not be found", StringComparison.OrdinalIgnoreCase)
			|| trimmed.IndexOf(":\\", StringComparison.Ordinal) >= 0
			|| trimmed.IndexOf('\\') >= 0
			|| trimmed.IndexOf('/') >= 0
			|| ContainsImageExtension(trimmed))
		{
			return ApplyFailedMessage;
		}
		return trimmed;
	}

	private static bool ContainsImageExtension(string text)
	{
		string[] extensions = { ".png", ".jpg", ".jpeg", ".webp", ".jfif", ".bmp", ".gif" };
		foreach (string ext in extensions)
		{
			if (text.IndexOf(ext, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshStatus()
	{
		WallpaperStatus status = WallpaperManager.GetStatus();
		if (status.Busy)
		{
			_statusText.Text = status.BusyMessage ?? "Working on wallpaper...";
			return;
		}
		if (_localStatusUntilUtc != default && DateTime.UtcNow < _localStatusUntilUtc)
		{
			_statusText.Text = _localStatusMessage;
			return;
		}
		if (!string.IsNullOrWhiteSpace(status.StatusMessage))
		{
			string safe = SanitizeStatusMessage(status.StatusMessage);
			_statusText.Text = safe.Length > 0 ? safe : "Pick a folder of images, then choose a wallpaper in the gallery.";
			return;
		}
		_statusText.Text = "Pick a folder of images, then choose a wallpaper in the gallery.";
	}

	private void UpdateLibraryInfo(bool force)
	{
		try
		{
			long stamp = 0;
			if (System.IO.File.Exists(WallpaperLibrary.LibraryFile))
			{
				System.IO.FileInfo info = new(WallpaperLibrary.LibraryFile);
				stamp = info.LastWriteTimeUtc.Ticks ^ info.Length;
			}
			if (!force && stamp == _libraryStamp)
			{
				return;
			}
			_libraryStamp = stamp;
			_libraryCount = WallpaperLibrary.Load().Count;
		}
		catch
		{
		}
		_libraryText.Text = _libraryCount <= 0
			? "No images yet \u2014 add a folder to get started."
			: _libraryCount + (_libraryCount == 1 ? " image in your folders" : " images in your folders");
	}

	private void OnManagerStateChanged()
	{
		if (_closed)
		{
			return;
		}
		try
		{
			if (Dispatcher.CheckAccess())
			{
				RefreshStatus();
			}
			else
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
				{
					if (!_closed)
					{
						RefreshStatus();
					}
				}));
			}
		}
		catch
		{
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		_closed = false;
		WallpaperManager.StateChanged += OnManagerStateChanged;
		WallpaperManager.ThemeChanged += OnThemeChanged;
		ApplyTheme();
		_stateTimer.Start();
		UpdateLibraryInfo(force: true);
		RefreshStatus();
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		_closed = true;
		_stateTimer.Stop();
		_localStatusTimer.Stop();
		WallpaperManager.StateChanged -= OnManagerStateChanged;
		WallpaperManager.ThemeChanged -= OnThemeChanged;
	}

	private static Button CreateButton(string text, bool primary)
	{
		Button button = new()
		{
			Content = text,
			FontFamily = BodyFont,
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(16.0, 8.0, 16.0, 8.0),
			Cursor = Cursors.Hand,
			Focusable = false
		};
		button.SetResourceReference(Control.ForegroundProperty, primary ? "WpOnAccent" : "WpPrimary");
		button.SetResourceReference(Control.BackgroundProperty, primary ? "WpAccent" : "WpFill");
		if (primary)
		{
			button.BorderBrush = Brushes.Transparent;
		}
		else
		{
			button.SetResourceReference(Control.BorderBrushProperty, "WpControlBorder");
		}

		FrameworkElementFactory border = new(typeof(Border));
		border.SetValue(Border.CornerRadiusProperty, new CornerRadius(10.0));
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
		hover.Setters.Add(new Setter(Control.BackgroundProperty, new DynamicResourceExtension(primary ? "WpAccentHover" : "WpHoverFill")));
		template.Triggers.Add(hover);
		Trigger pressed = new()
		{
			Property = ButtonBase.IsPressedProperty,
			Value = true
		};
		pressed.Setters.Add(new Setter(UIElement.OpacityProperty, 0.82));
		template.Triggers.Add(pressed);
		Trigger disabled = new()
		{
			Property = UIElement.IsEnabledProperty,
			Value = false
		};
		disabled.Setters.Add(new Setter(UIElement.OpacityProperty, 0.45));
		template.Triggers.Add(disabled);

		button.Template = template;
		return button;
	}

	// ------------------------------------------------------------------
	// Test hooks
	// ------------------------------------------------------------------

	internal string StatusMessageText => _statusText.Text;

	internal string LibraryMessageText => _libraryText.Text;

	internal Color ThemeCardColor => ((SolidColorBrush)Resources["WpCard"]).Color;

	internal Color ThemeAccentColor => ((SolidColorBrush)Resources["WpAccent"]).Color;

	internal Color ThemeOnAccentColor => ((SolidColorBrush)Resources["WpOnAccent"]).Color;

	internal Color ThemePrimaryTextColor => ((SolidColorBrush)Resources["WpPrimary"]).Color;

	internal Color ThemeSecondaryTextColor => ((SolidColorBrush)Resources["WpSecondary"]).Color;

	internal Color ThemeMutedTextColor => ((SolidColorBrush)Resources["WpMuted"]).Color;

	internal Color ThemeStaticPillColor => ((SolidColorBrush)_staticPill.Background).Color;

	internal Color ThemeSliderFillColor => ((SolidColorBrush)_qualityFill.Background).Color;

	internal Color ThemeSliderThumbColor => ((SolidColorBrush)_qualityThumb.Background).Color;

	internal Color ThemeStatusTextColor => ((SolidColorBrush)_statusText.Foreground).Color;

	internal void RefreshStatusForTest()
	{
		RefreshStatus();
	}
}

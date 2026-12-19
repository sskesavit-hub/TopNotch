using System;
using System.IO;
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
/// </summary>
internal sealed class WallpaperSettingsPage : UserControl
{
	private const double TrackWidth = 200.0;

	private const double ThumbSize = 16.0;

	private const int MinQuality = 60;

	private const int MaxQuality = 95;

	private static readonly SolidColorBrush PrimaryBrush = MakeBrush(239, 237, 232);

	private static readonly SolidColorBrush SecondaryBrush = MakeBrush(185, 182, 174);

	private static readonly SolidColorBrush MutedBrush = MakeBrush(125, 123, 118);

	private static readonly SolidColorBrush DarkTextBrush = MakeBrush(12, 12, 14);

	private static readonly SolidColorBrush CardBrush = MakeBrush(18, 18, 21);

	private static readonly SolidColorBrush SubtleBorderBrush = ArgbBrush(26, 239, 237, 232);

	private static readonly SolidColorBrush ControlBorderBrush = ArgbBrush(38, 239, 237, 232);

	private static readonly SolidColorBrush SubtleFillBrush = ArgbBrush(12, 239, 237, 232);

	private static readonly SolidColorBrush HoverFillBrush = ArgbBrush(28, 239, 237, 232);

	private static readonly SolidColorBrush AccentBrush = MakeBrush(91, 214, 138);

	private static readonly SolidColorBrush TrackBrush = MakeBrush(52, 52, 58);

	private static readonly FontFamily BodyFont = new("Segoe UI Variable Text, Segoe UI");

	private readonly TextBlock _libraryText;

	private readonly TextBlock _statusText;

	private readonly TextBlock _qualityValueText;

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
		Foreground = PrimaryBrush;
		TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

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
		modeRow.Children.Add(new Border
		{
			Background = PrimaryBrush,
			CornerRadius = new CornerRadius(14.0),
			Padding = new Thickness(16.0, 5.0, 16.0, 5.0),
			VerticalAlignment = VerticalAlignment.Center,
			Child = new TextBlock
			{
				Text = "Static",
				FontSize = 12.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = DarkTextBrush
			}
		});
		modeRow.Children.Add(new TextBlock
		{
			Text = "Static wallpaper only",
			FontSize = 12.0,
			Foreground = MutedBrush,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(12.0, 0.0, 0.0, 0.0)
		});
		root.Children.Add(modeRow);

		// Folder library card.
		StackPanel folderContent = new();

		TextBlock folderTitle = new()
		{
			Text = "Wallpaper folders",
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = PrimaryBrush
		};
		folderContent.Children.Add(folderTitle);

		TextBlock folderDescription = new()
		{
			Text = "Pick a folder of images. The gallery shows only the images from your added folders.",
			FontSize = 11.5,
			Foreground = MutedBrush,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0
		};
		folderContent.Children.Add(folderDescription);

		_libraryText = new TextBlock
		{
			FontSize = 11.5,
			Foreground = SecondaryBrush,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			Text = "No images yet — add a folder to get started."
		};
		folderContent.Children.Add(_libraryText);

		StackPanel buttonRow = new()
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Button addButton = CreateButton("Add folder…", primary: true);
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
			Foreground = MutedBrush,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0,
			Text = "Pick a folder of images, then choose a wallpaper in the gallery."
		};
		folderContent.Children.Add(_statusText);

		root.Children.Add(new Border
		{
			Background = CardBrush,
			BorderBrush = SubtleBorderBrush,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(16.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0),
			Child = folderContent
		});

		// Quality card.
		StackPanel qualityContent = new();

		TextBlock qualityTitle = new()
		{
			Text = "Image quality",
			FontSize = 13.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = PrimaryBrush
		};
		qualityContent.Children.Add(qualityTitle);

		_qualityValueText = new TextBlock
		{
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = PrimaryBrush,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(12.0, 0.0, 0.0, 0.0),
			MinWidth = 36.0
		};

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
			Foreground = MutedBrush,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			TextWrapping = TextWrapping.Wrap,
			LineHeight = 16.0
		};
		qualityContent.Children.Add(qualityNote);

		root.Children.Add(new Border
		{
			Background = CardBrush,
			BorderBrush = SubtleBorderBrush,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(16.0),
			Child = qualityContent
		});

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

		hit.Children.Add(new Border
		{
			Height = 4.0,
			CornerRadius = new CornerRadius(2.0),
			Background = TrackBrush,
			VerticalAlignment = VerticalAlignment.Center
		});

		_qualityFill = new Border
		{
			Height = 4.0,
			CornerRadius = new CornerRadius(2.0),
			Background = AccentBrush,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center
		};
		hit.Children.Add(_qualityFill);

		_qualityThumb = new Border
		{
			Width = ThumbSize,
			Height = ThumbSize,
			CornerRadius = new CornerRadius(ThumbSize / 2.0),
			Background = PrimaryBrush,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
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
				SetLocalStatus("Added " + added + (added == 1 ? " image" : " images") + " from " + Path.GetFileName(folder) + ". Open the gallery to apply one.");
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
			_statusText.Text = status.StatusMessage;
			return;
		}
		_statusText.Text = "Pick a folder of images, then choose a wallpaper in the gallery.";
	}

	private void UpdateLibraryInfo(bool force)
	{
		try
		{
			long stamp = 0;
			if (File.Exists(WallpaperLibrary.LibraryFile))
			{
				FileInfo info = new(WallpaperLibrary.LibraryFile);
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
			? "No images yet — add a folder to get started."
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
	}

	private static Button CreateButton(string text, bool primary)
	{
		Button button = new()
		{
			Content = text,
			FontFamily = BodyFont,
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = primary ? DarkTextBrush : PrimaryBrush,
			Background = primary ? PrimaryBrush : SubtleFillBrush,
			BorderBrush = primary ? Brushes.Transparent : ControlBorderBrush,
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(16.0, 8.0, 16.0, 8.0),
			Cursor = Cursors.Hand,
			Focusable = false
		};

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
		hover.Setters.Add(new Setter(Control.BackgroundProperty, primary ? MakeBrush(255, 255, 255) : HoverFillBrush));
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

	private static SolidColorBrush MakeBrush(byte r, byte g, byte b)
	{
		SolidColorBrush brush = new(Color.FromRgb(r, g, b));
		brush.Freeze();
		return brush;
	}

	private static SolidColorBrush ArgbBrush(byte a, byte r, byte g, byte b)
	{
		SolidColorBrush brush = new(Color.FromArgb(a, r, g, b));
		brush.Freeze();
		return brush;
	}
}
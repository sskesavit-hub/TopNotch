using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace NotchPixel.Wallpaper;

/// <summary>
/// Full-screen transparent overlay opened from the notch wallpaper icon.
/// Shows a horizontal strip of static wallpaper images from the folders the user added,
/// plus an "Add folder" card. Clicking an image applies it as the Windows desktop wallpaper.
/// </summary>
internal sealed class WallpaperGalleryWindow : Window
{
	private const double CardWidth = 140.0;

	private const double CardHeight = 210.0;

	private const double CardGap = 16.0;

	private const double CardRadius = 14.0;

	private const double StripRadius = 20.0;

	private static readonly SolidColorBrush StripBrush = ArgbBrush(217, 20, 18, 16);

	private static readonly SolidColorBrush StripBorderBrush = ArgbBrush(38, 255, 255, 255);

	private static readonly SolidColorBrush TextPrimaryBrush = MakeBrush(246, 244, 239);

	private static readonly SolidColorBrush TextSecondaryBrush = MakeBrush(190, 187, 180);

	private static readonly SolidColorBrush MutedBrush = MakeBrush(125, 123, 118);

	private static readonly SolidColorBrush PillBrush = ArgbBrush(204, 15, 14, 13);

	private static readonly SolidColorBrush PillBorderBrush = ArgbBrush(36, 255, 255, 255);

	private static readonly SolidColorBrush NeutralBrush = ArgbBrush(20, 239, 237, 232);

	private static readonly SolidColorBrush AccentBrush = MakeBrush(91, 214, 138);

	private static readonly SolidColorBrush CardSurfaceBrush = MakeBrush(26, 25, 28);

	private static readonly SolidColorBrush CardOutlineBrush = ArgbBrush(26, 255, 255, 255);

	private static readonly SolidColorBrush CheckBrush = MakeBrush(22, 20, 18);

	private static readonly FontFamily BodyFont = new("Segoe UI Variable Text, Segoe UI");

	private readonly Grid _root;

	private readonly Border _strip;

	private readonly StackPanel _cardsPanel;

	private readonly ScrollViewer _scroller;

	private readonly Border _statusDot;

	private readonly TextBlock _statusText;

	private readonly Border _statusPill;

	private readonly ScaleTransform _popupScale = new(1.0, 1.0);

	private readonly TranslateTransform _popupTranslate = new(0.0, 0.0);

	private readonly DispatcherTimer _flashTimer;

	private readonly DispatcherTimer _closeTimer;

	private readonly List<CardEntry> _cards = new();

	private int _focusIndex = -1;

	private bool _closed;

	private bool _closing;

	private bool _windowClosed;

	private string _flashMessage = "";

	private DateTime _flashUntilUtc;

	public WallpaperGalleryWindow()
	{
		Title = "TopNotch Wallpaper";
		WindowStyle = WindowStyle.None;
		AllowsTransparency = true;
		Background = new SolidColorBrush(Color.FromArgb(150, 0, 0, 0));
		ResizeMode = ResizeMode.NoResize;
		ShowInTaskbar = false;
		Topmost = true;
		WindowStartupLocation = WindowStartupLocation.Manual;
		Left = 0.0;
		Top = 0.0;
		Width = Math.Max(640.0, SystemParameters.PrimaryScreenWidth);
		Height = Math.Max(480.0, SystemParameters.PrimaryScreenHeight);
		FontFamily = BodyFont;
		Foreground = TextPrimaryBrush;
		TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
		UseLayoutRounding = true;
		Opacity = 0.0;

		_root = new Grid
		{
			Background = Brushes.Transparent,
			Focusable = true
		};
		_root.MouseLeftButtonDown += OnBackdropMouseDown;
		Content = _root;

		_cardsPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center
		};

		_scroller = new ScrollViewer
		{
			Content = _cardsPanel,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
			VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			Focusable = false,
			Background = Brushes.Transparent,
			PanningMode = PanningMode.HorizontalOnly
		};

		_strip = new Border
		{
			Height = 282.0,
			CornerRadius = new CornerRadius(StripRadius),
			Background = StripBrush,
			BorderBrush = StripBorderBrush,
			BorderThickness = new Thickness(1.0),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center,
			Padding = new Thickness(14.0, 16.0, 14.0, 16.0),
			MaxWidth = Math.Max(360.0, Width - 80.0),
			Child = _scroller,
			Effect = new DropShadowEffect
			{
				Color = Colors.Black,
				BlurRadius = 46.0,
				ShadowDepth = 10.0,
				Direction = 270.0,
				Opacity = 0.55
			}
		};
		TransformGroup stripTransform = new();
		stripTransform.Children.Add(_popupScale);
		stripTransform.Children.Add(_popupTranslate);
		_strip.RenderTransform = stripTransform;
		_strip.RenderTransformOrigin = new Point(0.5, 0.5);
		_root.Children.Add(_strip);

		_statusDot = new Border
		{
			Width = 6.0,
			Height = 6.0,
			CornerRadius = new CornerRadius(3.0),
			Background = NeutralBrush,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		_statusText = new TextBlock
		{
			FontSize = 12.0,
			Foreground = TextSecondaryBrush,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxWidth = 560.0
		};
		StackPanel pillStack = new()
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		pillStack.Children.Add(_statusDot);
		pillStack.Children.Add(_statusText);
		_statusPill = new Border
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Bottom,
			Margin = new Thickness(0.0, 0.0, 0.0, 40.0),
			Padding = new Thickness(14.0, 6.0, 15.0, 6.0),
			CornerRadius = new CornerRadius(14.0),
			Background = PillBrush,
			BorderBrush = PillBorderBrush,
			BorderThickness = new Thickness(1.0),
			Child = pillStack,
			IsHitTestVisible = false
		};
		_root.Children.Add(_statusPill);

		_flashTimer = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromMilliseconds(400.0)
		};
		_flashTimer.Tick += OnFlashTick;

		_closeTimer = new DispatcherTimer(DispatcherPriority.Send)
		{
			Interval = TimeSpan.FromMilliseconds(140.0)
		};
		_closeTimer.Tick += OnCloseTimerTick;

		PreviewKeyDown += OnWindowPreviewKeyDown;
		PreviewMouseWheel += OnWindowPreviewMouseWheel;
		Loaded += OnLoaded;
		Closed += (_, _) =>
		{
			_closed = true;
			_windowClosed = true;
			_closeTimer.Stop();
			_flashTimer.Stop();
		};

		LoadItems();
		UpdateStatusPill();
	}

	private void LoadItems()
	{
		_cards.Clear();
		_cardsPanel.Children.Clear();
		_focusIndex = -1;

		List<WallpaperLibraryItem> items = WallpaperLibrary.Load();
		string? current = WallpaperManager.GetStatus().StaticSourcePath;
		foreach (WallpaperLibraryItem item in items)
		{
			bool isCurrent = !string.IsNullOrWhiteSpace(current) && string.Equals(SafePath(item.Path), SafePath(current), StringComparison.OrdinalIgnoreCase);
			AddCard(item, isCurrent);
		}
		AddAddFolderCard();
		_scroller.ScrollToHorizontalOffset(0.0);
		AnimateCardsIn();
	}

	private void AddCard(WallpaperLibraryItem item, bool isCurrent)
	{
		Grid root = new()
		{
			Width = CardWidth,
			Height = CardHeight,
			Margin = new Thickness(CardGap / 2.0, 0.0, CardGap / 2.0, 0.0),
			Background = Brushes.Transparent,
			Cursor = Cursors.Hand
		};
		ScaleTransform scale = new(1.0, 1.0);
		root.RenderTransform = scale;
		root.RenderTransformOrigin = new Point(0.5, 0.5);

		Grid surface = new()
		{
			Clip = new RectangleGeometry(new Rect(0.0, 0.0, CardWidth, CardHeight), CardRadius, CardRadius)
		};
		root.Children.Add(surface);

		surface.Children.Add(new Border
		{
			Background = CardSurfaceBrush
		});

		Image image = new()
		{
			Stretch = Stretch.UniformToFill
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		surface.Children.Add(image);

		Border shade = new()
		{
			Height = 74.0,
			VerticalAlignment = VerticalAlignment.Bottom,
			IsHitTestVisible = false,
			Background = new LinearGradientBrush
			{
				StartPoint = new Point(0.5, 0.0),
				EndPoint = new Point(0.5, 1.0),
				GradientStops = new GradientStopCollection
				{
					new GradientStop(Color.FromArgb(0, 0, 0, 0), 0.0),
					new GradientStop(Color.FromArgb(205, 0, 0, 0), 1.0)
				}
			}
		};
		surface.Children.Add(shade);

		TextBlock name = new()
		{
			Text = item.Name,
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush,
			VerticalAlignment = VerticalAlignment.Bottom,
			HorizontalAlignment = HorizontalAlignment.Left,
			Margin = new Thickness(10.0, 0.0, 10.0, 9.0),
			TextWrapping = TextWrapping.Wrap,
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxHeight = 34.0,
			IsHitTestVisible = false
		};
		surface.Children.Add(name);

		Border check = new()
		{
			Width = 20.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(10.0),
			Background = CheckBrush,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(8.0, 8.0, 0.0, 0.0),
			Visibility = isCurrent ? Visibility.Visible : Visibility.Collapsed,
			IsHitTestVisible = false,
			Child = new TextBlock
			{
				Text = "✓",
				FontSize = 12.0,
				Foreground = AccentBrush,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			}
		};
		surface.Children.Add(check);

		root.Children.Add(new Border
		{
			CornerRadius = new CornerRadius(CardRadius),
			BorderBrush = CardOutlineBrush,
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false
		});

		CardEntry entry = new()
		{
			Root = root,
			Scale = scale,
			Item = item,
			CheckBadge = check,
			Thumbnail = image
		};
		root.MouseEnter += (_, _) => OnCardHover(entry, true);
		root.MouseLeave += (_, _) => OnCardHover(entry, false);
		root.MouseLeftButtonUp += (_, e) =>
		{
			e.Handled = true;
			_ = ApplyItemAsync(item);
		};

		_cards.Add(entry);
		_cardsPanel.Children.Add(root);

		_ = LoadThumbnailAsync(image, item.Path);
	}

	private void AddAddFolderCard()
	{
		Grid root = new()
		{
			Width = CardWidth,
			Height = CardHeight,
			Margin = new Thickness(CardGap / 2.0, 0.0, CardGap / 2.0, 0.0),
			Background = Brushes.Transparent,
			Cursor = Cursors.Hand
		};
		ScaleTransform scale = new(1.0, 1.0);
		root.RenderTransform = scale;
		root.RenderTransformOrigin = new Point(0.5, 0.5);

		Grid surface = new()
		{
			Clip = new RectangleGeometry(new Rect(0.0, 0.0, CardWidth, CardHeight), CardRadius, CardRadius)
		};
		root.Children.Add(surface);

		surface.Children.Add(new System.Windows.Shapes.Rectangle
		{
			Margin = new Thickness(1.0),
			RadiusX = CardRadius,
			RadiusY = CardRadius,
			Fill = new SolidColorBrush(Color.FromArgb(12, 255, 255, 255)),
			Stroke = new SolidColorBrush(Color.FromArgb(96, 255, 255, 255)),
			StrokeThickness = 1.4,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			StrokeDashCap = PenLineCap.Round
		});

		StackPanel stack = new()
		{
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		Grid plus = new()
		{
			Width = 26.0,
			Height = 26.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
		};
		plus.Children.Add(new Border
		{
			Width = 20.0,
			Height = 2.0,
			CornerRadius = new CornerRadius(1.0),
			Background = TextPrimaryBrush,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		});
		plus.Children.Add(new Border
		{
			Width = 2.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(1.0),
			Background = TextPrimaryBrush,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		});
		stack.Children.Add(plus);
		stack.Children.Add(new TextBlock
		{
			Text = "Add folder",
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = TextPrimaryBrush,
			HorizontalAlignment = HorizontalAlignment.Center
		});
		stack.Children.Add(new TextBlock
		{
			Text = "Show its images here",
			FontSize = 10.5,
			Foreground = MutedBrush,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		});
		surface.Children.Add(stack);

		CardEntry entry = new()
		{
			Root = root,
			Scale = scale,
			Item = null,
			CheckBadge = null
		};
		root.MouseEnter += (_, _) => OnCardHover(entry, true);
		root.MouseLeave += (_, _) => OnCardHover(entry, false);
		root.MouseLeftButtonUp += (_, e) =>
		{
			e.Handled = true;
			OpenAddFolderDialog();
		};

		_cards.Add(entry);
		_cardsPanel.Children.Add(root);
	}

	private static async Task LoadThumbnailAsync(Image target, string path)
	{
		try
		{
			BitmapSource? source = await Task.Run(() =>
			{
				try
				{
					BitmapImage bitmap = new();
					bitmap.BeginInit();
					bitmap.UriSource = new Uri(path, UriKind.Absolute);
					bitmap.CacheOption = BitmapCacheOption.OnLoad;
					bitmap.DecodePixelWidth = (int)(CardWidth * 2.0);
					bitmap.EndInit();
					bitmap.Freeze();
					return (BitmapSource)bitmap;
				}
				catch
				{
					return null;
				}
			});
			if (source != null)
			{
				target.Source = source;
			}
		}
		catch
		{
		}
	}

	private void OnCardHover(CardEntry entry, bool entering)
	{
		if (_closed)
		{
			return;
		}
		AnimateScale(entry.Scale, entering ? 1.045 : 1.0);
		int index = _cards.IndexOf(entry);
		if (entering)
		{
			_focusIndex = index;
			UpdateStatusPill();
		}
		else if (_focusIndex == index)
		{
			_focusIndex = -1;
			UpdateStatusPill();
		}
	}

	private static void AnimateScale(ScaleTransform scale, double to)
	{
		CubicEase ease = new()
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation animX = new(to, TimeSpan.FromMilliseconds(150.0))
		{
			EasingFunction = ease
		};
		DoubleAnimation animY = new(to, TimeSpan.FromMilliseconds(150.0))
		{
			EasingFunction = ease
		};
		scale.BeginAnimation(ScaleTransform.ScaleXProperty, animX);
		scale.BeginAnimation(ScaleTransform.ScaleYProperty, animY);
	}

	private async Task<bool> ApplyItemAsync(WallpaperLibraryItem item)
	{
		if (_closed)
		{
			return false;
		}
		ShowFlash("Applying " + item.Name + "...", 30.0);
		bool ok = await WallpaperManager.ApplyStaticAsync(item.Path);
		if (_closed)
		{
			return ok;
		}
		if (ok)
		{
			UpdateCurrentBadges(item.Path);
			ShowFlash("Wallpaper applied: " + item.Name, 3.0);
			return true;
		}
		string? message = WallpaperManager.GetStatus().StatusMessage;
		ShowFlash(string.IsNullOrWhiteSpace(message) ? "Could not apply wallpaper." : message, 5.0);
		return false;
	}

	private void UpdateCurrentBadges(string appliedPath)
	{
		string applied = SafePath(appliedPath);
		foreach (CardEntry card in _cards)
		{
			if (card.CheckBadge == null || card.Item == null)
			{
				continue;
			}
			bool isMatch = string.Equals(SafePath(card.Item.Path), applied, StringComparison.OrdinalIgnoreCase);
			card.CheckBadge.Visibility = isMatch ? Visibility.Visible : Visibility.Collapsed;
		}
	}

	private void OpenAddFolderDialog()
	{
		if (_closed)
		{
			return;
		}
		bool wasTopmost = Topmost;
		Topmost = false;
		try
		{
			using System.Windows.Forms.FolderBrowserDialog dialog = new()
			{
				Description = "Choose a folder of wallpaper images",
				UseDescriptionForTitle = true
			};
			if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				string folder = dialog.SelectedPath;
				if (!string.IsNullOrWhiteSpace(folder))
				{
					int added = WallpaperLibrary.AddFolder(folder);
					LoadItems();
					if (added > 0)
					{
						ShowFlash("Added " + added + (added == 1 ? " image" : " images") + " from " + Path.GetFileName(folder) + ".", 3.0);
					}
					else
					{
						ShowFlash("No new images found in that folder.", 4.0);
					}
				}
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Folder picker failed: " + ex.Message);
			ShowFlash("Could not open the folder picker.", 3.0);
		}
		finally
		{
			Topmost = wasTopmost;
			if (!_closed)
			{
				try
				{
					Activate();
					_root.Focus();
				}
				catch
				{
				}
			}
		}
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		try
		{
			Activate();
			_root.Focus();
		}
		catch
		{
		}
		PlayOpenAnimation();
	}

	private void PlayOpenAnimation()
	{
		if (_closed || _windowClosed)
		{
			return;
		}
		bool reduce = !SystemParameters.ClientAreaAnimation;
		CubicEase easeOut = new()
		{
			EasingMode = EasingMode.EaseOut
		};
		BeginAnimation(OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(reduce ? 120.0 : 200.0))
		{
			EasingFunction = easeOut
		});
		if (!reduce)
		{
			BackEase pop = new()
			{
				Amplitude = 0.2,
				EasingMode = EasingMode.EaseOut
			};
			DoubleAnimation scaleX = new(0.92, 1.0, TimeSpan.FromMilliseconds(320.0))
			{
				EasingFunction = pop
			};
			DoubleAnimation scaleY = new(0.92, 1.0, TimeSpan.FromMilliseconds(320.0))
			{
				EasingFunction = pop
			};
			DoubleAnimation slide = new(-18.0, 0.0, TimeSpan.FromMilliseconds(280.0))
			{
				EasingFunction = easeOut
			};
			_popupScale.BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
			_popupScale.BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);
			_popupTranslate.BeginAnimation(TranslateTransform.YProperty, slide);
		}
		_statusPill.Opacity = 0.0;
		_statusPill.BeginAnimation(OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(200.0))
		{
			BeginTime = TimeSpan.FromMilliseconds(reduce ? 0.0 : 110.0),
			EasingFunction = easeOut
		});
		AnimateCardsIn();
	}

	private void AnimateCardsIn()
	{
		if (_closed || _windowClosed || !IsLoaded)
		{
			return;
		}
		bool reduce = !SystemParameters.ClientAreaAnimation;
		CubicEase easeOut = new()
		{
			EasingMode = EasingMode.EaseOut
		};
		for (int i = 0; i < _cards.Count; i++)
		{
			FrameworkElement root = _cards[i].Root;
			root.BeginAnimation(OpacityProperty, null);
			if (reduce)
			{
				root.Opacity = 1.0;
				continue;
			}
			root.Opacity = 0.0;
			root.BeginAnimation(OpacityProperty, new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(180.0))
			{
				BeginTime = TimeSpan.FromMilliseconds(45.0 + Math.Min(i, 10) * 18.0),
				EasingFunction = easeOut
			});
		}
	}

	private void OnBackdropMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton != MouseButton.Left)
		{
			return;
		}
		if (_strip.IsMouseOver)
		{
			return;
		}
		e.Handled = true;
		CloseGallery();
	}

	private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (_closed)
		{
			return;
		}
		switch (e.Key)
		{
			case Key.Escape:
				e.Handled = true;
				CloseGallery();
				break;
			case Key.Left:
				e.Handled = true;
				MoveFocus(-1);
				break;
			case Key.Right:
				e.Handled = true;
				MoveFocus(1);
				break;
			case Key.Enter:
			case Key.Space:
				e.Handled = true;
				ActivateFocused();
				break;
		}
	}

	private void OnWindowPreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (_closed)
		{
			return;
		}
		_scroller.ScrollToHorizontalOffset(_scroller.HorizontalOffset - e.Delta * 0.5);
		e.Handled = true;
	}

	private void MoveFocus(int delta)
	{
		if (_cards.Count == 0)
		{
			return;
		}
		int next = _focusIndex < 0
			? (delta > 0 ? 0 : _cards.Count - 1)
			: Math.Clamp(_focusIndex + delta, 0, _cards.Count - 1);
		_focusIndex = next;
		ScrollCardIntoView(next);
		UpdateStatusPill();
	}

	private void ActivateFocused()
	{
		if (_cards.Count == 0)
		{
			OpenAddFolderDialog();
			return;
		}
		int index = _focusIndex < 0 ? 0 : _focusIndex;
		CardEntry entry = _cards[index];
		if (entry.Item == null)
		{
			OpenAddFolderDialog();
		}
		else
		{
			_ = ApplyItemAsync(entry.Item);
		}
	}

	private void ScrollCardIntoView(int index)
	{
		if (index < 0 || index >= _cards.Count)
		{
			return;
		}
		try
		{
			Point point = _cards[index].Root.TranslatePoint(new Point(0.0, 0.0), _cardsPanel);
			double target = point.X + (CardWidth / 2.0) - (_scroller.ViewportWidth / 2.0);
			double max = Math.Max(0.0, _scroller.ScrollableWidth);
			_scroller.ScrollToHorizontalOffset(Math.Clamp(target, 0.0, max));
		}
		catch
		{
		}
	}

	private void OnFlashTick(object? sender, EventArgs e)
	{
		if (_closed)
		{
			return;
		}
		if (_flashUntilUtc != default && DateTime.UtcNow >= _flashUntilUtc)
		{
			_flashMessage = "";
			_flashUntilUtc = default;
			_flashTimer.Stop();
			UpdateStatusPill();
		}
	}

	private void ShowFlash(string message, double seconds)
	{
		_flashMessage = message;
		_flashUntilUtc = DateTime.UtcNow.AddSeconds(seconds);
		UpdateStatusPill();
		if (!_flashTimer.IsEnabled)
		{
			_flashTimer.Start();
		}
	}

	private void UpdateStatusPill()
	{
		if (_closed)
		{
			return;
		}
		string text;
		if (!string.IsNullOrEmpty(_flashMessage) && DateTime.UtcNow < _flashUntilUtc)
		{
			text = _flashMessage;
		}
		else if (_focusIndex >= 0 && _focusIndex < _cards.Count)
		{
			CardEntry focused = _cards[_focusIndex];
			text = focused.Item != null ? focused.Item.Name : "Add folder…";
		}
		else if (_cards.Count <= 1)
		{
			text = "Add a folder of images to get started";
		}
		else
		{
			text = "Click a wallpaper to apply it to your desktop";
		}
		_statusText.Text = text;
		_statusDot.Background = _focusIndex >= 0 && _focusIndex < _cards.Count ? AccentBrush : NeutralBrush;
	}

	private void CloseGallery()
	{
		if (_closed || _closing)
		{
			return;
		}
		_closing = true;
		_closed = true;
		_flashTimer.Stop();
		try
		{
			CubicEase easeIn = new()
			{
				EasingMode = EasingMode.EaseIn
			};
			BeginAnimation(OpacityProperty, new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(130.0))
			{
				EasingFunction = easeIn
			});
			_popupScale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.955, TimeSpan.FromMilliseconds(130.0))
			{
				EasingFunction = easeIn
			});
			_popupScale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.955, TimeSpan.FromMilliseconds(130.0))
			{
				EasingFunction = easeIn
			});
			_popupTranslate.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(-12.0, TimeSpan.FromMilliseconds(130.0))
			{
				EasingFunction = easeIn
			});
		}
		catch
		{
			FinishClose();
			return;
		}
		_closeTimer.Start();
	}

	private void OnCloseTimerTick(object? sender, EventArgs e)
	{
		_closeTimer.Stop();
		FinishClose();
	}

	private void FinishClose()
	{
		if (_windowClosed)
		{
			return;
		}
		try
		{
			Close();
		}
		catch
		{
		}
	}

	internal int CardCount => _cards.Count;

	internal int FocusIndex => _focusIndex;

	internal string StatusPillText => _statusText.Text;

	internal WallpaperLibraryItem? ItemAt(int index) => index >= 0 && index < _cards.Count ? _cards[index].Item : null;

	internal bool IsAddCardAt(int index) => index >= 0 && index < _cards.Count && _cards[index].Item == null;

	internal bool IsThumbnailApplied(int index) => index >= 0 && index < _cards.Count && _cards[index].Thumbnail?.Source != null;

	internal bool IsCheckVisible(int index) => index >= 0 && index < _cards.Count && _cards[index].CheckBadge?.Visibility == Visibility.Visible;

	internal double CardScale(int index) => index >= 0 && index < _cards.Count ? _cards[index].Scale.ScaleX : 1.0;

	internal double PopupOpacity => Opacity;

	internal double StripScale => _popupScale.ScaleX;

	internal bool IsClosing => _closing;

	internal bool IsWindowClosed => _windowClosed;

	internal double CardOpacity(int index) => index >= 0 && index < _cards.Count ? _cards[index].Root.Opacity : 0.0;

	internal void ReloadItems()
	{
		if (_closed)
		{
			return;
		}
		LoadItems();
		UpdateStatusPill();
	}

	internal void SimulateHover(int index)
	{
		if (_closed)
		{
			return;
		}
		for (int i = 0; i < _cards.Count; i++)
		{
			if (i != index)
			{
				AnimateScale(_cards[i].Scale, 1.0);
			}
		}
		if (index < 0 || index >= _cards.Count)
		{
			_focusIndex = -1;
			UpdateStatusPill();
			return;
		}
		_focusIndex = index;
		AnimateScale(_cards[index].Scale, 1.045);
		UpdateStatusPill();
	}

	internal void SimulateKeyboardFocus(int index)
	{
		if (_closed || index < 0 || index >= _cards.Count)
		{
			return;
		}
		_focusIndex = index;
		ScrollCardIntoView(index);
		UpdateStatusPill();
	}

	internal Task<bool> ApplyCardAtAsync(int index)
	{
		if (_closed || index < 0 || index >= _cards.Count)
		{
			return Task.FromResult(false);
		}
		WallpaperLibraryItem? item = _cards[index].Item;
		return item == null ? Task.FromResult(false) : ApplyItemAsync(item);
	}

	private static string SafePath(string? path)
	{
		try
		{
			return string.IsNullOrWhiteSpace(path) ? "" : Path.GetFullPath(path);
		}
		catch
		{
			return path ?? "";
		}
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

	private sealed class CardEntry
	{
		public Grid Root = null!;

		public ScaleTransform Scale = null!;

		public WallpaperLibraryItem? Item;

		public Border? CheckBadge;

		public Image? Thumbnail;
	}
}
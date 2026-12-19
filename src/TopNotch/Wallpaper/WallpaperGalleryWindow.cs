using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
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
/// The strip opens and closes with the same liquid animation as the notch settings window,
/// and all of its colors come from the live TopNotch theme.
/// </summary>
internal sealed class WallpaperGalleryWindow : Window
{
	private const double CardWidth = 140.0;

	private const double CardHeight = 210.0;

	private const double CardGap = 16.0;

	private const double CardRadius = 14.0;

	private const double StripRadius = 20.0;

	private const double StripHeight = 282.0;

	private const string DefaultPill = "Scroll to browse \u00b7 Click a wallpaper to apply";

	private const string EmptyPill = "Add a folder of images to get started";

	private const string AddFolderPill = "Add folder\u2026";

	private const string ApplyingPill = "Applying wallpaper\u2026";

	private const string AppliedPill = "Wallpaper applied.";

	private const string ApplyFailedPill = "Could not apply that wallpaper. Try another image.";

	private static readonly FontFamily BodyFont = new("Segoe UI Variable Text, Segoe UI");

	private static readonly Style SlimScrollBarStyle = BuildScrollBarStyle();

	private readonly Grid _root;

	private readonly Border _strip;

	private readonly StackPanel _cardsPanel;

	private readonly ScrollViewer _scroller;

	private readonly Border _statusDot;

	private readonly TextBlock _statusText;

	private readonly Border _statusPill;

	private readonly DispatcherTimer _flashTimer;

	private readonly DispatcherTimer _closeTimer;

	private readonly List<CardEntry> _cards = new();

	private WallpaperTheme _theme = WallpaperTheme.Default;

	private int _focusIndex = -1;

	private bool _opening;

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
		Background = Brushes.Transparent;
		ResizeMode = ResizeMode.NoResize;
		ShowInTaskbar = false;
		Topmost = true;
		WindowStartupLocation = WindowStartupLocation.Manual;
		Left = 0.0;
		Top = 0.0;
		Width = Math.Max(640.0, SystemParameters.PrimaryScreenWidth);
		Height = Math.Max(480.0, SystemParameters.PrimaryScreenHeight);
		FontFamily = BodyFont;
		TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
		UseLayoutRounding = true;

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
			HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
			VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
			HorizontalContentAlignment = HorizontalAlignment.Center,
			VerticalContentAlignment = VerticalAlignment.Center,
			Focusable = false,
			Background = Brushes.Transparent,
			PanningMode = PanningMode.HorizontalOnly
		};
		_scroller.Resources[typeof(ScrollBar)] = SlimScrollBarStyle;

		_strip = new Border
		{
			Height = StripHeight,
			CornerRadius = new CornerRadius(StripRadius),
			BorderThickness = new Thickness(1.0),
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Center,
			Padding = new Thickness(14.0, 16.0, 14.0, 10.0),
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
		_strip.SetResourceReference(Border.BackgroundProperty, "WpStrip");
		_strip.SetResourceReference(Border.BorderBrushProperty, "WpStripBorder");
		_root.Children.Add(_strip);

		_statusDot = new Border
		{
			Width = 6.0,
			Height = 6.0,
			CornerRadius = new CornerRadius(3.0),
			Background = Brushes.Transparent,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		_statusDot.SetResourceReference(Border.BackgroundProperty, "WpNeutralDot");

		_statusText = new TextBlock
		{
			FontSize = 12.0,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxWidth = 560.0
		};
		_statusText.SetResourceReference(TextBlock.ForegroundProperty, "WpTextSecondary");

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
			BorderThickness = new Thickness(1.0),
			Child = pillStack,
			IsHitTestVisible = false
		};
		_statusPill.SetResourceReference(Border.BackgroundProperty, "WpPill");
		_statusPill.SetResourceReference(Border.BorderBrushProperty, "WpPillBorder");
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
		Closed += OnWindowClosed;

		SetResourceReference(Control.ForegroundProperty, "WpTextPrimary");
		ApplyTheme();
		WallpaperManager.ThemeChanged += OnThemeChanged;
		LoadItems();
		UpdateStatusPill();
	}

	private static SolidColorBrush Frozen(Color color)
	{
		SolidColorBrush brush = new(color);
		brush.Freeze();
		return brush;
	}

	private static Style BuildScrollBarStyle()
	{
		string xaml = """
			<Style xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
			       xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
			       TargetType="{x:Type ScrollBar}">
			  <Setter Property="Height" Value="12"/>
			  <Setter Property="MinWidth" Value="0"/>
			  <Setter Property="Background" Value="Transparent"/>
			  <Setter Property="Template">
			    <Setter.Value>
			      <ControlTemplate TargetType="{x:Type ScrollBar}">
			        <Grid Background="Transparent">
			          <Border Height="4" CornerRadius="2" Margin="4,0" VerticalAlignment="Center" Background="{DynamicResource WpScrollTrack}"/>
			          <Track x:Name="PART_Track" IsDirectionReversed="False" Margin="4,0">
			            <Track.DecreaseRepeatButton>
			              <RepeatButton Command="ScrollBar.PageLeftCommand" Focusable="False" IsTabStop="False">
			                <RepeatButton.Template>
			                  <ControlTemplate TargetType="{x:Type RepeatButton}">
			                    <Border Background="Transparent"/>
			                  </ControlTemplate>
			                </RepeatButton.Template>
			              </RepeatButton>
			            </Track.DecreaseRepeatButton>
			            <Track.IncreaseRepeatButton>
			              <RepeatButton Command="ScrollBar.PageRightCommand" Focusable="False" IsTabStop="False">
			                <RepeatButton.Template>
			                  <ControlTemplate TargetType="{x:Type RepeatButton}">
			                    <Border Background="Transparent"/>
			                  </ControlTemplate>
			                </RepeatButton.Template>
			              </RepeatButton>
			            </Track.IncreaseRepeatButton>
			            <Track.Thumb>
			              <Thumb MinWidth="28">
			                <Thumb.Template>
			                  <ControlTemplate TargetType="{x:Type Thumb}">
			                    <Border x:Name="ThumbBar" Height="8" CornerRadius="4" VerticalAlignment="Center" Background="{DynamicResource WpScrollThumb}"/>
			                    <ControlTemplate.Triggers>
			                      <Trigger Property="IsMouseOver" Value="True">
			                        <Setter TargetName="ThumbBar" Property="Border.Background" Value="{DynamicResource WpScrollThumbHover}"/>
			                      </Trigger>
			                      <Trigger Property="IsDragging" Value="True">
			                        <Setter TargetName="ThumbBar" Property="Border.Background" Value="{DynamicResource WpScrollThumbHover}"/>
			                      </Trigger>
			                    </ControlTemplate.Triggers>
			                  </ControlTemplate>
			                </Thumb.Template>
			              </Thumb>
			            </Track.Thumb>
			          </Track>
			        </Grid>
			      </ControlTemplate>
			    </Setter.Value>
			  </Setter>
			</Style>
			""";
		return (Style)XamlReader.Parse(xaml);
	}

	private void ApplyTheme()
	{
		WallpaperTheme theme = WallpaperManager.GetTheme();
		_theme = theme;
		Color surface = theme.Surface;
		Color primary = theme.TextPrimary;
		Color secondary = theme.TextSecondary;
		Color muted = theme.TextMuted;
		Color accent = theme.Accent;
		Resources["WpStrip"] = Frozen(WallpaperTheme.WithAlpha(surface, theme.PanelAlpha));
		Resources["WpStripBorder"] = Frozen(Color.FromArgb(38, 255, 255, 255));
		Resources["WpTextPrimary"] = Frozen(primary);
		Resources["WpTextSecondary"] = Frozen(secondary);
		Resources["WpTextMuted"] = Frozen(muted);
		Resources["WpPill"] = Frozen(WallpaperTheme.WithAlpha(theme.Blend(surface, Colors.Black, 0.35), 225));
		Resources["WpPillBorder"] = Frozen(Color.FromArgb(36, 255, 255, 255));
		Resources["WpNeutralDot"] = Frozen(Color.FromArgb(20, primary.R, primary.G, primary.B));
		Resources["WpAccent"] = Frozen(accent);
		Resources["WpOnAccent"] = Frozen(theme.OnAccent);
		Resources["WpCard"] = Frozen(theme.Blend(surface, primary, 0.10));
		Resources["WpCardOutline"] = Frozen(Color.FromArgb(26, 255, 255, 255));
		Resources["WpAddFill"] = Frozen(Color.FromArgb(12, 255, 255, 255));
		Resources["WpAddStroke"] = Frozen(Color.FromArgb(96, 255, 255, 255));
		Resources["WpScrollTrack"] = Frozen(Color.FromArgb(22, 255, 255, 255));
		Resources["WpScrollThumb"] = Frozen(WallpaperTheme.WithAlpha(secondary, 150));
		Resources["WpScrollThumbHover"] = Frozen(accent);
	}

	private void OnThemeChanged()
	{
		try
		{
			if (Dispatcher.CheckAccess())
			{
				if (!_windowClosed)
				{
					ApplyTheme();
				}
			}
			else
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(() =>
				{
					if (!_windowClosed)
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

		Border cardBackground = new();
		cardBackground.SetResourceReference(Border.BackgroundProperty, "WpCard");
		surface.Children.Add(cardBackground);

		Image image = new()
		{
			Stretch = Stretch.UniformToFill
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		surface.Children.Add(image);

		Border check = new()
		{
			Width = 20.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(10.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Top,
			Margin = new Thickness(8.0, 8.0, 0.0, 0.0),
			Visibility = isCurrent ? Visibility.Visible : Visibility.Collapsed,
			IsHitTestVisible = false
		};
		check.SetResourceReference(Border.BackgroundProperty, "WpAccent");
		TextBlock checkMark = new()
		{
			Text = "\u2713",
			FontSize = 12.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		checkMark.SetResourceReference(TextBlock.ForegroundProperty, "WpOnAccent");
		check.Child = checkMark;
		surface.Children.Add(check);

		Border outline = new()
		{
			CornerRadius = new CornerRadius(CardRadius),
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false
		};
		outline.SetResourceReference(Border.BorderBrushProperty, "WpCardOutline");
		root.Children.Add(outline);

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

		System.Windows.Shapes.Rectangle dashed = new()
		{
			Margin = new Thickness(1.0),
			RadiusX = CardRadius,
			RadiusY = CardRadius,
			StrokeThickness = 1.4,
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			StrokeDashCap = PenLineCap.Round
		};
		dashed.SetResourceReference(System.Windows.Shapes.Shape.FillProperty, "WpAddFill");
		dashed.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "WpAddStroke");
		surface.Children.Add(dashed);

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
		Border plusH = new()
		{
			Width = 20.0,
			Height = 2.0,
			CornerRadius = new CornerRadius(1.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		plusH.SetResourceReference(Border.BackgroundProperty, "WpTextPrimary");
		plus.Children.Add(plusH);
		Border plusV = new()
		{
			Width = 2.0,
			Height = 20.0,
			CornerRadius = new CornerRadius(1.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		plusV.SetResourceReference(Border.BackgroundProperty, "WpTextPrimary");
		plus.Children.Add(plusV);
		stack.Children.Add(plus);

		TextBlock title = new()
		{
			Text = AddFolderPill,
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		title.SetResourceReference(TextBlock.ForegroundProperty, "WpTextPrimary");
		stack.Children.Add(title);

		TextBlock subtitle = new()
		{
			Text = "Show its images here",
			FontSize = 10.5,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		subtitle.SetResourceReference(TextBlock.ForegroundProperty, "WpTextMuted");
		stack.Children.Add(subtitle);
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
		ShowFlash(ApplyingPill, 30.0);
		bool ok = await WallpaperManager.ApplyStaticAsync(item.Path);
		if (_closed)
		{
			return ok;
		}
		if (ok)
		{
			UpdateCurrentBadges(item.Path);
			ShowFlash(AppliedPill, 3.0);
			return true;
		}
		ShowFlash(ApplyFailedPill, 5.0);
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
						ShowFlash("Added " + added + (added == 1 ? " new image." : " new images."), 3.0);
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
			_scroller.ApplyTemplate();
			if (_scroller.Template?.FindName("PART_HorizontalScrollBar", _scroller) is ScrollBar bar)
			{
				bar.Style = SlimScrollBarStyle;
			}
			ApplyTheme();
			Activate();
			_root.Focus();
		}
		catch
		{
		}
	}

	private void OnWindowClosed(object? sender, EventArgs e)
	{
		_closed = true;
		_opening = false;
		_closing = false;
		_windowClosed = true;
		_closeTimer.Stop();
		_flashTimer.Stop();
		WallpaperManager.ThemeChanged -= OnThemeChanged;
	}

	// ------------------------------------------------------------------
	// Liquid open / close animation
	// ------------------------------------------------------------------

	internal void ShowAnimated()
	{
		if (_windowClosed)
		{
			return;
		}
		if (IsVisible && !_closing)
		{
			ActivateWindow();
			return;
		}
		if (_opening)
		{
			return;
		}
		ApplyTheme();
		_closed = false;
		_closing = false;
		_opening = true;
		WallpaperScreenRect rect = GetStripScreenRect();
		float radius = GetStripRadius();
		bool started = WallpaperManager.TryOpenAnimated(rect, radius, OnOpenAnimationCompleted);
		if (!started)
		{
			OnOpenAnimationCompleted();
		}
	}

	private void OnOpenAnimationCompleted()
	{
		try
		{
			if (Dispatcher.CheckAccess())
			{
				CompleteOpen();
			}
			else
			{
				Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(CompleteOpen));
			}
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Gallery open callback failed: " + ex.Message);
		}
	}

	private void CompleteOpen()
	{
		if (_windowClosed || _closed || !_opening)
		{
			return;
		}
		_opening = false;
		try
		{
			ApplyTheme();
			Show();
			if (WindowState == WindowState.Minimized)
			{
				WindowState = WindowState.Normal;
			}
			Topmost = true;
			Activate();
			Topmost = false;
			Focus();
			_root.Focus();
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Could not show wallpaper gallery: " + ex.Message);
		}
	}

	private void ActivateWindow()
	{
		try
		{
			if (WindowState == WindowState.Minimized)
			{
				WindowState = WindowState.Normal;
			}
			Topmost = true;
			Activate();
			Topmost = false;
			Focus();
			_root.Focus();
		}
		catch
		{
		}
	}

	private double GetDpiScale(out DesktopMetricsSnapshot metrics)
	{
		metrics = DesktopMetrics.Get();
		double dipWidth = SystemParameters.PrimaryScreenWidth;
		if (dipWidth > 1.0 && metrics.Primary.Width > 0)
		{
			double scale = metrics.Primary.Width / dipWidth;
			if (scale > 0.25 && scale < 8.0)
			{
				return scale;
			}
		}
		return 1.0;
	}

	private float GetStripRadius()
	{
		double scale = GetDpiScale(out _);
		return (float)(StripRadius * scale);
	}

	private WallpaperScreenRect GetStripScreenRect()
	{
		double winWidth = Width;
		double winHeight = Height;
		if (double.IsNaN(winWidth) || winWidth <= 0.0)
		{
			winWidth = Math.Max(640.0, SystemParameters.PrimaryScreenWidth);
		}
		if (double.IsNaN(winHeight) || winHeight <= 0.0)
		{
			winHeight = Math.Max(480.0, SystemParameters.PrimaryScreenHeight);
		}
		double maxStripWidth = Math.Max(0.0, winWidth - 80.0);
		double stripWidth = 0.0;
		try
		{
			_strip.Measure(new Size(maxStripWidth, winHeight));
			stripWidth = _strip.DesiredSize.Width;
		}
		catch
		{
		}
		if (double.IsNaN(stripWidth) || stripWidth < 4.0)
		{
			stripWidth = Math.Min(760.0, Math.Max(360.0, maxStripWidth));
		}
		stripWidth = Math.Min(stripWidth, Math.Max(4.0, maxStripWidth));
		double stripHeight = Math.Min(StripHeight, winHeight);
		double x = Math.Max(0.0, (winWidth - stripWidth) / 2.0);
		double y = Math.Max(0.0, (winHeight - stripHeight) / 2.0);
		double scale = GetDpiScale(out DesktopMetricsSnapshot metrics);
		int left = metrics.Primary.Left + (int)Math.Round(x * scale);
		int top = metrics.Primary.Top + (int)Math.Round(y * scale);
		int right = left + (int)Math.Round(stripWidth * scale);
		int bottom = top + (int)Math.Round(stripHeight * scale);
		return new WallpaperScreenRect(left, top, right, bottom);
	}

	// ------------------------------------------------------------------
	// Input
	// ------------------------------------------------------------------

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
		if (HandleKeyInput(e.Key))
		{
			e.Handled = true;
		}
	}

	private bool HandleKeyInput(Key key)
	{
		if (_closed)
		{
			return false;
		}
		switch (key)
		{
			case Key.Escape:
				CloseGallery();
				return true;
			case Key.Left:
				MoveFocus(-1);
				return true;
			case Key.Right:
				MoveFocus(1);
				return true;
			case Key.Enter:
			case Key.Space:
				ActivateFocused();
				return true;
			case Key.Home:
				ScrollByOffset(0.0);
				return true;
			case Key.End:
				ScrollByOffset(MaxOffset());
				return true;
			case Key.PageUp:
				ScrollByOffset(_scroller.HorizontalOffset - Math.Max(80.0, _scroller.ViewportWidth * 0.8));
				return true;
			case Key.PageDown:
				ScrollByOffset(_scroller.HorizontalOffset + Math.Max(80.0, _scroller.ViewportWidth * 0.8));
				return true;
			default:
				return false;
		}
	}

	private void OnWindowPreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (_closed)
		{
			return;
		}
		ScrollByOffset(_scroller.HorizontalOffset - e.Delta * 0.5);
		e.Handled = true;
	}

	private double MaxOffset()
	{
		return Math.Max(0.0, _scroller.ScrollableWidth);
	}

	private void ScrollByOffset(double offset)
	{
		_scroller.ScrollToHorizontalOffset(Math.Clamp(offset, 0.0, MaxOffset()));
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
			ScrollByOffset(target);
		}
		catch
		{
		}
	}

	// ------------------------------------------------------------------
	// Status pill
	// ------------------------------------------------------------------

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

	private int ImageCount()
	{
		int count = 0;
		for (int i = 0; i < _cards.Count; i++)
		{
			if (_cards[i].Item != null)
			{
				count++;
			}
		}
		return count;
	}

	private int ImageOrdinal(int cardIndex)
	{
		int ordinal = 0;
		for (int i = 0; i <= cardIndex && i < _cards.Count; i++)
		{
			if (_cards[i].Item != null)
			{
				ordinal++;
			}
		}
		return ordinal;
	}

	private void UpdateStatusPill()
	{
		if (_closed)
		{
			return;
		}
		string text;
		bool focusedCard = _focusIndex >= 0 && _focusIndex < _cards.Count;
		if (!string.IsNullOrEmpty(_flashMessage) && DateTime.UtcNow < _flashUntilUtc)
		{
			text = _flashMessage;
		}
		else if (focusedCard)
		{
			CardEntry focused = _cards[_focusIndex];
			if (focused.Item != null)
			{
				int total = ImageCount();
				int ordinal = ImageOrdinal(_focusIndex);
				text = $"Wallpaper {ordinal} of {total} \u00b7 Click to apply";
			}
			else
			{
				text = AddFolderPill;
			}
		}
		else if (ImageCount() == 0)
		{
			text = EmptyPill;
		}
		else
		{
			text = DefaultPill;
		}
		_statusText.Text = text;
		_statusDot.SetResourceReference(Border.BackgroundProperty, focusedCard ? "WpAccent" : "WpNeutralDot");
	}

	// ------------------------------------------------------------------
	// Close
	// ------------------------------------------------------------------

	private void CloseGallery()
	{
		if (_closed || _closing)
		{
			return;
		}
		_closing = true;
		_closed = true;
		_opening = false;
		_flashTimer.Stop();
		WallpaperScreenRect rect = GetStripScreenRect();
		float radius = GetStripRadius();
		try
		{
			if (IsVisible)
			{
				Hide();
			}
		}
		catch
		{
		}
		bool animated = WallpaperManager.TryCloseAnimated(rect, radius);
		if (!animated)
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

	internal void ForceClose()
	{
		_closeTimer.Stop();
		_flashTimer.Stop();
		_opening = false;
		_closing = false;
		_closed = true;
		FinishClose();
	}

	private void FinishClose()
	{
		_closing = false;
		if (_windowClosed)
		{
			return;
		}
		_windowClosed = true;
		try
		{
			Close();
		}
		catch
		{
		}
	}

	// ------------------------------------------------------------------
	// Test hooks
	// ------------------------------------------------------------------

	internal int CardCount => _cards.Count;

	internal int FocusIndex => _focusIndex;

	internal string StatusPillText => _statusText.Text;

	internal WallpaperLibraryItem? ItemAt(int index) => index >= 0 && index < _cards.Count ? _cards[index].Item : null;

	internal bool IsAddCardAt(int index) => index >= 0 && index < _cards.Count && _cards[index].Item == null;

	internal bool IsThumbnailApplied(int index) => index >= 0 && index < _cards.Count && _cards[index].Thumbnail?.Source != null;

	internal bool IsCheckVisible(int index) => index >= 0 && index < _cards.Count && _cards[index].CheckBadge?.Visibility == Visibility.Visible;

	internal double CardScale(int index) => index >= 0 && index < _cards.Count ? _cards[index].Scale.ScaleX : 1.0;

	internal bool IsOpening => _opening;

	internal bool IsClosing => _closing;

	internal bool IsWindowClosed => _windowClosed;

	internal bool IsShown => IsVisible;

	internal WallpaperTheme CurrentTheme => _theme;

	internal Color StripColor => ((SolidColorBrush)Resources["WpStrip"]).Color;

	internal Color AccentColor => ((SolidColorBrush)Resources["WpAccent"]).Color;

	internal Color CardColor => ((SolidColorBrush)Resources["WpCard"]).Color;

	internal Color StatusTextColor => ((SolidColorBrush)Resources["WpTextSecondary"]).Color;

	internal Color PillColor => ((SolidColorBrush)Resources["WpPill"]).Color;

	internal Color StripBorderColor => ((SolidColorBrush)Resources["WpStripBorder"]).Color;

	internal double HorizontalOffset => _scroller.HorizontalOffset;

	internal double ScrollableWidth => _scroller.ScrollableWidth;

	internal double ViewportWidth => _scroller.ViewportWidth;

	internal Visibility HorizontalScrollBarVisibility => _scroller.ComputedHorizontalScrollBarVisibility;

	internal bool HasScrollBar => _scroller.Template?.FindName("PART_HorizontalScrollBar", _scroller) is ScrollBar;

	internal WallpaperScreenRect ComputeStripScreenRect() => GetStripScreenRect();

	internal float ComputeStripRadius() => GetStripRadius();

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

	internal bool SimulateKey(Key key)
	{
		return HandleKeyInput(key);
	}

	internal void SimulateWheel(int delta)
	{
		if (_closed)
		{
			return;
		}
		ScrollByOffset(_scroller.HorizontalOffset - delta * 0.5);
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

	private sealed class CardEntry
	{
		public Grid Root = null!;

		public ScaleTransform Scale = null!;

		public WallpaperLibraryItem? Item;

		public Border? CheckBadge;

		public Image? Thumbnail;
	}
}

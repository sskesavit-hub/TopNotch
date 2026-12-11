using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace N;

internal sealed class NZ : ToggleButton
{
	private static Brush vGf = o(10, 132, byte.MaxValue);

	private static readonly Brush vGA = Brushes.Transparent;

	private static readonly Brush vGd = o(58, 58, 64);

	private static Effect? vGO;

	private static Brush vGH = Brushes.White;

	private static readonly Brush vGU = o(125, 123, 118);

	private static readonly Duration vGc = new Duration(TimeSpan.FromMilliseconds(160L));

	private const double vGh = 20.0;

	private Border? vGI;

	private Ellipse? vGu;

	private TranslateTransform? vGS;

	private bool vGK;

	[CompilerGenerated]
	private Action<bool>? vGV;

	public static void o(Color P_0, Color P_1)
	{
		vGf = o(P_0.R, P_0.G, P_0.B);
		vGO = null;
		vGH = ((0.299 * (double)(int)P_0.R + 0.587 * (double)(int)P_0.G + 0.114 * (double)(int)P_0.B > 150.0) ? o(P_1.R, P_1.G, P_1.B) : Brushes.White);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<bool>? P_0)
	{
		Action<bool> action = vGV;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vGV, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<bool>? P_0)
	{
		Action<bool> action = vGV;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vGV, value, action2);
		}
		while ((object)action != action2);
	}

	public NZ(bool P_0)
	{
		Width = 46.0;
		Height = 26.0;
		Cursor = Cursors.Hand;
		Background = Brushes.Transparent;
		BorderThickness = new Thickness(0.0);
		Focusable = true;
		IsChecked = P_0;
		Template = v();
		Checked += delegate
		{
			o(true);
		};
		Unchecked += delegate
		{
			o(false);
		};
	}

	[SpecialName]
	public bool o()
	{
		return IsChecked == true;
	}

	public void o(bool P_0, bool P_1)
	{
		if (o() != P_0)
		{
			vGK = true;
			IsChecked = P_0;
			vGK = false;
			v(P_0, P_1);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		vGI = GetTemplateChild(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUX()) as Border;
		if (GetTemplateChild(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUZ()) is Ellipse ellipse)
		{
			vGu = ellipse;
			vGS = new TranslateTransform(o() ? 20.0 : 0.0, 0.0);
			ellipse.RenderTransform = vGS;
		}
		v(o(), false);
	}

	private void o(bool P_0)
	{
		v(P_0, true);
		if (!vGK)
		{
			vGV?.Invoke(P_0);
		}
	}

	private void v(bool P_0, bool P_1)
	{
		if (vGI != null)
		{
			vGI.Background = (P_0 ? vGf : vGA);
			vGI.BorderBrush = (P_0 ? vGf : vGd);
			vGI.Effect = (P_0 ? vGO : null);
		}
		if (vGu != null)
		{
			vGu.Fill = (P_0 ? vGH : vGU);
		}
		if (vGS != null)
		{
			if (P_1)
			{
				vGS.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(P_0 ? 20.0 : 0.0, vGc)
				{
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseOut
					}
				});
			}
			else
			{
				vGS.BeginAnimation(TranslateTransform.XProperty, null);
				vGS.X = (P_0 ? 20.0 : 0.0);
			}
		}
	}

	private static ControlTemplate v()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Ellipse), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUZ());
		frameworkElementFactory.SetValue(FrameworkElement.WidthProperty, 18.0);
		frameworkElementFactory.SetValue(FrameworkElement.HeightProperty, 18.0);
		frameworkElementFactory.SetValue(Shape.FillProperty, Brushes.White);
		frameworkElementFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Left);
		frameworkElementFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(3.0, 0.0, 0.0, 0.0));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(Border), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUX());
		frameworkElementFactory2.SetValue(Border.CornerRadiusProperty, new CornerRadius(13.0));
		frameworkElementFactory2.SetValue(Border.BackgroundProperty, vGA);
		frameworkElementFactory2.SetValue(Border.BorderBrushProperty, vGd);
		frameworkElementFactory2.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory2.AppendChild(frameworkElementFactory);
		return new ControlTemplate(typeof(NZ))
		{
			VisualTree = frameworkElementFactory2
		};
	}

	private static Brush o(byte P_0, byte P_1, byte P_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Color.FromRgb(P_0, P_1, P_2));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	[CompilerGenerated]
	private void o(object P_0, RoutedEventArgs P_1)
	{
		o(true);
	}

	[CompilerGenerated]
	private void v(object P_0, RoutedEventArgs P_1)
	{
		o(false);
	}
}

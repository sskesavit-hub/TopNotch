using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using o;

namespace N;

internal sealed class No : StackPanel
{
	[CompilerGenerated]
	private sealed class o
	{
		public FrameworkElement Qaq;

		public Action<Point> Qai;

		internal void o__dup100607(object P_0, MouseButtonEventArgs P_1)
		{
			Qaq.CaptureMouse();
			Qai(P_1.GetPosition(Qaq));
			P_1.Handled = true;
		}

		internal void o__dup100608(object P_0, MouseEventArgs P_1)
		{
			if (Qaq.IsMouseCaptured)
			{
				Qai(P_1.GetPosition(Qaq));
			}
		}

		internal void v(object P_0, MouseButtonEventArgs P_1)
		{
			Qaq.ReleaseMouseCapture();
		}
	}

	private const double vmo = 148.0;

	private const double vmv = 16.0;

	private const double vmR = 14.0;

	private readonly Action<string> vmQ;

	private readonly Ellipse vmE;

	private readonly Ellipse vmW;

	private readonly Canvas vmk;

	private readonly Border vmB;

	private readonly Border vmX;

	private readonly Canvas vmZ;

	private readonly TextBlock vmN;

	private V.o vml;

	public No(string P_0, Brush P_1, FontFamily P_2, Action<string> P_3)
	{
		vmQ = P_3;
		vml = V.o__dup357(P_0);
		Width = 148.0;
		vmk = new Canvas
		{
			Width = 148.0,
			Height = 148.0,
			Background = Brushes.Transparent,
			Cursor = Cursors.Cross
		};
		Image image = new Image
		{
			Width = 148.0,
			Height = 148.0,
			Source = R()
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		vmE = new Ellipse
		{
			Width = 148.0,
			Height = 148.0,
			Fill = Brushes.Black,
			IsHitTestVisible = false
		};
		vmW = o__dup100590(16.0);
		vmk.Children.Add(image);
		vmk.Children.Add(vmE);
		vmk.Children.Add(vmW);
		o__dup100591(vmk, o__dup100592);
		Children.Add(vmk);
		vmB = new Border
		{
			Width = 148.0,
			Height = 14.0,
			CornerRadius = new CornerRadius(7.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(85, 128, 128, 128)),
			BorderThickness = new Thickness(1.0)
		};
		vmX = new Border
		{
			Width = 16.0,
			Height = 16.0,
			CornerRadius = new CornerRadius(8.0),
			BorderBrush = Brushes.White,
			BorderThickness = new Thickness(2.0),
			Background = Brushes.Transparent,
			IsHitTestVisible = false
		};
		vmZ = new Canvas
		{
			Width = 148.0,
			Height = 16.0,
			Background = Brushes.Transparent,
			Cursor = Cursors.SizeWE,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Canvas.SetTop(vmB, 1.0);
		vmZ.Children.Add(vmB);
		vmZ.Children.Add(vmX);
		o__dup100591(vmZ, v);
		Children.Add(vmZ);
		vmN = new TextBlock
		{
			Foreground = P_1,
			FontFamily = P_2,
			FontSize = 12.0,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
			HorizontalAlignment = HorizontalAlignment.Center
		};
		Children.Add(vmN);
		v();
	}

	private static Ellipse o__dup100590(double P_0)
	{
		return new Ellipse
		{
			Width = P_0,
			Height = P_0,
			Stroke = Brushes.White,
			StrokeThickness = 2.0,
			IsHitTestVisible = false,
			Effect = new DropShadowEffect
			{
				BlurRadius = 3.0,
				ShadowDepth = 0.0,
				Opacity = 0.7
			}
		};
	}

	private static void o__dup100591(FrameworkElement P_0, Action<Point> P_1)
	{
		P_0.MouseLeftButtonDown += (object obj, MouseButtonEventArgs e2) =>
		{
			P_0.CaptureMouse();
			P_1(e2.GetPosition(P_0));
			e2.Handled = true;
		};
		P_0.MouseMove += (object obj, MouseEventArgs e2) =>
		{
			if (P_0.IsMouseCaptured)
			{
				P_1(e2.GetPosition(P_0));
			}
		};
		P_0.MouseLeftButtonUp += delegate
		{
			P_0.ReleaseMouseCapture();
		};
	}

	private void o__dup100592(Point P_0)
	{
		(double Hue, double Saturation) tuple = V.o__dup358(P_0.X - 74.0, P_0.Y - 74.0, 74.0);
		double item = tuple.Hue;
		double item2 = tuple.Saturation;
		V.o o2 = vml;
		o2.o__dup361(item);
		o2.v(item2);
		o2.R((vml.R() < 0.05) ? 1.0 : vml.R());
		vml = o2;
		o__dup100593();
	}

	private void v(Point P_0)
	{
		V.o o2 = vml;
		o2.R(Math.Clamp(P_0.X / 148.0, 0.0, 1.0));
		vml = o2;
		o__dup100593();
	}

	private void o__dup100593()
	{
		v();
		vmQ(V.o__dup356(vml));
	}

	private void v()
	{
		var (num, num2) = V.v(vml.o__dup360(), vml.v(), 74.0);
		Canvas.SetLeft(vmW, 74.0 + num - 8.0);
		Canvas.SetTop(vmW, 74.0 + num2 - 8.0);
		vmE.Opacity = 1.0 - vml.R();
		V.o o2 = vml;
		o2.R(1.0);
		var (b2, b3, b4) = V.v(o2);
		vmB.Background = new LinearGradientBrush(Colors.Black, Color.FromRgb(b2, b3, b4), 0.0);
		Canvas.SetLeft(vmX, vml.R() * 148.0 - 8.0);
		vmN.Text = V.o__dup356(vml);
	}

	private static WriteableBitmap R()
	{
		byte[] array = new byte[350464];
		double num = 148.0;
		for (int num2 = 0; num2 < 296; num2++)
		{
			for (int num3 = 0; num3 < 296; num3++)
			{
				double num4 = (double)num3 + 0.5 - num;
				double num5 = (double)num2 + 0.5 - num;
				double num6 = Math.Clamp(num - Math.Sqrt(num4 * num4 + num5 * num5), 0.0, 1.0);
				if (!(num6 <= 0.0))
				{
					(double Hue, double Saturation) tuple = V.o__dup358(num4, num5, num);
					double item = tuple.Hue;
					double item2 = tuple.Saturation;
					(byte R, byte G, byte B) tuple2 = V.v(new V.o(item, item2, 1.0));
					byte item3 = tuple2.R;
					byte item4 = tuple2.G;
					byte item5 = tuple2.B;
					int num7 = (num2 * 296 + num3) * 4;
					array[num7] = (byte)((double)(int)item5 * num6);
					array[num7 + 1] = (byte)((double)(int)item4 * num6);
					array[num7 + 2] = (byte)((double)(int)item3 * num6);
					array[num7 + 3] = (byte)(255.0 * num6);
				}
			}
		}
		WriteableBitmap writeableBitmap = new WriteableBitmap(296, 296, 96.0, 96.0, PixelFormats.Pbgra32, null);
		writeableBitmap.WritePixels(new Int32Rect(0, 0, 296, 296), array, 1184, 0);
		writeableBitmap.Freeze();
		return writeableBitmap;
	}
}

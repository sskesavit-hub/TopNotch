using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel;
using NotchPixel.Scene;
using Q;
using R;
using SkiaSharp;
using W;
using X;
using Z;
using k;
using o;

namespace N;

internal sealed class NE : Border
{
	public enum Mode
	{
		Resting,
		Open
	}

	private sealed class v : IEquatable<v>
	{
		[CompilerGenerated]
		private  string QeB;

		[CompilerGenerated]
		private  string QeX;

		[CompilerGenerated]
		private  double QeZ;

		[CompilerGenerated]
		private Type Qcc
		{
			[CompilerGenerated]
			get
			{
				return typeof(v);
			}
		}

		public v(string P_0, string P_1, double P_2)
		{
			QeB = P_0;
			QeX = P_1;
			QeZ = P_2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v__dup100164()
		{
			return QeB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string P_0)
		{
			QeB = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R()
		{
			return QeX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup100165(string P_0)
		{
			QeX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double Q()
		{
			return QeZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(double P_0)
		{
			QeZ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vru());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsi());
			P_0.Append((object?)v__dup100164());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uj());
			P_0.Append((object?)R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrS());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v? P_0, v? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v? P_0, v? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(Qcc) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QeB)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QeX)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(QeZ);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as v);
		}

		[CompilerGenerated]
		public bool Equals(v? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qcc == P_0.Qcc && EqualityComparer<string>.Default.Equals(QeB, P_0.QeB) && EqualityComparer<string>.Default.Equals(QeX, P_0.QeX))
				{
					return EqualityComparer<double>.Default.Equals(QeZ, P_0.QeZ);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public v E()
		{
			return new v(this);
		}

		[CompilerGenerated]
		private v(v P_0)
		{
			QeB = P_0.QeB;
			QeX = P_0.QeX;
			QeZ = P_0.QeZ;
		}

		[CompilerGenerated]
		public void o(out string P_0, out string P_1, out double P_2)
		{
			P_0 = v__dup100164();
			P_1 = R();
			P_2 = Q();
		}
	}

	private enum Pacing
	{
		None,
		Slow,
		EveryFrame
	}

	private sealed class Q : Border
	{
		[CompilerGenerated]
		private sealed class o
		{
			public Q QAZ;

			public Action<bool> QAN;

			internal void o__dup100186()
			{
				QAZ.o__dup100181(false);
				QAN(obj: false);
			}

			internal void v()
			{
				QAZ.o__dup100181(true);
				QAN(obj: true);
			}
		}

		[CompilerGenerated]
		private sealed class v
		{
			public Action QAl;

			internal void o(object P_0, MouseButtonEventArgs P_1)
			{
				QAl();
				P_1.Handled = true;
			}
		}

		private readonly Border QeN;

		private readonly Border Qel;

		public Q(string P_0, string P_1, Action<bool> P_2)
		{
			Q QAZ = this;
			CornerRadius = new CornerRadius(12.0);
			Background = new SolidColorBrush(Color.FromArgb(153, 12, 12, 14));
			QeN = o__dup100183(P_0, () =>
			{
				QAZ.o__dup100181(false);
				P_2(obj: false);
			});
			Qel = o__dup100183(P_1, () =>
			{
				QAZ.o__dup100181(true);
				P_2(obj: true);
			});
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			stackPanel.Children.Add(QeN);
			stackPanel.Children.Add(Qel);
			Child = stackPanel;
			o__dup100181(true);
		}

		public void o__dup100181(bool P_0)
		{
			o__dup100182(QeN, !P_0);
			o__dup100182(Qel, P_0);
		}

		private static void o__dup100182(Border P_0, bool P_1)
		{
			P_0.Background = (P_1 ? new SolidColorBrush(Color.FromRgb(239, 237, 232)) : Brushes.Transparent);
			((TextBlock)P_0.Child).Foreground = (P_1 ? new SolidColorBrush(Color.FromRgb(12, 12, 14)) : new SolidColorBrush(Color.FromArgb(192, 239, 237, 232)));
		}

		private static Border o__dup100183(string P_0, Action P_1)
		{
			Border border = new Border();
			border.CornerRadius = new CornerRadius(10.0);
			border.Padding = new Thickness(10.0, 3.0, 10.0, 4.0);
			border.Margin = new Thickness(2.0);
			border.Cursor = Cursors.Hand;
			border.Child = new TextBlock
			{
				Text = P_0,
				FontSize = 11.5,
				FontWeight = FontWeights.SemiBold
			};
			border.MouseLeftButtonUp += (object obj, MouseButtonEventArgs e2) =>
			{
				P_1();
				e2.Handled = true;
			};
			return border;
		}
	}

	[CompilerGenerated]
	private static class E
	{
		public static Func<int, SKImage> QeC;
	}

	private const double vzv = 210.0;

	private const float vzR = 38f;

	private const float vzQ = 760f;

	private const double vzE = 1.0 / 30.0;

	private readonly Image vzW = new Image
	{
		Stretch = Stretch.None,
		SnapsToDevicePixels = true
	};

	private readonly Action<string> vzk;

	private readonly XR vzB = XR.vxr;

	private readonly XQ vzX;

	private readonly Stopwatch vzZ = Stopwatch.StartNew();

	private readonly Q vzN;

	private XE? vzl;

	private WriteableBitmap? vzC;

	private WI vzM;

	private Mode vzD = Mode.Open;

	private double vzF;

	private double vzx = double.NegativeInfinity;

	private bool vzp = true;

	private bool vzg;

	private double vza = double.NaN;

	private bool vze;

	private double vzt = double.NegativeInfinity;

	private int vzw;

	private bool vzf = true;

	private double vzA = 63.0;

	private float vzd = 0.7f;

	private bool vzO;

	private double vzH = double.NegativeInfinity;

	private SKImage?[] vzU = Array.Empty<SKImage>();

	private float vzc = 1f;

	private float vzh;

	private SKPoint? vzI;

	private static readonly v[] vzu = new v[3]
	{
		new v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHO(), 214.0),
		new v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHU(), 263.0),
		new v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHh(), 187.0)
	};

	private bool vzS;

	private Pacing vzK;

	private DispatcherTimer? vzV;

	private double vzs;

	private static readonly z vzY = new z();

	public NE(WI P_0, Action<string> P_1)
	{
		vzM = P_0;
		vzk = P_1;
		vzX = new XQ(vzB);
		vzX.H(true);
		Height = 210.0;
		CornerRadius = new CornerRadius(14.0);
		BorderThickness = new Thickness(1.0);
		BorderBrush = ZG.M__dup102289();
		ClipToBounds = true;
		Cursor = Cursors.Arrow;
		vzN = new Q(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHt()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xe()), (bool flag) =>
		{
			vzD = (flag ? Mode.Open : Mode.Resting);
			Q__dup100162();
		});
		TextBlock textBlock = new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHw()),
			Foreground = new SolidColorBrush(Color.FromArgb(176, 239, 237, 232)),
			FontSize = 11.0,
			Margin = new Thickness(12.0, 0.0, 0.0, 10.0),
			VerticalAlignment = VerticalAlignment.Bottom,
			HorizontalAlignment = HorizontalAlignment.Left,
			IsHitTestVisible = false,
			TextTrimming = TextTrimming.CharacterEllipsis,
			MaxWidth = 260.0
		};
		vzN.Margin = new Thickness(8.0, 0.0, 12.0, 8.0);
		vzN.HorizontalAlignment = HorizontalAlignment.Right;
		vzN.VerticalAlignment = VerticalAlignment.Bottom;
		textBlock.MaxWidth = double.PositiveInfinity;
		Grid grid = new Grid
		{
			VerticalAlignment = VerticalAlignment.Bottom
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(textBlock);
		Grid.SetColumn(vzN, 1);
		grid.Children.Add(vzN);
		Child = new Grid
		{
			Children = 
			{
				(UIElement)vzW,
				(UIElement)grid
			}
		};
		Loaded += delegate
		{
			o(true);
		};
		Unloaded += delegate
		{
			o(false);
			E__dup100163();
		};
		IsVisibleChanged += delegate
		{
			Q__dup100162();
			o(IsVisible && IsLoaded);
		};
		SizeChanged += (object obj, SizeChangedEventArgs e2) =>
		{
			vzC = null;
			Q__dup100162();
			Clip = new RectangleGeometry(new Rect(e2.NewSize), 14.0, 14.0);
		};
		vzW.MouseMove += (object obj, MouseEventArgs e2) =>
		{
			o(e2.GetPosition(vzW));
		};
		vzW.MouseLeave += delegate
		{
			vzI = null;
			Q__dup100162();
		};
		vzW.MouseLeftButtonDown += (object obj, MouseButtonEventArgs e2) =>
		{
			v__dup100155(e2.GetPosition(vzW));
			vzW.CaptureMouse();
			e2.Handled = true;
		};
		vzW.MouseLeftButtonUp += (object obj, MouseButtonEventArgs e2) =>
		{
			vzW.ReleaseMouseCapture();
			R(e2.GetPosition(vzW));
			e2.Handled = true;
		};
		vzW.MouseWheel += o;
		vzW.LostMouseCapture += delegate
		{
			vzl?.o__dup101481(XW.vdm);
			Q__dup100162();
		};
		vzW.Focusable = false;
		o(P_0, null);
	}

	public void o(WI P_0, WI? before)
	{
		vzM = P_0;
		if ((object)before != null)
		{
			if (P_0.O() != before.O())
			{
				o(Mode.Resting);
			}
			else if (P_0.U() != before.U() || P_0.H() != before.H() || P_0.A() != before.A())
			{
				o(Mode.Open);
			}
			if (P_0.c() != before.c() || P_0.vR() != before.vR() || P_0.t() != before.t())
			{
				vzt = o() + 0.6;
			}
		}
		if (vzl != null)
		{
			o(vzl);
		}
		Q__dup100162();
	}

	private void o(Mode P_0)
	{
		vzD = P_0;
		vzN.o__dup100181(P_0 == Mode.Open);
	}

	[SpecialName]
	private double o()
	{
		return vzZ.Elapsed.TotalSeconds;
	}

	private void o(XE P_0)
	{
		WI wI = vzM;
		P_0.o__dup101432(XH.o(wI.p(), wI.g()));
		P_0.R__dup101703(wI.V());
		P_0.W__dup101764(wI.O() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RC());
		P_0.p__dup101822(Qv.v(wI.H()));
		P_0.E__dup101754(Qv.o__dup509(wI.U()));
		P_0.Q__dup101730(We.o(wI.Y(), Zn.v()));
		bool flag = We.o(wI.L(), Zn.R());
		P_0.E__dup101749(flag);
		vzX.S(flag);
		vzX.d(wI.t() == IslandShape.Notch);
		vzX.R(RA.o(wI.w()));
		vzX.v((wI.t() == IslandShape.Notch) ? 0f : wI.q());
		vzX.B(wI.vk());
		vzX.E(Rf.o(wI.c()));
	}

	public void v__dup100153()
	{
		vzS = true;
		o(false);
	}

	private void o(bool P_0)
	{
		if ((!P_0 || !vzS) && P_0 != vzg)
		{
			vzg = P_0;
			if (P_0)
			{
				vzF = o();
			}
			o(P_0 ? Pacing.EveryFrame : Pacing.None);
		}
	}

	private void R()
	{
		if (!vzg)
		{
			o(Pacing.None);
			return;
		}
		double num = o();
		Window window = Window.GetWindow(this);
		bool flag = window != null && window.WindowState == WindowState.Minimized;
		int num2;
		if (!flag)
		{
			if (!vzp && vzl != null && !vzX.G())
			{
				SKPoint? sKPoint = vzI;
				if (!sKPoint.HasValue && !(num < vzt))
				{
					num2 = ((num < vzH) ? 1 : 0);
					goto IL_00e6;
				}
			}
			num2 = 1;
		}
		else
		{
			num2 = 0;
		}
		goto IL_00e6;
		IL_00e6:
		bool flag2 = (byte)num2 != 0;
		bool flag3 = (vzf || (vzl?.V() ?? false)) | flag;
		o(flag2 ? Pacing.EveryFrame : (flag3 ? Pacing.Slow : Pacing.None));
	}

	private void o(Pacing P_0)
	{
		if (P_0 == vzK)
		{
			return;
		}
		if (vzK == Pacing.EveryFrame)
		{
			CompositionTarget.Rendering -= o;
		}
		else if (vzK == Pacing.Slow)
		{
			vzV?.Stop();
		}
		if (vzK == Pacing.None)
		{
			vzF = o();
		}
		vzK = P_0;
		switch (P_0)
		{
		case Pacing.EveryFrame:
			CompositionTarget.Rendering += o;
			break;
		case Pacing.Slow:
			if (vzV == null)
			{
				vzV = new DispatcherTimer(DispatcherPriority.Render, Dispatcher)
				{
					Interval = TimeSpan.FromSeconds(1.0 / 30.0)
				};
				vzV.Tick += o;
			}
			vzV.Start();
			break;
		}
	}

	private void Q__dup100162()
	{
		vzp = true;
		if (vzg)
		{
			o(Pacing.EveryFrame);
		}
	}

	private void E__dup100163()
	{
		vzl?.Dispose();
		vzl = null;
		SKImage[] array = vzU;
		for (int num = 0; num < array.Length; num++)
		{
			array[num]?.Dispose();
		}
		vzU = Array.Empty<SKImage>();
	}

	private void o(object? sender, EventArgs P_1)
	{
		try
		{
			W();
			R();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHf() + ex);
			o(false);
		}
	}

	private void W()
	{
		if (IsVisible)
		{
			Window window = Window.GetWindow(this);
			if (window != null && window.IsVisible)
			{
				double num = o();
				float num2 = (float)Math.Clamp(num - vzF, 0.0, 0.1);
				vzF = num;
				if (vzf)
				{
					vzA += num2;
					if (vzA >= vzu[vzw].Q())
					{
						o(1);
					}
				}
				if (vzl == null)
				{
					vzl = new XE(vzB);
					o(vzl);
					vzU = Enumerable.Range(0, vzu.Length).Select(v__dup100157).ToArray();
					vzX.vf();
				}
				o(num);
				vzX.W(num2);
				window = Window.GetWindow(this);
				if ((window == null || window.WindowState != WindowState.Minimized) && (vzp || vzX.G() || vzl.V() || ((vzf || vzl.s()) && num - vzx >= 1.0 / 30.0)) && !(num - vzx < vzs * 3.0))
				{
					vzp = false;
					vzx = num;
					long timestamp = Stopwatch.GetTimestamp();
					v__dup100154(num);
					vzs = Stopwatch.GetElapsedTime(timestamp).TotalSeconds;
				}
				return;
			}
		}
		o(false);
	}

	private void o(double P_0)
	{
		SKPoint? sKPoint = vzI;
		int num;
		if (sKPoint.HasValue)
		{
			SKPoint valueOrDefault = sKPoint.GetValueOrDefault();
			if (vzl != null)
			{
				num = (SKRect.Inflate(vzl.o__dup101438(vzX, 760f), 6f, 6f).Contains(o(valueOrDefault)) ? 1 : 0);
				goto IL_0085;
			}
		}
		num = 0;
		goto IL_0085;
		IL_0085:
		bool flag = (byte)num != 0;
		if (flag && double.IsNaN(vza))
		{
			vza = P_0;
		}
		if (!flag)
		{
			vza = double.NaN;
		}
		double num2 = RH.o(vzM.vR()).o();
		vze = (flag && P_0 - vza >= num2) || (vze & flag);
		bool flag2 = P_0 < vzt;
		vzX.h(!flag2 && (vzD == Mode.Open || vze || ((vzX.o() == IslandMode.Expanded) & flag)));
	}

	private SKPoint o(SKPoint P_0)
	{
		return new SKPoint((P_0.X - vzh) / vzc, P_0.Y / vzc);
	}

	private void v__dup100154(double P_0)
	{
		DpiScale dpi = VisualTreeHelper.GetDpi(this);
		int num = (int)Math.Max(1.0, Math.Round(ActualWidth * dpi.DpiScaleX)) - 2;
		int num2 = (int)Math.Max(1.0, Math.Round(ActualHeight * dpi.DpiScaleY)) - 2;
		if (num < 8 || num2 < 8)
		{
			return;
		}
		if (vzC == null || vzC.PixelWidth != num || vzC.PixelHeight != num2)
		{
			vzC = new WriteableBitmap(num, num2, 96.0 * dpi.DpiScaleX, 96.0 * dpi.DpiScaleY, PixelFormats.Pbgra32, null);
			vzW.Source = vzC;
		}
		vzC.Lock();
		try
		{
			using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(num, num2, SKColorType.Bgra8888, SKAlphaType.Premul), vzC.BackBuffer, vzC.BackBufferStride);
			if (sKSurface != null)
			{
				o(sKSurface.Canvas, num, num2, P_0);
			}
			vzC.AddDirtyRect(new Int32Rect(0, 0, num, num2));
		}
		finally
		{
			vzC.Unlock();
		}
	}

	private void o(SKCanvas P_0, int P_1, int P_2, double P_3)
	{
		WI wI = vzM;
		float num = (float)Math.Clamp(wI.f(), 70, 150) / 100f;
		float num2 = wI.V();
		float num3 = (float)P_2 - 38f * (float)VisualTreeHelper.GetDpi(this).DpiScaleY;
		float num4 = vzB.O();
		float num5 = ((wI.t() == IslandShape.Notch) ? 0f : wI.q());
		float num6 = MathF.Min(MathF.Min((float)P_1 * 0.86f / 400f, num3 / (num4 + num5)), MathF.Min((float)P_1 * 0.94f / (400f * num2 * num), num3 / ((num4 * num2 + num5) * num)));
		vzc = num6 * num;
		o(P_0, P_1, P_2, num6);
		int num7 = Math.Max(0, wI.r());
		float num8 = Math.Clamp(wI.e() switch
		{
			IslandPosition.Left => ((float)num7 + 200f * Math.Max(1f, num2)) * num * num6, 
			IslandPosition.Right => (float)P_1 - ((float)num7 + 200f * Math.Max(1f, num2)) * num * num6, 
			_ => (float)P_1 / 2f, 
		}, 200f * num2 * vzc, Math.Max(200f * num2 * vzc, (float)P_1 - 200f * num2 * vzc));
		vzh = num8 - 380f * vzc;
		XE xE = vzl;
		xE.o__dup101435(Wf.R(wI.e()));
		if (xE.f() == IslandSide.Left)
		{
			vzh = (0f - xE.A()) * vzc;
		}
		else if (xE.f() == IslandSide.Right)
		{
			vzh = (float)P_1 - (760f - xE.A()) * vzc;
		}
		vzX.O(xE.f() != IslandSide.Top);
		xE.E__dup101750(num3 / vzc);
		xE.Q__dup101731(num3 * (float)wI.b() / 100f / vzc);
		SKPoint? sKPoint = vzI;
		SKPoint? sKPoint2;
		if (sKPoint.HasValue)
		{
			SKPoint valueOrDefault = sKPoint.GetValueOrDefault();
			if (vzX.o() == IslandMode.Expanded)
			{
				sKPoint2 = o(valueOrDefault);
				goto IL_03b3;
			}
		}
		sKPoint2 = null;
		goto IL_03b3;
		IL_03b3:
		xE.o__dup101480(sKPoint2);
		xE.o__dup101520(new Xl(true, vzd, vzO, vzH));
		v v2 = vzu[vzw];
		kj kj2 = new kj(true, vzf, v2.v__dup100164(), v2.R(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHA(), new Rm(TimeSpan.FromSeconds(vzA), TimeSpan.FromSeconds(v2.Q()), DateTimeOffset.Now, vzf), true, true, true, vzw + 1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		XF xF = default;
		xF.o(vzY);
		XF xF2 = xF;
		P_0.Save();
		P_0.Translate(vzh, 0f);
		xE.o__dup101442(P_0, vzc, 760f, vzX, kj2, vzU.ElementAtOrDefault(vzw), default, xF2, DateTimeOffset.Now, P_3);
		P_0.Restore();
	}

	private static void o(SKCanvas P_0, int P_1, int P_2, float P_3)
	{
		P_0.Clear(new SKColor(15, 18, 34));
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true
		};
		using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(P_1, P_2), new SKColor[2]
		{
			new SKColor(27, 36, 64),
			new SKColor(15, 18, 34)
		}, SKShaderTileMode.Clamp))
		{
			sKPaint.Shader = shader;
			P_0.DrawRect(0f, 0f, P_1, P_2, sKPaint);
		}
		using (SKShader shader2 = SKShader.CreateRadialGradient(new SKPoint((float)P_1 * 0.2f, (float)P_2 * 1.1f), (float)P_1 * 0.6f, new SKColor[2]
		{
			new SKColor(43, 74, 143),
			new SKColor(43, 74, 143, 0)
		}, SKShaderTileMode.Clamp))
		{
			sKPaint.Shader = shader2;
			P_0.DrawRect(0f, 0f, P_1, P_2, sKPaint);
		}
		using (SKShader shader3 = SKShader.CreateRadialGradient(new SKPoint((float)P_1 * 0.9f, 0f), (float)P_1 * 0.5f, new SKColor[2]
		{
			new SKColor(107, 43, 110),
			new SKColor(107, 43, 110, 0)
		}, SKShaderTileMode.Clamp))
		{
			sKPaint.Shader = shader3;
			P_0.DrawRect(0f, 0f, P_1, P_2, sKPaint);
		}
		sKPaint.Shader = null;
		float num = 40f * P_3;
		for (int num2 = 0; num2 < 2; num2++)
		{
			float num3 = (14f + (float)num2 * 70f) * P_3;
			float num4 = 44f * P_3;
			sKPaint.Color = ((num2 == 0) ? new SKColor(239, 237, 232, 48) : new SKColor(byte.MaxValue, 200, 74, 176));
			P_0.DrawRoundRect(SKRect.Create(num3 + 8f * P_3, num4, num, num * ((num2 == 0) ? 1f : 0.8f)), 6f * P_3, 6f * P_3, sKPaint);
			sKPaint.Color = new SKColor(239, 237, 232, 96);
			P_0.DrawRoundRect(SKRect.Create(num3, num4 + num + 6f * P_3, num + 16f * P_3, 5f * P_3), 2.5f * P_3, 2.5f * P_3, sKPaint);
		}
	}

	private void o(int P_0)
	{
		vzl?.W__dup101767(P_0);
		vzw = (vzw + P_0 + vzu.Length) % vzu.Length;
		vzA = 0.0;
		Q__dup100162();
	}

	private void o(Point P_0)
	{
		DpiScale dpi = VisualTreeHelper.GetDpi(this);
		vzI = new SKPoint((float)(P_0.X * dpi.DpiScaleX), (float)(P_0.Y * dpi.DpiScaleY));
		XE xE = vzl;
		if (xE != null && xE.K().o() == IslandHit.MusicVolume)
		{
			v__dup100156(vzI.Value);
		}
		Image image = vzW;
		XE xE2 = vzl;
		bool flag = xE2 != null;
		if (flag)
		{
			IslandHit islandHit = xE2.R__dup101705(o(vzI.Value).X, o(vzI.Value).Y).o();
			bool flag2 = (uint)islandHit <= 1u;
			flag = !flag2;
		}
		image.Cursor = (flag ? Cursors.Hand : Cursors.Arrow);
		Q__dup100162();
	}

	private void v__dup100155(Point P_0)
	{
		o(P_0);
		XE xE = vzl;
		if (xE == null)
		{
			return;
		}
		SKPoint? sKPoint = vzI;
		if (sKPoint.HasValue)
		{
			SKPoint valueOrDefault = sKPoint.GetValueOrDefault();
			SKPoint sKPoint2 = o(valueOrDefault);
			xE.o__dup101481(xE.R__dup101705(sKPoint2.X, sKPoint2.Y));
			if (xE.K().o() == IslandHit.MusicVolume)
			{
				v__dup100156(valueOrDefault);
			}
		}
	}

	private void R(Point P_0)
	{
		o(P_0);
		XE xE = vzl;
		if (xE == null)
		{
			return;
		}
		SKPoint? sKPoint = vzI;
		if (!sKPoint.HasValue)
		{
			return;
		}
		SKPoint valueOrDefault = sKPoint.GetValueOrDefault();
		SKPoint sKPoint2 = o(valueOrDefault);
		XW xW = xE.K();
		xE.o__dup101481(XW.vdm);
		XW xW2 = xE.R__dup101705(sKPoint2.X, sKPoint2.Y);
		if (xW2.o() != xW.o())
		{
			return;
		}
		switch (xW2.o())
		{
		case IslandHit.PlayPause:
			xE.o__dup101521(xW2.o());
			vzf = !vzf;
			break;
		case IslandHit.Next:
			xE.o__dup101521(xW2.o());
			o(1);
			break;
		case IslandHit.Previous:
			xE.o__dup101521(xW2.o());
			o(-1);
			break;
		case IslandHit.Progress:
		{
			double num = xE.W__dup101765(sKPoint2.X);
			if (num >= 0.0)
			{
				vzA = num * vzu[vzw].Q();
			}
			break;
		}
		case IslandHit.AlbumBackground:
			vzk(Qv.v(vzM.H()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QE() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QQ());
			break;
		case IslandHit.MusicMute:
			vzO = !vzO;
			vzH = o() + 0.9;
			break;
		}
		Q__dup100162();
	}

	private void v__dup100156(SKPoint P_0)
	{
		if (vzl != null)
		{
			float num = vzl.o__dup101427(IslandHit.MusicVolume, o(P_0).X, o(P_0).Y);
			if (!(num < 0f))
			{
				vzd = num;
				vzO = false;
				vzH = o() + 0.9;
			}
		}
	}

	private void o(object P_0, MouseWheelEventArgs P_1)
	{
		if (vzX.o() == IslandMode.Expanded)
		{
			vzd = Qv.o__dup511(vzO ? 0f : vzd, P_1.Delta);
			vzO = false;
			vzH = o() + 0.9;
			Q__dup100162();
			P_1.Handled = true;
		}
	}

	private static SKImage v__dup100157(int P_0)
	{
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(240, 240, SKColorType.Rgba8888, SKAlphaType.Premul));
		SKCanvas canvas = sKSurface.Canvas;
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true
		};
		switch (P_0)
		{
		case 0:
		{
			using (SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(0f, 240f), new SKColor[3]
			{
				new SKColor(byte.MaxValue, 106, 61),
				new SKColor(212, 36, 110),
				new SKColor(58, 15, 92)
			}, new float[3] { 0f, 0.55f, 1f }, SKShaderTileMode.Clamp))
			{
				sKPaint.Shader = shader;
				canvas.DrawRect(0f, 0f, 240f, 240f, sKPaint);
			}
			sKPaint.Shader = null;
			sKPaint.Color = new SKColor(byte.MaxValue, 209, 102);
			using (SKPath sKPath = new SKPath())
			{
				sKPath.AddArc(new SKRect(66f, 74f, 174f, 182f), 180f, 180f);
				sKPath.Close();
				canvas.DrawPath(sKPath, sKPaint);
			}
			sKPaint.Color = new SKColor(58, 15, 92);
			for (int num3 = 0; num3 < 6; num3++)
			{
				canvas.DrawRect(40f, 132 + num3 * 13, 160f, 5 + num3, sKPaint);
			}
			sKPaint.Color = new SKColor(27, 7, 48);
			canvas.DrawRect(0f, 196f, 240f, 44f, sKPaint);
			break;
		}
		case 1:
		{
			using (SKShader shader2 = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(240f, 240f), new SKColor[2]
			{
				new SKColor(11, 61, 145),
				new SKColor(0, 180, 216)
			}, SKShaderTileMode.Clamp))
			{
				sKPaint.Shader = shader2;
				canvas.DrawRect(0f, 0f, 240f, 240f, sKPaint);
			}
			sKPaint.Shader = null;
			sKPaint.Style = SKPaintStyle.Stroke;
			sKPaint.StrokeWidth = 6f;
			for (int num4 = 0; num4 < 7; num4++)
			{
				using SKPath sKPath2 = new SKPath();
				for (int num5 = 0; num5 <= 240; num5 += 8)
				{
					float num6 = (float)(60 + num4 * 26) + MathF.Sin((float)num5 / 22f + (float)num4) * 9f;
					if (num5 == 0)
					{
						sKPath2.MoveTo(num5, num6);
					}
					else
					{
						sKPath2.LineTo(num5, num6);
					}
				}
				sKPaint.Color = new SKColor(202, 240, 248, (byte)(255f * (0.25f + (float)num4 * 0.1f)));
				canvas.DrawPath(sKPath2, sKPaint);
			}
			sKPaint.Style = SKPaintStyle.Fill;
			sKPaint.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 208);
			canvas.DrawCircle(178f, 52f, 18f, sKPaint);
			break;
		}
		default:
		{
			canvas.Clear(new SKColor(18, 53, 36));
			(float, float, SKColor)[] array = new (float, float, SKColor)[5]
			{
				(70f, 80f, new SKColor(181, 228, 140)),
				(160f, 70f, new SKColor(byte.MaxValue, 230, 109)),
				(120f, 160f, new SKColor(82, 183, 136)),
				(190f, 175f, new SKColor(217, 237, 146)),
				(50f, 185f, new SKColor(118, 200, 147))
			};
			for (int num = 0; num < array.Length; num++)
			{
				(float, float, SKColor) tuple = array[num];
				float item = tuple.Item1;
				float item2 = tuple.Item2;
				SKColor item3 = tuple.Item3;
				sKPaint.Color = item3;
				for (int num2 = 0; num2 < 6; num2++)
				{
					canvas.Save();
					canvas.Translate(item + MathF.Cos(num2) * 18f, item2 + MathF.Sin(num2) * 18f);
					canvas.RotateRadians(num2);
					canvas.DrawOval(0f, 0f, 20f, 10f, sKPaint);
					canvas.Restore();
				}
				sKPaint.Color = new SKColor(18, 53, 36);
				canvas.DrawCircle(item, item2, 9f, sKPaint);
			}
			break;
		}
		}
		return sKSurface.Snapshot();
	}

	[CompilerGenerated]
	private void v__dup100158(bool P_0)
	{
		vzD = (P_0 ? Mode.Open : Mode.Resting);
		Q__dup100162();
	}

	[CompilerGenerated]
	private void o(object P_0, RoutedEventArgs P_1)
	{
		o(true);
	}

	[CompilerGenerated]
	private void v__dup100159(object P_0, RoutedEventArgs P_1)
	{
		o(false);
		E__dup100163();
	}

	[CompilerGenerated]
	private void o(object P_0, DependencyPropertyChangedEventArgs P_1)
	{
		Q__dup100162();
		o(IsVisible && IsLoaded);
	}

	[CompilerGenerated]
	private void o(object P_0, SizeChangedEventArgs P_1)
	{
		vzC = null;
		Q__dup100162();
		Clip = new RectangleGeometry(new Rect(P_1.NewSize), 14.0, 14.0);
	}

	[CompilerGenerated]
	private void o(object P_0, MouseEventArgs P_1)
	{
		o(P_1.GetPosition(vzW));
	}

	[CompilerGenerated]
	private void v__dup100160(object P_0, MouseEventArgs P_1)
	{
		vzI = null;
		Q__dup100162();
	}

	[CompilerGenerated]
	private void o(object P_0, MouseButtonEventArgs P_1)
	{
		v__dup100155(P_1.GetPosition(vzW));
		vzW.CaptureMouse();
		P_1.Handled = true;
	}

	[CompilerGenerated]
	private void v__dup100161(object P_0, MouseButtonEventArgs P_1)
	{
		vzW.ReleaseMouseCapture();
		R(P_1.GetPosition(vzW));
		P_1.Handled = true;
	}

	[CompilerGenerated]
	private void R(object P_0, MouseEventArgs P_1)
	{
		vzl?.o__dup101481(XW.vdm);
		Q__dup100162();
	}
}

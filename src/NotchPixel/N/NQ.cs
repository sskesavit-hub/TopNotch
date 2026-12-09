using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Q;
using SkiaSharp;
using W;
using X;
using Z;

namespace N;

internal sealed class NQ
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  byte[] QaP;

		[CompilerGenerated]
		private  int Qeo;

		[CompilerGenerated]
		private  int Qev;

		[CompilerGenerated]
		private  QH QeR;

		[CompilerGenerated]
		private  float QeQ;

		[CompilerGenerated]
		private  int QeE;

		[CompilerGenerated]
		private Type QcU
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(byte[] P_0, int P_1, int P_2, QH P_3, float P_4, int P_5)
		{
			QaP = P_0;
			Qeo = P_1;
			Qev = P_2;
			QeR = P_3;
			QeQ = P_4;
			QeE = P_5;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public byte[] v()
		{
			return QaP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100584(byte[] P_0)
		{
			QaP = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int R()
		{
			return Qeo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100585(int P_0)
		{
			Qeo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Q()
		{
			return Qev;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(int P_0)
		{
			Qev = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public QH E()
		{
			return QeR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100586(QH P_0)
		{
			QeR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float W()
		{
			return QeQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100587(float P_0)
		{
			QeQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int k()
		{
			return QeE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(int P_0)
		{
			QeE = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhD());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup100588(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup100588(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wY());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrh());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBJ());
			P_0.Append(W().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrI());
			P_0.Append(k().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(QcU) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(QaP)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Qeo)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Qev)) * -1521134295 + EqualityComparer<QH>.Default.GetHashCode(QeR)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(QeQ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QeE);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QcU == P_0.QcU && EqualityComparer<byte[]>.Default.Equals(QaP, P_0.QaP) && EqualityComparer<int>.Default.Equals(Qeo, P_0.Qeo) && EqualityComparer<int>.Default.Equals(Qev, P_0.Qev) && EqualityComparer<QH>.Default.Equals(QeR, P_0.QeR) && EqualityComparer<float>.Default.Equals(QeQ, P_0.QeQ))
				{
					return EqualityComparer<int>.Default.Equals(QeE, P_0.QeE);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o B()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			QaP = P_0.QaP;
			Qeo = P_0.Qeo;
			Qev = P_0.Qev;
			QeR = P_0.QeR;
			QeQ = P_0.QeQ;
			QeE = P_0.QeE;
		}

		[CompilerGenerated]
		public void o__dup100589(out byte[] P_0, out int P_1, out int P_2, out QH P_3, out float P_4, out int P_5)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W();
			P_5 = k();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public Window QeW;

		public NQ Qek;

		internal void o(object? _, EventArgs P_1)
		{
			Qek.vmJ = new WindowInteropHelper(QeW).Handle;
		}

		internal void o(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			Qek.o__dup100578();
		}

		internal void v__dup100613(object? _, EventArgs P_1)
		{
			Qek.R();
		}

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			Qek.R();
		}

		internal void R(object? _, EventArgs P_1)
		{
			Qek.vzo = true;
			Qek.vmr.Dispose();
		}
	}

	private const double vmc = 12.0;

	private const double vmh = 3.0;

	private const float vmI = 16f;

	private const float vmu = 0.25f;

	private const float vmS = 3.5f;

	private const float vmK = 0.5f;

	private static readonly ConditionalWeakTable<Window, NQ> vmV = new ConditionalWeakTable<Window, NQ>();

	private readonly Window vms;

	private readonly Border vmY;

	private readonly double vmL;

	private readonly Color vmy;

	private readonly Xr vmr;

	private readonly bool vmT;

	private WriteableBitmap? vmq;

	private ImageBrush? vmi;

	private SolidColorBrush? vmb;

	private QH vmj;

	private float vmn = 1f;

	private nint vmJ;

	private int vmm;

	private o? vmz;

	private byte[]? vmG;

	private volatile int vmP;

	private bool vzo;

	private NQ(Window P_0, Border P_1, double P_2, Color P_3, bool P_4)
	{
		vms = P_0;
		vmY = P_1;
		vmL = P_2;
		vmy = P_3;
		vmT = P_4;
		vmr = new Xr(0, 3.0, P_4 ? 3.5f : 16f, true, P_4 ? 0.5f : 0.25f);
	}

	public static void o__dup100577(Window P_0, Border P_1, double P_2, Color P_3, bool P_4, bool P_5 = false)
	{
		if (!P_4)
		{
			return;
		}
		try
		{
			NQ Qek = new NQ(P_0, P_1, P_2, P_3, P_5);
			vmV.AddOrUpdate(P_0, Qek);
			P_0.SourceInitialized += delegate
			{
				Qek.vmJ = new WindowInteropHelper(P_0).Handle;
			};
			P_0.IsVisibleChanged += delegate
			{
				Qek.o__dup100578();
			};
			P_0.LocationChanged += delegate
			{
				Qek.R();
			};
			P_0.SizeChanged += delegate
			{
				Qek.R();
			};
			P_0.Closed += delegate
			{
				Qek.vzo = true;
				Qek.vmr.Dispose();
			};
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHg() + ex.Message);
		}
	}

	private void o__dup100578()
	{
		if (vzo)
		{
			return;
		}
		try
		{
			if (vmJ == 0)
			{
				vmJ = new WindowInteropHelper(vms).Handle;
			}
			if (vmJ != 0)
			{
				if (!vms.IsVisible)
				{
					vmP++;
					vmj = default;
					R();
				}
				vmr.o__dup102078(vmJ, vms.IsVisible, 12.0, v__dup100583);
			}
		}
		catch (Exception ex)
		{
			o__dup100579(ex);
		}
	}

	private void o__dup100579(Exception P_0)
	{
		vzo = true;
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHa() + P_0.Message);
		try
		{
			vmr.Dispose();
			if (vmb == null)
			{
				vmb = o__dup100582(new SolidColorBrush(vmy));
			}
			vmY.Background = vmb;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHe() + ex.Message);
		}
	}

	private unsafe void v__dup100583()
	{
		if (vzo)
		{
			return;
		}
		Xc xc = vmr.QUU;
		if ((object)xc == null)
		{
			return;
		}
		SKImage sKImage = xc.v();
		SKImageInfo info = new SKImageInfo(sKImage.Width, sKImage.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
		byte[] array = Interlocked.Exchange(ref vmG, null);
		byte[] array2 = ((array != null && array.Length == info.BytesSize) ? array : new byte[info.BytesSize]);
		fixed (byte* pixels = array2)
		{
			using SKSurface sKSurface = SKSurface.Create(info, (nint)pixels, info.RowBytes);
			if (sKSurface == null)
			{
				return;
			}
			sKSurface.Canvas.DrawImage(sKImage, 0f, 0f);
			float num = o__dup100580(sKImage, xc);
			float num2 = (vmT ? Math.Clamp(0.36f + 0.34f * num, 0.36f, 0.7f) : Math.Clamp(0.58f + 0.32f * num, 0.58f, 0.9f));
			sKSurface.Canvas.DrawColor(new SKColor(vmy.R, vmy.G, vmy.B, (byte)(255f * num2)), SKBlendMode.SrcOver);
			sKSurface.Canvas.Flush();
		}
		float num3 = xc.E();
		QH qH = new QH(xc.R().X, xc.R().Y, (int)Math.Round((float)sKImage.Width / num3), (int)Math.Round((float)sKImage.Height / num3));
		o o2 = Interlocked.Exchange(ref vmz, new o(array2, info.Width, info.Height, qH, num3, vmP));
		if ((object)o2 != null)
		{
			Interlocked.CompareExchange(ref vmG, o2.v(), null);
		}
		if (Interlocked.Exchange(ref vmm, 1) == 1)
		{
			return;
		}
		vms.Dispatcher.BeginInvoke(DispatcherPriority.Render, (Action)(() =>
		{
			Interlocked.Exchange(ref vmm, 0);
			o o3 = Interlocked.Exchange(ref vmz, null);
			if ((object)o3 != null)
			{
				if (o3.k() == vmP)
				{
					o__dup100581(o3.v(), o3.R(), o3.Q(), o3.E(), o3.W());
				}
				Interlocked.CompareExchange(ref vmG, o3.v(), null);
			}
		}));
	}

	private float o__dup100580(SKImage P_0, Xc P_1)
	{
		if (vmJ == 0 || !ZV.o__dup100941(vmJ, out Zc zc))
		{
			return P_1.Q();
		}
		float num = P_1.E();
		int num2 = Math.Clamp((int)((float)(zc.vrd - P_1.R().X) * num), 0, P_0.Width - 1);
		int num3 = Math.Clamp((int)((float)(zc.vrO - P_1.R().Y) * num), 0, P_0.Height - 1);
		int num4 = Math.Clamp((int)((float)(zc.vrH - P_1.R().X) * num), num2 + 1, P_0.Width);
		int num5 = Math.Clamp((int)((float)(zc.vrU - P_1.R().Y) * num), num3 + 1, P_0.Height);
		using SKPixmap sKPixmap = P_0.PeekPixels();
		if (sKPixmap == null)
		{
			return P_1.Q();
		}
		double num6 = 0.0;
		int num7 = 0;
		int num8 = Math.Max(1, (num4 - num2) / 24);
		int num9 = Math.Max(1, (num5 - num3) / 16);
		for (int i = num3; i < num5; i += num9)
		{
			for (int j = num2; j < num4; j += num8)
			{
				SKColor pixelColor = sKPixmap.GetPixelColor(j, i);
				num6 += (0.0722 * (double)(int)pixelColor.Blue + 0.7152 * (double)(int)pixelColor.Green + 0.2126 * (double)(int)pixelColor.Red) / 255.0;
				num7++;
			}
		}
		return (num7 == 0) ? P_1.Q() : ((float)(num6 / (double)num7));
	}

	private void o__dup100581(byte[] P_0, int P_1, int P_2, QH P_3, float P_4)
	{
		if (vms.IsVisible)
		{
			if (vmq == null || vmq.PixelWidth != P_1 || vmq.PixelHeight != P_2)
			{
				vmq = new WriteableBitmap(P_1, P_2, 96.0, 96.0, PixelFormats.Pbgra32, null);
				vmi = new ImageBrush(vmq)
				{
					Stretch = Stretch.Fill,
					ViewboxUnits = BrushMappingMode.Absolute
				};
				RenderOptions.SetBitmapScalingMode(vmi, BitmapScalingMode.LowQuality);
			}
			vmq.WritePixels(new Int32Rect(0, 0, P_1, P_2), P_0, P_1 * 4, 0);
			vmj = P_3;
			vmn = P_4;
			R();
			if (Xr.vun)
			{
				vmr.o__dup102078(vmJ, false, 12.0, v__dup100583);
			}
		}
	}

	private void R()
	{
		if (vzo || vmJ == 0 || !ZV.o__dup100941(vmJ, out Zc zc))
		{
			return;
		}
		int num = (int)Math.Round(vmL * (double)ZV.E__dup100986(vmJ) / 96.0);
		QH qH = new QH(zc.vrd + num, zc.vrO + num, zc.vrH - zc.vrd - num * 2, zc.vrU - zc.vrO - num * 2);
		if (qH.R() <= 0 || qH.Q() <= 0)
		{
			return;
		}
		if (vmi == null || QU.Q(qH, vmj) < 0.5)
		{
			if (vmb == null)
			{
				vmb = o__dup100582(new SolidColorBrush(vmy));
			}
			if (vmY.Background != vmb)
			{
				vmY.Background = vmb;
			}
		}
		else
		{
			QH qH2 = QU.o__dup460(qH, vmj);
			float num2 = vmn;
			vmi.Viewbox = new Rect((float)qH2.o() * num2, (float)qH2.v() * num2, (float)qH2.R() * num2, (float)qH2.Q() * num2);
			if (vmY.Background != vmi)
			{
				vmY.Background = vmi;
			}
		}
	}

	private static SolidColorBrush o__dup100582(SolidColorBrush P_0)
	{
		P_0.Freeze();
		return P_0;
	}

	[CompilerGenerated]
	private void Q()
	{
		Interlocked.Exchange(ref vmm, 0);
		o o2 = Interlocked.Exchange(ref vmz, null);
		if ((object)o2 != null)
		{
			if (o2.k() == vmP)
			{
				o__dup100581(o2.v(), o2.R(), o2.Q(), o2.E(), o2.W());
			}
			Interlocked.CompareExchange(ref vmG, o2.v(), null);
		}
	}
}

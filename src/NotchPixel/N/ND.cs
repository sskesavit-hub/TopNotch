using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using R;
using SkiaSharp;
using W;
using X;
using Z;
using k;
using v;

namespace N;

internal sealed class ND : BS
{
	private new sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  int QwF;

		[CompilerGenerated]
		private  string[] Qwx;

		[CompilerGenerated]
		private  float Qwp;

		[CompilerGenerated]
		private  float Qwg;

		[CompilerGenerated]
		private  SKTypeface Qwa;

		[CompilerGenerated]
		private Type Qch
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(int P_0, string[] P_1, float P_2, float P_3, SKTypeface P_4)
		{
			QwF = P_0;
			Qwx = P_1;
			Qwp = P_2;
			Qwg = P_3;
			Qwa = P_4;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public int v()
		{
			return QwF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100140(int P_0)
		{
			QwF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string[] R()
		{
			return Qwx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100141(string[] P_0)
		{
			Qwx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float Q()
		{
			return Qwp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100142(float P_0)
		{
			Qwp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float E()
		{
			return Qwg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(float P_0)
		{
			Qwg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKTypeface W()
		{
			return Qwa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100143(SKTypeface P_0)
		{
			Qwa = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTR());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup100144(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup100144(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTQ());
			P_0.Append(v().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTE());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsU());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTW());
			P_0.Append(W());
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(Qch) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QwF)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(Qwx)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Qwp)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Qwg)) * -1521134295 + EqualityComparer<SKTypeface>.Default.GetHashCode(Qwa);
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
				if ((object)P_0 != null && Qch == P_0.Qch && EqualityComparer<int>.Default.Equals(QwF, P_0.QwF) && EqualityComparer<string[]>.Default.Equals(Qwx, P_0.Qwx) && EqualityComparer<float>.Default.Equals(Qwp, P_0.Qwp) && EqualityComparer<float>.Default.Equals(Qwg, P_0.Qwg))
				{
					return EqualityComparer<SKTypeface>.Default.Equals(Qwa, P_0.Qwa);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o k()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			QwF = P_0.QwF;
			Qwx = P_0.Qwx;
			Qwp = P_0.Qwp;
			Qwg = P_0.Qwg;
			Qwa = P_0.Qwa;
		}

		[CompilerGenerated]
		public void o__dup100145(out int P_0, out string[] P_1, out float P_2, out float P_3, out SKTypeface P_4)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W();
		}
	}

	private new  struct v(SKRect P_0, SKRect P_1, SKRect P_2, SKRect P_3, SKRect P_4, SKRect P_5, SKRect P_6, float P_7) : IEquatable<v>
	{
		[CompilerGenerated]
		private  SKRect Qwe = P_0;

		[CompilerGenerated]
		private  SKRect Qwt = P_1;

		[CompilerGenerated]
		private  SKRect Qww = P_2;

		[CompilerGenerated]
		private  SKRect Qwf = P_3;

		[CompilerGenerated]
		private  SKRect QwA = P_4;

		[CompilerGenerated]
		private  SKRect Qwd = P_5;

		[CompilerGenerated]
		private  SKRect QwO = P_6;

		[CompilerGenerated]
		private  float QwH = P_7;

		[SpecialName]
		[CompilerGenerated]
		public SKRect o()
		{
			return Qwe;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKRect P_0)
		{
			Qwe = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect v__dup100166()
		{
			return Qwt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup100167(SKRect P_0)
		{
			Qwt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect R()
		{
			return Qww;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(SKRect P_0)
		{
			Qww = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect Q()
		{
			return Qwf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(SKRect P_0)
		{
			Qwf = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect E()
		{
			return QwA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void E(SKRect P_0)
		{
			QwA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect W()
		{
			return Qwd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void W(SKRect P_0)
		{
			Qwd = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect k()
		{
			return QwO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void k(SKRect P_0)
		{
			QwO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float B()
		{
			return QwH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			QwH = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrm());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrz());
			P_0.Append(o().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrG());
			P_0.Append(v__dup100166().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTk());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrP());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hm());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTB());
			P_0.Append(W().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTX());
			P_0.Append(k().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBJ());
			P_0.Append(B().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v P_0, v P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v P_0, v P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((EqualityComparer<SKRect>.Default.GetHashCode(Qwe) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Qwt)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Qww)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Qwf)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(QwA)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Qwd)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(QwO)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(QwH);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is v)
			{
				return Equals((v)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(v P_0)
		{
			if (EqualityComparer<SKRect>.Default.Equals(Qwe, P_0.Qwe) && EqualityComparer<SKRect>.Default.Equals(Qwt, P_0.Qwt) && EqualityComparer<SKRect>.Default.Equals(Qww, P_0.Qww) && EqualityComparer<SKRect>.Default.Equals(Qwf, P_0.Qwf) && EqualityComparer<SKRect>.Default.Equals(QwA, P_0.QwA) && EqualityComparer<SKRect>.Default.Equals(Qwd, P_0.Qwd) && EqualityComparer<SKRect>.Default.Equals(QwO, P_0.QwO))
			{
				return EqualityComparer<float>.Default.Equals(QwH, P_0.QwH);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out SKRect P_0, out SKRect P_1, out SKRect P_2, out SKRect P_3, out SKRect P_4, out SKRect P_5, out SKRect P_6, out float P_7)
		{
			P_0 = o();
			P_1 = v__dup100166();
			P_2 = R();
			P_3 = Q();
			P_4 = E();
			P_5 = W();
			P_6 = k();
			P_7 = B();
		}
	}

	private enum Part
	{
		None,
		Header,
		Close,
		TurnOn,
		Line
	}

	[CompilerGenerated]
	private new sealed class Q
	{
		public ND QwU;

		public SKImage Qwc;

		internal void o()
		{
			QwU.RHz?.Dispose();
			QwU.RHz = Qwc;
			QwU.RHP = ((Qwc == null) ? Ry.Bm : v__dup100110(Qwc));
			QwU.C();
			if (QwU.F())
			{
				QwU.e();
			}
		}
	}

	private const int RHs = 33;

	private const double RHY = 4.0;

	private const double RHL = 0.25;

	private const double RHy = 1.0;

	private static readonly SKTypeface RHr = BG.o(SKFontStyleWeight.Bold) ?? SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), SKFontStyle.Bold) ?? SKTypeface.Default;

	private static readonly SKTypeface RHT = BG.o(SKFontStyleWeight.Normal) ?? SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr()) ?? SKTypeface.Default;

	private readonly Func<kq> RHq;

	private readonly Action RHi;

	private readonly Action<double> RHb;

	private readonly SKPaint RHj = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint RHn = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint RHJ = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke,
		StrokeCap = SKStrokeCap.Round
	};

	private readonly SKPaint RHm = new SKPaint
	{
		IsAntialias = true
	};

	private SKImage? RHz;

	private SKImage? RHG;

	private Ry RHP = Ry.Bm;

	private SKColor RUo = o__dup100091(Ry.Bm.o());

	private SKColor RUv = o__dup100091(Ry.Bm.v());

	private Timer? RUR;

	private int RUQ;

	private double RUE;

	private bool RUW;

	private kq? RUk;

	private static readonly Dictionary<int, SKTypeface> RUB = new Dictionary<int, SKTypeface>();

	private readonly Dictionary<(SKTypeface Face, float Size), SKFont> RUX = new Dictionary<(SKTypeface, float), SKFont>();

	private Xo RUZ = new Xo();

	private Ri? RUN;

	private float RUl;

	private List<o> RUC = new List<o>();

	private float RUM;

	private float RUD;

	private double RUF;

	private int RUx = -1;

	private Part RUp;

	private readonly Stopwatch RUg = Stopwatch.StartNew();

	private const float RUa = 76f;

	private const float RUe = 22f;

	private const float RUt = 31f;

	private const float RUw = 14f;

	private const float RUf = 23f;

	private const int RUA = 200;

	private int RUd = 33;

	private SKRect RUO;

	private float RUH;

	public ND(Func<kq> P_0, Action P_1, Action<double> P_2)
	{
		RHq = P_0;
		RHi = P_1;
		RHb = P_2;
	}

	[SpecialName]
	protected string o__dup100086()
	{
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhj();
	}

	protected override string QHc => o__dup100086();

	[SpecialName]
	protected override int v__dup101000()
	{
		return 380;
	}

	[SpecialName]
	protected override int R__dup101006()
	{
		return 540;
	}

	[SpecialName]
	protected override int Q__dup101010()
	{
		return 260;
	}

	[SpecialName]
	protected override int E__dup101013()
	{
		return 280;
	}

	[SpecialName]
	protected override float W__dup101015()
	{
		return 76f;
	}

	protected override Zc o__dup101018(Zc P_0, double P_1, Zc P_2)
	{
		double num = (double)v__dup101000() * P_1;
		double val = (double)R__dup101006() * P_1;
		double num2 = Math.Clamp((double)(P_0.vrd + P_0.vrH) / 2.0 - num / 2.0, (double)P_2.vrd + 8.0 * P_1, (double)P_2.vrH - num - 8.0 * P_1);
		double num3 = Math.Max((double)P_2.vrO + 8.0 * P_1, (double)P_0.vrU + 10.0 * P_1);
		val = Math.Min(val, Math.Max((double)E__dup101013() * P_1, (double)P_2.vrU - num3 - 16.0 * P_1));
		return NM.o(num2, num3, num, val);
	}

	public void o__dup100088(SKImage? P_0)
	{
		Nl.o__dup100519(() =>
		{
			RHz?.Dispose();
			RHz = P_0;
			RHP = ((P_0 == null) ? Ry.Bm : v__dup100110(P_0));
			C();
			if (F())
			{
				e();
			}
		});
	}

	protected override void B__dup101039()
	{
		RUM = float.NaN;
		RUF = 0.0;
		RUE = 0.0;
		RUd = 33;
		RUR?.Change(33, 33);
		if (RUR != null)
		{
			return;
		}
		RUR = new Timer(delegate
		{
			if (Interlocked.Exchange(ref RUQ, 1) == 0)
			{
				Nl.o__dup100519(N);
			}
		}, null, 33, 33);
	}

	private void o__dup101026(bool P_0)
	{
		int num = (P_0 ? 200 : 33);
		if (RUR == null || num == RUd)
		{
			return;
		}
		RUd = num;
		try
		{
			RUR.Change(num, num);
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void N()
	{
		Volatile.Write(ref RUQ, 0);
		if (!F())
		{
			RUR?.Dispose();
			RUR = null;
		}
		else if (!(RUg.Elapsed.TotalSeconds < RUE) || !(RUk == RHq()))
		{
			e();
		}
	}

	private SKFont o__dup100090(SKTypeface P_0, float P_1)
	{
		(SKTypeface, float) key = (P_0, MathF.Round(P_1, 2));
		if (!RUX.TryGetValue(key, out SKFont value))
		{
			if (RUX.Count > 32)
			{
				l();
			}
			value = (RUX[key] = new SKFont(P_0, key.Item2));
		}
		return value;
	}

	private void l()
	{
		foreach (SKFont value in RUX.Values)
		{
			value.Dispose();
		}
		RUX.Clear();
	}

	protected override void X__dup101040()
	{
		C();
		l();
		RUZ.Dispose();
		RUZ = new Xo();
		RUN = null;
	}

	protected override void Z__dup101041()
	{
		C();
		l();
		RUN = null;
		RUE = 0.0;
	}

	private new void C()
	{
		RHG?.Dispose();
		RHG = null;
	}

	private static Ry v__dup100110(SKImage P_0)
	{
		try
		{
			using SKBitmap sKBitmap = new SKBitmap(24, 24, SKColorType.Rgba8888, SKAlphaType.Premul);
			using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
			{
				sKCanvas.DrawImage(P_0, new SKRect(0f, 0f, 24f, 24f), new SKSamplingOptions(SKFilterMode.Linear));
			}
			Wp[] array = new Wp[576];
			for (int i = 0; i < 24; i++)
			{
				for (int j = 0; j < 24; j++)
				{
					SKColor pixel = sKBitmap.GetPixel(j, i);
					array[i * 24 + j] = new Wp(pixel.Red, pixel.Green, pixel.Blue);
				}
			}
			return Ry.o(array);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhn() + ex.Message);
			return Ry.Bm;
		}
	}

	private static SKColor o__dup100091(Wp P_0)
	{
		return new SKColor(P_0.o(), P_0.v(), P_0.R());
	}

	private SKImage? o__dup100092(int P_0, int P_1)
	{
		if (RHG != null || RHz == null || P_0 <= 0 || P_1 <= 0)
		{
			return RHG;
		}
		try
		{
			SKImageInfo info = new SKImageInfo(P_0, P_1, SKColorType.Rgba8888, SKAlphaType.Premul);
			using SKSurface sKSurface = SKSurface.Create(info);
			SKCanvas canvas = sKSurface.Canvas;
			canvas.Clear(RUo);
			float num = Math.Max((float)P_0 / (float)RHz.Width, (float)P_1 / (float)RHz.Height) * 1.25f;
			float num2 = (float)RHz.Width * num;
			float num3 = (float)RHz.Height * num;
			using SKPaint paint = new SKPaint
			{
				ImageFilter = SKImageFilter.CreateBlur((float)P_0 / 7f, (float)P_0 / 7f),
				IsAntialias = true
			};
			canvas.DrawImage(RHz, SKRect.Create(((float)P_0 - num2) / 2f, ((float)P_1 - num3) / 2f, num2, num3), new SKSamplingOptions(SKFilterMode.Linear), paint);
			using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, 0f), new SKPoint(0f, P_1), new SKColor[3]
			{
				RUo.WithAlpha(176),
				RUo.WithAlpha(216),
				RUo.WithAlpha(242)
			}, new float[3] { 0f, 0.55f, 1f }, SKShaderTileMode.Clamp);
			using SKPaint paint2 = new SKPaint
			{
				Shader = shader
			};
			canvas.DrawRect(info.Rect, paint2);
			RHG = sKSurface.Snapshot();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhJ() + ex.Message);
		}
		return RHG;
	}

	private new v M()
	{
		float num = (float)base.M();
		float num2 = base.C()?.v() ?? 0;
		float num3 = base.C()?.R() ?? 0;
		SKRect sKRect = new SKRect(0f, 0f, num2, 76f * num);
		SKRect sKRect2 = SKRect.Create(22f * num, 16f * num, 44f * num, 44f * num);
		float num4 = 26f * num;
		SKRect sKRect3 = SKRect.Create(num2 - 14f * num - num4, 14f * num, num4, num4);
		SKRect sKRect4 = new SKRect(22f * num, num3 - 22f * num, num2 - 22f * num, num3 - 19f * num);
		SKRect sKRect5 = new SKRect(22f * num, sKRect.Bottom, num2 - 22f * num, sKRect4.Top - 14f * num);
		SKRect sKRect6 = SKRect.Create(num2 / 2f - 80f * num, sKRect5.MidY + 46f * num, 160f * num, 34f * num);
		return new v(new SKRect(0f, 0f, num2, num3), sKRect, sKRect2, sKRect3, sKRect5, sKRect4, sKRect6, num);
	}

	private List<o> o__dup100093(Ri P_0, float P_1, float P_2)
	{
		if ((object)P_0 == RUN && Math.Abs(P_1 - RUl) < 0.5f)
		{
			return RUC;
		}
		List<o> list = new List<o>(P_0.v().Count);
		float num = 0f;
		for (int i = 0; i < P_0.v().Count; i++)
		{
			string text = ((P_0.v()[i].R().Length > 0) ? P_0.v()[i].R() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhm());
			SKTypeface sKTypeface = o__dup100094(text);
			using SKFont sKFont = new SKFont(sKTypeface, 23f * P_2);
			string[] array = o__dup100095(text, sKFont, P_1);
			float num2 = (float)array.Length * 31f * P_2;
			list.Add(new o(i, array, num, num2, sKTypeface));
			num += num2 + 14f * P_2;
		}
		RUC = list;
		RUN = P_0;
		RUl = P_1;
		return list;
	}

	private static SKTypeface o__dup100094(string P_0)
	{
		foreach (Rune item in P_0.EnumerateRunes())
		{
			if (item.Value < 592 || char.IsWhiteSpace((char)Math.Min(item.Value, 65535)))
			{
				continue;
			}
			lock (RUB)
			{
				if (!RUB.TryGetValue(item.Value, out SKTypeface value))
				{
					using SKFont sKFont = new SKFont(RHr);
					value = (sKFont.ContainsGlyph(item.Value) ? RHr : (SKFontManager.Default.MatchCharacter(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), SKFontStyle.Bold, null, item.Value) ?? RHr));
					if (RUB.Count < 512)
					{
						RUB[item.Value] = value;
					}
				}
				if (value != RHr)
				{
					return value;
				}
			}
		}
		return RHr;
	}

	private string[] o__dup100095(string P_0, SKFont P_1, float P_2)
	{
		string[] array = P_0.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 0)
		{
			return new string[1] { P_0 };
		}
		List<string> list = new List<string>();
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string text3 = ((text.Length == 0) ? text2 : (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + text2));
			if (text.Length > 0 && RUZ.o(text3, P_1) > P_2)
			{
				list.Add(text);
				text = text2;
			}
			else
			{
				text = text3;
			}
		}
		if (text.Length > 0)
		{
			list.Add(text);
		}
		return list.ToArray();
	}

	protected override void o__dup101017(SKCanvas P_0)
	{
		v v2 = M();
		float num = v2.B();
		kq kq2 = (RUk = RHq());
		double totalSeconds = RUg.Elapsed.TotalSeconds;
		P_0.Clear(SKColors.Transparent);
		SKColor sKColor = o__dup100091(RHP.o());
		SKColor sKColor2 = o__dup100091(RHP.v());
		RUo = o__dup100101(RUo, sKColor, 0.12f);
		RUv = o__dup100101(RUv, sKColor2, 0.12f);
		RUW = !o__dup100102(RUo, sKColor) || !o__dup100102(RUv, sKColor2);
		RUE = totalSeconds + (kq2.v().R() ? 0.25 : 1.0);
		float num2 = 22f * num;
		using SKRoundRect rect = new SKRoundRect(v2.o(), num2);
		P_0.Save();
		P_0.ClipRoundRect(rect, SKClipOperation.Intersect, antialias: true);
		RHj.Color = RUo;
		P_0.DrawRect(v2.o(), RHj);
		SKImage sKImage = o__dup100092((int)v2.o().Width, (int)v2.o().Height);
		if (sKImage != null)
		{
			P_0.DrawImage(sKImage, 0f, 0f, RHm);
		}
		o__dup100097(P_0, v2, kq2);
		kj kj2 = kq2.v();
		if (!kq2.Q())
		{
			o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhz()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhG()), true);
		}
		else if (!kj2.v())
		{
			o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhP()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIo()), false);
		}
		else if (!kq2.E())
		{
			o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIv()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIR()), false);
		}
		else if (!kj2.k().W())
		{
			o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIQ()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIE()), false);
		}
		else if (kq2.R().E())
		{
			o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIW()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIk()), false);
		}
		else if (kq2.R().Q() || kq2.R().v().Length == 0)
		{
			o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIB()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), false);
		}
		else
		{
			Ri ri = kq2.R().QcZ;
			if ((object)ri == null || !ri.R())
			{
				o__dup100098(P_0, v2, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIX()), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIZ()), false);
			}
			else
			{
				o__dup100099(P_0, v2, ri, kj2, totalSeconds);
			}
		}
		o__dup100100(P_0, v2, kj2);
		P_0.Restore();
		if (RUW || totalSeconds < RUF)
		{
			RUE = 0.0;
		}
		o__dup101026(RUE > 0.0 && !kq2.v().R());
		RHJ.StrokeWidth = 1f * num;
		RHJ.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 31);
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(v2.o(), -0.5f, -0.5f), num2 - 0.5f), RHJ);
	}

	private void o__dup100097(SKCanvas P_0, v P_1, kq P_2)
	{
		float num = P_1.B();
		kj kj2 = P_2.v();
		if (RHz != null)
		{
			P_0.Save();
			P_0.ClipRoundRect(new SKRoundRect(P_1.R(), 10f * num), SKClipOperation.Intersect, antialias: true);
			P_0.DrawImage(RHz, P_1.R(), new SKSamplingOptions(SKFilterMode.Linear), RHm);
			P_0.Restore();
		}
		else
		{
			RHj.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 26);
			P_0.DrawRoundRect(new SKRoundRect(P_1.R(), 10f * num), RHj);
		}
		float num2 = P_1.R().Right + 12f * num;
		float num3 = P_1.Q().Left - 10f * num;
		SKFont sKFont = o__dup100090(o__dup100094(kj2.Q()), 15f * num);
		SKFont sKFont2 = o__dup100090(RHT, 13f * num);
		RHn.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 242);
		RUZ.o(P_0, v__dup100111(kj2.v() ? kj2.Q() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtd()), sKFont, num3 - num2), num2, P_1.R().MidY - 3f * num, SKTextAlign.Left, sKFont, RHn);
		RHn.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 153);
		RUZ.o(P_0, v__dup100111(kj2.E(), sKFont2, num3 - num2), num2, P_1.R().MidY + 15f * num, SKTextAlign.Left, sKFont2, RHn);
		if (RUp == Part.Close)
		{
			RHj.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 38);
			P_0.DrawCircle(P_1.Q().MidX, P_1.Q().MidY, P_1.Q().Width / 2f, RHj);
		}
		RHJ.StrokeWidth = 1.6f * num;
		RHJ.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 204);
		float num4 = 4.5f * num;
		P_0.DrawLine(P_1.Q().MidX - num4, P_1.Q().MidY - num4, P_1.Q().MidX + num4, P_1.Q().MidY + num4, RHJ);
		P_0.DrawLine(P_1.Q().MidX + num4, P_1.Q().MidY - num4, P_1.Q().MidX - num4, P_1.Q().MidY + num4, RHJ);
	}

	private void o__dup100098(SKCanvas P_0, v P_1, string P_2, string P_3, bool P_4)
	{
		float num = P_1.B();
		using SKFont sKFont = new SKFont(RHr, 17f * num);
		using SKFont sKFont2 = new SKFont(RHT, 13f * num);
		RHn.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 230);
		RUZ.o(P_0, P_2, P_1.E().MidX, P_1.E().MidY - 10f * num, SKTextAlign.Center, sKFont, RHn);
		if (P_3.Length > 0)
		{
			RHn.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 153);
			float num2 = P_1.E().MidY + 14f * num;
			string[] array = o__dup100095(P_3, sKFont2, P_1.E().Width - 20f * num);
			foreach (string text in array)
			{
				RUZ.o(P_0, text, P_1.E().MidX, num2, SKTextAlign.Center, sKFont2, RHn);
				num2 += 18f * num;
			}
		}
		if (!P_4)
		{
			return;
		}
		SKRect sKRect = P_1.k();
		sKRect.Offset(0f, (float)Math.Max(0, o__dup100095(P_3, sKFont2, P_1.E().Width - 20f * num).Length - 2) * 18f * num);
		RHj.Color = ((RUp == Part.TurnOn) ? RUv : RUv.WithAlpha(224));
		P_0.DrawRoundRect(new SKRoundRect(sKRect, sKRect.Height / 2f), RHj);
		RHn.Color = ((o__dup100103(RUv) > 0.6f) ? new SKColor(16, 16, 18) : SKColors.White);
		using SKFont sKFont3 = new SKFont(RHr, 13f * num);
		RUZ.o(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIN()), sKRect.MidX, sKRect.MidY + 4.5f * num, SKTextAlign.Center, sKFont3, RHn);
		RUO = sKRect;
	}

	private void o__dup100099(SKCanvas P_0, v P_1, Ri P_2, kj P_3, double P_4)
	{
		float num = P_1.B();
		List<o> list = o__dup100093(P_2, P_1.E().Width, num);
		if (list.Count == 0)
		{
			return;
		}
		TimeSpan timeSpan = P_3.k().v(DateTimeOffset.Now);
		int num2 = Math.Max(0, P_2.o(timeSpan));
		int num3 = P_2.o(timeSpan) + 1;
		double num4 = P_3.k().E();
		if (P_3.R() && num4 > 0.0 && num3 < P_2.v().Count)
		{
			RUE = Math.Min(RUE, P_4 + Math.Max(0.0, (P_2.v()[num3].v() - timeSpan).TotalSeconds / num4));
		}
		float num5 = P_1.E().Top + P_1.E().Height * 0.4f;
		float num6 = list[num2].Q() + list[num2].E() / 2f;
		if (float.IsNaN(RUM))
		{
			RUM = num6;
		}
		if (P_4 < RUF)
		{
			num6 = RUD;
		}
		RUM += (num6 - RUM) * 0.16f;
		if (Math.Abs(num6 - RUM) > 0.5f)
		{
			RUW = true;
		}
		P_0.Save();
		P_0.ClipRect(P_1.E());
		foreach (o item in list)
		{
			float num7 = num5 + item.Q() - RUM;
			if (num7 + item.E() < P_1.E().Top - 40f * num || num7 > P_1.E().Bottom + 40f * num)
			{
				continue;
			}
			int num8 = Math.Abs(item.v() - num2);
			bool flag = item.v() == num2;
			float num9 = Math.Clamp(Math.Min(num7 + item.E() - P_1.E().Top, P_1.E().Bottom - num7) / (60f * num), 0f, 1f);
			float num10 = (flag ? 1f : MathF.Max(0.16f, 0.5f - (float)num8 * 0.1f));
			if (item.v() == RUx && !flag)
			{
				num10 = MathF.Min(1f, num10 + 0.25f);
			}
			num10 *= num9;
			if (num10 <= 0.01f)
			{
				continue;
			}
			SKFont sKFont = o__dup100090(item.W(), 23f * num * (flag ? 1f : 0.92f));
			RHn.Color = (flag ? o__dup100101(SKColors.White, RUv, 0.25f) : SKColors.White).WithAlpha((byte)(255f * num10));
			float num11 = num7 + 31f * num * 0.72f;
			string[] array = item.R();
			foreach (string text in array)
			{
				if (vh.o(text))
				{
					RUZ.o(P_0, text, P_1.E().Right, num11, SKTextAlign.Right, sKFont, RHn);
				}
				else
				{
					RUZ.o(P_0, text, P_1.E().Left, num11, SKTextAlign.Left, sKFont, RHn);
				}
				num11 += 31f * num;
			}
		}
		P_0.Restore();
		RUH = num5;
	}

	private void o__dup100100(SKCanvas P_0, v P_1, kj P_2)
	{
		if (P_2.v() && P_2.k().W())
		{
			float num = (float)P_2.k().R(DateTimeOffset.Now);
			RHj.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 38);
			P_0.DrawRoundRect(new SKRoundRect(P_1.W(), P_1.W().Height / 2f), RHj);
			SKRect rect = new SKRect(P_1.W().Left, P_1.W().Top, P_1.W().Left + P_1.W().Width * num, P_1.W().Bottom);
			RHj.Color = RUv;
			P_0.DrawRoundRect(new SKRoundRect(rect, P_1.W().Height / 2f), RHj);
		}
	}

	private static SKColor o__dup100101(SKColor P_0, SKColor P_1, float P_2)
	{
		return new SKColor((byte)((float)(int)P_0.Red + (float)(P_1.Red - P_0.Red) * P_2), (byte)((float)(int)P_0.Green + (float)(P_1.Green - P_0.Green) * P_2), (byte)((float)(int)P_0.Blue + (float)(P_1.Blue - P_0.Blue) * P_2), (byte)((float)(int)P_0.Alpha + (float)(P_1.Alpha - P_0.Alpha) * P_2));
	}

	private static bool o__dup100102(SKColor P_0, SKColor P_1)
	{
		if (Math.Abs(P_0.Red - P_1.Red) <= 8 && Math.Abs(P_0.Green - P_1.Green) <= 8 && Math.Abs(P_0.Blue - P_1.Blue) <= 8)
		{
			return Math.Abs(P_0.Alpha - P_1.Alpha) <= 8;
		}
		return false;
	}

	private static float o__dup100103(SKColor P_0)
	{
		return (float)(int)Math.Max(P_0.Red, Math.Max(P_0.Green, P_0.Blue)) / 255f;
	}

	private string v__dup100111(string P_0, SKFont P_1, float P_2)
	{
		if (RUZ.o(P_0, P_1) <= P_2)
		{
			return P_0;
		}
		int num = 0;
		int num2 = P_0.Length;
		while (num < num2)
		{
			int num3 = (num + num2 + 1) / 2;
			if (RUZ.o(P_0.Substring(0, num3) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E(), P_1) <= P_2)
			{
				num = num3;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return P_0.Substring(0, num) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E();
	}

	private Part o__dup100104(ZU P_0, out int P_1)
	{
		P_1 = -1;
		v v2 = M();
		SKPoint pt = new SKPoint(P_0.vrf, P_0.vrA);
		if (v2.Q().Contains(pt))
		{
			return Part.Close;
		}
		kq kq2 = RHq();
		if (!kq2.Q() && RUO.Contains(pt))
		{
			return Part.TurnOn;
		}
		if (v2.v__dup100166().Contains(pt))
		{
			return Part.Header;
		}
		if (kq2.Q())
		{
			Ri ri = kq2.R().QcZ;
			if ((object)ri != null && ri.R() && v2.E().Contains(pt))
			{
				foreach (o item in RUC)
				{
					float num = RUH + item.Q() - RUM;
					if (pt.Y >= num && pt.Y <= num + item.E())
					{
						P_1 = item.v();
						return Part.Line;
					}
				}
			}
		}
		return Part.None;
	}

	protected override bool o__dup101019(ZU? P_0)
	{
		Part part = Part.None;
		int num = -1;
		if (P_0.HasValue)
		{
			ZU valueOrDefault = P_0.GetValueOrDefault();
			part = o__dup100104(valueOrDefault, out num);
		}
		if (part == RUp && num == RUx)
		{
			return false;
		}
		RUp = part;
		RUx = num;
		return true;
	}

	protected override bool o__dup101020(ZU P_0)
	{
		int num;
		switch (o__dup100104(P_0, out num))
		{
		case Part.Close:
			x();
			return true;
		case Part.TurnOn:
			RHi();
			return true;
		case Part.Line:
		{
			kq kq2 = RHq();
			Ri ri = kq2.R().QcZ;
			if ((object)ri != null && kq2.v().B() && kq2.v().k().W() && num < ri.v().Count)
			{
				RHb(ri.v()[num].v().TotalSeconds / kq2.v().k().v()
					.TotalSeconds);
				RUF = 0.0;
			}
			return true;
		}
		default:
			return false;
		}
	}

	protected override nint v__dup101001(ZU P_0)
	{
		Part part = o__dup100104(P_0, out var num);
		bool flag = (uint)(part - 2) <= 1u;
		if (!flag && (o__dup100104(P_0, out num) != Part.Line || !RHq().v().B()))
		{
			return 0;
		}
		return ZV.o__dup100911((nint)0, (nint)32649);
	}

	protected override void o__dup101021(ZU P_0, int P_1)
	{
		if (RUC.Count != 0)
		{
			float num = (float)base.M();
			float num2 = ((RUg.Elapsed.TotalSeconds < RUF) ? RUD : RUM);
			List<o> rUC = RUC;
			o o2 = rUC[rUC.Count - 1];
			RUD = Math.Clamp(num2 - (float)Math.Sign(P_1) * 31f * num * 3f, 0f, o2.Q() + o2.E());
			RUF = RUg.Elapsed.TotalSeconds + 4.0;
			e();
		}
	}

	[CompilerGenerated]
	private void o__dup101037(object? P_0)
	{
		if (Interlocked.Exchange(ref RUQ, 1) == 0)
		{
			Nl.o__dup100519(N);
		}
	}
}

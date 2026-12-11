using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NotchPixel.Core.Integrations;
using NotchPixel.Services;
using Q;
using SkiaSharp;
using W;
using X;
using Z;
using k;

namespace N;

internal sealed class NM : BS
{
	private enum Part
	{
		None,
		Header,
		Close,
		Latest,
		Messages
	}

	private new  struct v(List<ke> P_0, int P_1) : IEquatable<v>
	{
		[CompilerGenerated]
		private  List<ke> QwE = P_0;

		[CompilerGenerated]
		private  int QwW = P_1;

		[SpecialName]
		[CompilerGenerated]
		public List<ke> o()
		{
			return QwE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(List<ke> P_0)
		{
			QwE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int v__dup100533()
		{
			return QwW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int P_0)
		{
			QwW = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrn());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrJ());
			P_0.Append(o());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hG());
			P_0.Append(v__dup100533().ToString());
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
			return EqualityComparer<List<ke>>.Default.GetHashCode(QwE) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QwW);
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
			if (EqualityComparer<List<ke>>.Default.Equals(QwE, P_0.QwE))
			{
				return EqualityComparer<int>.Default.Equals(QwW, P_0.QwW);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out List<ke> P_0, out int P_1)
		{
			P_0 = o();
			P_1 = v__dup100533();
		}
	}

	private new  struct R(SKRect P_0, SKRect P_1, SKRect P_2, SKRect P_3, SKRect P_4, float P_5) : IEquatable<R>
	{
		[CompilerGenerated]
		private  SKRect Qwk = P_0;

		[CompilerGenerated]
		private  SKRect QwB = P_1;

		[CompilerGenerated]
		private  SKRect QwX = P_2;

		[CompilerGenerated]
		private  SKRect QwZ = P_3;

		[CompilerGenerated]
		private  SKRect QwN = P_4;

		[CompilerGenerated]
		private  float Qwl = P_5;

		[SpecialName]
		[CompilerGenerated]
		public SKRect o()
		{
			return Qwk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKRect P_0)
		{
			Qwk = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect v()
		{
			return QwB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(SKRect P_0)
		{
			QwB = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect R__dup100561()
		{
			return QwX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R__dup100562(SKRect P_0)
		{
			QwX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect Q()
		{
			return QwZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(SKRect P_0)
		{
			QwZ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect E()
		{
			return QwN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void E(SKRect P_0)
		{
			QwN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float W()
		{
			return Qwl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			Qwl = P_0;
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
			P_0.Append(v().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrP());
			P_0.Append(R__dup100561().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTo());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTv());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBJ());
			P_0.Append(W().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(R P_0, R P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(R P_0, R P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<SKRect>.Default.GetHashCode(Qwk) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(QwB)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(QwX)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(QwZ)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(QwN)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Qwl);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is R)
			{
				return Equals((R)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(R P_0)
		{
			if (EqualityComparer<SKRect>.Default.Equals(Qwk, P_0.Qwk) && EqualityComparer<SKRect>.Default.Equals(QwB, P_0.QwB) && EqualityComparer<SKRect>.Default.Equals(QwX, P_0.QwX) && EqualityComparer<SKRect>.Default.Equals(QwZ, P_0.QwZ) && EqualityComparer<SKRect>.Default.Equals(QwN, P_0.QwN))
			{
				return EqualityComparer<float>.Default.Equals(Qwl, P_0.Qwl);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out SKRect P_0, out SKRect P_1, out SKRect P_2, out SKRect P_3, out SKRect P_4, out float P_5)
		{
			P_0 = o();
			P_1 = v();
			P_2 = R__dup100561();
			P_3 = Q();
			P_4 = E();
			P_5 = W();
		}
	}

	[CompilerGenerated]
	private new sealed class Q
	{
		public kx QwC;

		public NM QwM;

		internal void o()
		{
			if (!(QwC == QwM.RwQ))
			{
				QwM.RwQ = QwC;
				QwM.C();
				QwM.e();
			}
		}
	}

	private readonly Func<kF> RwR;

	private kx RwQ = kx.Gy;

	private Part RwE;

	private const float RwW = 36f;

	private const float Rwk = 12f;

	private const float RwB = 7f;

	private static readonly SKTypeface RwX = SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), SKFontStyle.Bold) ?? SKTypeface.Default;

	private Xo RwZ = new Xo();

	private static readonly SKColor RwN = new SKColor(145, 70, byte.MaxValue);

	private static readonly SKColor Rwl = new SKColor(byte.MaxValue, 0, 51);

	private static readonly SKColor[] RwC = new SKColor[8]
	{
		new SKColor(byte.MaxValue, 122, 122),
		new SKColor(byte.MaxValue, 176, 92),
		new SKColor(245, 215, 110),
		new SKColor(139, 224, 139),
		new SKColor(92, 214, 201),
		new SKColor(111, 183, byte.MaxValue),
		new SKColor(169, 155, byte.MaxValue),
		new SKColor(240, 139, 217)
	};

	private static readonly SKPath RwM = o(SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcb()));

	private static readonly SKPath RwD = SKPath.ParseSvgPathData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcj());

	private readonly SKPaint RwF = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint Rwx = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint Rwp = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke,
		StrokeJoin = SKStrokeJoin.Round
	};

	private readonly SKPaint Rwg = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke,
		StrokeCap = SKStrokeCap.Round
	};

	private kt? Rwa;

	private float Rwe;

	private readonly Dictionary<QC, v> Rwt = new Dictionary<QC, v>(ReferenceEqualityComparer.Instance);

	private float Rww;

	private float Rwf;

	private float RwA;

	private QC? Rwd;

	private static readonly SKPaint RwO = new SKPaint
	{
		IsAntialias = true
	};

	public NM(Func<kF> P_0)
	{
		RwR = P_0;
	}

	[SpecialName]
	protected string o()
	{
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcy();
	}

	protected override string QHc => o();

	[SpecialName]
	protected override int v__dup101000()
	{
		return 340;
	}

	[SpecialName]
	protected override int R__dup101006()
	{
		return 460;
	}

	[SpecialName]
	protected override int Q__dup101010()
	{
		return 220;
	}

	[SpecialName]
	protected override int E__dup101013()
	{
		return 160;
	}

	[SpecialName]
	protected override float W__dup101015()
	{
		return 36f;
	}

	public void o(kx P_0)
	{
		Nl.o__dup100519(() =>
		{
			if (!(P_0 == RwQ))
			{
				RwQ = P_0;
				C();
				e();
			}
		});
	}

	protected override void B__dup101039()
	{
		Rwf = 0f;
	}

	protected override void X__dup101040()
	{
		Rwa?.Dispose();
		Rwa = null;
		RwZ.Dispose();
		RwZ = new Xo();
		C();
		RwE = Part.None;
	}

	protected override void Z__dup101041()
	{
		C();
	}

	protected override Zc o__dup101018(Zc P_0, double P_1, Zc P_2)
	{
		double num = (double)v__dup101000() * P_1;
		double val = (double)R__dup101006() * P_1;
		double num2 = (double)P_2.vrH - num - 16.0 * P_1;
		double num3 = Math.Max((double)P_2.vrO + 16.0 * P_1, (double)P_0.vrU + 8.0 * P_1);
		val = Math.Min(val, Math.Max((double)E__dup101013() * P_1, (double)P_2.vrU - num3 - 16.0 * P_1));
		return o(num2, num3, num, val);
	}

	internal static Zc o(double P_0, double P_1, double P_2, double P_3)
	{
		int num = (int)Math.Round(P_0);
		int num2 = (int)Math.Round(P_1);
		return new Zc
		{
			vrd = num,
			vrO = num2,
			vrH = num + (int)Math.Round(P_2),
			vrU = num2 + (int)Math.Round(P_3)
		};
	}

	protected override bool o__dup101019(ZU? P_0)
	{
		int num;
		if (P_0.HasValue)
		{
			ZU valueOrDefault = P_0.GetValueOrDefault();
			num = (int)R__dup100531(valueOrDefault);
		}
		else
		{
			num = 0;
		}
		Part part = (Part)num;
		if (part == RwE)
		{
			return false;
		}
		RwE = part;
		return true;
	}

	protected override bool o__dup101020(ZU P_0)
	{
		switch (R__dup100531(P_0))
		{
		case Part.Close:
			x();
			return true;
		case Part.Latest:
			Rwf = 0f;
			e();
			return true;
		default:
			return false;
		}
	}

	protected override nint v__dup101001(ZU P_0)
	{
		Part part = R__dup100531(P_0);
		if ((uint)(part - 2) > 1u)
		{
			return 0;
		}
		return ZV.o__dup100911((nint)0, (nint)32649);
	}

	protected override void o__dup101021(ZU P_0, int P_1)
	{
		float num = (Rwa?.v() ?? 18f) * 3f;
		Rwf = Math.Clamp(Rwf + ((P_1 > 0) ? num : (0f - num)), 0f, RwA);
		e();
	}

	private Part R__dup100531(ZU P_0)
	{
		R r = l();
		SKPoint pt = new SKPoint(P_0.vrf, P_0.vrA);
		if (r.R__dup100561().Contains(pt))
		{
			return Part.Close;
		}
		if (Rwf > 0f && r.E().Contains(pt))
		{
			return Part.Latest;
		}
		if (r.v().Contains(pt))
		{
			return Part.Header;
		}
		return Part.Messages;
	}

	[SpecialName]
	private static SKTypeface N()
	{
		return BG.v(SKFontStyleWeight.SemiBold) ?? RwX;
	}

	private static SKPath o(SKPath P_0)
	{
		P_0.FillType = SKPathFillType.EvenOdd;
		return P_0;
	}

	private R l()
	{
		float num = (float)M();
		float num2 = base.C()?.v() ?? 0;
		float num3 = base.C()?.R() ?? 0;
		SKRect sKRect = new SKRect(0f, 0f, num2, 36f * num);
		float num4 = 24f * num;
		SKRect sKRect2 = SKRect.Create(num2 - 10f * num - num4, (sKRect.Height - num4) / 2f, num4, num4);
		SKRect sKRect3 = new SKRect(12f * num, sKRect.Bottom, num2 - 12f * num, num3 - 10f * num);
		SKRect sKRect4 = SKRect.Create(num2 / 2f - 70f * num, sKRect3.Bottom - 34f * num, 140f * num, 26f * num);
		return new R(new SKRect(0f, 0f, num2, num3), sKRect, sKRect2, sKRect3, sKRect4, num);
	}

	private new void C()
	{
		Rwt.Clear();
		Rww = 0f;
	}

	private kt o(float P_0)
	{
		float num = RwQ.E() * P_0;
		if (Rwa != null && Math.Abs(Rwe - num) < 0.01f)
		{
			return Rwa;
		}
		Rwa?.Dispose();
		Rwa = new kt(num);
		Rwe = num;
		C();
		return Rwa;
	}

	protected override void o__dup101017(SKCanvas P_0)
	{
		R r = l();
		kt kt2 = o(r.W());
		kF kF2 = RwR();
		P_0.Clear(SKColors.Transparent);
		float radius = RwQ.k() * r.W();
		RwF.Color = RwQ.v().WithAlpha(RwQ.R());
		P_0.DrawRoundRect(new SKRoundRect(r.o(), radius), RwF);
		if (D() && RwQ.B())
		{
			Rwg.StrokeWidth = 1f * r.W();
			Rwg.Color = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 64);
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(r.o(), -0.5f, -0.5f), radius), Rwg);
		}
		float num = ((!RwQ.B() || D()) ? 1f : 0f);
		if (num > 0f)
		{
			o(P_0, r, kF2, kt2, num);
		}
		P_0.Save();
		P_0.ClipRect(r.Q());
		o(P_0, r, kF2, kt2);
		P_0.Restore();
		if (Rwf > 0f)
		{
			o(P_0, r, kt2);
		}
	}

	private void o(SKCanvas P_0, R P_1, kF P_2, kt P_3, float P_4)
	{
		float num = P_1.W();
		byte alpha = (byte)(255f * P_4);
		float num2 = 12f * num;
		float midY = P_1.v().MidY;
		Rwx.Color = RwQ.Q().WithAlpha(alpha);
		using (SKFont sKFont = new SKFont(N(), 13f * num))
		{
			RwZ.o(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcr()), num2, midY + 4.5f * num, SKTextAlign.Left, sKFont, Rwx);
			num2 += RwZ.o(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcr()), sKFont) + 12f * num;
		}
		kp[] array = new kp[2]
		{
			P_2.v(),
			P_2.R()
		};
		for (int i = 0; i < array.Length; i++)
		{
			kp kp2 = array[i];
			if (kp2.R() != ChatStatus.Off)
			{
				SKRect sKRect = SKRect.Create(num2, midY - 7f * num, 14f * num, 14f * num);
				o(P_0, kp2.o(), sKRect, P_4);
				SKPaint rwF = RwF;
				SKColor sKColor;
				switch (kp2.R())
				{
				case ChatStatus.Live:
					sKColor = new SKColor(52, 199, 89);
					break;
				case ChatStatus.Connecting:
				case ChatStatus.NotLive:
					sKColor = new SKColor(byte.MaxValue, 176, 32);
					break;
				default:
					sKColor = new SKColor(byte.MaxValue, 69, 58);
					break;
				}
				rwF.Color = sKColor.WithAlpha(alpha);
				P_0.DrawCircle(sKRect.Right + 1f * num, sKRect.Bottom - 1f * num, 3f * num, RwF);
				num2 = sKRect.Right + 12f * num;
			}
		}
		RwF.Color = RwQ.Q().WithAlpha((byte)((float)((RwE == Part.Close) ? 56 : 28) * P_4));
		P_0.DrawRoundRect(new SKRoundRect(P_1.R__dup100561(), P_1.R__dup100561().Height / 2f), RwF);
		Rwg.Color = RwQ.Q().WithAlpha((byte)(216f * P_4));
		Rwg.StrokeWidth = 1.5f * num;
		float midX = P_1.R__dup100561().MidX;
		float midY2 = P_1.R__dup100561().MidY;
		float num3 = 4f * num;
		P_0.DrawLine(midX - num3, midY2 - num3, midX + num3, midY2 + num3, Rwg);
		P_0.DrawLine(midX + num3, midY2 - num3, midX - num3, midY2 + num3, Rwg);
	}

	private void o(SKCanvas P_0, R P_1, kF P_2, kt P_3)
	{
		IReadOnlyList<QC> readOnlyList = P_2.o().v__dup323();
		if (readOnlyList.Count == 0)
		{
			v__dup100529(P_0, P_1, P_2, P_3);
			RwA = 0f;
			return;
		}
		float num = P_1.W();
		float num2 = P_3.o__dup101995() * 1.05f;
		float num3 = P_1.Q().Left + num2 + 7f * num;
		float num4 = P_1.Q().Right - num3;
		if (Math.Abs(num4 - Rww) > 0.5f)
		{
			Rwt.Clear();
			Rww = num4;
		}
		float num5 = 7f * num;
		QC qC = readOnlyList[readOnlyList.Count - 1];
		if (Rwf > 0f && (object)Rwd != null && (object)qC != Rwd)
		{
			int num6 = readOnlyList.Count - 1;
			while (num6 >= 0 && (object)readOnlyList[num6] != Rwd)
			{
				Rwf += (float)o(readOnlyList[num6], P_3, num4).v__dup100533() * P_3.v() + num5;
				num6--;
			}
		}
		Rwd = qC;
		float num7 = 0f;
		foreach (QC item in readOnlyList)
		{
			num7 += (float)o(item, P_3, num4).v__dup100533() * P_3.v() + num5;
		}
		RwA = Math.Max(0f, num7 - P_1.Q().Height);
		Rwf = Math.Min(Rwf, RwA);
		bool flag = RwQ.B();
		Rwp.StrokeWidth = Math.Max(2f, P_3.o__dup101995() * 0.2f);
		Rwp.Color = new SKColor(0, 0, 0, 200);
		float num8 = P_1.Q().Bottom + Rwf;
		int num9 = readOnlyList.Count - 1;
		while (num9 >= 0)
		{
			QC qC2 = readOnlyList[num9];
			v v2 = o(qC2, P_3, num4);
			float num10 = (float)v2.v__dup100533() * P_3.v();
			float num11 = num8 - num10;
			if (num11 < P_1.Q().Bottom && num8 > P_1.Q().Top)
			{
				SKRect sKRect = SKRect.Create(P_1.Q().Left, num11 + (P_3.v() - num2) / 2f, num2, num2);
				o(P_0, qC2.v(), sKRect);
				foreach (ke item2 in v2.o())
				{
					float num12 = num11 + (float)item2.R() * P_3.v() + (P_3.v() - P_3.o__dup101995()) / 2f + P_3.R() * 0.92f;
					if (flag)
					{
						P_3.o__dup102006(P_0, item2.o(), num3 + item2.v(), num12, Rwp);
					}
					Rwx.Color = item2.Q();
					P_3.o__dup102006(P_0, item2.o(), num3 + item2.v(), num12, Rwx);
				}
			}
			num8 = num11 - num5;
			if (!(num8 < P_1.Q().Top))
			{
				num9--;
				continue;
			}
			break;
		}
	}

	private v o(QC P_0, kt P_1, float P_2)
	{
		if (Rwt.TryGetValue(P_0, out var value))
		{
			return value;
		}
		List<(string, bool, SKColor)> list = new List<(string, bool, SKColor)> { (P_0.Q(), true, o(P_0)) };
		if (P_0.B().Length > 0)
		{
			list.Add((P_0.B(), true, RwQ.W()));
		}
		string[] array = P_0.E().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		foreach (string item in array)
		{
			list.Add((item, false, RwQ.Q()));
		}
		(List<ke> Runs, int Lines) tuple = P_1.o__dup102003(list, 0f, P_2);
		List<ke> item2 = tuple.Runs;
		int item3 = tuple.Lines;
		v v2 = new v(item2, item3);
		if (Rwt.Count > 600)
		{
			Rwt.Clear();
		}
		Rwt[P_0] = v2;
		return v2;
	}

	private SKColor o(QC P_0)
	{
		SKColor sKColor = ((P_0.W() != 0) ? new SKColor((byte)(P_0.W() >> 16), (byte)(P_0.W() >> 8), (byte)P_0.W()) : RwC[(int)((uint)StringComparer.Ordinal.GetHashCode(P_0.Q()) % RwC.Length)]);
		bool flag = o(RwQ.v()) < 0.5f || RwQ.B();
		float num = o(sKColor);
		if (flag && num < 0.45f)
		{
			return o(sKColor, SKColors.White, 0.45f - num + 0.2f);
		}
		if (!flag && num > 0.55f)
		{
			return o(sKColor, SKColors.Black, num - 0.55f + 0.25f);
		}
		return sKColor;
	}

	private static float o(SKColor P_0)
	{
		return (0.2126f * (float)(int)P_0.Red + 0.7152f * (float)(int)P_0.Green + 0.0722f * (float)(int)P_0.Blue) / 255f;
	}

	private static SKColor o(SKColor P_0, SKColor P_1, float P_2)
	{
		P_2 = Math.Clamp(P_2, 0f, 1f);
		return new SKColor((byte)((float)(int)P_0.Red + (float)(P_1.Red - P_0.Red) * P_2), (byte)((float)(int)P_0.Green + (float)(P_1.Green - P_0.Green) * P_2), (byte)((float)(int)P_0.Blue + (float)(P_1.Blue - P_0.Blue) * P_2));
	}

	private void v__dup100529(SKCanvas P_0, R P_1, kF P_2, kt P_3)
	{
		List<string> list = new List<string>();
		kp[] array = new kp[2]
		{
			P_2.v(),
			P_2.R()
		};
		for (int i = 0; i < array.Length; i++)
		{
			kp kp2 = array[i];
			if (kp2.R() != ChatStatus.Off)
			{
				list.Add(kg.o__dup100859(kp2));
			}
		}
		list.Add((list.Count == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcq()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcT()));
		float num = P_1.Q().MidY - (float)list.Count * P_3.v() / 2f;
		foreach (string item in list)
		{
			IEnumerable<(string, bool, SKColor)> words = from item3 in item.Split(' ')
				select (w: item3, false, RwQ.Q().WithAlpha(176));
			var (list2, num2) = P_3.o__dup102003(words, 0f, P_1.Q().Width);
			foreach (ke item2 in list2)
			{
				if (RwQ.B())
				{
					P_3.o__dup102006(P_0, item2.o(), P_1.Q().Left + item2.v(), num + (float)item2.R() * P_3.v() + P_3.R(), Rwp);
				}
				Rwx.Color = item2.Q();
				P_3.o__dup102006(P_0, item2.o(), P_1.Q().Left + item2.v(), num + (float)item2.R() * P_3.v() + P_3.R(), Rwx);
			}
			num += (float)num2 * P_3.v() + 6f * P_1.W();
		}
	}

	private void o(SKCanvas P_0, R P_1, kt P_2)
	{
		Wa wa = Wa.o(XH.R(RwQ.W()), XH.R(RwQ.v()));
		bool flag = RwE == Part.Latest;
		RwF.Color = XH.o(flag ? wa.R() : wa.o());
		P_0.DrawRoundRect(new SKRoundRect(P_1.E(), P_1.E().Height / 2f), RwF);
		SKColor color = XH.o(flag ? wa.Q() : wa.v());
		using SKFont sKFont = new SKFont(N(), 12f * P_1.W());
		Rwx.Color = color;
		RwZ.o(P_0, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vci()), P_1.E().MidX, P_1.E().MidY + 4.2f * P_1.W(), SKTextAlign.Center, sKFont, Rwx);
	}

	internal static void o(SKCanvas P_0, ChatPlatform P_1, SKRect P_2, float P_3 = 1f)
	{
		lock (RwO)
		{
			byte alpha = (byte)(255f * P_3);
			P_0.Save();
			P_0.Translate(P_2.Left, P_2.Top);
			P_0.Scale(P_2.Width / 24f);
			if (P_1 == ChatPlatform.Twitch)
			{
				RwO.Color = SKColors.White.WithAlpha(alpha);
				P_0.DrawPath(RwD, RwO);
				RwO.Color = RwN.WithAlpha(alpha);
				P_0.DrawPath(RwM, RwO);
			}
			else
			{
				RwO.Color = Rwl.WithAlpha(alpha);
				P_0.DrawRoundRect(new SKRoundRect(new SKRect(0f, 4f, 24f, 20f), 5f), RwO);
				RwO.Color = SKColors.White.WithAlpha(alpha);
				using SKPath sKPath = new SKPath();
				sKPath.MoveTo(9.6f, 8.2f);
				sKPath.LineTo(16.2f, 12f);
				sKPath.LineTo(9.6f, 15.8f);
				sKPath.Close();
				P_0.DrawPath(sKPath, RwO);
			}
			P_0.Restore();
		}
	}

	[CompilerGenerated]
	private (string w, bool, SKColor) o(string P_0)
	{
		return (w: P_0, false, RwQ.Q().WithAlpha(176));
	}
}

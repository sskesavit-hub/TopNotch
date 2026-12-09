using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NotchPixel.Scene;
using SkiaSharp;
using X;
using Z;
using k;

namespace N;

internal sealed class NF : BS
{
	private enum Part
	{
		None,
		Close,
		Done,
		Network,
		Clipboard,
		KeepOpen,
		ConfirmClose
	}

	private new  struct v(kt P_0, List<ke> P_1, int P_2, bool P_3, float P_4, Part P_5) : IEquatable<v>
	{
		[CompilerGenerated]
		private  kt QwY = P_0;

		[CompilerGenerated]
		private  List<ke> QwL = P_1;

		[CompilerGenerated]
		private  int Qwy = P_2;

		[CompilerGenerated]
		private  bool Qwr = P_3;

		[CompilerGenerated]
		private  float QwT = P_4;

		[CompilerGenerated]
		private  Part Qwq = P_5;

		[SpecialName]
		[CompilerGenerated]
		public kt o()
		{
			return QwY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(kt P_0)
		{
			QwY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public List<ke> v__dup100361()
		{
			return QwL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(List<ke> P_0)
		{
			QwL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int R()
		{
			return Qwy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int P_0)
		{
			Qwy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return Qwr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(bool P_0)
		{
			Qwr = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float E()
		{
			return QwT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			QwT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Part W()
		{
			return Qwq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(Part P_0)
		{
			Qwq = P_0;
		}

		[SpecialName]
		public float k()
		{
			return (float)R() * o().v() + E();
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTl());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fq());
			P_0.Append(o());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTC());
			P_0.Append(v__dup100361());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hG());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTM());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTD());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTF());
			P_0.Append(W().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
			P_0.Append(k().ToString());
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
			return ((((EqualityComparer<kt>.Default.GetHashCode(QwY) * -1521134295 + EqualityComparer<List<ke>>.Default.GetHashCode(QwL)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Qwy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Qwr)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(QwT)) * -1521134295 + EqualityComparer<Part>.Default.GetHashCode(Qwq);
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
			if (EqualityComparer<kt>.Default.Equals(QwY, P_0.QwY) && EqualityComparer<List<ke>>.Default.Equals(QwL, P_0.QwL) && EqualityComparer<int>.Default.Equals(Qwy, P_0.Qwy) && EqualityComparer<bool>.Default.Equals(Qwr, P_0.Qwr) && EqualityComparer<float>.Default.Equals(QwT, P_0.QwT))
			{
				return EqualityComparer<Part>.Default.Equals(Qwq, P_0.Qwq);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out kt P_0, out List<ke> P_1, out int P_2, out bool P_3, out float P_4, out Part P_5)
		{
			P_0 = o();
			P_1 = v__dup100361();
			P_2 = R();
			P_3 = Q();
			P_4 = E();
			P_5 = W();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private new sealed class R
	{
		public static readonly R Qwi = new R();

		public static Func<BU, bool> Qwb;

		public static Func<string, bool> Qwj;

		public static Func<v, float> Qwn;

		public static Func<ke, float> QwJ;

		public static Func<ka, float> Qwm;

		public static Func<ka, float> Qwz;

		internal bool o(BU P_0)
		{
			return !P_0.E();
		}

		internal bool o(string P_0)
		{
			return P_0.Length > 0;
		}

		internal float o(v P_0)
		{
			return P_0.k();
		}

		internal float o(ke P_0)
		{
			return P_0.v() + P_0.o().E();
		}

		internal float o(ka P_0)
		{
			return P_0.E();
		}

		internal float v(ka P_0)
		{
			return P_0.E();
		}
	}

	[CompilerGenerated]
	private new sealed class Q
	{
		public NF QwG;

		public XH QwP;

		public float Qfo;

		internal void o()
		{
			QwG.RSV = QwP.E();
			QwG.RSc = QwP.R().WithAlpha(Math.Max(QwP.R().Alpha, (byte)242));
			QwG.RSs = Qfo;
			QwG.e();
		}
	}

	[CompilerGenerated]
	private new sealed class E
	{
		public bool Qfv;

		public SKColor QfR;

		internal (string w, bool bold, SKColor color) o(string P_0)
		{
			return (w: P_0, bold: Qfv, color: QfR);
		}
	}

	[CompilerGenerated]
	private new sealed class W
	{
		public v QfQ;

		internal bool o(ke P_0)
		{
			return P_0.R() == QfQ.R() - 1;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private new struct k
	{
		public kt QfE;

		public float QfW;

		public NF Qfk;

		public SKCanvas QfB;
	}

	private const float RSt = 40f;

	private const float RSw = 16f;

	private const float RSf = 10f;

	private const float RSA = 34f;

	private const float RSd = 110f;

	private const int RSO = 4;

	private static readonly SKColor RSH = XE.veu;

	private static readonly SKColor RSU = XE.veS;

	private SKColor RSc = new SKColor(11, 11, 12, 245);

	private static readonly SKColor RSh = new SKColor(byte.MaxValue, 176, 64);

	private readonly Func<BZ> RSI;

	private readonly Action RSu;

	private readonly Action RSS;

	private readonly float RSK;

	private SKColor RSV = new SKColor(10, 132, byte.MaxValue);

	private float RSs = 22f;

	private kt? RSY;

	private kt? RSL;

	private kt? RSy;

	private float RSr;

	private readonly SKPaint RST = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint RSq = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint RSi = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke,
		StrokeCap = SKStrokeCap.Round
	};

	private Part RSb;

	private SKRect RSj;

	private SKRect RSn;

	private SKRect RSJ;

	private SKRect RSm;

	private SKRect RSz;

	private SKRect RSG;

	private bool RSP;

	private static readonly SKColor RKo = new SKColor(232, 59, 48);

	private Timer? RKv;

	private bool RKR = true;

	private readonly Stopwatch RKQ = Stopwatch.StartNew();

	private const int RKE = 33;

	[SpecialName]
	protected override float k__dup101038()
	{
		return RSs;
	}

	public NF(Func<BZ> P_0, Action P_1, Action P_2, float P_3)
	{
		RSI = P_0;
		RSu = P_1;
		RSS = P_2;
		RSK = P_3;
	}

	[SpecialName]
	protected string o()
	{
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vug();
	}

	protected override string QHc => o();

	[SpecialName]
	protected override int v__dup101000()
	{
		return 300;
	}

	[SpecialName]
	protected override int R__dup101006()
	{
		return 500;
	}

	[SpecialName]
	protected override int Q__dup101010()
	{
		return 250;
	}

	[SpecialName]
	protected override int E__dup101013()
	{
		return 400;
	}

	[SpecialName]
	protected override float W__dup101015()
	{
		return 40f;
	}

	public void o(XH P_0, float P_1)
	{
		Nl.o__dup100519(() =>
		{
			RSV = P_0.E();
			RSc = P_0.R().WithAlpha(Math.Max(P_0.R().Alpha, (byte)242));
			RSs = P_1;
			e();
		});
	}

	protected override Zc o__dup101018(Zc P_0, double P_1, Zc P_2)
	{
		double num = (double)v__dup101000() * P_1;
		double num2 = 12.0 * P_1;
		double num3 = (double)(P_0.vrd + P_0.vrH) / 2.0;
		double num4 = (double)RSK * P_1 / 2.0;
		double num5 = num3 + num4 + num2;
		if (num5 + num > (double)P_2.vrH - num2)
		{
			num5 = num3 - num4 - num2 - num;
		}
		num5 = Math.Clamp(num5, (double)P_2.vrd + num2, Math.Max((double)P_2.vrd + num2, (double)P_2.vrH - num2 - num));
		double num6 = Math.Max((double)P_2.vrO + num2, (double)P_0.vrO + num2);
		double num7 = Math.Min((double)R__dup101006() * P_1, Math.Max((double)E__dup101013() * P_1, (double)P_2.vrU - num6 - num2));
		return NM.o(num5, num6, num, num7);
	}

	protected override void B__dup101039()
	{
		RSP = false;
		if (!XV.vIV || RKv != null)
		{
			return;
		}
		RKv = new Timer(delegate
		{
			if (Volatile.Read(in RKR))
			{
				p();
			}
		}, null, 33, 33);
	}

	protected override void X__dup101040()
	{
		RKv?.Dispose();
		RKv = null;
		RSY?.Dispose();
		RSL?.Dispose();
		RSy?.Dispose();
		RSY = (RSL = (RSy = null));
		RSb = Part.None;
		RSj = (RSn = (RSJ = (RSm = (RSz = (RSG = SKRect.Empty)))));
		RSP = false;
	}

	private Part R__dup100346(ZU P_0)
	{
		SKPoint pt = new SKPoint(P_0.vrf, P_0.vrA);
		if (RSP && RSz.Contains(pt))
		{
			return Part.KeepOpen;
		}
		if (RSP && RSG.Contains(pt))
		{
			return Part.ConfirmClose;
		}
		if (RSj.Contains(pt))
		{
			return Part.Close;
		}
		if (!RSP && RSn.Contains(pt))
		{
			return Part.Done;
		}
		if (RSJ.Contains(pt))
		{
			return Part.Network;
		}
		if (RSm.Contains(pt))
		{
			return Part.Clipboard;
		}
		return Part.None;
	}

	protected override bool o__dup101019(ZU? P_0)
	{
		int num;
		if (P_0.HasValue)
		{
			ZU valueOrDefault = P_0.GetValueOrDefault();
			num = (int)R__dup100346(valueOrDefault);
		}
		else
		{
			num = 0;
		}
		Part part = (Part)num;
		if (part == RSb)
		{
			return false;
		}
		RSb = part;
		return true;
	}

	protected override bool o__dup101020(ZU P_0)
	{
		int num;
		switch (R__dup100346(P_0))
		{
		case Part.Close:
			num = 0;
			goto IL_0054;
		case Part.Done:
			num = 1;
			goto IL_0054;
		case Part.ConfirmClose:
			RSP = false;
			x();
			return true;
		case Part.KeepOpen:
			RSP = false;
			return true;
		case Part.Network:
			RSu();
			return true;
		case Part.Clipboard:
			{
				RSS();
				return true;
			}
			IL_0054:
			if (RSP)
			{
				if (num == 0)
				{
					goto case Part.ConfirmClose;
				}
				if (num == 1)
				{
					break;
				}
			}
			N();
			return true;
		}
		return false;
	}

	protected override nint v__dup101001(ZU P_0)
	{
		if (R__dup100346(P_0) == Part.None)
		{
			return 0;
		}
		return ZV.o__dup100911((nint)0, (nint)32649);
	}

	private void o(float P_0)
	{
		if (RSY == null || !(Math.Abs(RSr - P_0) < 0.001f))
		{
			RSY?.Dispose();
			RSL?.Dispose();
			RSy?.Dispose();
			RSY = new kt(14.5f * P_0);
			RSL = new kt(13f * P_0);
			RSy = new kt(12f * P_0);
			RSr = P_0;
		}
	}

	private static v o(kt P_0, string P_1, SKColor P_2, bool P_3, float P_4, float P_5, Part P_6 = Part.None)
	{
		var (list, num) = P_0.o__dup102003(from item in P_1.Split(' ')
			select (w: item, bold: P_3, color: P_2), 0f, P_4);
		return new v(P_0, list, num, false, P_5, P_6);
	}

	private static v o(kt P_0, string P_1, SKColor P_2, float P_3, float P_4, float P_5)
	{
		List<ke> list = new List<ke>();
		float num = P_4;
		foreach (ka item in P_0.o__dup102005(P_1, false, P_3 - P_4))
		{
			list.Add(new ke(item, num, 0, P_2));
			num += item.E();
		}
		return new v(P_0, list, 1, true, P_5, Part.None);
	}

	private List<v> o(BZ P_0, float P_1, float P_2)
	{
		kt rSY = RSY;
		kt rSL = RSL;
		kt rSy = RSy;
		SKColor sKColor = RSH.WithAlpha(184);
		SKColor sKColor2 = RSH.WithAlpha(140);
		List<BU> list = (from bU in P_0.R()
			where !bU.E()
			select bU).ToList();
		List<v> list2 = new List<v> { o(rSY, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vua()), RSH, true, P_1, 10f * P_2) };
		if (!P_0.v().k())
		{
			if (list.Count == 0)
			{
				list2.Add(o(rSL, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vue()), sKColor, false, P_1, 6f * P_2));
				list2.Add(o(rSy, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vut()), sKColor2, false, P_1, 0f));
			}
			else
			{
				list2.Add(o(rSL, (list.Count == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuf()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuw(), list.Count), sKColor, false, P_1, 6f * P_2));
				int num = ((list.Count > 4) ? 3 : list.Count);
				for (int num2 = 0; num2 < num; num2++)
				{
					list2.Add(o(rSL, list[num2].R(), RSH, P_1, 16f * P_2, 3f * P_2));
				}
				if (list.Count > num)
				{
					list2.Add(o(rSL, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuA(), list.Count - num), sKColor, P_1, 16f * P_2, 3f * P_2));
				}
				list2.Add(o(rSy, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vud()), sKColor2, false, P_1, 0f));
			}
		}
		else
		{
			list2.Add(o(rSL, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuO()), sKColor, false, P_1, 6f * P_2));
			if (list.Count > 0)
			{
				list2.Add(o(rSy, (list.Count == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuU()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuH(), list.Count), sKColor2, false, P_1, 0f));
			}
		}
		int index = list2.Count - 1;
		v value = list2[list2.Count - 1];
		value.o(12f * P_2);
		list2[index] = value;
		list2.Add(o(rSy, P_0.v().B() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuh()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuc()), RSV, false, P_1, 0f, Part.Clipboard));
		if (P_0.v().W() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BY())
		{
			int index2 = list2.Count - 1;
			value = list2[list2.Count - 1];
			value.o(12f * P_2);
			list2[index2] = value;
			list2.Add(o(rSL, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuI()), RSh, true, P_1, 2f * P_2));
			list2.Add(o(rSy, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuu()), RSV, false, P_1, 0f, Part.Network));
		}
		int num3 = P_0.v().Q();
		int num4 = P_0.v().E();
		if (num3 + num4 > 0)
		{
			int index3 = list2.Count - 1;
			value = list2[list2.Count - 1];
			value.o(12f * P_2);
			list2[index3] = value;
			string text = string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), new string[2]
			{
				(num3 > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuS(), num3) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
				(num4 > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuK(), num4) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()
			}.Where((string text2) => text2.Length > 0));
			list2.Add(o(rSy, text, RSV, true, P_1, 0f));
		}
		return list2;
	}

	protected override void o__dup101017(SKCanvas P_0)
	{
		float num = (float)M();
		float num2 = C()?.v() ?? 0;
		float num3 = C()?.R() ?? 0;
		o(num);
		BZ bZ = RSI();
		P_0.Clear(SKColors.Transparent);
		SKRect sKRect = new SKRect(0f, 0f, num2, num3);
		o__dup101023(P_0, sKRect, RSs * num, RSc, RST);
		RSi.Color = RSH.WithAlpha(26);
		RSi.StrokeWidth = 1f;
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(sKRect, -0.5f, -0.5f), RSs * num), RSi);
		float num4 = 16f * num;
		float num5 = 40f * num;
		o(P_0, bZ, num2, num5, num4, num);
		RSn = new SKRect(num4, num3 - num4 - 34f * num, num2 - num4, num3 - num4);
		if (!RSP)
		{
			o(P_0, num);
		}
		float num6 = num2 - num4 * 2f;
		List<v> list = o(bZ, num6, num);
		float num7 = list.Sum((v v2) => v2.k());
		float num8 = Math.Min(Math.Max(RSn.Top - 14f * num - num5 - num7 - 16f * num, 110f * num), num6);
		SKRect sKRect2 = SKRect.Create((num2 - num8) / 2f, num5, num8, num8);
		o(P_0, bZ.v(), sKRect2, num);
		P_0.Save();
		float num9 = RSn.Top - 6f * num;
		P_0.ClipRect(new SKRect(0f, sKRect2.Bottom, num2, num9));
		float num10 = sKRect2.Bottom + 16f * num;
		RSJ = SKRect.Empty;
		RSm = SKRect.Empty;
		foreach (v item in list)
		{
			o(P_0, item, num4, num10, num);
			SKRect sKRect3 = new SKRect(num4 - 4f * num, num10 - 2f * num, num2 - num4 + 4f * num, num10 + (float)item.R() * item.o().v() + 2f * num);
			if (num10 + (float)item.R() * item.o().v() <= num9)
			{
				if (item.W() == Part.Network)
				{
					RSJ = sKRect3;
				}
				else if (item.W() == Part.Clipboard)
				{
					RSm = sKRect3;
				}
			}
			num10 += item.k();
		}
		P_0.Restore();
		if (RSP)
		{
			RSJ = (RSm = SKRect.Empty);
			o(P_0, num2, num4, num);
		}
	}

	private void o(SKCanvas P_0, BZ P_1, float P_2, float P_3, float P_4, float P_5)
	{
		string text = (P_1.v().k() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vus()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuV()));
		kt rSY = RSY;
		float num = 24f * P_5;
		RSj = SKRect.Create(P_2 - 10f * P_5 - num, (P_3 - num) / 2f, num, num);
		float num2 = P_4;
		float num3 = P_3 / 2f + rSY.o__dup101995() * 0.36f;
		RSq.Color = RSH;
		foreach (ka item in rSY.o__dup102005(text, true, RSj.Left - P_4 - 8f * P_5))
		{
			rSY.o__dup102006(P_0, item, num2, num3, RSq);
			num2 += item.E();
		}
		if (RSb == Part.Close)
		{
			RST.Color = new SKColor(232, 59, 48);
			P_0.DrawOval(RSj, RST);
			XM.o__dup101902(P_0, LucideIcon.X, RSj.MidX, RSj.MidY, 14f * P_5, SKColors.White);
		}
		else
		{
			RSi.Color = RSH.WithAlpha(46);
			RSi.StrokeWidth = 1f;
			P_0.DrawOval(SKRect.Inflate(RSj, -0.5f, -0.5f), RSi);
			XM.o__dup101902(P_0, LucideIcon.X, RSj.MidX, RSj.MidY, 14f * P_5, RSH.WithAlpha(216));
		}
	}

	private void o(SKCanvas P_0, Xf P_1, SKRect P_2, float P_3)
	{
		RST.Color = SKColors.White;
		P_0.DrawRoundRect(new SKRoundRect(P_2, 12f * P_3), RST);
		int num = P_1.R().Length;
		if (num == 0)
		{
			return;
		}
		float num2 = 10f * P_3;
		float num3 = MathF.Max(1f, MathF.Floor((P_2.Width - num2 * 2f) / (float)num));
		float num4 = MathF.Round(P_2.Left + (P_2.Width - num3 * (float)num) / 2f);
		float num5 = MathF.Round(P_2.Top + (P_2.Height - num3 * (float)num) / 2f);
		RST.Color = SKColors.Black;
		RST.IsAntialias = false;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				if (P_1.R()[i][j])
				{
					P_0.DrawRect(num4 + (float)j * num3, num5 + (float)i * num3, num3, num3, RST);
				}
			}
		}
		RST.IsAntialias = true;
		float num6 = P_2.Width * 0.12f;
		float num7 = -5f * P_3;
		SKRect sKRect = SKRect.Inflate(P_2, 0f - num7, 0f - num7);
		RSi.Color = RSV;
		RSi.StrokeWidth = 2.5f * P_3;
		RSi.StrokeCap = SKStrokeCap.Round;
		(float, float, int, int)[] array = new (float, float, int, int)[4]
		{
			(sKRect.Left, sKRect.Top, 1, 1),
			(sKRect.Right, sKRect.Top, -1, 1),
			(sKRect.Left, sKRect.Bottom, 1, -1),
			(sKRect.Right, sKRect.Bottom, -1, -1)
		};
		for (int l = 0; l < array.Length; l++)
		{
			var (num8, num9, num10, num11) = array[l];
			P_0.DrawLine(num8, num9, num8 + (float)num10 * num6, num9, RSi);
			P_0.DrawLine(num8, num9, num8, num9 + (float)num11 * num6, RSi);
		}
		bool flag = RKv != null && P_1.Q() == 0 && P_1.E() == 0 && num > 0;
		Volatile.Write(ref RKR, flag);
		if (!flag)
		{
			return;
		}
		float num12 = (float)(RKQ.Elapsed.TotalSeconds % 2.6 / 2.6);
		float num13 = P_2.Top + P_2.Height * (0.5f - 0.5f * MathF.Cos(num12 * MathF.PI * 2f));
		float num14 = 22f * P_3;
		using SKShader shader = SKShader.CreateLinearGradient(new SKPoint(0f, num13 - num14), new SKPoint(0f, num13 + num14), new SKColor[3]
		{
			RSV.WithAlpha(0),
			RSV.WithAlpha(85),
			RSV.WithAlpha(0)
		}, SKShaderTileMode.Clamp);
		using SKPaint paint = new SKPaint
		{
			Shader = shader
		};
		P_0.Save();
		P_0.ClipRoundRect(new SKRoundRect(P_2, 12f * P_3), SKClipOperation.Intersect, antialias: true);
		P_0.DrawRect(new SKRect(P_2.Left, num13 - num14, P_2.Right, num13 + num14), paint);
		P_0.Restore();
	}

	private void o(SKCanvas P_0, v P_1, float P_2, float P_3, float P_4)
	{
		kt kt2 = P_1.o();
		if (P_1.Q())
		{
			RST.Color = RSV;
			float num = 4f * P_4;
			P_0.DrawRect(SKRect.Create(P_2 + 3f * P_4, P_3 + (kt2.v() - num) / 2f, num, num), RST);
		}
		foreach (ke item in P_1.v__dup100361())
		{
			RSq.Color = ((P_1.W() != Part.None && RSb == P_1.W()) ? item.Q().WithAlpha(byte.MaxValue) : item.Q());
			float num2 = P_3 + (float)item.R() * kt2.v() + (kt2.v() - kt2.o__dup101995()) / 2f + kt2.R() * 0.92f;
			kt2.o__dup102006(P_0, item.o(), P_2 + item.v(), num2, RSq);
		}
		if (P_1.W() != Part.None && RSb == P_1.W())
		{
			float num3 = (from ke2 in P_1.v__dup100361()
				where ke2.R() == P_1.R() - 1
				select ke2.v() + ke2.o().E()).DefaultIfEmpty(0f).Max();
			float num4 = P_3 + (float)P_1.R() * kt2.v() - 3f * P_4;
			RSi.Color = RSV;
			RSi.StrokeWidth = 1f * P_4;
			P_0.DrawLine(P_2, num4, P_2 + num3, num4, RSi);
		}
	}

	public void N()
	{
		Nl.o__dup100519(() =>
		{
			RSP = true;
			e();
		});
	}

	private void o(SKCanvas P_0, float P_1, float P_2, float P_3)
	{
		k k2 = default;
		k2.QfW = P_3;
		k2.Qfk = this;
		k2.QfB = P_0;
		k2.QfE = RSL;
		kt rSy = RSy;
		float num = 8f * k2.QfW;
		float num2 = RSn.Top - rSy.o__dup101995() * 1.5f - k2.QfE.o__dup101995() * 1.4f - num;
		RST.Color = RSc.WithAlpha(byte.MaxValue);
		k2.QfB.DrawRect(new SKRect(0f, num2 - 6f * k2.QfW, P_1, RSn.Top - 4f * k2.QfW), RST);
		float num3 = num2 + k2.QfE.o__dup101995();
		List<ka> list = k2.QfE.o__dup102005(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuY()), true, P_1 - P_2 * 2f);
		float num4 = P_2;
		RSq.Color = RSH;
		foreach (ka item in list)
		{
			k2.QfE.o__dup102006(k2.QfB, item, num4, num3, RSq);
			num4 += item.E();
		}
		num3 += rSy.o__dup101995() * 1.45f;
		num4 = P_2;
		RSq.Color = RSH.WithAlpha(153);
		foreach (ka item2 in rSy.o__dup102005(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuL()), false, P_1 - P_2 * 2f))
		{
			rSy.o__dup102006(k2.QfB, item2, num4, num3, RSq);
			num4 += item2.E();
		}
		float num5 = 8f * k2.QfW;
		float num6 = (RSn.Width - num5) / 2f;
		RSz = new SKRect(RSn.Left, RSn.Top, RSn.Left + num6, RSn.Bottom);
		RSG = new SKRect(RSz.Right + num5, RSn.Top, RSn.Right, RSn.Bottom);
		RST.Color = ((RSb == Part.KeepOpen) ? new SKColor(220, 217, 210) : RSH);
		k2.QfB.DrawRoundRect(new SKRoundRect(RSz, RSz.Height / 2f), RST);
		o(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuy()), RSz, RSU, ref k2);
		RST.Color = ((RSb == Part.ConfirmClose) ? RKo.WithAlpha(byte.MaxValue) : RKo.WithAlpha(216));
		k2.QfB.DrawRoundRect(new SKRoundRect(RSG, RSG.Height / 2f), RST);
		o(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nt()), RSG, SKColors.White, ref k2);
	}

	private void o(SKCanvas P_0, float P_1)
	{
		bool flag = RSb == Part.Done;
		RST.Color = (flag ? new SKColor(220, 217, 210) : RSH);
		P_0.DrawRoundRect(new SKRoundRect(RSn, RSn.Height / 2f), RST);
		kt rSL = RSL;
		List<ka> list = rSL.o__dup102005(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA()), true, RSn.Width - 16f * P_1);
		float num = RSn.MidX - list.Sum((ka ka2) => ka2.E()) / 2f;
		float num2 = RSn.MidY + rSL.o__dup101995() * 0.36f;
		RSq.Color = RSU;
		foreach (ka item in list)
		{
			rSL.o__dup102006(P_0, item, num, num2, RSq);
			num += item.E();
		}
	}

	[CompilerGenerated]
	private void o__dup101037(object? P_0)
	{
		if (Volatile.Read(in RKR))
		{
			p();
		}
	}

	[CompilerGenerated]
	private void l()
	{
		RSP = true;
		e();
	}

	[CompilerGenerated]
	private void o(string P_0, SKRect P_1, SKColor P_2, ref k P_3)
	{
		List<ka> list = P_3.QfE.o__dup102005(P_0, true, P_1.Width - 12f * P_3.QfW);
		float num = P_1.MidX - list.Sum((ka ka2) => ka2.E()) / 2f;
		float num2 = P_1.MidY + P_3.QfE.o__dup101995() * 0.36f;
		RSq.Color = P_2;
		foreach (ka item in list)
		{
			P_3.QfE.o__dup102006(P_3.QfB, item, num, num2, RSq);
			num += item.E();
		}
	}
}

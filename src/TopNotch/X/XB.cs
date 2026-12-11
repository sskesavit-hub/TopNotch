using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Deck;
using NotchPixel.Scene;
using NotchPixel.Services;
using W;
using Z;

namespace X;

public  struct XB(DeckState P_0, bool[][] P_1, DeckPendingPhone? Pending, IReadOnlyList<Xk> P_3, string? TypedCode = null, bool P_5 = false, bool[][]? AppModules = null, DeckAppCode P_7 = DeckAppCode.Either) : IEquatable<XB>
{
	[CompilerGenerated]
	private  DeckState vOo = P_0;

	[CompilerGenerated]
	private  bool[][] vOv = P_1;

	[CompilerGenerated]
	private readonly DeckPendingPhone? vOR = Pending;

	[CompilerGenerated]
	private  IReadOnlyList<Xk> vOQ = P_3;

	[CompilerGenerated]
	private readonly string? vOE = TypedCode;

	[CompilerGenerated]
	private  bool vOW = P_5;

	[CompilerGenerated]
	private readonly bool[][]? vOk = AppModules;

	[CompilerGenerated]
	private  DeckAppCode vOB = P_7;

	public DeckPendingPhone? QHj
	{
		[CompilerGenerated]
		get
		{
			return vOR;
		}
		[CompilerGenerated]
		init
		{
			vOR = value;
		}
	}

	public string? QHn
	{
		[CompilerGenerated]
		get
		{
			return vOE;
		}
		[CompilerGenerated]
		init
		{
			vOE = value;
		}
	}

	public bool[][]? QHJ
	{
		[CompilerGenerated]
		get
		{
			return vOk;
		}
		[CompilerGenerated]
		init
		{
			vOk = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public DeckState o()
	{
		return vOo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DeckState P_0)
	{
		vOo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool[][] v()
	{
		return vOv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool[][] P_0)
	{
		vOv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Xk> Q()
	{
		return vOQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<Xk> P_0)
	{
		vOQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return vOW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vOW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DeckAppCode B()
	{
		return vOB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DeckAppCode P_0)
	{
		vOB = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GF());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.up());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gx());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gp());
		P_0.Append(QHj);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gg());
		P_0.Append(Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ga());
		P_0.Append((object?)QHn);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ge());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gt());
		P_0.Append(QHJ);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gw());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XB P_0, XB P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XB P_0, XB P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<DeckState>.Default.GetHashCode(vOo) * -1521134295 + EqualityComparer<bool[][]>.Default.GetHashCode(vOv)) * -1521134295 + EqualityComparer<DeckPendingPhone>.Default.GetHashCode(vOR)) * -1521134295 + EqualityComparer<IReadOnlyList<Xk>>.Default.GetHashCode(vOQ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vOE)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vOW)) * -1521134295 + EqualityComparer<bool[][]>.Default.GetHashCode(vOk)) * -1521134295 + EqualityComparer<DeckAppCode>.Default.GetHashCode(vOB);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is XB)
		{
			return Equals((XB)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(XB P_0)
	{
		if (EqualityComparer<DeckState>.Default.Equals(vOo, P_0.vOo) && EqualityComparer<bool[][]>.Default.Equals(vOv, P_0.vOv) && EqualityComparer<DeckPendingPhone>.Default.Equals(vOR, P_0.vOR) && EqualityComparer<IReadOnlyList<Xk>>.Default.Equals(vOQ, P_0.vOQ) && EqualityComparer<string>.Default.Equals(vOE, P_0.vOE) && EqualityComparer<bool>.Default.Equals(vOW, P_0.vOW) && EqualityComparer<bool[][]>.Default.Equals(vOk, P_0.vOk))
		{
			return EqualityComparer<DeckAppCode>.Default.Equals(vOB, P_0.vOB);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out DeckState P_0, out bool[][] P_1, out DeckPendingPhone? Pending, out IReadOnlyList<Xk> P_3, out string? TypedCode, out bool P_5, out bool[][]? AppModules, out DeckAppCode P_7)
	{
		P_0 = o();
		P_1 = v();
		Pending = QHj;
		P_3 = Q();
		TypedCode = QHn;
		P_5 = W();
		AppModules = QHJ;
		P_7 = B();
	}
}
internal static class Xb
{
	[CompilerGenerated]
	private sealed class o
	{
		public List<string> RGb;

		public StringBuilder RGj;

		internal bool o__dup100187(nint P_0, nint P_1)
		{
			if (!ZV.F(P_0))
			{
				return true;
			}
			RGj.Clear();
			if (Xb.o__dup100184(P_0, RGj, RGj.Capacity) <= 0)
			{
				return true;
			}
			ZV.v__dup100970(P_0, out var num);
			string fileName = Path.GetFileName(ZW.v((int)num));
			if (vSM.Contains(fileName, StringComparer.OrdinalIgnoreCase))
			{
				RGb.Add(RGj.ToString());
			}
			return true;
		}
	}

	private static readonly string[] vSM = new string[9]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZx(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZp(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZg(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZa(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZe(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZt(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZw(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZA()
	};

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowTextW")]
	private static extern int o__dup100184(nint P_0, StringBuilder P_1, int P_2);

	public static IReadOnlyList<string> o__dup100185()
	{
		List<string> RGb = new List<string>();
		try
		{
			StringBuilder RGj = new StringBuilder(512);
			ZV.o__dup100940((nint P_0, nint P_1) =>
			{
				if (!ZV.F(P_0))
				{
					return true;
				}
				RGj.Clear();
				if (o__dup100184(P_0, RGj, RGj.Capacity) <= 0)
				{
					return true;
				}
				ZV.v__dup100970(P_0, out var num);
				string fileName = Path.GetFileName(ZW.v((int)num));
				if (vSM.Contains(fileName, StringComparer.OrdinalIgnoreCase))
				{
					RGb.Add(RGj.ToString());
				}
				return true;
			}, 0);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZF() + ex.Message);
		}
		return RGb;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NotchPixel.Core.Widgets;
using NotchPixel.Scene;
using k;

namespace X;

public  struct XW(IslandHit P_0, int P_1 = 0) : IEquatable<XW>
{
	[CompilerGenerated]
	private  IslandHit vdn = P_0;

	[CompilerGenerated]
	private  int vdJ = P_1;

	public static readonly XW vdm = new XW(IslandHit.None);

	[SpecialName]
	[CompilerGenerated]
	public IslandHit o()
	{
		return vdn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IslandHit P_0)
	{
		vdn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return vdJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vdJ = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gl());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hK());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GC());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XW P_0, XW P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XW P_0, XW P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<IslandHit>.Default.GetHashCode(vdn) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vdJ);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is XW)
		{
			return Equals((XW)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(XW P_0)
	{
		if (EqualityComparer<IslandHit>.Default.Equals(vdn, P_0.vdn))
		{
			return EqualityComparer<int>.Default.Equals(vdJ, P_0.vdJ);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IslandHit P_0, out int P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public  struct Xw(kB P_0, kR P_1, bool P_2, bool P_3, bool P_4, bool P_5, bool P_6, bool P_7, bool P_8, bool P_9, BD P_10, string P_11, string P_12, IReadOnlyList<ControlTile>? Tiles = null, string P_14 = "", string P_15 = "", kJ P_16 = default(kJ)) : IEquatable<Xw>
{
	[CompilerGenerated]
	private  kB vUL = P_0;

	[CompilerGenerated]
	private  kR vUy = P_1;

	[CompilerGenerated]
	private  bool vUr = P_2;

	[CompilerGenerated]
	private  bool vUT = P_3;

	[CompilerGenerated]
	private  bool vUq = P_4;

	[CompilerGenerated]
	private  bool vUi = P_5;

	[CompilerGenerated]
	private  bool vUb = P_6;

	[CompilerGenerated]
	private  bool vUj = P_7;

	[CompilerGenerated]
	private  bool vUn = P_8;

	[CompilerGenerated]
	private  bool vUJ = P_9;

	[CompilerGenerated]
	private  BD vUm = P_10;

	[CompilerGenerated]
	private  string vUz = P_11;

	[CompilerGenerated]
	private  string vUG = P_12;

	[CompilerGenerated]
	private readonly IReadOnlyList<ControlTile>? vUP = Tiles;

	[CompilerGenerated]
	private  string vco = P_14;

	[CompilerGenerated]
	private  string vcv = P_15;

	[CompilerGenerated]
	private  kJ vcR = P_16;

	public IReadOnlyList<ControlTile>? QUw
	{
		[CompilerGenerated]
		get
		{
			return vUP;
		}
		[CompilerGenerated]
		init
		{
			vUP = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public kB o()
	{
		return vUL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kB P_0)
	{
		vUL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kR v()
	{
		return vUy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kR P_0)
	{
		vUy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vUr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vUr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vUT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vUT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vUq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vUq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return vUi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		vUi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return vUb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(bool P_0)
	{
		vUb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return vUj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(bool P_0)
	{
		vUj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X()
	{
		return vUn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(bool P_0)
	{
		vUn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Z()
	{
		return vUJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(bool P_0)
	{
		vUJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public BD N()
	{
		return vUm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(BD P_0)
	{
		vUm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string l()
	{
		return vUz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vUz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string C()
	{
		return vUG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vUG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string D()
	{
		return vco;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vco = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string F()
	{
		return vcv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		vcv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public kJ x()
	{
		return vcR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kJ P_0)
	{
		vcR = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkt());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkw());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eq());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkf());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkA());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkd());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkO());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkH());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkU());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkc());
		P_0.Append(X().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkh());
		P_0.Append(Z().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.yQ());
		P_0.Append(N().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkI());
		P_0.Append((object?)l());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vku());
		P_0.Append((object?)C());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWp());
		P_0.Append(QUw);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWH());
		P_0.Append((object?)D());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWU());
		P_0.Append((object?)F());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkS());
		P_0.Append(x().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xw P_0, Xw P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xw P_0, Xw P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((((((EqualityComparer<kB>.Default.GetHashCode(vUL) * -1521134295 + EqualityComparer<kR>.Default.GetHashCode(vUy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUr)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUi)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUb)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUn)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUJ)) * -1521134295 + EqualityComparer<BD>.Default.GetHashCode(vUm)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vUz)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vUG)) * -1521134295 + EqualityComparer<IReadOnlyList<ControlTile>>.Default.GetHashCode(vUP)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vco)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vcv)) * -1521134295 + EqualityComparer<kJ>.Default.GetHashCode(vcR);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xw)
		{
			return Equals((Xw)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xw P_0)
	{
		if (EqualityComparer<kB>.Default.Equals(vUL, P_0.vUL) && EqualityComparer<kR>.Default.Equals(vUy, P_0.vUy) && EqualityComparer<bool>.Default.Equals(vUr, P_0.vUr) && EqualityComparer<bool>.Default.Equals(vUT, P_0.vUT) && EqualityComparer<bool>.Default.Equals(vUq, P_0.vUq) && EqualityComparer<bool>.Default.Equals(vUi, P_0.vUi) && EqualityComparer<bool>.Default.Equals(vUb, P_0.vUb) && EqualityComparer<bool>.Default.Equals(vUj, P_0.vUj) && EqualityComparer<bool>.Default.Equals(vUn, P_0.vUn) && EqualityComparer<bool>.Default.Equals(vUJ, P_0.vUJ) && EqualityComparer<BD>.Default.Equals(vUm, P_0.vUm) && EqualityComparer<string>.Default.Equals(vUz, P_0.vUz) && EqualityComparer<string>.Default.Equals(vUG, P_0.vUG) && EqualityComparer<IReadOnlyList<ControlTile>>.Default.Equals(vUP, P_0.vUP) && EqualityComparer<string>.Default.Equals(vco, P_0.vco) && EqualityComparer<string>.Default.Equals(vcv, P_0.vcv))
		{
			return EqualityComparer<kJ>.Default.Equals(vcR, P_0.vcR);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out kB P_0, out kR P_1, out bool P_2, out bool P_3, out bool P_4, out bool P_5, out bool P_6, out bool P_7, out bool P_8, out bool P_9, out BD P_10, out string P_11, out string P_12, out IReadOnlyList<ControlTile>? Tiles, out string P_14, out string P_15, out kJ P_16)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
		P_6 = k();
		P_7 = B();
		P_8 = X();
		P_9 = Z();
		P_10 = N();
		P_11 = l();
		P_12 = C();
		Tiles = QUw;
		P_14 = D();
		P_15 = F();
		P_16 = x();
	}
}

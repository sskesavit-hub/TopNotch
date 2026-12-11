using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using o;

namespace X;

public  struct Xa(IReadOnlyList<P> P_0, bool P_1, DateTimeOffset P_2) : IEquatable<Xa>
{
	[CompilerGenerated]
	private  IReadOnlyList<P> vUO = P_0;

	[CompilerGenerated]
	private  bool vUH = P_1;

	[CompilerGenerated]
	private  DateTimeOffset vUU = P_2;

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<P> o()
	{
		return vUO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<P> P_0)
	{
		vUO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vUH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vUH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset R()
	{
		return vUU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		vUU = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkZ());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkN());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWJ());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tW());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xa P_0, Xa P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xa P_0, Xa P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<IReadOnlyList<P>>.Default.GetHashCode(vUO) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vUH)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(vUU);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xa)
		{
			return Equals((Xa)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xa P_0)
	{
		if (EqualityComparer<IReadOnlyList<P>>.Default.Equals(vUO, P_0.vUO) && EqualityComparer<bool>.Default.Equals(vUH, P_0.vUH))
		{
			return EqualityComparer<DateTimeOffset>.Default.Equals(vUU, P_0.vUU);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<P> P_0, out bool P_1, out DateTimeOffset P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public  struct XA(bool P_0, TimeSpan P_1, bool P_2, string P_3 = "", string P_4 = "", float P_5 = 0f, float P_6 = 0f, bool P_7 = false, bool P_8 = false, bool P_9 = false) : IEquatable<XA>
{
	[CompilerGenerated]
	private  bool vcC = P_0;

	[CompilerGenerated]
	private  TimeSpan vcM = P_1;

	[CompilerGenerated]
	private  bool vcD = P_2;

	[CompilerGenerated]
	private  string vcF = P_3;

	[CompilerGenerated]
	private  string vcx = P_4;

	[CompilerGenerated]
	private  float vcp = P_5;

	[CompilerGenerated]
	private  float vcg = P_6;

	[CompilerGenerated]
	private  bool vca = P_7;

	[CompilerGenerated]
	private  bool vce = P_8;

	[CompilerGenerated]
	private  bool vct = P_9;

	public static readonly XA vcw = new XA(false, TimeSpan.Zero, false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vcC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vcC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan v()
	{
		return vcM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TimeSpan P_0)
	{
		vcM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vcD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vcD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vcF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vcF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return vcx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vcx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float W()
	{
		return vcp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		vcp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float k()
	{
		return vcg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		vcg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return vca;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vca = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X()
	{
		return vce;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		vce = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Z()
	{
		return vct;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(bool P_0)
	{
		vct = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vky());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkr());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkT());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ei());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkq());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cF());
		P_0.Append((object?)E());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vki());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkb());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkj());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkn());
		P_0.Append(X().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkJ());
		P_0.Append(Z().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XA P_0, XA P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XA P_0, XA P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((EqualityComparer<bool>.Default.GetHashCode(vcC) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(vcM)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vcD)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vcF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vcx)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vcp)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vcg)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vca)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vce)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vct);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is XA)
		{
			return Equals((XA)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(XA P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(vcC, P_0.vcC) && EqualityComparer<TimeSpan>.Default.Equals(vcM, P_0.vcM) && EqualityComparer<bool>.Default.Equals(vcD, P_0.vcD) && EqualityComparer<string>.Default.Equals(vcF, P_0.vcF) && EqualityComparer<string>.Default.Equals(vcx, P_0.vcx) && EqualityComparer<float>.Default.Equals(vcp, P_0.vcp) && EqualityComparer<float>.Default.Equals(vcg, P_0.vcg) && EqualityComparer<bool>.Default.Equals(vca, P_0.vca) && EqualityComparer<bool>.Default.Equals(vce, P_0.vce))
		{
			return EqualityComparer<bool>.Default.Equals(vct, P_0.vct);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out TimeSpan P_1, out bool P_2, out string P_3, out string P_4, out float P_5, out float P_6, out bool P_7, out bool P_8, out bool P_9)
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
	}
}

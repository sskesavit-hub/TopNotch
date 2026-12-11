using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace X;

public  struct Xk(string P_0, string P_1, bool P_2) : IEquatable<Xk>
{
	[CompilerGenerated]
	private  string vdz = P_0;

	[CompilerGenerated]
	private  string vdG = P_1;

	[CompilerGenerated]
	private  bool vdP = P_2;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return vdz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vdz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vdG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vdG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vdP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vdP = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GM());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
		P_0.Append((object?)o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GD());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xk P_0, Xk P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xk P_0, Xk P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(vdz) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vdG)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vdP);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xk)
		{
			return Equals((Xk)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xk P_0)
	{
		if (EqualityComparer<string>.Default.Equals(vdz, P_0.vdz) && EqualityComparer<string>.Default.Equals(vdG, P_0.vdG))
		{
			return EqualityComparer<bool>.Default.Equals(vdP, P_0.vdP);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out bool P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public sealed class XK : Exception
{
	public XK(string P_0)
		: base(P_0)
	{
	}

	public XK(string P_0, Exception P_1)
		: base(P_0, P_1)
	{
	}
}

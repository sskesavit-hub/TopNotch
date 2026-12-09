using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct WW(string P_0, long P_1, double P_2) : IEquatable<WW>
{
	[CompilerGenerated]
	private  string gR = P_0;

	[CompilerGenerated]
	private  long gQ = P_1;

	[CompilerGenerated]
	private  double gE = P_2;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return gR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		gR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return gQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		gQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return gE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		gE = P_0;
	}

	[SpecialName]
	public bool Q()
	{
		return R() <= 0.0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iv());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xz());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cZ());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iR());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iQ());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WW P_0, WW P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WW P_0, WW P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(gR) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(gQ)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(gE);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WW)
		{
			return Equals((WW)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WW P_0)
	{
		if (EqualityComparer<string>.Default.Equals(gR, P_0.gR) && EqualityComparer<long>.Default.Equals(gQ, P_0.gQ))
		{
			return EqualityComparer<double>.Default.Equals(gE, P_0.gE);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out long P_1, out double P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct WZ(string P_0, long P_1, double P_2) : IEquatable<WZ>
{
	[CompilerGenerated]
	private  string ge = P_0;

	[CompilerGenerated]
	private  long gt = P_1;

	[CompilerGenerated]
	private  double gw = P_2;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return ge;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ge = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return gt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		gt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return gw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		gw = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iC());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UH());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WZ P_0, WZ P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WZ P_0, WZ P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(ge) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(gt)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(gw);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WZ)
		{
			return Equals((WZ)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WZ P_0)
	{
		if (EqualityComparer<string>.Default.Equals(ge, P_0.ge) && EqualityComparer<long>.Default.Equals(gt, P_0.gt))
		{
			return EqualityComparer<double>.Default.Equals(gw, P_0.gw);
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

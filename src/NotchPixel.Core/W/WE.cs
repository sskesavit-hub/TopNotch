using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct WE(string P_0, long P_1) : IEquatable<WE>
{
	[CompilerGenerated]
	private  string go = P_0;

	[CompilerGenerated]
	private  long gv = P_1;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return go;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		go = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return gv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		gv = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.io());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wG());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cZ());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WE P_0, WE P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WE P_0, WE P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(go) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(gv);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WE)
		{
			return Equals((WE)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WE P_0)
	{
		if (EqualityComparer<string>.Default.Equals(go, P_0.go))
		{
			return EqualityComparer<long>.Default.Equals(gv, P_0.gv);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out long P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public static class We
{
	public const double gG = 1.75;

	public static double o(double P_0, int P_1)
	{
		return Math.Clamp((P_0 > 0.0) ? P_0 : ((double)((P_1 > 0) ? P_1 : 100) / 100.0), 1.0, 1.75);
	}

	public static bool o(bool? P_0, bool P_1)
	{
		return P_0 ?? P_1;
	}

	public static float o(float P_0, bool P_1)
	{
		if (!P_1)
		{
			return P_0;
		}
		return P_0 * 2f;
	}
}

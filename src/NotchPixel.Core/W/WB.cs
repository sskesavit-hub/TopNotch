using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct WB(string P_0, long P_1) : IEquatable<WB>
{
	[CompilerGenerated]
	private  string gD = P_0;

	[CompilerGenerated]
	private  long gF = P_1;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return gD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		gD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return gF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		gF = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iZ());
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
	public static bool operator !=(WB P_0, WB P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WB P_0, WB P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(gD) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(gF);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WB)
		{
			return Equals((WB)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WB P_0)
	{
		if (EqualityComparer<string>.Default.Equals(gD, P_0.gD))
		{
			return EqualityComparer<long>.Default.Equals(gF, P_0.gF);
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

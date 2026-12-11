using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Activities;

namespace W;

public  struct WD(Sensor P_0, string P_1) : IEquatable<WD>
{
	[CompilerGenerated]
	private  Sensor gV = P_0;

	[CompilerGenerated]
	private  string gs = P_1;

	[SpecialName]
	[CompilerGenerated]
	public Sensor o()
	{
		return gV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Sensor P_0)
	{
		gV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return gs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		gs = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ij());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.@in());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fa());
		P_0.Append((object?)v());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WD P_0, WD P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WD P_0, WD P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Sensor>.Default.GetHashCode(gV) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(gs);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WD)
		{
			return Equals((WD)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WD P_0)
	{
		if (EqualityComparer<Sensor>.Default.Equals(gV, P_0.gV))
		{
			return EqualityComparer<string>.Default.Equals(gs, P_0.gs);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out Sensor P_0, out string P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

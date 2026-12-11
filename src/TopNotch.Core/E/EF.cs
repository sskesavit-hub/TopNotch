using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public  struct EF(long P_0, double P_1, double P_2) : IEquatable<EF>
{
	[CompilerGenerated]
	private  long Mc = P_0;

	[CompilerGenerated]
	private  double Mh = P_1;

	[CompilerGenerated]
	private  double MI = P_2;

	[SpecialName]
	[CompilerGenerated]
	public long o()
	{
		return Mc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		Mc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return Mh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		Mh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return MI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		MI = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uR());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uv());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uQ());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uE());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EF P_0, EF P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EF P_0, EF P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<long>.Default.GetHashCode(Mc) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Mh)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(MI);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is EF)
		{
			return Equals((EF)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(EF P_0)
	{
		if (EqualityComparer<long>.Default.Equals(Mc, P_0.Mc) && EqualityComparer<double>.Default.Equals(Mh, P_0.Mh))
		{
			return EqualityComparer<double>.Default.Equals(MI, P_0.MI);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out long P_0, out double P_1, out double P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public static class Ef
{
	public static double? o(double P_0)
	{
		if (!double.IsFinite(P_0) || !(P_0 >= 0.0))
		{
			return null;
		}
		return Math.Min(P_0, 100.0);
	}

	public static double? o(ulong P_0, ulong P_1, ulong P_2)
	{
		ulong num = P_1 + P_2;
		if (num == 0L || P_0 > num)
		{
			return null;
		}
		return Math.Clamp(100.0 * (double)(num - P_0) / (double)num, 0.0, 100.0);
	}

	public static double o(ulong P_0, ulong P_1)
	{
		if (P_0 == 0L)
		{
			return 0.0;
		}
		ulong num = ((P_1 >= P_0) ? 0 : (P_0 - P_1));
		return 100.0 * (double)num / (double)P_0;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public  struct RU(float P_0, float P_1, float P_2, float P_3) : IEquatable<RU>
{
	[CompilerGenerated]
	private  float km = P_0;

	[CompilerGenerated]
	private  float kz = P_1;

	[CompilerGenerated]
	private  float kG = P_2;

	[CompilerGenerated]
	private  float kP = P_3;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return km;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		km = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return kz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		kz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return kG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		kG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return kP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(float P_0)
	{
		kP = P_0;
	}

	public bool o(float P_0, float P_1)
	{
		if (P_0 >= o() && P_0 <= R() && P_1 >= v())
		{
			return P_1 <= Q();
		}
		return false;
	}

	public RU E(float P_0)
	{
		return new RU(o() - P_0, v() - P_0, R() + P_0, Q() + P_0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.@as());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BM());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BD());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BF());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bx());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RU P_0, RU P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RU P_0, RU P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<float>.Default.GetHashCode(km) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(kz)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(kG)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(kP);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RU)
		{
			return Equals((RU)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RU P_0)
	{
		if (EqualityComparer<float>.Default.Equals(km, P_0.km) && EqualityComparer<float>.Default.Equals(kz, P_0.kz) && EqualityComparer<float>.Default.Equals(kG, P_0.kG))
		{
			return EqualityComparer<float>.Default.Equals(kP, P_0.kP);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1, out float P_2, out float P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public static class Ru
{
	public const string BX = "fluid";

	public const string BZ = "balanced";

	public const string BN = "saver";

	public const string Bl = "balanced";

	private const double BC = 61.0;

	public static int o(string P_0, double P_1, bool P_2, bool P_3 = false)
	{
		if ((!P_3 && !v(P_0, P_2)) || P_1 <= 61.0 || double.IsNaN(P_1))
		{
			return 1;
		}
		return Math.Clamp((int)Math.Ceiling(P_1 / 61.0), 1, 4);
	}

	public static double o(string P_0, bool P_1 = false)
	{
		if (P_1)
		{
			return 0.05;
		}
		double result;
		if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ab())
		{
			result = 1.0 / 60.0;
		}
		else
		{
			result = ((!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aj())) ? (1.0 / 30.0) : 0.05);
		}
		return result;
	}

	private static bool v(string P_0, bool P_1)
	{
		if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ab()))
		{
			if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aj())
			{
				return true;
			}
			return P_1;
		}
		return false;
	}
}

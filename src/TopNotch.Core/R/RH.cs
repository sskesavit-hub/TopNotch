using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public  struct RH(double P_0, double P_1, double P_2) : IEquatable<RH>
{
	[CompilerGenerated]
	private  double ky = P_0;

	[CompilerGenerated]
	private  double kr = P_1;

	[CompilerGenerated]
	private  double kT = P_2;

	public const int kq = 150;

	public const int ki = 0;

	public const int kb = 1500;

	public const double kj = 0.4;

	public const double kn = 0.6;

	public const double kJ = 0.2;

	[SpecialName]
	[CompilerGenerated]
	public double o()
	{
		return ky;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		ky = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return kr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		kr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return kT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(double P_0)
	{
		kT = P_0;
	}

	[SpecialName]
	public double Q()
	{
		return v();
	}

	public static RH o(int P_0)
	{
		double num = (double)Math.Clamp(P_0, 0, 1500) / 1000.0;
		return new RH(num, Math.Max(num, 0.4), Math.Max(num, 0.6));
	}

	public static bool o(double P_0, double P_1, bool P_2)
	{
		if (!P_2)
		{
			return P_1 - P_0 >= 0.2;
		}
		return true;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aI());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.au());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aS());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aK());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aV());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RH P_0, RH P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RH P_0, RH P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<double>.Default.GetHashCode(ky) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(kr)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(kT);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RH)
		{
			return Equals((RH)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RH P_0)
	{
		if (EqualityComparer<double>.Default.Equals(ky, P_0.ky) && EqualityComparer<double>.Default.Equals(kr, P_0.kr))
		{
			return EqualityComparer<double>.Default.Equals(kT, P_0.kT);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out double P_0, out double P_1, out double P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public  struct Rh(float P_0, float P_1) : IEquatable<Rh>
{
	[CompilerGenerated]
	private  float BW = P_0;

	[CompilerGenerated]
	private  float Bk = P_1;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return BW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		BW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Bk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		Bk = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ai());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xX());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xZ());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rh P_0, Rh P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rh P_0, Rh P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(BW) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Bk);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Rh)
		{
			return Equals((Rh)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Rh P_0)
	{
		if (EqualityComparer<float>.Default.Equals(BW, P_0.BW))
		{
			return EqualityComparer<float>.Default.Equals(Bk, P_0.Bk);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

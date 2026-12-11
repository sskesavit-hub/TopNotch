using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public  struct RF(bool P_0, bool P_1, bool P_2, bool P_3) : IEquatable<RF>
{
	[CompilerGenerated]
	private  bool kv = P_0;

	[CompilerGenerated]
	private  bool kR = P_1;

	[CompilerGenerated]
	private  bool kQ = P_2;

	[CompilerGenerated]
	private  bool kE = P_3;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return kv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		kv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return kR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		kR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return kQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		kQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return kE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		kE = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aC());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aM());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aD());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aF());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ax());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RF P_0, RF P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RF P_0, RF P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<bool>.Default.GetHashCode(kv) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(kR)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(kQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(kE);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RF)
		{
			return Equals((RF)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RF P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(kv, P_0.kv) && EqualityComparer<bool>.Default.Equals(kR, P_0.kR) && EqualityComparer<bool>.Default.Equals(kQ, P_0.kQ))
		{
			return EqualityComparer<bool>.Default.Equals(kE, P_0.kE);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out bool P_2, out bool P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public static class Rf
{
	public const string kf = "relaxed";

	public const string kA = "normal";

	public const string kd = "quick";

	public static float o(string? P_0)
	{
		if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ac()))
		{
			if (P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ah())
			{
				return 0.75f;
			}
			return 1f;
		}
		return 1.45f;
	}
}

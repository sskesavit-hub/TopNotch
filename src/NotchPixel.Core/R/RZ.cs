using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public  struct RZ(string P_0, string P_1, string P_2, string P_3, string P_4) : IEquatable<RZ>
{
	[CompilerGenerated]
	private  string Wd = P_0;

	[CompilerGenerated]
	private  string WO = P_1;

	[CompilerGenerated]
	private  string WH = P_2;

	[CompilerGenerated]
	private  string WU = P_3;

	[CompilerGenerated]
	private  string Wc = P_4;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return Wd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Wd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return WO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		WO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return WH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		WH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return WU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		WU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return Wc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		Wc = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pU());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pc());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ph());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pI());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pu());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZM());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RZ P_0, RZ P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RZ P_0, RZ P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<string>.Default.GetHashCode(Wd) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WO)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WH)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WU)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Wc);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RZ)
		{
			return Equals((RZ)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RZ P_0)
	{
		if (EqualityComparer<string>.Default.Equals(Wd, P_0.Wd) && EqualityComparer<string>.Default.Equals(WO, P_0.WO) && EqualityComparer<string>.Default.Equals(WH, P_0.WH) && EqualityComparer<string>.Default.Equals(WU, P_0.WU))
		{
			return EqualityComparer<string>.Default.Equals(Wc, P_0.Wc);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out string P_3, out string P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}
public  struct Rz(TimeSpan P_0, TimeSpan P_1, DateTimeOffset? P_2, bool P_3, double P_4 = 1.0) : IEquatable<Rz>
{
	[CompilerGenerated]
	private  TimeSpan XS = P_0;

	[CompilerGenerated]
	private  TimeSpan XK = P_1;

	[CompilerGenerated]
	private  DateTimeOffset? XV = P_2;

	[CompilerGenerated]
	private  bool Xs = P_3;

	[CompilerGenerated]
	private  double XY = P_4;

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan o()
	{
		return XS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TimeSpan P_0)
	{
		XS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan v()
	{
		return XK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(TimeSpan P_0)
	{
		XK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? R()
	{
		return XV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset? P_0)
	{
		XV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return Xs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Xs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return XY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		XY = P_0;
	}

	public bool o(Rz P_0)
	{
		if (o() == P_0.o() && v() == P_0.v())
		{
			DateTimeOffset? dateTimeOffset = R();
			DateTimeOffset? dateTimeOffset2 = P_0.R();
			if (dateTimeOffset.HasValue != dateTimeOffset2.HasValue)
			{
				return false;
			}
			if (!dateTimeOffset.HasValue)
			{
				return true;
			}
			return dateTimeOffset.GetValueOrDefault() == dateTimeOffset2.GetValueOrDefault();
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wC());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wk());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wB());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wM());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wZ());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wN());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rz P_0, Rz P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rz P_0, Rz P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<TimeSpan>.Default.GetHashCode(XS) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(XK)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(XV)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Xs)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(XY);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Rz)
		{
			return Equals((Rz)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Rz P_0)
	{
		if (EqualityComparer<TimeSpan>.Default.Equals(XS, P_0.XS) && EqualityComparer<TimeSpan>.Default.Equals(XK, P_0.XK) && EqualityComparer<DateTimeOffset?>.Default.Equals(XV, P_0.XV) && EqualityComparer<bool>.Default.Equals(Xs, P_0.Xs))
		{
			return EqualityComparer<double>.Default.Equals(XY, P_0.XY);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out TimeSpan P_0, out TimeSpan P_1, out DateTimeOffset? P_2, out bool P_3, out double P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}

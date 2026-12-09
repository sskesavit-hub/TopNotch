using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public static class RM
{
	public static bool o(bool P_0, bool P_1, bool P_2)
	{
		return !P_0 | P_1 | P_2;
	}

	public static int o(bool P_0, bool P_1, int P_2, int P_3)
	{
		if (!(!P_0 | P_1))
		{
			if (P_2 == 0)
			{
				return P_3;
			}
			return P_2;
		}
		return 0;
	}
}
public  struct Rm(TimeSpan P_0, TimeSpan P_1, DateTimeOffset P_2, bool P_3, double P_4 = 1.0) : IEquatable<Rm>
{
	[CompilerGenerated]
	private  TimeSpan XH = P_0;

	[CompilerGenerated]
	private  TimeSpan XU = P_1;

	[CompilerGenerated]
	private  DateTimeOffset Xc = P_2;

	[CompilerGenerated]
	private  bool Xh = P_3;

	[CompilerGenerated]
	private  double XI = P_4;

	public static readonly Rm Xu = new Rm(TimeSpan.Zero, TimeSpan.Zero, DateTimeOffset.MinValue, false);

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan o()
	{
		return XH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TimeSpan P_0)
	{
		XH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan v()
	{
		return XU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(TimeSpan P_0)
	{
		XU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset R()
	{
		return Xc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		Xc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return Xh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Xh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return XI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		XI = P_0;
	}

	[SpecialName]
	public bool W()
	{
		return v() > TimeSpan.Zero;
	}

	public TimeSpan v(DateTimeOffset P_0)
	{
		TimeSpan timeSpan = o();
		if (Q())
		{
			TimeSpan timeSpan2 = P_0 - R();
			if (timeSpan2 > TimeSpan.Zero)
			{
				timeSpan += timeSpan2 * k();
			}
		}
		if (W() && timeSpan > v())
		{
			timeSpan = v();
		}
		if (timeSpan < TimeSpan.Zero)
		{
			timeSpan = TimeSpan.Zero;
		}
		return timeSpan;
	}

	public static Rm o(Rm P_0, Rz? P_1, Rz P_2, DateTimeOffset P_3)
	{
		if (P_1.HasValue)
		{
			Rz valueOrDefault = P_1.GetValueOrDefault();
			if (P_2.o(valueOrDefault))
			{
				if (P_0.Q() == P_2.Q() && P_0.E().Equals(P_2.E()))
				{
					return P_0;
				}
				return new Rm(P_0.v(P_3), P_2.v(), P_3, P_2.Q(), P_2.E());
			}
		}
		return new Rm(P_2.o(), P_2.v(), P_2.R() ?? P_3, P_2.Q(), P_2.E());
	}

	[SpecialName]
	private double k()
	{
		if (!double.IsFinite(E()) || !(E() >= 0.0))
		{
			return 1.0;
		}
		return E();
	}

	public double R(DateTimeOffset P_0)
	{
		if (!W())
		{
			return 0.0;
		}
		return Math.Clamp(v(P_0) / v(), 0.0, 1.0);
	}

	public static string R(TimeSpan P_0)
	{
		if (P_0 < TimeSpan.Zero)
		{
			P_0 = TimeSpan.Zero;
		}
		if (!(P_0.TotalHours >= 1.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Minutes);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Seconds, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler2.AppendFormatted((int)P_0.TotalHours);
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Minutes, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0.Seconds, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wW());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wX());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wZ());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wN());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wl());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rm P_0, Rm P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rm P_0, Rm P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<TimeSpan>.Default.GetHashCode(XH) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(XU)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(Xc)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Xh)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(XI);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Rm)
		{
			return Equals((Rm)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Rm P_0)
	{
		if (EqualityComparer<TimeSpan>.Default.Equals(XH, P_0.XH) && EqualityComparer<TimeSpan>.Default.Equals(XU, P_0.XU) && EqualityComparer<DateTimeOffset>.Default.Equals(Xc, P_0.Xc) && EqualityComparer<bool>.Default.Equals(Xh, P_0.Xh))
		{
			return EqualityComparer<double>.Default.Equals(XI, P_0.XI);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out TimeSpan P_0, out TimeSpan P_1, out DateTimeOffset P_2, out bool P_3, out double P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}

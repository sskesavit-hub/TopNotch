using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public sealed class Wv
{
	private const double pT = 3.0;

	private double pq;

	private double pi;

	private bool pb;

	[CompilerGenerated]
	private bool pj;

	[CompilerGenerated]
	private TimeSpan? pn;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return pj;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		pj = P_0;
	}

	[SpecialName]
	public bool v()
	{
		return pb;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan? R()
	{
		return pn;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(TimeSpan? P_0)
	{
		pn = P_0;
	}

	public void o(bool P_0, double P_1)
	{
		pb = P_0;
		if (P_0)
		{
			if (!o())
			{
				o(true);
				pq = P_1;
				o(null);
			}
			pi = P_1;
		}
		else if (o() && !(P_1 - pi < 3.0))
		{
			o(false);
			o((TimeSpan?)TimeSpan.FromSeconds(Math.Max(0.0, pi - pq)));
		}
	}

	public TimeSpan o(double P_0)
	{
		if (!o())
		{
			return TimeSpan.Zero;
		}
		return TimeSpan.FromSeconds(Math.Max(0.0, P_0 - pq));
	}

	public static string o(TimeSpan P_0)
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
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using o;

namespace W;

public static class Wl
{
	public static y? o(IReadOnlyList<y> P_0, DateTimeOffset P_1)
	{
		y y2 = null;
		foreach (y item in P_0)
		{
			if (!item.E() && !(item.R() > P_1) && !(item.Q() <= P_1) && ((object)y2 == null || item.Q() < y2.Q()))
			{
				y2 = item;
			}
		}
		return y2;
	}

	public static string o(TimeSpan P_0)
	{
		if (P_0 <= TimeSpan.Zero)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iI();
		}
		int num = (int)Math.Ceiling(P_0.TotalMinutes);
		if (num < 60)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iu());
			defaultInterpolatedStringHandler.AppendFormatted(Math.Max(1, num));
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iS());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		int value = num / 60;
		int num2 = num % 60;
		if (num2 != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iu());
			defaultInterpolatedStringHandler2.AppendFormatted(value);
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iK());
			defaultInterpolatedStringHandler2.AppendFormatted(num2);
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iS());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(10, 1);
		defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iu());
		defaultInterpolatedStringHandler3.AppendFormatted(value);
		defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iV());
		return defaultInterpolatedStringHandler3.ToStringAndClear();
	}
}

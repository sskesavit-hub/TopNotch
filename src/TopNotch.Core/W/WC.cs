using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public static class WC
{
	public static string o(int P_0)
	{
		if (P_0 < 0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		int num = Math.Max(1, (int)Math.Round((double)P_0 / 60.0));
		if (num < 60)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 1);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.@is());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		int value = num / 60;
		int num2 = num % 60;
		if (num2 != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(12, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(value);
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iK());
			defaultInterpolatedStringHandler2.AppendFormatted(num2);
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.@is());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(7, 1);
		defaultInterpolatedStringHandler3.AppendFormatted(value);
		defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iY());
		return defaultInterpolatedStringHandler3.ToStringAndClear();
	}
}

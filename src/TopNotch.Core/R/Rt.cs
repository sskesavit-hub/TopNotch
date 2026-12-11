using System;
using System.Runtime.CompilerServices;

namespace R;

public sealed class Rt(long P_0)
{
	[CompilerGenerated]
	private long kF = P_0;

	private long? kx;

	public long o(long P_0, int P_1)
	{
		long? num = kx;
		long num2;
		if (num.HasValue)
		{
			long valueOrDefault = num.GetValueOrDefault();
			if (Math.Abs(P_0 - valueOrDefault) < kF)
			{
				num2 = valueOrDefault;
				goto IL_0051;
			}
		}
		num2 = P_0;
		goto IL_0051;
		IL_0051:
		long num3 = num2;
		kx = num3 + P_1;
		return num3;
	}
}
public static class RT
{
	public static float o(bool P_0, bool P_1, bool P_2, float P_3, float P_4, float P_5)
	{
		return ((!P_0) ? (P_2 ? 1f : P_4) : (P_1 ? P_3 : 0f)) * (1f - P_5);
	}
}

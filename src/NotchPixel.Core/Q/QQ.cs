using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NotchPixel.Core.Media;

namespace Q;

public static class QQ
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o wd = new o();

		public static Func<QR, bool> wO;

		public static Func<QR, bool> wH;

		internal bool o__dup394(QR P_0)
		{
			return P_0.v() == PlaybackState.Playing;
		}

		internal bool v(QR P_0)
		{
			return true;
		}
	}

	public static int o__dup392(IReadOnlyList<QR> P_0, string P_1, string P_2)
	{
		if (P_0.Count == 0)
		{
			return -1;
		}
		int num = o__dup393(P_0, P_1, (QR qR) => qR.v() == PlaybackState.Playing);
		if (num >= 0)
		{
			return num;
		}
		for (int num2 = 0; num2 < P_0.Count; num2++)
		{
			if (P_0[num2].o() == P_2 && !P_0[num2].W())
			{
				return num2;
			}
		}
		int num3 = -1;
		for (int num4 = 0; num4 < P_0.Count; num4++)
		{
			if (!P_0[num4].W() && (num3 < 0 || P_0[num4].k() > P_0[num3].k()))
			{
				num3 = num4;
			}
		}
		if (num3 >= 0)
		{
			return num3;
		}
		int num5 = o__dup393(P_0, P_1, delegate
		{
			return true;
		});
		if (num5 < 0)
		{
			return 0;
		}
		return num5;
	}

	private static int o__dup393(IReadOnlyList<QR> P_0, string P_1, Func<QR, bool> P_2)
	{
		int num = -1;
		for (int i = 0; i < P_0.Count; i++)
		{
			if (P_2(P_0[i]))
			{
				if (P_0[i].o() == P_1)
				{
					return i;
				}
				if (num < 0)
				{
					num = i;
				}
			}
		}
		return num;
	}
}
public static class Qq
{
	public const int lf = 120;

	public const float lA = 14f;

	public static (int Steps, int Carry) o(int P_0, int P_1)
	{
		if (P_0 != 0 && P_1 != 0 && Math.Sign(P_0) != Math.Sign(P_1))
		{
			P_0 = 0;
		}
		int num = P_0 + P_1;
		int num2 = num / 120;
		return (Steps: -num2, Carry: num - num2 * 120);
	}

	public static int o(float P_0)
	{
		if (float.IsFinite(P_0) && !(MathF.Abs(P_0) < 14f))
		{
			if (!(P_0 < 0f))
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}
}

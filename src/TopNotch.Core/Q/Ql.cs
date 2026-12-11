using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Q;

public static class Ql
{
	[CompilerGenerated]
	private sealed class o
	{
		public float wy;

		internal float o__dup311(int P_0)
		{
			return MathF.Abs((float)P_0 - wy);
		}
	}

	public const float ZA = 3.2f;

	private const float Zd = 0.72f;

	private const float ZO = 0.24f;

	private const float ZH = 0.78f;

	public static QN o__dup309(float P_0)
	{
		float num = MathF.Abs(P_0);
		float num2 = MathF.Min(num, 1f);
		float num3 = MathF.Max(num - 1f, 0f);
		float num4 = (float)MathF.Sign(P_0) * (0.72f * num2 + 0.24f * num3);
		float num5 = 1f - 0.22000003f * num2 - 0.04f * num3;
		float num6 = Math.Clamp(P_0, -1f, 1f);
		float num7 = Math.Clamp(1f - 0.22f * num3 - ((num > 2.2f) ? (num - 2.2f) : 0f), 0f, 1f);
		return new QN(num4, num5, num6, num7);
	}

	public static IReadOnlyList<int> o__dup310(int P_0, float P_1)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < P_0; i++)
		{
			if (MathF.Abs((float)i - P_1) < 3.2f)
			{
				list.Add(i);
			}
		}
		List<int> list2 = new List<int>();
		list2.AddRange(list.OrderByDescending((int num) => MathF.Abs((float)num - P_1)));
		return new _003C_003Ez__ReadOnlyList<int>(list2);
	}
}
public static class QL
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o fk = new o();

		public static Func<QY, bool> fB;

		public static Func<QY, bool> fX;

		internal bool o__dup318(QY P_0)
		{
			if (P_0.E() && P_0.R())
			{
				return !P_0.Q();
			}
			return false;
		}

		internal bool v(QY P_0)
		{
			bool flag = P_0.E() && !P_0.Q();
			if (flag)
			{
				uint num = P_0.v();
				bool flag2 = ((num == 24 || num == 131) ? true : false);
				flag = !flag2;
			}
			return flag;
		}
	}

	public const double lX = 5.0;

	private const uint lZ = 24u;

	private const uint lN = 131u;

	public static IReadOnlyList<QY> o__dup316(IReadOnlyList<QY> P_0)
	{
		List<QY> list = P_0.Where((QY qY) => qY.E() && qY.R() && !qY.Q()).ToList();
		if (list.Count > 0)
		{
			return list;
		}
		return P_0.Where((QY qY) =>
		{
			bool flag = qY.E() && !qY.Q();
			if (flag)
			{
				uint num = qY.v();
				bool flag2 = ((num == 24 || num == 131) ? true : false);
				flag = !flag2;
			}
			return flag;
		}).ToList();
	}

	public static (double Down, double Up) o__dup317(IReadOnlyList<QY> P_0, IReadOnlyList<QY> P_1, double P_2)
	{
		if (!(P_2 > 0.0) || P_2 > 5.0)
		{
			return (Down: 0.0, Up: 0.0);
		}
		ulong num = 0uL;
		ulong num2 = 0uL;
		foreach (QY item in P_1)
		{
			foreach (QY item2 in P_0)
			{
				if (item2.o() == item.o())
				{
					if (item.W() >= item2.W())
					{
						num += item.W() - item2.W();
					}
					if (item.k() >= item2.k())
					{
						num2 += item.k() - item2.k();
					}
					break;
				}
			}
		}
		return (Down: (double)num / P_2, Up: (double)num2 / P_2);
	}
}

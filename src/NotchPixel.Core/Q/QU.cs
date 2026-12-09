using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Q;

public static class QU
{
	[CompilerGenerated]
	private sealed class o
	{
		public QH fv;

		internal double o__dup462(QH P_0)
		{
			return R(fv, P_0);
		}
	}

	public static QH o__dup460(QH P_0, QH P_1)
	{
		return new QH(P_0.o() - P_1.o(), P_0.v() - P_1.v(), P_0.R(), P_0.Q());
	}

	public static QH o__dup461(QH P_0, IReadOnlyList<QH> P_1)
	{
		QH? qH = null;
		foreach (QH item in P_1)
		{
			if (!(Q(P_0, item) <= 0.0))
			{
				QH value;
				if (qH.HasValue)
				{
					QH valueOrDefault = qH.GetValueOrDefault();
					value = v(valueOrDefault, item);
				}
				else
				{
					value = item;
				}
				qH = value;
			}
		}
		if (qH.HasValue)
		{
			return qH.GetValueOrDefault();
		}
		if (P_1.Count != 0)
		{
			return P_1.MinBy((QH qH2) => R(P_0, qH2));
		}
		return P_0;
	}

	private static QH v(QH P_0, QH P_1)
	{
		int num = Math.Min(P_0.o(), P_1.o());
		int num2 = Math.Min(P_0.v(), P_1.v());
		return new QH(num, num2, Math.Max(P_0.E(), P_1.E()) - num, Math.Max(P_0.W(), P_1.W()) - num2);
	}

	private static double R(QH P_0, QH P_1)
	{
		double num = Math.Max(0, Math.Max(P_1.o() - P_0.E(), P_0.o() - P_1.E()));
		double num2 = Math.Max(0, Math.Max(P_1.v() - P_0.W(), P_0.v() - P_1.W()));
		return num * num + num2 * num2;
	}

	public static double Q(QH P_0, QH P_1)
	{
		if (P_0.R() <= 0 || P_0.Q() <= 0)
		{
			return 0.0;
		}
		int num = Math.Max(0, Math.Min(P_0.E(), P_1.E()) - Math.Max(P_0.o(), P_1.o()));
		int num2 = Math.Max(0, Math.Min(P_0.W(), P_1.W()) - Math.Max(P_0.v(), P_1.v()));
		return (double)num * (double)num2 / ((double)P_0.R() * (double)P_0.Q());
	}
}
public static class Qu
{
	public const double Nb = 1.5;

	public static bool o(bool P_0, bool P_1)
	{
		if (!P_0)
		{
			return !P_1;
		}
		return false;
	}

	public static QI o(QI P_0, in Qh input)
	{
		double? num = (input.Q() ? new double?(P_0.R() ?? input.k()) : ((double?)null));
		bool flag = input.Q() && (P_0.Q() || (!input.E() && input.W()) || input.k() - num >= 1.5);
		if (!input.R())
		{
			return new QI(false, 0.0, num, flag);
		}
		if (input.E())
		{
			return new QI(true, input.k(), num, flag);
		}
		if (P_0.o() && (input.W() || input.k() - P_0.v() >= 1.5))
		{
			return new QI(false, 0.0, num, flag);
		}
		QI result = P_0;
		result.o(num);
		result.v(flag);
		return result;
	}

	public static bool v(QI P_0, in Qh input)
	{
		if (o(input.o(), input.v()) && (!input.R() || (!input.E() && !P_0.o())))
		{
			if (input.Q())
			{
				return !P_0.Q();
			}
			return false;
		}
		return true;
	}

	public static bool o(QI P_0, in Qh input, double P_2)
	{
		if (o(input.o(), input.v()) && (input.E() || P_0.o()))
		{
			return input.k() - P_2 >= 1.5;
		}
		return true;
	}

	public static bool o(bool P_0, bool P_1, bool P_2)
	{
		if (!P_1)
		{
			if (P_0)
			{
				return !P_2;
			}
			return false;
		}
		return true;
	}

	public static bool v(bool P_0, bool P_1, bool P_2)
	{
		if (P_1 && !P_0)
		{
			return !P_2;
		}
		return false;
	}
}

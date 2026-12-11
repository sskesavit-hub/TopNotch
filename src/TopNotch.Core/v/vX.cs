using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public  struct vX(double P_0, double P_1, double P_2, double P_3) : IEquatable<vX>
{
	[CompilerGenerated]
	private  double Ri = P_0;

	[CompilerGenerated]
	private  double Rb = P_1;

	[CompilerGenerated]
	private  double Rj = P_2;

	[CompilerGenerated]
	private  double Rn = P_3;

	[SpecialName]
	[CompilerGenerated]
	public double o()
	{
		return Ri;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		Ri = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return Rb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		Rb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return Rj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(double P_0)
	{
		Rj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return Rn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(double P_0)
	{
		Rn = P_0;
	}

	public static vX o(DateTime P_0, DayOfWeek P_1 = DayOfWeek.Monday)
	{
		double totalDays = P_0.TimeOfDay.TotalDays;
		double num = ((double)((P_0.DayOfWeek - P_1 + 7) % 7) + totalDays) / 7.0;
		double num2 = ((double)(P_0.Day - 1) + totalDays) / (double)DateTime.DaysInMonth(P_0.Year, P_0.Month);
		double num3 = ((double)(P_0.DayOfYear - 1) + totalDays) / (double)(DateTime.IsLeapYear(P_0.Year) ? 366 : 365);
		return new vX(totalDays, num, num2, num3);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bs());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vv());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BY());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BL());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.By());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vX P_0, vX P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vX P_0, vX P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<double>.Default.GetHashCode(Ri) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Rb)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Rj)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Rn);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vX)
		{
			return Equals((vX)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vX P_0)
	{
		if (EqualityComparer<double>.Default.Equals(Ri, P_0.Ri) && EqualityComparer<double>.Default.Equals(Rb, P_0.Rb) && EqualityComparer<double>.Default.Equals(Rj, P_0.Rj))
		{
			return EqualityComparer<double>.Default.Equals(Rn, P_0.Rn);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out double P_0, out double P_1, out double P_2, out double P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public static class vx
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o eP = new o();

		public static Func<vF, bool> to;

		public static Func<vF, bool> tv;

		public static Func<vF, bool> tR;

		public static Func<vF, bool> tQ;

		internal bool o__dup690(vF P_0)
		{
			return P_0.Q();
		}

		internal bool v(vF P_0)
		{
			return !P_0.Q();
		}

		internal bool R(vF P_0)
		{
			return !P_0.Q();
		}

		internal bool Q(vF P_0)
		{
			return P_0.Q();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string tE;

		internal bool o(vF P_0)
		{
			return P_0.v() == tE;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string tW;

		internal bool o(vF P_0)
		{
			return P_0.v() == tW;
		}

		internal vF v(vF P_0)
		{
			if (!(P_0.v() == tW))
			{
				return P_0;
			}
			vF vF2 = P_0.E();
			vF2.o(!P_0.Q());
			return vF2;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string tk;

		internal bool o(vF P_0)
		{
			return P_0.v() != tk;
		}
	}

	public const int QB = 30;

	private const int QX = 200;

	public static IReadOnlyList<vF> o__dup683(IReadOnlyList<vF> P_0, string P_1)
	{
		return o__dup685(P_0, P_1, o__dup684());
	}

	public static string o__dup684()
	{
		return Guid.NewGuid().ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kW()).Substring(0, 8);
	}

	public static IReadOnlyList<vF> o__dup685(IReadOnlyList<vF> P_0, string P_1, string P_2)
	{
		if (P_0.Any((vF vF3) => vF3.v() == P_2))
		{
			return P_0;
		}
		string text = P_1.Trim();
		if (text.Length == 0)
		{
			return P_0;
		}
		if (P_0.Count >= 30)
		{
			vF vF2 = P_0.FirstOrDefault((vF vF3) => vF3.Q());
			if ((object)vF2 == null)
			{
				return P_0;
			}
			P_0 = R__dup689(P_0, vF2.v());
		}
		if (text.Length > 200)
		{
			text = text.Substring(0, 200);
		}
		IReadOnlyList<vF> readOnlyList = P_0;
		int num = 0;
		vF[] array = new vF[1 + readOnlyList.Count];
		foreach (vF item in readOnlyList)
		{
			array[num] = item;
			num++;
		}
		array[num] = new vF(P_2, text);
		return new _003C_003Ez__ReadOnlyArray<vF>(array);
	}

	public static IReadOnlyList<vF> v__dup687(IReadOnlyList<vF> P_0, string P_1)
	{
		if (!P_0.Any((vF vF2) => vF2.v() == P_1))
		{
			return P_0;
		}
		List<vF> list = new List<vF>();
		list.AddRange(P_0.Select((vF vF2) =>
		{
			if (vF2.v() == P_1)
			{
				vF vF3 = vF2.E();
				vF3.o(!vF2.Q());
				return vF3;
			}
			return vF2;
		}));
		return new _003C_003Ez__ReadOnlyList<vF>(list);
	}

	public static IReadOnlyList<vF> R__dup689(IReadOnlyList<vF> P_0, string P_1)
	{
		List<vF> list = new List<vF>();
		list.AddRange(P_0.Where((vF vF2) => vF2.v() != P_1));
		return new _003C_003Ez__ReadOnlyList<vF>(list);
	}

	public static IReadOnlyList<vF> o__dup686(IReadOnlyList<vF> P_0)
	{
		List<vF> list = new List<vF>();
		list.AddRange(P_0.Where((vF vF2) => !vF2.Q()));
		return new _003C_003Ez__ReadOnlyList<vF>(list);
	}

	public static IReadOnlyList<vF> v__dup688(IReadOnlyList<vF> P_0)
	{
		List<vF> list = new List<vF>();
		list.AddRange(P_0.Where((vF vF2) => !vF2.Q()));
		list.AddRange(P_0.Where((vF vF2) => vF2.Q()));
		return new _003C_003Ez__ReadOnlyList<vF>(list);
	}
}

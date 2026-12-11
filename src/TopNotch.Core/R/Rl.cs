using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using W;

namespace R;

public sealed class Rl
{
	public const double Wh = 0.9;

	public const int WI = 32;

	private readonly HashSet<int> Wu = new HashSet<int>();

	private readonly Queue<int> WS = new Queue<int>();

	public static bool o(int P_0, int P_1, int P_2, int P_3)
	{
		if (!((double)P_0 < (double)P_2 * 0.9))
		{
			return (double)P_1 < (double)P_3 * 0.9;
		}
		return true;
	}

	public bool o(int P_0, bool P_1)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (!P_1)
		{
			return Wu.Contains(P_0);
		}
		if (Wu.Add(P_0))
		{
			WS.Enqueue(P_0);
			if (WS.Count > 32)
			{
				Wu.Remove(WS.Dequeue());
			}
		}
		return false;
	}
}
public  struct RL(Wp P_0, Wp P_1) : IEquatable<RL>
{
	[CompilerGenerated]
	private  Wp BT = P_0;

	[CompilerGenerated]
	private  Wp Bq = P_1;

	public const double Bi = 0.72;

	public const double Bb = 0.66;

	private const double Bj = 0.12;

	[SpecialName]
	[CompilerGenerated]
	public Wp o()
	{
		return BT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Wp P_0)
	{
		BT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wp v()
	{
		return Bq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Wp P_0)
	{
		Bq = P_0;
	}

	public static RL? o(IReadOnlyList<Wp> P_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		foreach (Wp item3 in P_0)
		{
			(double H, double S, double L) tuple = o((int)item3.o(), (int)item3.v(), (int)item3.R());
			double item = tuple.S;
			double item2 = tuple.L;
			double num5 = item * item * (1.0 - Math.Abs(item2 - 0.55) * 1.6);
			if (!(num5 <= 0.0))
			{
				num += (double)(int)item3.o() * num5;
				num2 += (double)(int)item3.v() * num5;
				num3 += (double)(int)item3.R() * num5;
				num4 += num5;
			}
		}
		if (num4 <= 0.0)
		{
			return null;
		}
		var (num6, num7, _) = o(num / num4, num2 / num4, num3 / num4);
		if (num7 < 0.12)
		{
			return null;
		}
		return new RL(v(num6, Math.Min(1.0, num7 * 1.1), 0.72), v(num6, Math.Min(1.0, num7 * 1.2), 0.66));
	}

	public static (double H, double S, double L) o(double P_0, double P_1, double P_2)
	{
		P_0 /= 255.0;
		P_1 /= 255.0;
		P_2 /= 255.0;
		double num = Math.Max(P_0, Math.Max(P_1, P_2));
		double num2 = Math.Min(P_0, Math.Min(P_1, P_2));
		double num3 = (num + num2) / 2.0;
		if (num - num2 < 1E-09)
		{
			return (H: 0.0, S: 0.0, L: num3);
		}
		double num4 = num - num2;
		double item = ((num3 > 0.5) ? (num4 / (2.0 - num - num2)) : (num4 / (num + num2)));
		double num5;
		if (num == P_0)
		{
			num5 = (P_1 - P_2) / num4 + (double)((P_1 < P_2) ? 6 : 0);
		}
		else
		{
			num5 = ((num != P_1) ? ((P_0 - P_1) / num4 + 4.0) : ((P_2 - P_0) / num4 + 2.0));
		}
		return (H: num5 * 60.0, S: item, L: num3);
	}

	public static Wp v(double P_0, double P_1, double P_2)
	{
		double num = (1.0 - Math.Abs(2.0 * P_2 - 1.0)) * P_1;
		double num2 = (P_0 % 360.0 + 360.0) % 360.0 / 60.0;
		double num3 = num * (1.0 - Math.Abs(num2 % 2.0 - 1.0));
		(double, double, double) tuple;
		if (num2 < 1.0)
		{
			tuple = (num, num3, 0.0);
		}
		else if (num2 < 2.0)
		{
			tuple = (num3, num, 0.0);
		}
		else if (num2 < 3.0)
		{
			tuple = (0.0, num, num3);
		}
		else if (num2 < 4.0)
		{
			tuple = (0.0, num3, num);
		}
		else
		{
			tuple = ((!(num2 < 5.0)) ? (num, 0.0, num3) : (num3, 0.0, num));
		}
		(double, double, double) tuple2 = tuple;
		double item = tuple2.Item1;
		double item2 = tuple2.Item2;
		double item3 = tuple2.Item3;
		double num4 = P_2 - num / 2.0;
		return new Wp(o(item + num4), o(item2 + num4), o(item3 + num4));
	}

	private static byte o(double P_0)
	{
		return (byte)Math.Clamp(Math.Round(P_0 * 255.0), 0.0, 255.0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eW());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ek());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eB());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RL P_0, RL P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RL P_0, RL P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Wp>.Default.GetHashCode(BT) * -1521134295 + EqualityComparer<Wp>.Default.GetHashCode(Bq);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RL)
		{
			return Equals((RL)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RL P_0)
	{
		if (EqualityComparer<Wp>.Default.Equals(BT, P_0.BT))
		{
			return EqualityComparer<Wp>.Default.Equals(Bq, P_0.Bq);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out Wp P_0, out Wp P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

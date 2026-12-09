using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public  struct vk(double P_0, double P_1, string P_2) : IEquatable<vk>
{
	[CompilerGenerated]
	private  double RL = P_0;

	[CompilerGenerated]
	private  double Ry = P_1;

	[CompilerGenerated]
	private  string Rr = P_2;

	[SpecialName]
	[CompilerGenerated]
	public double o()
	{
		return RL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		RL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return Ry;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		Ry = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Rr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Rr = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BA());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bd());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BO());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BH());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vk P_0, vk P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vk P_0, vk P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<double>.Default.GetHashCode(RL) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Ry)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Rr);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vk)
		{
			return Equals((vk)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vk P_0)
	{
		if (EqualityComparer<double>.Default.Equals(RL, P_0.RL) && EqualityComparer<double>.Default.Equals(Ry, P_0.Ry))
		{
			return EqualityComparer<string>.Default.Equals(Rr, P_0.Rr);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out double P_0, out double P_1, out string P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public static class vK
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o<o__tp1> where o__tp1 : notnull
	{
		public static readonly o<o__tp1> tO = new o<o__tp1>();

		public static Func<(o__tp1 pin, int rank), int> tH;

		public static Func<(o__tp1 pin, int rank), o__tp1> tU;

		internal int o__dup534((o__tp1 pin, int rank) p)
		{
			return p.rank;
		}

		internal o__tp1 v((o__tp1 pin, int rank) p)
		{
			return p.pin;
		}
	}

	[CompilerGenerated]
	private sealed class v<o> where o : notnull
	{
		public Dictionary<string, int> tc;

		public Func<o, string> th;

		public IReadOnlyList<string> tI;

		internal (o pin, int rank) o__dup542(o P_0, int P_1)
		{
			int value;
			return (pin: P_0, rank: tc.TryGetValue(th(P_0), out value) ? value : (tI.Count + P_1));
		}
	}

	public static int o__dup452(vj P_0, IReadOnlyList<int> P_1, float P_2)
	{
		int result = 0;
		float num = float.MaxValue;
		for (int i = 0; i < P_1.Count; i++)
		{
			vb vb2 = P_0.v()[P_1[i]];
			float num2 = MathF.Abs(P_2 - (vb2.v() + vb2.o().v() / 2f));
			if (!(num2 >= num))
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	public static IReadOnlyList<T> o__dup453<T>(IReadOnlyList<T> P_0, int P_1, int P_2)
	{
		if (P_1 < 0 || P_1 >= P_0.Count || P_2 < 0 || P_2 >= P_0.Count || P_1 == P_2)
		{
			return P_0;
		}
		List<T> list = P_0.ToList();
		T item = list[P_1];
		list.RemoveAt(P_1);
		list.Insert(P_2, item);
		return list;
	}

	public static IReadOnlyList<T> o__dup454<T>(IReadOnlyList<T> P_0, Func<T, string> P_1, IReadOnlyList<string> P_2)
	{
		Dictionary<string, int> tc = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < P_2.Count; i++)
		{
			tc.TryAdd(P_2[i], i);
		}
		return (from p in P_0.Select((T val, int num) => (pin: val, rank: tc.TryGetValue(P_1(val), out var value) ? value : (P_2.Count + num)))
			orderby p.rank
			select p.pin).ToArray();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public sealed class WR
{
	public  struct o(string P_0, int P_1, long P_2) : IEquatable<o>
	{
		[CompilerGenerated]
		private  string Oh = P_0;

		[CompilerGenerated]
		private  int OI = P_1;

		[CompilerGenerated]
		private  long Ou = P_2;

		[SpecialName]
		[CompilerGenerated]
		public string o__dup302()
		{
			return Oh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup303(string P_0)
		{
			Oh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int v()
		{
			return OI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup304(int P_0)
		{
			OI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long R()
		{
			return Ou;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup305(long P_0)
		{
			Ou = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jA());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup306(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup306(StringBuilder P_0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.n());
			P_0.Append((object?)o__dup302());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jd());
			P_0.Append(v().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jO());
			P_0.Append(R().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o P_0, o P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o P_0, o P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<string>.Default.GetHashCode(Oh) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OI)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Ou);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is o)
			{
				return Equals((o)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(o P_0)
		{
			if (EqualityComparer<string>.Default.Equals(Oh, P_0.Oh) && EqualityComparer<int>.Default.Equals(OI, P_0.OI))
			{
				return EqualityComparer<long>.Default.Equals(Ou, P_0.Ou);
			}
			return false;
		}

		[CompilerGenerated]
		public void o__dup307(out string P_0, out int P_1, out long P_2)
		{
			P_0 = o__dup302();
			P_1 = v();
			P_2 = R();
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<string, bool> OS;

		public static Func<string, string> OK;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R OV = new R();

		public static Func<o, bool> Os;

		public static Func<o, int> OY;

		public static Func<string, bool> OL;

		public static Func<KeyValuePair<string, long>, string> Oy;

		public static Func<o, string> Or;

		internal bool o(o P_0)
		{
			if (WR.o__dup299(P_0.o__dup302()))
			{
				return P_0.R() >= 0;
			}
			return false;
		}

		internal int v(o P_0)
		{
			return P_0.v();
		}

		internal bool o(string P_0)
		{
			return P_0.Length > 0;
		}

		internal string o(KeyValuePair<string, long> P_0)
		{
			return P_0.Key;
		}

		internal string R__dup308(o P_0)
		{
			return P_0.o__dup302();
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public long OT;

		public Dictionary<int, (string App, long Time, long LastEncoded)> Oq;

		public WR Oi;

		public Func<KeyValuePair<string, long>, bool> Ob;

		internal bool o(KeyValuePair<string, long> P_0)
		{
			return P_0.Value < OT;
		}

		internal bool o(o P_0)
		{
			long item = Oq[P_0.v()].LastEncoded;
			if (item != long.MinValue)
			{
				return item >= OT;
			}
			return false;
		}

		internal bool o(string P_0)
		{
			return !Oi.pG.ContainsKey(WF.v__dup154(P_0));
		}
	}

	public static readonly TimeSpan pJ = TimeSpan.FromSeconds(10L);

	private static readonly HashSet<string> pm = new HashSet<string>(StringComparer.Ordinal)
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qQ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qE(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qW(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.qk()
	};

	private readonly Dictionary<int, (string App, long Time, long LastEncoded)> pz = new Dictionary<int, (string, long, long)>();

	private readonly Dictionary<string, long> pG = new Dictionary<string, long>(StringComparer.Ordinal);

	[SpecialName]
	public int o__dup298()
	{
		return pz.Count;
	}

	public static bool o__dup299(string P_0)
	{
		return pm.Contains(WF.v__dup154(P_0));
	}

	public static IReadOnlyList<string> o__dup300(IReadOnlyList<string> P_0)
	{
		return WF.o__dup152(P_0.Where(o__dup299));
	}

	public IReadOnlyList<string> o__dup301(IEnumerable<o> P_0, IReadOnlyCollection<string> P_1, long P_2)
	{
		o[] array = P_0.Where((o o3) => o__dup299(o3.o__dup302()) && o3.R() >= 0).DistinctBy((o o3) => o3.v()).ToArray();
		Dictionary<int, (string App, long Time, long LastEncoded)> Oq = new Dictionary<int, (string, long, long)>();
		o[] array2 = array;
		int key;
		for (key = 0; key < array2.Length; key++)
		{
			o o2 = array2[key];
			string text = WF.v__dup154(o2.o__dup302());
			long item = long.MinValue;
			if (pz.TryGetValue(o2.v(), out (string, long, long) value) && value.Item1 == text && o2.R() >= value.Item2)
			{
				item = ((o2.R() > value.Item2) ? P_2 : value.Item3);
			}
			Oq[o2.v()] = (text, o2.R(), item);
		}
		pz.Clear();
		foreach (KeyValuePair<int, (string, long, long)> item3 in Oq)
		{
			item3.Deconstruct(out key, out var value2);
			int key2 = key;
			(string, long, long) value3 = value2;
			pz[key2] = value3;
		}
		long OT = P_2 - pJ.Ticks;
		foreach (string item4 in from text2 in P_1.Select(WF.v__dup154)
			where text2.Length > 0
			select text2)
		{
			pG[item4] = P_2;
		}
		string[] array3 = (from keyValuePair in pG
			where keyValuePair.Value < OT
			select keyValuePair.Key).ToArray();
		foreach (string key3 in array3)
		{
			pG.Remove(key3);
		}
		return WF.o__dup152(from o3 in array.Where((o o3) =>
			{
				long item2 = Oq[o3.v()].LastEncoded;
				return item2 != long.MinValue && item2 >= OT;
			})
			select o3.o__dup302() into text2
			where !pG.ContainsKey(WF.v__dup154(text2))
			select text2);
	}
}

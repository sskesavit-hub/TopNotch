using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public sealed class vS
{
	private readonly Queue<(string Key, string Source)> Qi = new Queue<(string, string)>();

	private readonly HashSet<string> Qb = new HashSet<string>(StringComparer.Ordinal);

	[SpecialName]
	public int o()
	{
		return Qi.Count;
	}

	public bool o(string P_0)
	{
		return Qb.Contains(P_0);
	}

	[SpecialName]
	public IReadOnlyCollection<string> v()
	{
		return Qb;
	}

	public bool o(string P_0, string P_1)
	{
		if (!Qb.Add(P_0))
		{
			return false;
		}
		Qi.Enqueue((P_0, P_1));
		return true;
	}

	public int o(Action<string, string> P_0, Func<double> P_1, double P_2)
	{
		int num = 0;
		(string, string) result;
		while (Qi.TryDequeue(out result))
		{
			Qb.Remove(result.Item1);
			P_0(result.Item1, result.Item2);
			num++;
			if (P_1() >= P_2)
			{
				break;
			}
		}
		return num;
	}

	public static string o(string P_0, int P_1)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(P_0.ToUpperInvariant() + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xl() + P_1)), 0, 16).ToLowerInvariant() + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xC();
	}
}
public static class vs
{
	[CompilerGenerated]
	private sealed class o
	{
		public HashSet<string> tu;

		public HashSet<string> tS;

		public HashSet<string> tK;

		internal bool o__dup533(string P_0)
		{
			if (!tu.Contains(P_0))
			{
				return !tS.Contains(P_0);
			}
			return false;
		}

		internal bool v(string P_0)
		{
			if (!tK.Contains(P_0))
			{
				return tS.Contains(P_0);
			}
			return false;
		}
	}

	public static vV o__dup532(IReadOnlyCollection<string>? seen, IReadOnlyList<string> P_1, IReadOnlyCollection<string> P_2)
	{
		HashSet<string> tu = new HashSet<string>(seen ?? Array.Empty<string>(), StringComparer.OrdinalIgnoreCase);
		HashSet<string> tK = new HashSet<string>(P_1, StringComparer.OrdinalIgnoreCase);
		HashSet<string> tS = new HashSet<string>(P_2, StringComparer.OrdinalIgnoreCase);
		string[] array = P_1.Where((string item) => !tu.Contains(item) && !tS.Contains(item)).ToArray();
		string[] array2 = tu.Where((string item) => !tK.Contains(item) && tS.Contains(item)).ToArray();
		return new vV(array, array2, new _003C_003Ez__ReadOnlyArray<string>(P_1.ToArray()));
	}
}

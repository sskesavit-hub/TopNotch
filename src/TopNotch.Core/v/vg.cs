using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using o;

namespace v;

public sealed class vg : IEquatable<vg>
{
	[CompilerGenerated]
	private  bool QC;

	[CompilerGenerated]
	private  int? QM;

	[CompilerGenerated]
	private  double? QD;

	[CompilerGenerated]
	private  DateTimeOffset QF;

	[CompilerGenerated]
	private Type QAf
	{
		[CompilerGenerated]
		get
		{
			return typeof(vg);
		}
	}

	public vg(bool P_0, int? P_1, double? P_2, DateTimeOffset P_3)
	{
		QC = P_0;
		QM = P_1;
		QD = P_2;
		QF = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return QC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		QC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? R()
	{
		return QM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int? P_0)
	{
		QM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? Q()
	{
		return QD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double? P_0)
	{
		QD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset E()
	{
		return QF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		QF = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XT());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xq());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xi());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xb());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xj());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vg? P_0, vg? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vg? P_0, vg? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(QAf) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(QC)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(QM)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(QD)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(QF);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vg);
	}

	[CompilerGenerated]
	public bool Equals(vg? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAf == P_0.QAf && EqualityComparer<bool>.Default.Equals(QC, P_0.QC) && EqualityComparer<int?>.Default.Equals(QM, P_0.QM) && EqualityComparer<double?>.Default.Equals(QD, P_0.QD))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(QF, P_0.QF);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vg W()
	{
		return new vg(this);
	}

	[CompilerGenerated]
	private vg(vg P_0)
	{
		QC = P_0.QC;
		QM = P_0.QM;
		QD = P_0.QD;
		QF = P_0.QF;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out int? P_1, out double? P_2, out DateTimeOffset P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
public static class vG
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tr = new o();

		public static Func<KeyValuePair<string, long>, (long Value, vz)> tT;

		public static Func<(long At, vz Pin), long> tq;

		public static Func<(long At, vz Pin), vz> ti;

		public static Func<string, vz> tb;

		internal (long Value, vz) o__dup375(KeyValuePair<string, long> P_0)
		{
			return (Value: P_0.Value, new vz(P_0.Key, true));
		}

		internal long o__dup376((long At, vz Pin) f)
		{
			return f.At;
		}

		internal vz v((long At, vz Pin) f)
		{
			return f.Pin;
		}

		internal vz o__dup377(string P_0)
		{
			return new vz(P_0, false);
		}
	}

	public static IReadOnlyList<vz> o__dup371(byte[]? favorites, IReadOnlyCollection<string> P_1)
	{
		List<(long, vz)> list = new List<(long, vz)>();
		List<string> list2 = new List<string>();
		string[] array = ((favorites == null || favorites.Length <= 1) ? Array.Empty<string>() : new string[2]
		{
			o__dup372(favorites, 0),
			o__dup372(favorites, 1)
		});
		foreach (string item in P_1)
		{
			long num = o__dup373(array, item);
			if (num >= 0)
			{
				list.Add((num, new vz(item, false)));
			}
			else
			{
				list2.Add(item);
			}
		}
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			foreach (Match item2 in o__dup374().Matches(array[num2]))
			{
				long num3 = 2L * (long)item2.Index + num2;
				if (!dictionary.TryGetValue(item2.Value, out var value) || num3 < value)
				{
					dictionary[item2.Value] = num3;
				}
			}
		}
		list.AddRange(dictionary.Select((KeyValuePair<string, long> keyValuePair) => (Value: keyValuePair.Value, new vz(keyValuePair.Key, true))));
		List<vz> list3 = new List<vz>();
		list3.AddRange(list.OrderBy(((long At, vz Pin) tuple) => tuple.At).Select(((long At, vz Pin) tuple) => tuple.Pin));
		list3.AddRange(from text in list2.Order(StringComparer.OrdinalIgnoreCase)
			select new vz(text, false));
		return new _003C_003Ez__ReadOnlyList<vz>(list3);
	}

	private static string o__dup372(byte[] P_0, int P_1)
	{
		return Encoding.Unicode.GetString(P_0, P_1, (P_0.Length - P_1) & -2);
	}

	private static long o__dup373(string[] P_0, string P_1)
	{
		long num = -1L;
		for (int num2 = 0; num2 < P_0.Length; num2++)
		{
			int num3 = P_0[num2].IndexOf(P_1, StringComparison.OrdinalIgnoreCase);
			if (num3 >= 0)
			{
				long num4 = 2L * (long)num3 + num2;
				if (num < 0 || num4 < num)
				{
					num = num4;
				}
			}
		}
		return num;
	}

	private static Regex o__dup374()
	{
		return A.A__dup9;
	}
}

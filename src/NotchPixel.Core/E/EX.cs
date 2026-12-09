using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Displays;

namespace E;

public  struct EX(BrightnessWay P_0, string? P_1) : IEquatable<EX>
{
	[CompilerGenerated]
	private sealed class o
	{
		public string fu;

		internal bool o__dup677(string P_0)
		{
			return EX.o__dup674(P_0, fu);
		}
	}

	[CompilerGenerated]
	private  BrightnessWay Ci = P_0;

	[CompilerGenerated]
	private  string? Cb = P_1;

	public static readonly EX Cj = new EX(BrightnessWay.None, null);

	[SpecialName]
	[CompilerGenerated]
	public BrightnessWay o__dup670()
	{
		return Ci;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup671(BrightnessWay P_0)
	{
		Ci = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? v()
	{
		return Cb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup672(string? P_0)
	{
		Cb = P_0;
	}

	public static EX o__dup673(string? P_0, bool P_1, string? P_2, IReadOnlyCollection<string> monitorScreens)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			if (P_1)
			{
				return new EX(BrightnessWay.Panel, P_2);
			}
			if (monitorScreens.Count <= 0)
			{
				return Cj;
			}
			return new EX(BrightnessWay.Monitor, monitorScreens.First());
		}
		if (P_1 && o__dup674(P_0, P_2))
		{
			return new EX(BrightnessWay.Panel, P_2);
		}
		string text = monitorScreens.FirstOrDefault((string text2) => o__dup674(text2, P_0));
		if (text != null)
		{
			return new EX(BrightnessWay.Monitor, text);
		}
		if (P_1 && P_2 == null)
		{
			return new EX(BrightnessWay.Panel, null);
		}
		return Cj;
	}

	private static bool o__dup674(string? P_0, string? P_1)
	{
		if (P_0 != null && P_1 != null)
		{
			return string.Equals(P_0, P_1, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Iy());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup675(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup675(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ir());
		P_0.Append(o__dup670().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IT());
		P_0.Append((object?)v());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EX P_0, EX P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EX P_0, EX P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BrightnessWay>.Default.GetHashCode(Ci) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Cb);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is EX)
		{
			return Equals((EX)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(EX P_0)
	{
		if (EqualityComparer<BrightnessWay>.Default.Equals(Ci, P_0.Ci))
		{
			return EqualityComparer<string>.Default.Equals(Cb, P_0.Cb);
		}
		return false;
	}

	[CompilerGenerated]
	public void o__dup676(out BrightnessWay P_0, out string? P_1)
	{
		P_0 = o__dup670();
		P_1 = v();
	}
}
public static class Ex
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o fY = new o();

		public static Comparison<EF> fL;

		internal int o__dup682(EF P_0, EF P_1)
		{
			return P_0.o().CompareTo(P_1.o());
		}
	}

	public const double Mu = 10.0;

	public static ED? o__dup678(string P_0)
	{
		string[] array = P_0.Split('_', 11);
		if (array.Length < 10 || array[0] != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uW() || array[2] != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uk() || array[5] != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uB() || array[7] != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uX())
		{
			return null;
		}
		if (!int.TryParse(array[1], NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		if (!o__dup679(array[3], out var num) || !o__dup679(array[4], out var num2))
		{
			return null;
		}
		if (!int.TryParse(array[6], NumberStyles.None, CultureInfo.InvariantCulture, out var result2))
		{
			return null;
		}
		if (!int.TryParse(array[8], NumberStyles.None, CultureInfo.InvariantCulture, out var result3))
		{
			return null;
		}
		if (array[9] != AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uZ())
		{
			return null;
		}
		string text = ((array.Length > 10) ? array[10] : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		return new ED(result, (long)((num << 32) | num2), result2, result3, text);
	}

	private static bool o__dup679(string P_0, out ulong P_1)
	{
		P_1 = 0uL;
		if (P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pr(), StringComparison.OrdinalIgnoreCase) && ulong.TryParse(P_0.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out P_1))
		{
			return P_1 <= uint.MaxValue;
		}
		return false;
	}

	public static IReadOnlyList<EF> o__dup680(IEnumerable<(string Instance, double Percent)> samples, IReadOnlyCollection<int>? focus = null)
	{
		Dictionary<(long, int, int), double> dictionary = new Dictionary<(long, int, int), double>();
		Dictionary<long, double> dictionary2 = new Dictionary<long, double>();
		foreach (var sample in samples)
		{
			string item = sample.Instance;
			double item2 = sample.Percent;
			ED? eD = o__dup678(item);
			if (!eD.HasValue)
			{
				continue;
			}
			ED valueOrDefault = eD.GetValueOrDefault();
			if (double.IsFinite(item2))
			{
				(long, int, int) key = (valueOrDefault.v(), valueOrDefault.R(), valueOrDefault.Q());
				dictionary[key] = dictionary.GetValueOrDefault(key) + Math.Max(0.0, item2);
				if (item2 > 0.0 && focus != null && focus.Contains(valueOrDefault.o()))
				{
					dictionary2[valueOrDefault.v()] = Math.Max(dictionary2.GetValueOrDefault(valueOrDefault.v()), item2);
				}
			}
		}
		Dictionary<long, double> dictionary3 = new Dictionary<long, double>();
		double value;
		foreach (KeyValuePair<(long, int, int), double> item4 in dictionary)
		{
			item4.Deconstruct(out var key2, out value);
			long item3 = key2.Item1;
			double value2 = value;
			dictionary3[item3] = Math.Max(dictionary3.GetValueOrDefault(item3), Math.Clamp(value2, 0.0, 100.0));
		}
		foreach (long key4 in dictionary2.Keys)
		{
			dictionary3.TryAdd(key4, 0.0);
		}
		List<EF> list = new List<EF>(dictionary3.Count);
		foreach (KeyValuePair<long, double> item5 in dictionary3)
		{
			item5.Deconstruct(out var key3, out value);
			long num = key3;
			double num2 = value;
			list.Add(new EF(num, num2, Math.Clamp(dictionary2.GetValueOrDefault(num), 0.0, 100.0)));
		}
		list.Sort((EF P_0, EF P_1) => P_0.o().CompareTo(P_1.o()));
		return list;
	}

	public static EF? o__dup681(IReadOnlyList<EF> P_0, long? P_1 = null)
	{
		EF? result = null;
		EF? result2 = null;
		EF? eF = null;
		foreach (EF item in P_0)
		{
			if (item.R() > 0.0 && (!result.HasValue || item.R() > result.Value.R()))
			{
				result = item;
			}
			if (!result2.HasValue || item.v() > result2.Value.v())
			{
				result2 = item;
			}
			if (item.o() == P_1)
			{
				eF = item;
			}
		}
		if (result.HasValue)
		{
			return result;
		}
		if (eF.HasValue)
		{
			EF valueOrDefault = eF.GetValueOrDefault();
			if (result2.HasValue && result2.GetValueOrDefault().v() - valueOrDefault.v() <= 10.0)
			{
				return valueOrDefault;
			}
		}
		return result2;
	}
}

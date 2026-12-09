using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vM
{
	public  struct o(IReadOnlyList<string> P_0, IReadOnlyList<string> P_1) : IEquatable<o>
	{
		[CompilerGenerated]
		private  IReadOnlyList<string> ej = P_0;

		[CompilerGenerated]
		private  IReadOnlyList<string> en = P_1;

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<string> o__dup425()
		{
			return ej;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup426(IReadOnlyList<string> P_0)
		{
			ej = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<string> v()
		{
			return en;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(IReadOnlyList<string> P_0)
		{
			en = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bU());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup427(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup427(StringBuilder P_0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bc());
			P_0.Append(o__dup425());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bh());
			P_0.Append(v());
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
			return EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(ej) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(en);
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
			if (EqualityComparer<IReadOnlyList<string>>.Default.Equals(ej, P_0.ej))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(en, P_0.en);
			}
			return false;
		}

		[CompilerGenerated]
		public void o__dup428(out IReadOnlyList<string> P_0, out IReadOnlyList<string> P_1)
		{
			P_0 = o__dup425();
			P_1 = v();
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<char, bool> eJ;
	}

	private static readonly Dictionary<string, string> Qv = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XW()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xk(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XB()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XX(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XZ()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XN(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xl()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XC(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XM()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XD(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XF()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xx(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xp()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xg(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xa()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xe(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xt()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xw(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xf()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XA(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xd()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XO(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XH()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XU(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xc()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xh(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XI()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xu(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XS()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XK()
	};

	public static o o__dup420(string P_0)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] array = P_0.Split(new char[3] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].ToUpperInvariant();
			if (Qv.ContainsKey(text))
			{
				if (!list.Contains(text))
				{
					list.Add(text);
				}
				continue;
			}
			if (text.Length == 6 && text.All(char.IsLetter))
			{
				text += AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wb();
			}
			if (!list2.Contains(text))
			{
				list2.Add(text);
			}
		}
		return new o(list, list2);
	}

	public static string v__dup424(string P_0)
	{
		return Qv[P_0];
	}

	public static vC? R(string P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement property = jsonDocument.RootElement.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bj()).GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bn())[0].GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BJ());
			if (!property.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bm(), out var value) || !o__dup422(value, out var num))
			{
				return null;
			}
			string text = property.GetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bz()).GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
			if (text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wb(), StringComparison.Ordinal))
			{
				string text2 = text;
				text = text2.Substring(0, text2.Length - 2);
			}
			double num3;
			if (property.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BG(), out var value2) && o__dup422(value2, out var num2))
			{
				num3 = num2;
			}
			else
			{
				num3 = ((!property.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BP(), out var value3) || !o__dup422(value3, out var num4) || !(num4 > 0.0)) ? 0.0 : ((num - num4) / num4 * 100.0));
			}
			return new vC(text, num, num3);
		}
		catch (Exception ex) when ((ex is JsonException || ex is KeyNotFoundException || ex is IndexOutOfRangeException || ex is InvalidOperationException || ex is FormatException) ? true : false)
		{
			return null;
		}
	}

	public static IReadOnlyList<vC> o__dup421(string P_0, IReadOnlyList<string> P_1)
	{
		List<vC> list = new List<vC>();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
			{
				return list;
			}
			foreach (string item in P_1)
			{
				if (Qv.TryGetValue(item, out string value) && jsonDocument.RootElement.TryGetProperty(value, out var value2) && value2.ValueKind == JsonValueKind.Object && value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xo(), out var value3) && o__dup422(value3, out var num))
				{
					double num2 = ((value2.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xv(), out var value4) && o__dup422(value4, out var num3)) ? num3 : 0.0);
					list.Add(new vC(item.ToUpperInvariant(), num, num2));
				}
			}
		}
		catch (Exception ex) when ((ex is JsonException || ex is InvalidOperationException) ? true : false)
		{
		}
		return list;
	}

	private static bool o__dup422(JsonElement P_0, out double P_1)
	{
		P_1 = 0.0;
		if (P_0.ValueKind == JsonValueKind.Number && P_0.TryGetDouble(out P_1))
		{
			return double.IsFinite(P_1);
		}
		return false;
	}

	public static string o__dup423(double P_0)
	{
		double num = Math.Abs(P_0);
		string text;
		if (num >= 1000.0)
		{
			text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XE();
		}
		else
		{
			text = ((num >= 10.0) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XQ() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XR());
		}
		return P_0.ToString(text, CultureInfo.InvariantCulture);
	}
}
public static class vm
{
	public const double ES = 31.0;

	public static double o(double P_0, double? P_1)
	{
		if (P_1.HasValue)
		{
			double valueOrDefault = P_1.GetValueOrDefault();
			return Math.Max(0.0, valueOrDefault + 31.0 - P_0);
		}
		return 0.0;
	}

	public static bool o(string P_0, string P_1)
	{
		if (P_1 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xn())
		{
			return P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xJ(), StringComparison.Ordinal);
		}
		return false;
	}
}

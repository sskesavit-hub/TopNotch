using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using o;

namespace Q;

public sealed class Qg : IEquatable<Qg>
{
	[CompilerGenerated]
	private  string ZJ;

	[CompilerGenerated]
	private  string Zm;

	[CompilerGenerated]
	private  string Zz;

	[CompilerGenerated]
	private  IReadOnlyList<QC> ZG;

	[CompilerGenerated]
	private Type QAJ
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qg);
		}
	}

	public Qg(string P_0, string P_1, string P_2, IReadOnlyList<QC> P_3)
	{
		ZJ = P_0;
		Zm = P_1;
		Zz = P_2;
		ZG = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return ZJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ZJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Zm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Zm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Zz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		Zz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<QC> E()
	{
		return ZG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<QC> P_0)
	{
		ZG = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AX());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AZ());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AN());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Al());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AC());
		P_0.Append(E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qg? P_0, Qg? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qg? P_0, Qg? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QAJ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ZJ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zm)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zz)) * -1521134295 + EqualityComparer<IReadOnlyList<QC>>.Default.GetHashCode(ZG);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qg);
	}

	[CompilerGenerated]
	public bool Equals(Qg? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAJ == P_0.QAJ && EqualityComparer<string>.Default.Equals(ZJ, P_0.ZJ) && EqualityComparer<string>.Default.Equals(Zm, P_0.Zm) && EqualityComparer<string>.Default.Equals(Zz, P_0.Zz))
			{
				return EqualityComparer<IReadOnlyList<QC>>.Default.Equals(ZG, P_0.ZG);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qg W()
	{
		return new Qg(this);
	}

	[CompilerGenerated]
	private Qg(Qg P_0)
	{
		ZJ = P_0.ZJ;
		Zm = P_0.Zm;
		Zz = P_0.Zz;
		ZG = P_0.ZG;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out IReadOnlyList<QC> P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
public static class QG
{
	public sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  Uri fg;

		[CompilerGenerated]
		private  int fa;

		[CompilerGenerated]
		private  int fe;

		[CompilerGenerated]
		private Type Qdc
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(Uri P_0, int P_1, int P_2)
		{
			fg = P_0;
			fa = P_1;
			fe = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public Uri v()
		{
			return fg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup348(Uri P_0)
		{
			fg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int R()
		{
			return fa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup349(int P_0)
		{
			fa = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Q()
		{
			return fe;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(int P_0)
		{
			fe = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bP());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup350(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup350(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jo());
			P_0.Append(v());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jv());
			P_0.Append(R().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jR());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(Qdc) * -1521134295 + EqualityComparer<Uri>.Default.GetHashCode(fg)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(fa)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(fe);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qdc == P_0.Qdc && EqualityComparer<Uri>.Default.Equals(fg, P_0.fg) && EqualityComparer<int>.Default.Equals(fa, P_0.fa))
				{
					return EqualityComparer<int>.Default.Equals(fe, P_0.fe);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o E()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			fg = P_0.fg;
			fa = P_0.fa;
			fe = P_0.fe;
		}

		[CompilerGenerated]
		public void o__dup351(out Uri P_0, out int P_1, out int P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v ft = new v();

		public static Func<string, bool> fw;

		public static Func<o, int> ff;

		public static Func<o, int> fA;

		internal bool o(string P_0)
		{
			return P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jQ(), StringComparison.Ordinal);
		}

		internal int o(o P_0)
		{
			return P_0.Q();
		}

		internal int v__dup355(o P_0)
		{
			return P_0.Q();
		}
	}

	private const int CZ = 180;

	private static Regex o__dup336()
	{
		return l.l__dup122;
	}

	private static Regex v__dup342()
	{
		return C.C__dup4;
	}

	public static IReadOnlyList<o> o__dup337(string P_0, Uri P_1)
	{
		List<o> list = new List<o>();
		foreach (Match item in o__dup336().Matches(P_0))
		{
			Dictionary<string, string> dictionary = v__dup344(item.Value);
			string text = dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hI(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).ToLowerInvariant();
			string valueOrDefault = dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hu(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
			if (valueOrDefault.Length == 0 || o__dup340(valueOrDefault, dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ())))
			{
				continue;
			}
			bool flag = !Uri.TryCreate(P_1, WebUtility.HtmlDecode(valueOrDefault.Trim()), out Uri result);
			if (!flag)
			{
				string scheme = result.Scheme;
				bool flag2 = ((scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hS() || scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hK()) ? true : false);
				flag = !flag2;
			}
			if (!flag)
			{
				int num = o__dup339(dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hV(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
				string[] array = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
				if (array.Any((string text2) => text2.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jQ(), StringComparison.Ordinal)))
				{
					list.Add(new o(result, (num > 0) ? num : 180, 2000 + ((num > 0) ? num : 180)));
				}
				else if (array.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hs()))
				{
					list.Add(new o(result, num, 1000 + ((num > 0) ? num : 16)));
				}
			}
		}
		List<o> list2 = new List<o>();
		list2.AddRange(list.OrderByDescending((o o2) => o2.Q()));
		return new _003C_003Ez__ReadOnlyList<o>(list2);
	}

	public static Uri? v__dup343(string P_0, Uri P_1)
	{
		foreach (Match item in o__dup336().Matches(P_0))
		{
			Dictionary<string, string> dictionary = v__dup344(item.Value);
			if (dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hI(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Split(' ').Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hY(), StringComparer.OrdinalIgnoreCase))
			{
				bool flag = Uri.TryCreate(P_1, WebUtility.HtmlDecode(dictionary.GetValueOrDefault(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hu(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim()), out Uri result);
				if (flag)
				{
					string scheme = result.Scheme;
					bool flag2 = ((scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hS() || scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hK()) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					return result;
				}
			}
		}
		return null;
	}

	public static IReadOnlyList<o> R(string P_0, Uri P_1)
	{
		List<o> list = new List<o>();
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			if (!jsonDocument.RootElement.TryGetProperty(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hL(), out var value) || value.ValueKind != JsonValueKind.Array)
			{
				return list;
			}
			foreach (JsonElement item in value.EnumerateArray())
			{
				if (item.ValueKind != JsonValueKind.Object)
				{
					continue;
				}
				string text = o__dup341(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hy());
				if (text.Length != 0 && !o__dup340(text, o__dup341(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oe())))
				{
					bool flag = !Uri.TryCreate(P_1, text, out Uri result);
					if (!flag)
					{
						string scheme = result.Scheme;
						bool flag2 = ((scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hS() || scheme == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hK()) ? true : false);
						flag = !flag2;
					}
					if (!flag)
					{
						int num = o__dup339(o__dup341(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hV()));
						bool flag3 = o__dup341(item, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hr()).Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hT(), StringComparison.OrdinalIgnoreCase);
						list.Add(new o(result, num, 1500 + Math.Min(num, 512) - (flag3 ? 1 : 0)));
					}
				}
			}
		}
		catch (JsonException)
		{
		}
		List<o> list2 = new List<o>();
		list2.AddRange(list.OrderByDescending((o o2) => o2.Q()));
		return new _003C_003Ez__ReadOnlyList<o>(list2);
	}

	public static IReadOnlyList<o> o__dup338(Uri P_0)
	{
		return new _003C_003Ez__ReadOnlyArray<o>(new o[2]
		{
			new o(new Uri(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hq()), 180, 500),
			new o(new Uri(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hi()), 0, 100)
		});
	}

	public static int o__dup339(string P_0)
	{
		int num = 0;
		string[] array = P_0.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			int num3 = text.IndexOfAny(new char[2] { 'x', 'X' });
			if (num3 > 0 && int.TryParse(text.Substring(0, num3), out var result) && int.TryParse(text.Substring(num3 + 1), out var result2))
			{
				num = Math.Max(num, Math.Min(result, result2));
			}
		}
		return num;
	}

	private static bool o__dup340(string P_0, string P_1)
	{
		if (!P_1.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hb(), StringComparison.OrdinalIgnoreCase) && !P_0.Split('?', '#')[0].EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dS(), StringComparison.OrdinalIgnoreCase))
		{
			return P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hj(), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static Dictionary<string, string> v__dup344(string P_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (Match item in v__dup342().Matches(P_0))
		{
			Dictionary<string, string> dictionary2 = dictionary;
			string value = item.Groups[1].Value;
			string value2;
			if (item.Groups[2].Success)
			{
				value2 = item.Groups[2].Value;
			}
			else
			{
				value2 = (item.Groups[3].Success ? item.Groups[3].Value : item.Groups[4].Value);
			}
			dictionary2.TryAdd(value, value2);
		}
		return dictionary;
	}

	private static string o__dup341(JsonElement P_0, string P_1)
	{
		if (!P_0.TryGetProperty(P_1, out var value) || value.ValueKind != JsonValueKind.String)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		return value.GetString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}
}

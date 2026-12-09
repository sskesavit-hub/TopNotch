using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public sealed class vH : IEquatable<vH>
{
	[CompilerGenerated]
	private  string QK;

	[CompilerGenerated]
	private  string QV;

	[CompilerGenerated]
	private readonly string? Qs;

	[CompilerGenerated]
	private Type QAH
	{
		[CompilerGenerated]
		get
		{
			return typeof(vH);
		}
	}

	public string? QAU
	{
		[CompilerGenerated]
		get
		{
			return Qs;
		}
		[CompilerGenerated]
		init
		{
			Qs = value;
		}
	}

	public vH(string P_0, string P_1, string? Fallback = null)
	{
		QK = P_0;
		QV = P_1;
		Qs = Fallback;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return QK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		QK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return QV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		QV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZN());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Zl());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZC());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ZM());
		P_0.Append((object?)QAU);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vH? P_0, vH? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vH? P_0, vH? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAH) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QV)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Qs);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vH);
	}

	[CompilerGenerated]
	public bool Equals(vH? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAH == P_0.QAH && EqualityComparer<string>.Default.Equals(QK, P_0.QK) && EqualityComparer<string>.Default.Equals(QV, P_0.QV))
			{
				return EqualityComparer<string>.Default.Equals(Qs, P_0.Qs);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vH E()
	{
		return new vH(this);
	}

	[CompilerGenerated]
	private vH(vH P_0)
	{
		QK = P_0.QK;
		QV = P_0.QV;
		Qs = P_0.Qs;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string? Fallback)
	{
		P_0 = v();
		P_1 = R();
		Fallback = QAU;
	}
}
public static class vh
{
	private enum Kind : byte
	{
		L,
		R,
		EN,
		AN,
		ES,
		ET,
		CS,
		NSM,
		WS,
		ON
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v tf = new v();

		public static Func<Kind, bool> tA;

		public static Func<int, bool> td;

		internal bool o(Kind P_0)
		{
			if (P_0 <= Kind.R)
			{
				return true;
			}
			return false;
		}

		internal bool o(int P_0)
		{
			return P_0 % 2 == 1;
		}
	}

	public static bool o(string P_0)
	{
		foreach (Rune item in P_0.EnumerateRunes())
		{
			if (o(item) == Kind.R)
			{
				return true;
			}
		}
		return false;
	}

	public static IReadOnlyList<vc> v__dup401(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return Array.Empty<vc>();
		}
		(List<int> Starts, Kind[] Kinds, bool[] Arabic) tuple = R(P_0);
		List<int> item = tuple.Starts;
		Kind[] item2 = tuple.Kinds;
		bool[] item3 = tuple.Arabic;
		bool flag = item2.FirstOrDefault((Kind kind) => kind <= Kind.R) == Kind.R && item2.Contains(Kind.R, null);
		int[] array = o(item2, item3, flag);
		return o(P_0, item, array);
	}

	private static (List<int> Starts, Kind[] Kinds, bool[] Arabic) R(string P_0)
	{
		List<int> list = new List<int>();
		List<Kind> list2 = new List<Kind>();
		List<bool> list3 = new List<bool>();
		int num = 0;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			list.Add(num);
			Kind kind = o(item);
			list2.Add(kind);
			list3.Add(kind == Kind.R && o(item.Value));
			num += item.Utf16SequenceLength;
		}
		return (Starts: list, Kinds: list2.ToArray(), Arabic: list3.ToArray());
	}

	private static bool o(int P_0)
	{
		if (P_0 >= 64336)
		{
			if (P_0 >= 65136)
			{
				if (P_0 <= 65279)
				{
					goto IL_007f;
				}
			}
			else if (P_0 <= 65023)
			{
				goto IL_007f;
			}
		}
		else if (P_0 >= 2144)
		{
			if (P_0 <= 2303)
			{
				goto IL_007f;
			}
		}
		else if (P_0 >= 1536 && P_0 <= 1983)
		{
			goto IL_007f;
		}
		return false;
		IL_007f:
		return true;
	}

	private static Kind o(Rune P_0)
	{
		int value = P_0.Value;
		bool flag;
		switch (value)
		{
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
		case 1776:
		case 1777:
		case 1778:
		case 1779:
		case 1780:
		case 1781:
		case 1782:
		case 1783:
		case 1784:
		case 1785:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return Kind.EN;
		}
		switch (value)
		{
		case 1632:
		case 1633:
		case 1634:
		case 1635:
		case 1636:
		case 1637:
		case 1638:
		case 1639:
		case 1640:
		case 1641:
		case 1643:
		case 1644:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return Kind.AN;
		}
		if ((value == 43 || value == 45 || value == 8722) ? true : false)
		{
			return Kind.ES;
		}
		switch (value)
		{
		case 35:
		case 36:
		case 37:
		case 162:
		case 163:
		case 165:
		case 176:
		case 1642:
		case 8240:
		case 8364:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return Kind.ET;
		}
		switch (value)
		{
		case 44:
		case 46:
		case 47:
		case 58:
		case 160:
		case 1548:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return Kind.CS;
		}
		if (value >= 67584)
		{
			if (value >= 124928)
			{
				if (value <= 126975)
				{
					goto IL_02f5;
				}
			}
			else if (value <= 69631)
			{
				goto IL_02f5;
			}
		}
		else if (value >= 64285)
		{
			if (value >= 65136)
			{
				if (value <= 65279)
				{
					goto IL_02f5;
				}
			}
			else if (value <= 65023)
			{
				goto IL_02f5;
			}
		}
		else if (value >= 1424 && value <= 2303)
		{
			goto IL_02f5;
		}
		flag = false;
		goto IL_030c;
		IL_030c:
		if (flag)
		{
			UnicodeCategory unicodeCategory = Rune.GetUnicodeCategory(P_0);
			if ((unicodeCategory != UnicodeCategory.NonSpacingMark && unicodeCategory != UnicodeCategory.EnclosingMark) || 1 == 0)
			{
				return Kind.R;
			}
			return Kind.NSM;
		}
		UnicodeCategory unicodeCategory2 = Rune.GetUnicodeCategory(P_0);
		if ((unicodeCategory2 == UnicodeCategory.NonSpacingMark || unicodeCategory2 == UnicodeCategory.EnclosingMark) ? true : false)
		{
			return Kind.NSM;
		}
		if (Rune.IsWhiteSpace(P_0))
		{
			return Kind.WS;
		}
		if (Rune.IsLetter(P_0) || unicodeCategory2 == UnicodeCategory.SpacingCombiningMark)
		{
			return Kind.L;
		}
		return Kind.ON;
		IL_02f5:
		flag = true;
		goto IL_030c;
	}

	private static int[] o(Kind[] P_0, bool[] P_1, bool P_2)
	{
		Kind[] array = (Kind[])P_0.Clone();
		int num = array.Length;
		Kind kind = (P_2 ? Kind.R : Kind.L);
		for (int i = 0; i < num; i++)
		{
			if (array[i] == Kind.NSM)
			{
				array[i] = ((i == 0) ? kind : array[i - 1]);
			}
		}
		bool flag = false;
		for (int j = 0; j < num; j++)
		{
			Kind kind2 = array[j];
			if (kind2 <= Kind.R)
			{
				flag = P_1[j];
			}
			else if ((array[j] == Kind.EN) & flag)
			{
				array[j] = Kind.AN;
			}
		}
		for (int k = 1; k < num - 1; k++)
		{
			if (array[k] == Kind.ES && array[k - 1] == Kind.EN && array[k + 1] == Kind.EN)
			{
				array[k] = Kind.EN;
				continue;
			}
			bool flag2 = array[k] == Kind.CS && array[k - 1] == array[k + 1];
			if (flag2)
			{
				Kind kind2 = array[k - 1];
				bool flag3 = kind2 - 2 <= Kind.R;
				flag2 = flag3;
			}
			if (flag2)
			{
				array[k] = array[k - 1];
			}
		}
		for (int l = 0; l < num; l++)
		{
			if (array[l] != Kind.ET)
			{
				continue;
			}
			int m;
			for (m = l; m < num && array[m] == Kind.ET; m++)
			{
			}
			if ((l > 0 && array[l - 1] == Kind.EN) || (m < num && array[m] == Kind.EN))
			{
				for (int n = l; n < m; n++)
				{
					array[n] = Kind.EN;
				}
			}
			l = m - 1;
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			Kind kind2 = array[num2];
			if (kind2 - 4 <= Kind.EN)
			{
				array[num2] = Kind.ON;
			}
		}
		Kind kind3 = kind;
		for (int num3 = 0; num3 < num; num3++)
		{
			Kind kind2 = array[num3];
			if (kind2 <= Kind.R)
			{
				kind3 = array[num3];
			}
			else if (array[num3] == Kind.EN && kind3 == Kind.L)
			{
				array[num3] = Kind.L;
			}
		}
		for (int num4 = 0; num4 < num; num4++)
		{
			Kind kind2 = array[num4];
			if (kind2 - 8 > Kind.R)
			{
				continue;
			}
			int num5 = num4;
			while (true)
			{
				bool flag2 = num5 < num;
				if (flag2)
				{
					kind2 = array[num5];
					bool flag3 = kind2 - 8 <= Kind.R;
					flag2 = flag3;
				}
				if (!flag2)
				{
					break;
				}
				num5++;
			}
			Kind kind4 = ((num4 == 0) ? kind : o(array[num4 - 1]));
			Kind kind5 = ((num5 == num) ? kind : o(array[num5]));
			Kind kind6 = ((kind4 == kind5) ? kind4 : kind);
			for (int num6 = num4; num6 < num5; num6++)
			{
				array[num6] = kind6;
			}
			num4 = num5 - 1;
		}
		int num7 = (P_2 ? 1 : 0);
		int[] array2 = new int[num];
		int[] array3;
		int num9;
		int num11;
		for (int num8 = 0; num8 < num; array3[num9] = num11, num8++)
		{
			array3 = array2;
			num9 = num8;
			int num10 = num7 % 2;
			Kind kind2 = array[num8];
			switch (num10)
			{
			case 0:
				switch (kind2)
				{
				case Kind.R:
					num11 = 1;
					continue;
				case Kind.EN:
				case Kind.AN:
					num11 = 2;
					continue;
				}
				break;
			case 1:
				if (kind2 != Kind.L && kind2 - 2 > Kind.R)
				{
					break;
				}
				num11 = 2;
				continue;
			}
			num11 = num7;
		}
		int num12 = num - 1;
		while (num12 >= 0 && P_0[num12] == Kind.WS)
		{
			array2[num12] = num7;
			num12--;
		}
		return array2;
	}

	private static Kind o(Kind P_0)
	{
		if (P_0 != Kind.L)
		{
			return Kind.R;
		}
		return Kind.L;
	}

	private static List<vc> o(string P_0, List<int> P_1, int[] P_2)
	{
		int num = P_2.Length;
		int[] array = Enumerable.Range(0, num).ToArray();
		int num2 = P_2.Where((int num11) => num11 % 2 == 1).DefaultIfEmpty(int.MaxValue).Min();
		int num3 = P_2.Max();
		while (num3 >= num2 && num3 > 0)
		{
			for (int num4 = 0; num4 < num; num4++)
			{
				if (P_2[array[num4]] >= num3)
				{
					int num5;
					for (num5 = num4; num5 < num && P_2[array[num5]] >= num3; num5++)
					{
					}
					Array.Reverse(array, num4, num5 - num4);
					num4 = num5;
				}
			}
			num3--;
		}
		List<vc> list = new List<vc>();
		int num6 = 0;
		for (int num7 = 1; num7 <= num; num7++)
		{
			bool flag = P_2[array[num6]] % 2 == 1;
			if (num7 >= num || P_2[array[num7]] != P_2[array[num6]] || array[num7] != array[num7 - 1] + ((!flag) ? 1 : (-1)))
			{
				int index = (flag ? array[num7 - 1] : array[num6]);
				int num8 = (flag ? array[num6] : array[num7 - 1]);
				int num9 = P_1[index];
				int num10 = ((num8 + 1 < num) ? P_1[num8 + 1] : P_0.Length);
				list.Add(new vc(num9, num10 - num9, flag));
				num6 = num7;
			}
		}
		return list;
	}
}

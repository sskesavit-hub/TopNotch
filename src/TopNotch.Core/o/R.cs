using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class R : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup142 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup145(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup145(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 11 && num == 0)
				{
					return true;
				}
				runtextpos = P_0.Length;
				return false;
			}

			private bool v(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if (num != 0)
				{
					return false;
				}
				char c2;
				if ((uint)readOnlySpan.Length < 11u || (c2 = readOnlySpan[0]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[1]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[2]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[3]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[4]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[5]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[6]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[7]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[8]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[9]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[10]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0)
				{
					return false;
				}
				if (11 < readOnlySpan.Length)
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 11);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup142();
		}
	}

	internal static readonly R R__dup143 = new R();

	private R()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.k();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public static class r
{
	private sealed class o
	{
		public string? eo;

		public string? ev;

		public string? eR;

		public string? eQ;

		public string? eE;

		public string? eW;

		public string? ek;

		public string? eB;

		public string? eX;

		public string? eZ;

		public string? eN;

		public string? el;

		public string? eC;

		public string? eM;

		[CompilerGenerated]
		private readonly List<(string Value, string? Params)> eD = new List<(string, string)>();

		public List<(string Value, string? Params)> QdO
		{
			[CompilerGenerated]
			get
			{
				return eD;
			}
		}
	}

	private sealed class v : IEquatable<v>
	{
		[CompilerGenerated]
		private  string eF;

		[CompilerGenerated]
		private  int ex;

		[CompilerGenerated]
		private  int? ep;

		[CompilerGenerated]
		private  DateTimeOffset? eg;

		[CompilerGenerated]
		private  HashSet<DayOfWeek> ea;

		[CompilerGenerated]
		private Type QdH
		{
			[CompilerGenerated]
			get
			{
				return typeof(v);
			}
		}

		public v(string P_0, int P_1, int? P_2, DateTimeOffset? P_3, HashSet<DayOfWeek> P_4)
		{
			eF = P_0;
			ex = P_1;
			ep = P_2;
			eg = P_3;
			ea = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string v__dup188()
		{
			return eF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string P_0)
		{
			eF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int R()
		{
			return ex;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int P_0)
		{
			ex = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? Q()
		{
			return ep;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int? P_0)
		{
			ep = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public DateTimeOffset? E()
		{
			return eg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(DateTimeOffset? P_0)
		{
			eg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public HashSet<DayOfWeek> W()
		{
			return ea;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(HashSet<DayOfWeek> P_0)
		{
			ea = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bx());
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
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bp());
			P_0.Append((object?)v__dup188());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bg());
			P_0.Append(R().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ux());
			P_0.Append(Q().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ba());
			P_0.Append(E().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.be());
			P_0.Append(W());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v? P_0, v? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v? P_0, v? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(QdH) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(eF)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ex)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(ep)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(eg)) * -1521134295 + EqualityComparer<HashSet<DayOfWeek>>.Default.GetHashCode(ea);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as v);
		}

		[CompilerGenerated]
		public bool Equals(v? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QdH == P_0.QdH && EqualityComparer<string>.Default.Equals(eF, P_0.eF) && EqualityComparer<int>.Default.Equals(ex, P_0.ex) && EqualityComparer<int?>.Default.Equals(ep, P_0.ep) && EqualityComparer<DateTimeOffset?>.Default.Equals(eg, P_0.eg))
				{
					return EqualityComparer<HashSet<DayOfWeek>>.Default.Equals(ea, P_0.ea);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public v k()
		{
			return new v(this);
		}

		[CompilerGenerated]
		private v(v P_0)
		{
			eF = P_0.eF;
			ex = P_0.ex;
			ep = P_0.ep;
			eg = P_0.eg;
			ea = P_0.ea;
		}

		[CompilerGenerated]
		public void o(out string P_0, out int P_1, out int? P_2, out DateTimeOffset? P_3, out HashSet<DayOfWeek> P_4)
		{
			P_0 = v__dup188();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W();
		}
	}

	internal  struct R(DateTime P_0, TimeZoneInfo P_1, bool P_2) : IEquatable<R>
	{
		[CompilerGenerated]
		private  DateTime ee = P_0;

		[CompilerGenerated]
		private  TimeZoneInfo et = P_1;

		[CompilerGenerated]
		private  bool ew = P_2;

		[SpecialName]
		[CompilerGenerated]
		public DateTime o()
		{
			return ee;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(DateTime P_0)
		{
			ee = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public TimeZoneInfo v()
		{
			return et;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(TimeZoneInfo P_0)
		{
			et = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool R__dup196()
		{
			return ew;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(bool P_0)
		{
			ew = P_0;
		}

		[SpecialName]
		public DateTimeOffset Q()
		{
			return r.o__dup179(o(), v());
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bt());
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
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bw());
			P_0.Append(o().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bf());
			P_0.Append(v());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qy());
			P_0.Append(R__dup196().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bA());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(R P_0, R P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(R P_0, R P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<DateTime>.Default.GetHashCode(ee) * -1521134295 + EqualityComparer<TimeZoneInfo>.Default.GetHashCode(et)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ew);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is R)
			{
				return Equals((R)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(R P_0)
		{
			if (EqualityComparer<DateTime>.Default.Equals(ee, P_0.ee) && EqualityComparer<TimeZoneInfo>.Default.Equals(et, P_0.et))
			{
				return EqualityComparer<bool>.Default.Equals(ew, P_0.ew);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out DateTime P_0, out TimeZoneInfo P_1, out bool P_2)
		{
			P_0 = o();
			P_1 = v();
			P_2 = R__dup196();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q ef = new Q();

		public static Comparison<y> eA;

		internal int o(y P_0, y P_1)
		{
			return P_0.R().CompareTo(P_1.R());
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct E
	{
		public TimeSpan? ed;

		public R eO;

		public TimeSpan eH;
	}

	private const int vw = 400;

	private const int vf = 20000;

	public static IReadOnlyList<y> o__dup175(string P_0, DateTimeOffset P_1, DateTimeOffset P_2)
	{
		List<o> list = o__dup176(o__dup183(P_0));
		Dictionary<string, TimeZoneInfo> dictionary = new Dictionary<string, TimeZoneInfo>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, HashSet<DateTime>> dictionary2 = new Dictionary<string, HashSet<DateTime>>(StringComparer.Ordinal);
		foreach (o item3 in list)
		{
			if (item3.eN != null && item3.el != null && o__dup181(item3.el, item3.eC, dictionary, out var r2))
			{
				if (!dictionary2.TryGetValue(item3.eN, out var value))
				{
					value = (dictionary2[item3.eN] = new HashSet<DateTime>());
				}
				value.Add(r2.Q().UtcDateTime);
			}
		}
		List<y> list2 = new List<y>();
		foreach (o item4 in list)
		{
			if (item4.ev == null || string.Equals(item4.eM, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QT(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			HashSet<DateTime> hashSet2 = new HashSet<DateTime>();
			foreach (var item5 in item4.QdO)
			{
				string item = item5.Value;
				string item2 = item5.Params;
				string[] array = item.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
				for (int num = 0; num < array.Length; num++)
				{
					if (o__dup181(array[num], item2, dictionary, out var r3))
					{
						hashSet2.Add(r3.Q().UtcDateTime);
					}
				}
			}
			if (item4.el == null && item4.eN != null && dictionary2.TryGetValue(item4.eN, out var value2))
			{
				hashSet2.UnionWith(value2);
			}
			o__dup177(list2, item4, (item4.el == null) ? item4.eW : null, hashSet2, dictionary, P_1, P_2);
		}
		list2.Sort((y y2, y y3) => y2.R().CompareTo(y3.R()));
		return list2;
	}

	private static List<o> o__dup176(List<string> P_0)
	{
		List<o> list = new List<o>();
		o o2 = null;
		int num = 0;
		foreach (string item in P_0)
		{
			if (item.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qq(), StringComparison.OrdinalIgnoreCase))
			{
				o2 = new o();
				num = 0;
			}
			else
			{
				if (o2 == null)
				{
					continue;
				}
				if (item.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qi(), StringComparison.OrdinalIgnoreCase))
				{
					list.Add(o2);
					o2 = null;
				}
				else if (item.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qb(), StringComparison.OrdinalIgnoreCase))
				{
					num++;
				}
				else if (item.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qj(), StringComparison.OrdinalIgnoreCase))
				{
					num = Math.Max(0, num - 1);
				}
				else
				{
					if (num > 0)
					{
						continue;
					}
					int num2 = item.IndexOf(':');
					if (num2 < 0)
					{
						continue;
					}
					string text = item.Substring(0, num2);
					string text2 = item.Substring(num2 + 1);
					int num3 = text.IndexOf(';');
					string text3 = ((num3 < 0) ? text : text.Substring(0, num3)).ToUpperInvariant();
					string text4 = ((num3 < 0) ? null : text.Substring(num3 + 1));
					if (text3 == null)
					{
						continue;
					}
					switch (text3.Length)
					{
					case 7:
						switch (text3[0])
						{
						case 'S':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qn())
							{
								o2.eo = v__dup186(text2);
							}
							break;
						case 'D':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QJ())
							{
								o2.ev = text2;
								o2.eR = text4;
							}
							break;
						}
						break;
					case 5:
						switch (text3[0])
						{
						case 'D':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qm())
							{
								o2.eQ = text2;
								o2.eE = text4;
							}
							break;
						case 'R':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qz())
							{
								o2.eW = text2;
							}
							break;
						}
						break;
					case 6:
						switch (text3[0])
						{
						case 'E':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QG())
							{
								o2.QdO.Add((text2, text4));
							}
							break;
						case 'S':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QP())
							{
								o2.eM = text2.Trim();
							}
							break;
						}
						break;
					case 3:
						switch (text3[1])
						{
						case 'I':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Eo())
							{
								o2.eN = text2.Trim();
							}
							break;
						case 'R':
							if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ev())
							{
								o2.eX = text2;
							}
							break;
						}
						break;
					case 13:
						if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ER())
						{
							o2.el = text2;
							o2.eC = text4;
						}
						break;
					case 8:
						if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EQ())
						{
							o2.ek = v__dup186(text2);
						}
						break;
					case 11:
						if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EE())
						{
							o2.eB = v__dup186(text2);
						}
						break;
					case 19:
						if (text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EW())
						{
							o2.eZ = text2;
						}
						break;
					}
				}
			}
		}
		return list;
	}

	private static void o__dup177(List<y> P_0, o P_1, string? rrule, HashSet<DateTime> P_3, Dictionary<string, TimeZoneInfo> P_4, DateTimeOffset P_5, DateTimeOffset P_6)
	{
		E e2 = default;
		if (!o__dup181(P_1.ev, P_1.eR, P_4, out e2.eO))
		{
			return;
		}
		string text = P_1.eo ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ek();
		string text2 = q.o(P_1.eZ, P_1.eX, P_1.ek, P_1.eB);
		R? r2 = ((P_1.eQ != null && o__dup181(P_1.eQ, P_1.eE, P_4, out var value)) ? new R?(value) : ((R?)null));
		TimeSpan? ed;
		if (r2.HasValue)
		{
			R valueOrDefault = r2.GetValueOrDefault();
			if (valueOrDefault.v() == e2.eO.v())
			{
				ed = valueOrDefault.o() - e2.eO.o();
				goto IL_0157;
			}
		}
		ed = null;
		goto IL_0157;
		IL_0157:
		e2.ed = ed;
		TimeSpan eH;
		if (r2.HasValue)
		{
			eH = r2.GetValueOrDefault().Q() - e2.eO.Q();
		}
		else
		{
			eH = (e2.eO.R__dup196() ? TimeSpan.FromDays(1) : TimeSpan.FromHours(1));
		}
		e2.eH = eH;
		if (!r2.HasValue && e2.eO.R__dup196())
		{
			e2.ed = TimeSpan.FromDays(1);
		}
		if (rrule == null)
		{
			DateTimeOffset dateTimeOffset = e2.eO.Q();
			DateTimeOffset dateTimeOffset2 = o__dup184(e2.eO.o(), dateTimeOffset, ref e2);
			if (dateTimeOffset2 > P_5 && dateTimeOffset < P_6)
			{
				P_0.Add(new y(text, dateTimeOffset, dateTimeOffset2, e2.eO.R__dup196(), text2));
			}
			return;
		}
		v v2 = o__dup178(rrule, P_4);
		string text3 = v2.v__dup188();
		if ((!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EB()) && !(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EX())) || 1 == 0)
		{
			return;
		}
		int num = ((v2.v__dup188() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EB()) ? v2.R() : (7 * v2.R()));
		int num2 = ((v2.v__dup188() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EX() && v2.W().Count > 0) ? 1 : num);
		DateTime dateTime = e2.eO.o();
		if (!v2.Q().HasValue)
		{
			double totalDays = (P_5 - e2.eO.Q() - e2.eH).TotalDays;
			int num3 = (int)Math.Min(int.MaxValue / Math.Max(1, num), Math.Floor(totalDays / (double)num)) - 1;
			if (num3 > 0)
			{
				dateTime = dateTime.AddDays((double)num3 * (double)num);
			}
		}
		int num4 = 0;
		int num5 = 0;
		for (int num6 = 0; num5 < 400 && num6 < 20000; num6++, dateTime = dateTime.AddDays(num2))
		{
			DateTimeOffset dateTimeOffset3 = o__dup179(dateTime, e2.eO.v());
			if (dateTimeOffset3 >= P_6)
			{
				break;
			}
			DateTimeOffset? dateTimeOffset4 = v2.E();
			if (dateTimeOffset4.HasValue)
			{
				DateTimeOffset valueOrDefault2 = dateTimeOffset4.GetValueOrDefault();
				if (dateTimeOffset3 > valueOrDefault2)
				{
					break;
				}
			}
			int? num7 = v2.Q();
			if (num7.HasValue)
			{
				int valueOrDefault3 = num7.GetValueOrDefault();
				if (num4 >= valueOrDefault3)
				{
					break;
				}
			}
			if (v2.v__dup188() == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EX() && v2.W().Count > 0)
			{
				int num8 = (dateTime.Date - e2.eO.o().Date).Days / 7;
				if (!v2.W().Contains(dateTime.DayOfWeek) || num8 % v2.R() != 0)
				{
					continue;
				}
			}
			num4++;
			if (!P_3.Contains(dateTimeOffset3.UtcDateTime))
			{
				DateTimeOffset dateTimeOffset5 = o__dup184(dateTime, dateTimeOffset3, ref e2);
				if (!(dateTimeOffset5 <= P_5))
				{
					P_0.Add(new y(text, dateTimeOffset3, dateTimeOffset5, e2.eO.R__dup196(), text2));
					num5++;
				}
			}
		}
	}

	private static v o__dup178(string P_0, Dictionary<string, TimeZoneInfo> P_1)
	{
		string text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		int num = 1;
		int? num2 = null;
		DateTimeOffset? dateTimeOffset = null;
		HashSet<DayOfWeek> hashSet = new HashSet<DayOfWeek>();
		string[] array = P_0.Split(';', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text2 in array)
		{
			int num4 = text2.IndexOf('=');
			if (num4 < 0)
			{
				continue;
			}
			string text3 = text2.Substring(0, num4).ToUpperInvariant();
			string text4 = text2.Substring(num4 + 1);
			if (!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EZ()))
			{
				int result2;
				if (!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EN()))
				{
					int result;
					if (!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.El()))
					{
						R r2;
						if (!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EC()))
						{
							if (!(text3 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EM()))
							{
								continue;
							}
							string[] array2 = text4.Split(',');
							int num5 = 0;
							while (num5 < array2.Length)
							{
								string text5 = array2[num5];
								string text6;
								if (text5.Length < 2)
								{
									text6 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
								}
								else
								{
									text6 = text5.Substring(text5.Length - 2).ToUpperInvariant();
								}
								string text7 = text6;
								DayOfWeek? dayOfWeek;
								if (text7 != null)
								{
									int length = text7.Length;
									if (length == 2)
									{
										char c2 = text7[1];
										if ((uint)c2 <= 72u)
										{
											if (c2 != 'A')
											{
												if (c2 != 'E')
												{
													if (c2 != 'H' || !(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Eg()))
													{
														goto IL_03df;
													}
													dayOfWeek = DayOfWeek.Thursday;
												}
												else
												{
													if (!(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ep()))
													{
														goto IL_03df;
													}
													dayOfWeek = DayOfWeek.Wednesday;
												}
											}
											else
											{
												if (!(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ee()))
												{
													goto IL_03df;
												}
												dayOfWeek = DayOfWeek.Saturday;
											}
										}
										else if (c2 != 'O')
										{
											if (c2 != 'R')
											{
												if (c2 != 'U')
												{
													goto IL_03df;
												}
												if (!(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EF()))
												{
													if (!(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ex()))
													{
														goto IL_03df;
													}
													dayOfWeek = DayOfWeek.Sunday;
												}
												else
												{
													dayOfWeek = DayOfWeek.Tuesday;
												}
											}
											else
											{
												if (!(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ea()))
												{
													goto IL_03df;
												}
												dayOfWeek = DayOfWeek.Friday;
											}
										}
										else
										{
											if (!(text7 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ED()))
											{
												goto IL_03df;
											}
											dayOfWeek = DayOfWeek.Monday;
										}
										goto IL_03f1;
									}
								}
								goto IL_03df;
								IL_03f1:
								DayOfWeek? dayOfWeek2 = dayOfWeek;
								if (dayOfWeek2.HasValue)
								{
									DayOfWeek valueOrDefault = dayOfWeek2.GetValueOrDefault();
									hashSet.Add(valueOrDefault);
								}
								num5++;
								continue;
								IL_03df:
								dayOfWeek = null;
								goto IL_03f1;
							}
						}
						else if (o__dup181(text4, null, P_1, out r2))
						{
							dateTimeOffset = r2.Q();
						}
					}
					else if (int.TryParse(text4, out result))
					{
						num2 = result;
					}
				}
				else if (int.TryParse(text4, out result2) && result2 > 0)
				{
					num = result2;
				}
			}
			else
			{
				text = text4.ToUpperInvariant();
			}
		}
		return new v(text, num, num2, dateTimeOffset, hashSet);
	}

	private static DateTimeOffset o__dup179(DateTime P_0, TimeZoneInfo P_1)
	{
		P_0 = DateTime.SpecifyKind(P_0, DateTimeKind.Unspecified);
		if (P_1.IsInvalidTime(P_0))
		{
			P_0 = P_0.AddHours(1.0);
		}
		return TimeZoneInfo.ConvertTime(new DateTimeOffset(P_0, P_1.GetUtcOffset(P_0)), TimeZoneInfo.Local);
	}

	public static bool o__dup180(string P_0, string? parameters, out DateTimeOffset P_2, out bool P_3)
	{
		bool flag = o__dup181(P_0, parameters, null, out var r2);
		P_2 = (flag ? r2.Q() : default(DateTimeOffset));
		P_3 = flag && r2.R__dup196();
		return flag;
	}

	private static bool o__dup181(string P_0, string? parameters, Dictionary<string, TimeZoneInfo>? zones, out R P_3)
	{
		P_3 = default;
		P_0 = P_0.Trim();
		if ((parameters != null && parameters.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Et(), StringComparison.OrdinalIgnoreCase) && !parameters.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ew(), StringComparison.OrdinalIgnoreCase)) || P_0.Length == 8)
		{
			if (!DateTime.TryParseExact((P_0.Length >= 8) ? P_0.Substring(0, 8) : P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ef(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
			{
				return false;
			}
			P_3 = new R(result, TimeZoneInfo.Local, true);
			return true;
		}
		bool flag = P_0.EndsWith('Z');
		string text;
		if (!flag)
		{
			text = P_0;
		}
		else
		{
			string text2 = P_0;
			text = text2.Substring(0, text2.Length - 1);
		}
		if (!DateTime.TryParseExact(text, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EA(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2))
		{
			return false;
		}
		P_3 = new R(result2, flag ? TimeZoneInfo.Utc : v__dup185(parameters, zones), false);
		return true;
	}

	private static TimeZoneInfo v__dup185(string? parameters, Dictionary<string, TimeZoneInfo>? zones)
	{
		string text = o__dup182(parameters, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ed());
		if (text == null)
		{
			return TimeZoneInfo.Local;
		}
		if (zones != null && zones.TryGetValue(text, out TimeZoneInfo value))
		{
			return value;
		}
		TimeZoneInfo timeZoneInfo = TimeZoneInfo.Local;
		string text2 = text;
		while (text2.Length > 0)
		{
			if (TimeZoneInfo.TryFindSystemTimeZoneById(text2, out TimeZoneInfo timeZoneInfo2))
			{
				timeZoneInfo = timeZoneInfo2;
				break;
			}
			int num = text2.IndexOf('/');
			if (num < 0 || text2.IndexOf('/', num + 1) < 0)
			{
				break;
			}
			text2 = text2.Substring(num + 1);
		}
		if (zones != null)
		{
			zones[text] = timeZoneInfo;
		}
		return timeZoneInfo;
	}

	private static string? o__dup182(string? P_0, string name)
	{
		if (P_0 == null)
		{
			return null;
		}
		string[] array = P_0.Split(';');
		foreach (string text in array)
		{
			int num2 = text.IndexOf('=');
			if (num2 >= 0 && text.Substring(0, num2).Trim().Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				string text2 = text.Substring(num2 + 1).Trim().Trim('"')
					.Trim();
				if (text2.Length <= 0)
				{
					return null;
				}
				return text2;
			}
		}
		return null;
	}

	public static List<string> o__dup183(string P_0)
	{
		List<string> list = new List<string>();
		string[] array = P_0.Split('\n');
		for (int num = 0; num < array.Length; num++)
		{
			string text = array[num].TrimEnd('\r');
			if (text.Length > 0 && (text[0] == ' ' || text[0] == '\t') && list.Count > 0)
			{
				List<string> list2 = list;
				list2[list2.Count - 1] += text.Substring(1);
			}
			else
			{
				list.Add(text);
			}
		}
		return list;
	}

	private static string v__dup186(string P_0)
	{
		return P_0.Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EO(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw()).Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EH(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw()).Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EU(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ec())
			.Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Eh(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EI())
			.Replace(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Eu(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ES());
	}

	[CompilerGenerated]
	internal static DateTimeOffset o__dup184(DateTime P_0, DateTimeOffset P_1, ref E P_2)
	{
		if (P_2.ed.HasValue)
		{
			TimeSpan valueOrDefault = P_2.ed.GetValueOrDefault();
			return o__dup179(P_0 + valueOrDefault, P_2.eO.v());
		}
		return P_1 + P_2.eH;
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;
using o;

namespace v;

public sealed class vo
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o eK = new o();

		public static Comparison<P> eV;

		public static Comparison<P> es;

		public static Func<P, bool> eY;

		public static Comparison<P> eL;

		internal int o__dup449(P P_0, P P_1)
		{
			return P_0.Q().CompareTo(P_1.Q());
		}

		internal int v(P P_0, P P_1)
		{
			return P_0.Q().CompareTo(P_1.Q());
		}

		internal bool o__dup450(P P_0)
		{
			return P_0.E() != ReminderRepeat.None;
		}

		internal int R(P P_0, P P_1)
		{
			return P_0.Q().CompareTo(P_1.Q());
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public DateTimeOffset ey;

		internal bool o(P P_0)
		{
			return P_0.Q() <= ey;
		}

		internal bool v__dup451(P P_0)
		{
			return P_0.Q() <= ey;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct R
	{
		public string[] er;
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string eT;

		internal bool o(P P_0)
		{
			return P_0.v() == eT;
		}
	}

	public const int Ra = 16;

	private readonly List<P> Re = new List<P>();

	private static readonly Dictionary<string, string[]> Rt = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
	{
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kD()] = new string[2]
		{
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kF(),
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kx()
		},
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kp()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kg() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ka()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ke() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kt()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kw() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kf()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kA() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kd()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kO() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kU() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kc()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kh() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kI()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ku() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kS()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kK() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kV()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ke() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ks()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kY() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kL()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ky() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kr()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kT() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kq()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ki() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kb()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kj() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kn()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kT() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kJ()] = new string[2]
		{
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.km(),
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kz()
		},
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kG()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kP() },
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bo()] = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kP() }
	};

	public P? QAa
	{
		get
		{
			if (Re.Count <= 0)
			{
				return null;
			}
			return Re[0];
		}
	}

	[SpecialName]
	public IReadOnlyList<P> o__dup429()
	{
		return Re;
	}

	[SpecialName]
	public int v__dup446()
	{
		return Re.Count;
	}

	public P o__dup430(string P_0, DateTimeOffset P_1, ReminderRepeat P_2 = ReminderRepeat.None)
	{
		P p2 = new P(Guid.NewGuid().ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kW()).Substring(0, 8), P_0.Trim(), P_1, P_2);
		Re.Add(p2);
		Re.Sort((P p3, P p4) => p3.Q().CompareTo(p4.Q()));
		while (Re.Count > 16)
		{
			Re.RemoveAt(Re.Count - 1);
		}
		return p2;
	}

	public void o__dup431(IEnumerable<P> P_0)
	{
		Re.Clear();
		Re.AddRange(P_0);
		Re.Sort((P p2, P p3) => p2.Q().CompareTo(p3.Q()));
	}

	public bool o__dup432(string P_0)
	{
		return Re.RemoveAll((P p2) => p2.v() == P_0) > 0;
	}

	public void R__dup448()
	{
		Re.Clear();
	}

	public IReadOnlyList<P> o__dup433(DateTimeOffset P_0, TimeZoneInfo? zone = null)
	{
		if (Re.Count == 0 || Re[0].Q() > P_0)
		{
			return Array.Empty<P>();
		}
		P[] array = Re.Where((P p3) => p3.Q() <= P_0).ToArray();
		Re.RemoveAll((P p3) => p3.Q() <= P_0);
		foreach (P item in array.Where((P p3) => p3.E() != ReminderRepeat.None))
		{
			List<P> re = Re;
			P p2 = item.W();
			p2.o(o__dup435(item.Q(), item.E(), P_0, zone));
			re.Add(p2);
		}
		Re.Sort((P p3, P p4) => p3.Q().CompareTo(p4.Q()));
		return array;
	}

	public P o__dup434(P P_0, TimeSpan P_1, DateTimeOffset P_2)
	{
		return o__dup430(P_0.R(), P_2 + P_1, ReminderRepeat.None);
	}

	public static DateTimeOffset o__dup435(DateTimeOffset P_0, ReminderRepeat P_1, DateTimeOffset P_2, TimeZoneInfo? P_3 = null)
	{
		if (P_1 == ReminderRepeat.None)
		{
			return P_0;
		}
		P_3 = v__dup447(P_0, P_3);
		DateTime dateTime = TimeZoneInfo.ConvertTime(P_0, P_3).DateTime;
		DateTimeOffset dateTimeOffset;
		do
		{
			dateTime = ((P_1 == ReminderRepeat.Weekly) ? dateTime.AddDays(7.0) : dateTime.AddDays(1.0));
			if (P_1 == ReminderRepeat.Weekdays)
			{
				while (true)
				{
					DayOfWeek dayOfWeek = dateTime.DayOfWeek;
					if ((dayOfWeek != DayOfWeek.Sunday && dayOfWeek != DayOfWeek.Saturday) || 1 == 0)
					{
						break;
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
			dateTimeOffset = o__dup437(dateTime, P_3);
		}
		while (dateTimeOffset <= P_2);
		return dateTimeOffset;
	}

	public static DateTimeOffset o__dup436(DateTimeOffset P_0, int P_1, TimeZoneInfo? P_2 = null)
	{
		P_2 = v__dup447(P_0, P_2);
		return o__dup437(TimeZoneInfo.ConvertTime(P_0, P_2).Date.AddDays(1.0).AddHours(P_1), P_2);
	}

	public static DateTimeOffset o__dup437(DateTime P_0, TimeZoneInfo P_1)
	{
		P_0 = DateTime.SpecifyKind(P_0, DateTimeKind.Unspecified);
		if (P_1.IsInvalidTime(P_0))
		{
			P_0 = P_0.AddHours(1.0);
		}
		return new DateTimeOffset(P_0, P_1.GetUtcOffset(P_0));
	}

	private static TimeZoneInfo v__dup447(DateTimeOffset P_0, TimeZoneInfo? zone)
	{
		if (zone != null)
		{
			return zone;
		}
		TimeZoneInfo local = TimeZoneInfo.Local;
		if (!(local.GetUtcOffset(P_0) == P_0.Offset))
		{
			return TimeZoneInfo.CreateCustomTimeZone(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kk(), P_0.Offset, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kk(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kk());
		}
		return local;
	}

	public static P? o__dup438(string P_0, DateTimeOffset P_1)
	{
		return o__dup440(P_0, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kB());
	}

	public static P? o__dup439(string line, DateTimeOffset P_1, TimeZoneInfo? P_2)
	{
		return o__dup440(line, P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kB(), P_2);
	}

	public static P? o__dup440(string P_0, DateTimeOffset P_1, string P_2, TimeZoneInfo? zone = null)
	{
		string text = P_0.Trim();
		if (text.Length == 0)
		{
			return null;
		}
		string[] er;
		if (!Rt.TryGetValue(P_2 ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), out string[] value))
		{
			er = new string[1] { AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kX() };
		}
		else
		{
			string text2 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kX();
			string[] array = value;
			int num = 0;
			string[] array2 = new string[1 + array.Length];
			array2[num] = text2;
			num++;
			ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(array);
			readOnlySpan.CopyTo(new Span<string>(array2).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			er = array2;
		}
		R r2 = default;
		r2.er = er;
		bool flag = false;
		if (o__dup445(ref text, ref r2))
		{
			flag = true;
		}
		o__dup443(ref text, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vc());
		if (!flag && o__dup445(ref text, ref r2))
		{
			flag = true;
		}
		zone = v__dup447(P_1, zone);
		DateTimeOffset dateTimeOffset = (flag ? o__dup436(P_1, 9, zone) : P_1.AddHours(1.0));
		string text3 = text.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		DateTimeOffset? dateTimeOffset2 = o__dup441(text3, P_1, flag, zone);
		if (dateTimeOffset2.HasValue)
		{
			DateTimeOffset valueOrDefault = dateTimeOffset2.GetValueOrDefault();
			dateTimeOffset = valueOrDefault;
			text = text.Substring(text3.Length).TrimStart();
		}
		else
		{
			TimeSpan? timeSpan = o__dup442(text3, ref text);
			if (timeSpan.HasValue)
			{
				TimeSpan valueOrDefault2 = timeSpan.GetValueOrDefault();
				dateTimeOffset = P_1 + valueOrDefault2;
			}
		}
		string text4 = text.Trim();
		return new P(Guid.NewGuid().ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kW()).Substring(0, 8), (text4.Length > 0) ? text4 : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kv(), dateTimeOffset);
	}

	private static DateTimeOffset? o__dup441(string P_0, DateTimeOffset P_1, bool P_2, TimeZoneInfo P_3)
	{
		if (!P_0.Contains(':'))
		{
			return null;
		}
		if (!TimeSpan.TryParseExact(P_0, new string[2]
		{
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kZ(),
			AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kN()
		}, CultureInfo.InvariantCulture, out var result))
		{
			return null;
		}
		DateTime date = TimeZoneInfo.ConvertTime(P_1, P_3).Date;
		DateTimeOffset dateTimeOffset = o__dup437((P_2 ? date.AddDays(1.0) : date) + result, P_3);
		return (!P_2 && dateTimeOffset <= P_1) ? o__dup437(date.AddDays(1.0) + result, P_3) : dateTimeOffset;
	}

	private static TimeSpan? o__dup442(string P_0, ref string P_1)
	{
		if (P_0.Length == 0)
		{
			return null;
		}
		char c2 = char.ToLowerInvariant(P_0[P_0.Length - 1]);
		string text;
		if (!char.IsDigit(c2))
		{
			text = P_0.Substring(0, P_0.Length - 1);
		}
		else
		{
			text = P_0;
		}
		string text2 = text;
		if (text2.Length == 0 || !int.TryParse(text2, NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result <= 0)
		{
			return null;
		}
		TimeSpan value = c2 switch
		{
			'h' => TimeSpan.FromHours(result), 
			's' => TimeSpan.FromSeconds(result), 
			_ => TimeSpan.FromMinutes(result), 
		};
		P_1 = P_1.Substring(P_0.Length).TrimStart();
		string text3 = P_1.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		if (char.IsDigit(c2) && text3.Length > 0)
		{
			string text4 = text3.ToLowerInvariant();
			if (text4.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kl()))
			{
				value = TimeSpan.FromHours(result);
				P_1 = P_1.Substring(text3.Length).TrimStart();
			}
			else if (text4.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vm()))
			{
				value = TimeSpan.FromMinutes(result);
				P_1 = P_1.Substring(text3.Length).TrimStart();
			}
			else if (text4.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vJ()))
			{
				value = TimeSpan.FromSeconds(result);
				P_1 = P_1.Substring(text3.Length).TrimStart();
			}
		}
		return value;
	}

	private static bool o__dup443(ref string P_0, string P_1)
	{
		if (!P_0.StartsWith(P_1, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (P_0.Length > P_1.Length && P_0[P_1.Length] != ' ')
		{
			return false;
		}
		P_0 = P_0.Substring(P_1.Length).TrimStart();
		return true;
	}

	public static string o__dup444(TimeSpan P_0)
	{
		double totalSeconds = P_0.TotalSeconds;
		if (!(totalSeconds < 60.0))
		{
			if (!(totalSeconds <= 3600.0))
			{
				if (totalSeconds <= 86400.0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
					defaultInterpolatedStringHandler.AppendFormatted(Math.Ceiling(P_0.TotalHours), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
					defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vz());
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(Math.Ceiling(P_0.TotalDays), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
				defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kM());
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler3.AppendFormatted(Math.Ceiling(P_0.TotalMinutes), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
			defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.z());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kC();
	}

	[CompilerGenerated]
	internal static bool o__dup445(ref string P_0, ref R P_1)
	{
		string[] array = P_1.er;
		foreach (string text in array)
		{
			if (o__dup443(ref P_0, text))
			{
				return true;
			}
		}
		return false;
	}
}
public static class vO
{
	public static int o(WidgetTiles P_0)
	{
		return o(vt.o__dup552(P_0));
	}

	public static int o(IReadOnlyList<WidgetTiles> P_0)
	{
		if (Math.Min(P_0.Count, 4) < 3)
		{
			return 1;
		}
		return 2;
	}

	public static vd o(WidgetTiles P_0, float P_1, float P_2, float P_3, float P_4, float P_5, float P_6)
	{
		return o(vt.o__dup552(P_0), P_1, P_2, P_3, P_4, P_5, P_6);
	}

	public static vd o(IReadOnlyList<WidgetTiles> P_0, float P_1, float P_2, float P_3, float P_4, float P_5, float P_6)
	{
		WidgetTiles[] array = P_0.Take(4).ToArray();
		if (array.Length == 4)
		{
			float num = (P_3 - P_5) / 2f;
			float num2 = P_2 + P_4 + P_5;
			return new vd(new _003C_003Ez__ReadOnlyArray<vA>(new vA[4]
			{
				new vA(array[0], new vf(P_1, P_2, num, P_4)),
				new vA(array[1], new vf(P_1 + num + P_5, P_2, num, P_4)),
				new vA(array[2], new vf(P_1, num2, num, P_4)),
				new vA(array[3], new vf(P_1 + num + P_5, num2, num, P_4))
			}), P_1 + P_3 / 2f, P_2 + P_4 + P_5 / 2f, 2);
		}
		float num3 = P_2 + P_4 / 2f;
		if (array.Length <= 1)
		{
			return new vd(new _003C_003Ez__ReadOnlySingleElementList<vA>(new vA((array.Length == 1) ? array[0] : WidgetTiles.None, new vf(P_1, P_2, P_3 - P_6 - P_5, P_4))), P_1 + P_3 - P_6 / 2f, num3, 1);
		}
		float num4 = (P_3 - P_6 - P_5 * 2f) / 2f;
		List<vA> list = new List<vA>
		{
			new vA(array[0], new vf(P_1, P_2, num4, P_4)),
			new vA(array[1], new vf(P_1 + P_3 - num4, P_2, num4, P_4))
		};
		if (array.Length == 3)
		{
			list.Add(new vA(array[2], new vf(P_1, P_2 + P_4 + P_5, P_3, P_4)));
		}
		return new vd(list, P_1 + P_3 / 2f, num3, (array.Length != 3) ? 1 : 2);
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;
internal sealed class k : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup78 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup92(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup92(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 38)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.r);
					if (num2 >= 0)
					{
						runtextpos = num + num2;
						return true;
					}
				}
				runtextpos = P_0.Length;
				return false;
			}

			private bool v(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				int start = num;
				int num2 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				if (!span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.q()))
				{
					o__dup93(0);
					return false;
				}
				num += 36;
				span = P_0.Slice(num);
				num2 = num;
				int num3 = span.IndexOf('"');
				if (num3 < 0)
				{
					num3 = span.Length;
				}
				if (num3 == 0)
				{
					o__dup93(0);
					return false;
				}
				span = span.Slice(num3);
				num += num3;
				Capture(1, num2, num);
				if (span.IsEmpty || span[0] != '"')
				{
					o__dup93(0);
					return false;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup93(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup78();
		}
	}

	internal static readonly k k__dup91 = new k();

	private k()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.N();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}
public static class K
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o aT = new o();

		public static Func<string, string> aq;

		public static Func<string, bool> ai;

		internal string o__dup116(string P_0)
		{
			return Regex.Replace(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim();
		}

		internal bool v(string P_0)
		{
			return Regex.Replace(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bN(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Contains('H');
		}
	}

	public const string vo = "system";

	public const string vv = "12h";

	public const string vR = "24h";

	private static volatile TimeFormatMode vQ;

	private static readonly ConcurrentDictionary<string, bool> vE = new ConcurrentDictionary<string, bool>();

	private static readonly ConcurrentDictionary<string, string> vW = new ConcurrentDictionary<string, string>();

	[SpecialName]
	public static TimeFormatMode o__dup104()
	{
		return vQ;
	}

	[SpecialName]
	public static void o__dup105(TimeFormatMode P_0)
	{
		vQ = P_0;
	}

	public static TimeFormatMode o__dup106(string? P_0)
	{
		string text = P_0?.Trim().ToLowerInvariant();
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ru()))
		{
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RS())
			{
				return TimeFormatMode.Hour24;
			}
			return TimeFormatMode.System;
		}
		return TimeFormatMode.Hour12;
	}

	public static string v(TimeFormatMode P_0)
	{
		return P_0 switch
		{
			TimeFormatMode.Hour12 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ru(), 
			TimeFormatMode.Hour24 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RS(), 
			_ => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RK(), 
		};
	}

	public static bool o__dup107(TimeFormatMode P_0, CultureInfo P_1)
	{
		return P_0 switch
		{
			TimeFormatMode.Hour24 => true, 
			TimeFormatMode.Hour12 => false, 
			_ => v(P_1.DateTimeFormat.ShortTimePattern), 
		};
	}

	public static string o__dup108(DateTimeOffset P_0, TimeFormatMode P_1, CultureInfo P_2)
	{
		string shortTimePattern = P_2.DateTimeFormat.ShortTimePattern;
		bool flag = o__dup107(P_1, P_2);
		if (v(shortTimePattern) == flag)
		{
			return P_0.ToString(shortTimePattern, P_2);
		}
		if (!flag)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(R(P_0));
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Minute, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw());
			defaultInterpolatedStringHandler.AppendFormatted(o__dup112(P_0, P_2));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rs(), P_2);
	}

	public static (string Digits, string Suffix) v(DateTimeOffset P_0, TimeFormatMode P_1, CultureInfo P_2)
	{
		if (o__dup107(P_1, P_2))
		{
			return (Digits: o__dup108(P_0, P_1, P_2), Suffix: AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		string shortTimePattern = P_2.DateTimeFormat.ShortTimePattern;
		if (v(shortTimePattern))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(R(P_0));
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Minute, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
			return (Digits: defaultInterpolatedStringHandler.ToStringAndClear(), Suffix: o__dup112(P_0, P_2));
		}
		string orAdd = vW.GetOrAdd(shortTimePattern, (string input) => Regex.Replace(input, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim());
		string item;
		if (orAdd.Length <= 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler2.AppendFormatted(R(P_0));
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
			defaultInterpolatedStringHandler2.AppendFormatted(P_0.Minute, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
			item = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		else
		{
			item = P_0.ToString(orAdd, P_2);
		}
		return (Digits: item, Suffix: o__dup112(P_0, P_2));
	}

	public static string o__dup109(DateTimeOffset P_0, DateTimeOffset P_1, TimeFormatMode P_2, CultureInfo P_3)
	{
		if (!(P_0.Date == P_1.Date))
		{
			return P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RY(), P_3) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw() + o__dup108(P_0, P_2, P_3);
		}
		return o__dup108(P_0, P_2, P_3);
	}

	public static string o__dup110(DateTimeOffset P_0)
	{
		return o__dup108(P_0, o__dup104(), CultureInfo.CurrentCulture);
	}

	public static (string Digits, string Suffix) v(DateTimeOffset P_0)
	{
		return v(P_0, o__dup104(), CultureInfo.CurrentCulture);
	}

	public static string o__dup111(DateTimeOffset P_0, DateTimeOffset P_1)
	{
		return o__dup109(P_0, P_1, o__dup104(), CultureInfo.CurrentCulture);
	}

	private static int R(DateTimeOffset P_0)
	{
		if (P_0.Hour % 12 != 0)
		{
			return P_0.Hour % 12;
		}
		return 12;
	}

	private static string o__dup112(DateTimeOffset P_0, CultureInfo P_1)
	{
		DateTimeFormatInfo dateTimeFormat = P_1.DateTimeFormat;
		string text = ((P_0.Hour < 12) ? dateTimeFormat.AMDesignator : dateTimeFormat.PMDesignator);
		if (text.Length <= 0)
		{
			if (P_0.Hour >= 12)
			{
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RL();
			}
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ry();
		}
		return text;
	}

	private static bool v(string P_0)
	{
		return vE.GetOrAdd(P_0, (string input) => Regex.Replace(input, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bN(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Contains('H'));
	}
}

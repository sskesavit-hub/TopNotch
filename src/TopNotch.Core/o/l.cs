using System;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class l : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup120 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup125(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup125(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 6)
				{
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					int num2;
					for (num2 = 0; num2 < readOnlySpan.Length - 5; num2++)
					{
						int num3 = readOnlySpan.Slice(num2).IndexOf('<');
						if (num3 < 0)
						{
							break;
						}
						num2 += num3;
						if ((uint)(num2 + 4) >= (uint)readOnlySpan.Length)
						{
							break;
						}
						char c2;
						if (((((c2 = readOnlySpan[num2 + 4]) | 0x20) == 107) | (c2 == 'K')) && (readOnlySpan[num2 + 1] | 0x20) == 108)
						{
							runtextpos = num + num2;
							return true;
						}
					}
				}
				runtextpos = P_0.Length;
				return false;
			}

			private bool v(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				char c2;
				if ((uint)readOnlySpan.Length < 5u || readOnlySpan[0] != '<' || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jj(), StringComparison.OrdinalIgnoreCase) || ((((c2 = readOnlySpan[4]) | 0x20) != 107) & (c2 != 'K')))
				{
					return false;
				}
				if (!U.v(P_0, num + 5))
				{
					return false;
				}
				int num2 = readOnlySpan.Slice(5).IndexOf('>');
				if (num2 < 0)
				{
					num2 = readOnlySpan.Length - 5;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				if ((uint)readOnlySpan.Length < 6u || readOnlySpan[5] != '>')
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 6);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup120();
		}
	}

	internal static readonly l l__dup122 = new l();

	private l()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.F();
		roptions = RegexOptions.IgnoreCase;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public static class L
{
	public static bool o(DateTime P_0, DateTime? P_1, DateTime? P_2, bool P_3)
	{
		if (P_1.HasValue)
		{
			DateTime valueOrDefault = P_1.GetValueOrDefault();
			if (P_2.HasValue)
			{
				DateTime valueOrDefault2 = P_2.GetValueOrDefault();
				TimeSpan timeOfDay = valueOrDefault.TimeOfDay;
				TimeSpan timeOfDay2 = valueOrDefault2.TimeOfDay;
				if (timeOfDay == timeOfDay2)
				{
					return P_3;
				}
				TimeSpan timeOfDay3 = P_0.TimeOfDay;
				if (!(timeOfDay < timeOfDay2))
				{
					if (!(timeOfDay3 >= timeOfDay))
					{
						return timeOfDay3 < timeOfDay2;
					}
					return true;
				}
				if (timeOfDay3 >= timeOfDay)
				{
					return timeOfDay3 < timeOfDay2;
				}
				return false;
			}
		}
		return P_3;
	}

	public static DateTime o(DateTimeOffset P_0, TimeSpan P_1)
	{
		return P_0.UtcDateTime + P_1;
	}
}

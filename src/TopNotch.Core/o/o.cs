using System;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class o : Regex
{
	private sealed class o__dup113 : RegexRunnerFactory
	{
		private sealed class o__dup115 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup119(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup119(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 32)
				{
					int num2 = P_0.Slice(num).IndexOfAnyInRange('a', 'p');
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
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				readOnlySpan = P_0.Slice(num);
				int num2 = num;
				if (U.c)
				{
					CheckTimeout();
				}
				if ((uint)(num - 1) < P_0.Length && char.IsAsciiLetterLower(P_0[num - 1]))
				{
					num--;
					return false;
				}
				num = num2;
				readOnlySpan = P_0.Slice(num);
				if ((uint)readOnlySpan.Length < 32u || readOnlySpan.Slice(0, 32).ContainsAnyExceptInRange('a', 'p'))
				{
					return false;
				}
				num += 32;
				readOnlySpan = P_0.Slice(num);
				int num3 = num;
				if (U.c)
				{
					CheckTimeout();
				}
				if (!readOnlySpan.IsEmpty && char.IsAsciiLetterLower(readOnlySpan[0]))
				{
					return false;
				}
				num = num3;
				readOnlySpan = P_0.Slice(num);
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup115();
		}
	}

	internal static readonly global::o.o o__dup118;

	private o()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.E();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o__dup113();
		capsize = 1;
	}

	static o()
	{
		
	}
}
internal sealed class O : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup123 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup126(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup126(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 9)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.T);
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
				ReadOnlySpan<char> span = P_0.Slice(num);
				if ((uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.i(), StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				num += 8;
				span = P_0.Slice(num);
				int num2;
				for (num2 = 0; (uint)num2 < (uint)span.Length; num2++)
				{
					char c2;
					if (!(((c2 = span[num2]) < '\u0080') ? ((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Jv()[(int)c2 >> 4] & (1 << (c2 & 0xF))) != 0) : RegexRunner.CharInClass(c2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Jo())))
					{
						break;
					}
				}
				if (num2 == 0)
				{
					return false;
				}
				span = span.Slice(num2);
				Capture(0, start, runtextpos = num + num2);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup123();
		}
	}

	internal static readonly O O__dup124 = new O();

	private O()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.h();
		roptions = RegexOptions.IgnoreCase;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}

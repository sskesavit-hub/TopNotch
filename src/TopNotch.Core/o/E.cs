using System;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class E : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup23 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup28(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup28(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if ((uint)num < (uint)P_0.Length && num == 0)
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
				int num2;
				for (num2 = 0; num2 < 100 && (uint)num2 < (uint)readOnlySpan.Length; num2++)
				{
					char c2;
					if ((c2 = readOnlySpan[num2]) >= '{')
					{
						break;
					}
					if ((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0)
					{
						break;
					}
				}
				if (num2 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				if ((uint)num < (uint)P_0.Length)
				{
					return false;
				}
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup23();
		}
	}

	internal static readonly E E__dup25 = new E();

	private E()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.X();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
internal sealed class e : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup26 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup29(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup29(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 4 && num == 0)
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
				if (readOnlySpan.IsEmpty)
				{
					return false;
				}
				switch (readOnlySpan[0])
				{
				case 'M':
				case 'm':
					if ((uint)readOnlySpan.Length < 4u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nb(), StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					num += 4;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'S':
				case 's':
					if ((uint)readOnlySpan.Length < 6u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nj(), StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					num += 6;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'A':
				case 'a':
					if ((uint)readOnlySpan.Length < 8u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nn(), StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					num += 8;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'D':
				case 'd':
					if ((uint)readOnlySpan.Length < 4u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nJ(), StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					num += 4;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'E':
				case 'e':
					if ((uint)readOnlySpan.Length < 8u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nm(), StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					num += 8;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'C':
				case 'c':
					if ((uint)readOnlySpan.Length < 5u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nz(), StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					num += 5;
					readOnlySpan = P_0.Slice(num);
					break;
				default:
					return false;
				}
				if (num < P_0.Length - 1 || ((uint)num < (uint)P_0.Length && P_0[num] != '\n'))
				{
					return false;
				}
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup26();
		}
	}

	internal static readonly e e__dup27 = new e();

	private e()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.A();
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class W : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup189 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup194(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup194(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 72)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.Y);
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
				if (!span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.y()))
				{
					o__dup195(0);
					return false;
				}
				num += 60;
				span = P_0.Slice(num);
				num2 = num;
				char c2;
				if ((uint)span.Length < 11u || (c2 = span[0]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[1]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[2]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[3]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[4]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[5]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[6]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[7]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[8]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[9]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = span[10]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0)
				{
					o__dup195(0);
					return false;
				}
				num += 11;
				span = P_0.Slice(num);
				Capture(1, num2, num);
				if (span.IsEmpty || span[0] != '"')
				{
					o__dup195(0);
					return false;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup195(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup189();
		}
	}

	internal static readonly W W__dup193 = new W();

	private W()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Z();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}
internal sealed class w : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup197 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup199(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup199(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 10)
				{
					while (true)
					{
						ReadOnlySpan<char> span = P_0.Slice(num);
						int num2 = span.IndexOfAny('-', '–', '—');
						if (num2 < 0)
						{
							break;
						}
						int num3 = num2 - 1;
						while ((uint)num3 < (uint)span.Length && char.IsWhiteSpace(span[num3]))
						{
							num3--;
						}
						if (num2 - num3 - 1 < 1)
						{
							num += num2 + 1;
							continue;
						}
						runtextpos = num + num3 + 1;
						runtrackpos = num + num2;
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
				int num3 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				num = runtrackpos;
				span = P_0.Slice(num);
				if (runtextpos < num)
				{
					runtextpos = num;
				}
				char c2;
				if (span.IsEmpty || (((c2 = span[0]) != '-') & (c2 != '–') & (c2 != '—')))
				{
					o__dup200(0);
					return false;
				}
				num++;
				span = P_0.Slice(num);
				int num4;
				for (num4 = 0; (uint)num4 < (uint)span.Length && char.IsWhiteSpace(span[num4]); num4++)
				{
				}
				if (num4 == 0)
				{
					o__dup200(0);
					return false;
				}
				span = span.Slice(num4);
				num += num4;
				if ((uint)span.Length < 7u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nG(), StringComparison.OrdinalIgnoreCase))
				{
					o__dup200(0);
					return false;
				}
				num += 7;
				span = P_0.Slice(num);
				num2 = 0;
				while (true)
				{
					U.o(ref runstack, ref num3, Crawlpos(), num);
					num2++;
					int start2 = num;
					int num5;
					for (num5 = 0; (uint)num5 < (uint)span.Length && char.IsWhiteSpace(span[num5]); num5++)
					{
					}
					if (num5 != 0)
					{
						span = span.Slice(num5);
						num += num5;
						if ((uint)span.Length >= 5u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nP(), StringComparison.OrdinalIgnoreCase))
						{
							num += 5;
							span = P_0.Slice(num);
							Capture(1, start2, num);
							if (num2 == 0)
							{
								continue;
							}
							goto IL_0382;
						}
					}
					goto IL_0305;
					IL_0382:
					if (num >= P_0.Length - 1 && ((uint)num >= (uint)P_0.Length || P_0[num] == '\n'))
					{
						break;
					}
					goto IL_0305;
					IL_0305:
					if (--num2 < 0)
					{
						o__dup200(0);
						return false;
					}
					num = runstack[--num3];
					o__dup200(runstack[--num3]);
					span = P_0.Slice(num);
					goto IL_0382;
				}
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup200(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup197();
		}
	}

	internal static readonly w w__dup198 = new w();

	private w()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.O();
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class X : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup216 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup228(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup228(ReadOnlySpan<char> P_0)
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
						if ((readOnlySpan[num2 + 1] | 0x20) == 104 && (readOnlySpan[num2 + 4] | 0x20) == 100)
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
				int num2 = 0;
				int num3 = 0;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if ((uint)readOnlySpan.Length < 5u || readOnlySpan[0] != '<' || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jq(), StringComparison.OrdinalIgnoreCase))
				{
					o__dup229(0);
					return false;
				}
				num += 5;
				readOnlySpan = P_0.Slice(num);
				num2 = 0;
				while (true)
				{
					U.o(ref runstack, ref num3, Crawlpos(), num);
					num2++;
					int start2 = num;
					if (readOnlySpan.IsEmpty || !char.IsWhiteSpace(readOnlySpan[0]))
					{
						goto IL_01c1;
					}
					int num4 = readOnlySpan.Slice(1).IndexOf('>');
					if (num4 < 0)
					{
						num4 = readOnlySpan.Length - 1;
					}
					readOnlySpan = readOnlySpan.Slice(num4);
					num += num4;
					num++;
					readOnlySpan = P_0.Slice(num);
					Capture(1, start2, num);
					if (num2 == 0)
					{
						continue;
					}
					goto IL_023e;
					IL_023e:
					if (!readOnlySpan.IsEmpty && readOnlySpan[0] == '>')
					{
						break;
					}
					goto IL_01c1;
					IL_01c1:
					if (--num2 < 0)
					{
						o__dup229(0);
						return false;
					}
					num = runstack[--num3];
					o__dup229(runstack[--num3]);
					readOnlySpan = P_0.Slice(num);
					goto IL_023e;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup229(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup216();
		}
	}

	internal static readonly X X__dup227 = new X();

	private X()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.C();
		roptions = RegexOptions.IgnoreCase;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}
internal sealed class x : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup230 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup232(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					CheckTimeout();
				}
			}

			private bool o__dup232(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 2)
				{
					ReadOnlySpan<char> span = P_0.Slice(num);
					int num2 = span.IndexOfAny('(', '[');
					if (num2 >= 0)
					{
						int num3 = num2 - 1;
						while ((uint)num3 < (uint)span.Length && char.IsWhiteSpace(span[num3]))
						{
							num3--;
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
				if (span.IsEmpty || (((c2 = span[0]) != '(') & (c2 != '[')))
				{
					return false;
				}
				num++;
				span = P_0.Slice(num);
				num2 = num;
				int num4 = span.IndexOfAny(U.s);
				if (num4 < 0)
				{
					num4 = span.Length;
				}
				span = span.Slice(num4);
				num += num4;
				num3 = num;
				while (span.IsEmpty || (((c2 = span[0]) != ')') & (c2 != ']')))
				{
					CheckTimeout();
					if (num2 >= num3 || (num3 = P_0.Slice(num2, num3 - num2).LastIndexOfAny(')', ']')) < 0)
					{
						return false;
					}
					num3 += num2;
					num = num3;
					span = P_0.Slice(num);
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup230();
		}
	}

	internal static readonly x x__dup231 = new x();

	private x()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.e();
		roptions = RegexOptions.CultureInvariant;
		internalMatchTimeout = TimeSpan.FromMilliseconds(100L);
		factory = new o();
		capsize = 1;
	}
}

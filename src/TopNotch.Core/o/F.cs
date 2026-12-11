using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class F : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup30 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup33(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup33(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 10 && num == 0)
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
				int num2 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				if (num != 0)
				{
					o__dup34(0);
					return false;
				}
				if ((uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jm(), StringComparison.OrdinalIgnoreCase))
				{
					o__dup34(0);
					return false;
				}
				int num3;
				for (num3 = 8; (uint)num3 < (uint)span.Length && char.IsWhiteSpace(span[num3]); num3++)
				{
				}
				span = span.Slice(num3);
				num += num3;
				num2 = num;
				char c2;
				if (!span.IsEmpty && (((c2 = span[0]) == '+') | (c2 == '-')))
				{
					span = span.Slice(1);
					num++;
				}
				int num4;
				for (num4 = 0; (uint)num4 < (uint)span.Length && char.IsDigit(span[num4]); num4++)
				{
				}
				if (num4 == 0)
				{
					o__dup34(0);
					return false;
				}
				span = span.Slice(num4);
				num += num4;
				Capture(1, num2, num);
				int num5;
				for (num5 = 0; (uint)num5 < (uint)span.Length && char.IsWhiteSpace(span[num5]); num5++)
				{
				}
				span = span.Slice(num5);
				num += num5;
				if (span.IsEmpty || span[0] != ']')
				{
					o__dup34(0);
					return false;
				}
				if (2 < span.Length || (1 < span.Length && span[1] != '\n'))
				{
					o__dup34(0);
					return false;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup34(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup30();
		}
	}

	internal static readonly F F__dup32 = new F();

	private F()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.a();
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}
internal sealed class f : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup38 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup41(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup41(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 5)
				{
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					int num2;
					for (num2 = 0; num2 < readOnlySpan.Length - 4; num2++)
					{
						int num3 = readOnlySpan.Slice(num2).IndexOf('<');
						if (num3 < 0)
						{
							break;
						}
						num2 += num3;
						if ((uint)(num2 + 1) >= (uint)readOnlySpan.Length)
						{
							break;
						}
						if (char.IsDigit(readOnlySpan[num2 + 1]))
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
				int num4 = 0;
				int num5 = 0;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != '<')
				{
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				int num6;
				for (num6 = 0; num6 < 3 && (uint)num6 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num6]); num6++)
				{
				}
				if (num6 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num6);
				num += num6;
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != ':')
				{
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				num2 = num;
				int num7;
				for (num7 = 0; num7 < 2 && (uint)num7 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num7]); num7++)
				{
				}
				if (num7 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num7);
				num += num7;
				num3 = num;
				num2++;
				while (true)
				{
					num4 = 0;
					while (true)
					{
						U.o(ref runstack, ref num5, num);
						num4++;
						char c2;
						if (!readOnlySpan.IsEmpty && !(((c2 = readOnlySpan[0]) != '.') & (c2 != ':')))
						{
							num++;
							readOnlySpan = P_0.Slice(num);
							int num8;
							for (num8 = 0; num8 < 3 && (uint)num8 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num8]); num8++)
							{
							}
							if (num8 != 0)
							{
								readOnlySpan = readOnlySpan.Slice(num8);
								num += num8;
								if (num4 == 0)
								{
									continue;
								}
								goto IL_03b5;
							}
						}
						goto IL_036e;
						IL_03b5:
						if (!readOnlySpan.IsEmpty && readOnlySpan[0] == '>')
						{
							Capture(0, start, runtextpos = num + 1);
							return true;
						}
						goto IL_036e;
						IL_036e:
						if (--num4 < 0)
						{
							break;
						}
						num = runstack[--num5];
						readOnlySpan = P_0.Slice(num);
						goto IL_03b5;
					}
					if (U.c)
					{
						CheckTimeout();
					}
					if (num2 >= num3)
					{
						break;
					}
					num = --num3;
					readOnlySpan = P_0.Slice(num);
				}
				return false;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup38();
		}
	}

	internal static readonly f f__dup39 = new f();

	private f()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.H();
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class D : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup40 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup44(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup44(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 5 && num == runtextstart)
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
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if (num != runtextstart)
				{
					o__dup45(0);
					return false;
				}
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != '[')
				{
					o__dup45(0);
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				num2 = num;
				int num9;
				for (num9 = 0; num9 < 3 && (uint)num9 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num9]); num9++)
				{
				}
				if (num9 == 0)
				{
					o__dup45(0);
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num9);
				num += num9;
				Capture(1, num2, num);
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != ':')
				{
					o__dup45(0);
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				num3 = num;
				num5 = num;
				int num10;
				for (num10 = 0; num10 < 2 && (uint)num10 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num10]); num10++)
				{
				}
				if (num10 == 0)
				{
					o__dup45(0);
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num10);
				num += num10;
				num6 = num;
				num5++;
				while (true)
				{
					num4 = Crawlpos();
					Capture(2, num3, num);
					num7 = 0;
					while (true)
					{
						U.o(ref runstack, ref num8, Crawlpos(), num);
						num7++;
						char c2;
						if (!readOnlySpan.IsEmpty && !(((c2 = readOnlySpan[0]) != '.') & (c2 != ':')))
						{
							num++;
							readOnlySpan = P_0.Slice(num);
							int start2 = num;
							int num11;
							for (num11 = 0; num11 < 3 && (uint)num11 < (uint)readOnlySpan.Length && char.IsDigit(readOnlySpan[num11]); num11++)
							{
							}
							if (num11 != 0)
							{
								readOnlySpan = readOnlySpan.Slice(num11);
								num += num11;
								Capture(3, start2, num);
								if (num7 == 0)
								{
									continue;
								}
								goto IL_04db;
							}
						}
						goto IL_0472;
						IL_04db:
						if (!readOnlySpan.IsEmpty && readOnlySpan[0] == ']')
						{
							Capture(0, start, runtextpos = num + 1);
							return true;
						}
						goto IL_0472;
						IL_0472:
						if (--num7 < 0)
						{
							break;
						}
						num = runstack[--num8];
						o__dup45(runstack[--num8]);
						readOnlySpan = P_0.Slice(num);
						goto IL_04db;
					}
					o__dup45(num4);
					if (U.c)
					{
						CheckTimeout();
					}
					if (num5 >= num6)
					{
						break;
					}
					num = --num6;
					readOnlySpan = P_0.Slice(num);
				}
				o__dup45(0);
				return false;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup45(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup40();
		}
	}

	internal static readonly D D__dup42 = new D();

	private D()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.g();
		roptions = RegexOptions.CultureInvariant;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 4;
	}
}
internal sealed class d : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup21 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup24(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup24(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 6 && num == 0)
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
				if (!readOnlySpan.IsEmpty && readOnlySpan[0] == '#')
				{
					readOnlySpan = readOnlySpan.Slice(1);
					num++;
				}
				if ((uint)readOnlySpan.Length < 6u || !char.IsAsciiHexDigit(readOnlySpan[0]) || !char.IsAsciiHexDigit(readOnlySpan[1]) || !char.IsAsciiHexDigit(readOnlySpan[2]) || !char.IsAsciiHexDigit(readOnlySpan[3]) || !char.IsAsciiHexDigit(readOnlySpan[4]) || !char.IsAsciiHexDigit(readOnlySpan[5]))
				{
					return false;
				}
				if (7 < readOnlySpan.Length || (6 < readOnlySpan.Length && readOnlySpan[6] != '\n'))
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 6);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup21();
		}
	}

	internal static readonly d d__dup22 = new d();

	private d()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.c();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}

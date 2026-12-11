using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;
internal sealed class p : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup127 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup129(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					CheckTimeout();
				}
			}

			private bool o__dup129(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 2)
				{
					ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
					int num2;
					for (num2 = 0; num2 < readOnlySpan.Length - 1; num2++)
					{
						int num3 = readOnlySpan.Slice(num2).IndexOfAny(U.V);
						if (num3 < 0)
						{
							break;
						}
						num2 += num3;
						if ((uint)(num2 + 1) >= (uint)readOnlySpan.Length)
						{
							break;
						}
						char c2;
						if (((c2 = readOnlySpan[num2 + 1]) < '\u0080') ? ((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jG()[(int)c2 >> 4] & (1 << (c2 & 0xF))) != 0) : RegexRunner.CharInClass(c2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jz()))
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
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				int num14 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				if (!U.R(P_0, num))
				{
					o__dup130(0);
					return false;
				}
				num8 = num;
				num6 = num;
				num4 = Crawlpos();
				if ((uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jP(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_013b;
				}
				num2 = 0;
				num += 8;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_063e:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				char c2;
				if ((uint)span.Length < 2u || span[0] != '4' || ((((c2 = span[1]) | 0x20) != 107) & (c2 != 'K')))
				{
					goto IL_06fd;
				}
				num2 = 7;
				num += 2;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0b2a:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nC(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0bad;
				}
				num2 = 11;
				num += 8;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_1268:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 4u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nA(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_12eb;
				}
				num2 = 23;
				num += 4;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_155f:
				while (true)
				{
					Capture(1, num8, num);
					if (!U.v(P_0, num))
					{
						CheckTimeout();
						switch (num2)
						{
						case 0:
							break;
						case 1:
							goto IL_01be;
						case 2:
							goto IL_0241;
						case 3:
							goto IL_0318;
						case 4:
							goto IL_0467;
						case 5:
							goto IL_05bb;
						case 6:
							goto IL_063e;
						case 7:
							goto IL_06fd;
						case 8:
							goto IL_0780;
						case 9:
							goto IL_0961;
						case 10:
							goto IL_0ab3;
						case 11:
							goto IL_0bad;
						case 12:
							goto IL_0c30;
						case 13:
							goto IL_0cb3;
						case 14:
							goto IL_0d36;
						case 15:
							goto IL_0e5c;
						case 16:
							goto IL_0f56;
						case 17:
							goto IL_0fd9;
						case 18:
							goto IL_105c;
						case 19:
							goto IL_10df;
						case 20:
							goto IL_1162;
						case 21:
							goto IL_11e5;
						case 22:
							goto IL_1268;
						case 23:
							goto IL_12eb;
						case 24:
							goto IL_136e;
						case 25:
							goto IL_1431;
						case 26:
							o__dup130(0);
							return false;
						default:
							continue;
						}
						break;
					}
					runtextpos = num;
					Capture(0, start, num);
					return true;
				}
				goto IL_013b;
				IL_0ab3:
				if (--num12 >= 0)
				{
					num = runstack[--num14];
					o__dup130(runstack[--num14]);
					span = P_0.Slice(num);
					goto IL_0b1c;
				}
				goto IL_0b2a;
				IL_013b:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.no(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_01be;
				}
				num2 = 1;
				num += 5;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_1162:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 3u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nw(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_11e5;
				}
				num2 = 21;
				num += 3;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_06fd:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 2u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nB(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0780;
				}
				num2 = 8;
				num += 2;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_01be:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nv(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0241;
				}
				num2 = 2;
				num += 5;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0ec5:
				num2 = 15;
				goto IL_155f;
				IL_0b1c:
				num2 = 10;
				goto IL_155f;
				IL_0241:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length >= 5u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nR(), StringComparison.OrdinalIgnoreCase))
				{
					num += 5;
					span = P_0.Slice(num);
					num10 = num;
					if (!span.IsEmpty && (span[0] | 0x20) == 115)
					{
						span = span.Slice(1);
						num++;
					}
					num11 = num;
					goto IL_035f;
				}
				goto IL_037a;
				IL_0780:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if (!span.IsEmpty && (span[0] | 0x20) == 102)
				{
					num7 = num;
					num5 = Crawlpos();
					if ((uint)span.Length < 4u || !span.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nX(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_084f;
					}
					num3 = 0;
					num += 4;
					span = P_0.Slice(num);
					goto IL_097f;
				}
				goto IL_098d;
				IL_0bad:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nM(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0c30;
				}
				num2 = 12;
				num += 5;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0e5c:
				if (--num13 >= 0)
				{
					num = runstack[--num14];
					o__dup130(runstack[--num14]);
					span = P_0.Slice(num);
					goto IL_0ec5;
				}
				goto IL_0ed3;
				IL_0c30:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 6u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nD(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0cb3;
				}
				num2 = 13;
				num += 6;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0d36:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length >= 4u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nx(), StringComparison.OrdinalIgnoreCase))
				{
					num += 4;
					span = P_0.Slice(num);
					num13 = 0;
					while (true)
					{
						U.o(ref runstack, ref num14, Crawlpos(), num);
						num13++;
						int start2 = num;
						if ((uint)span.Length < 3u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.np(), StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						num += 3;
						span = P_0.Slice(num);
						Capture(3, start2, num);
						if (num13 == 0)
						{
							continue;
						}
						goto IL_0ec5;
					}
					goto IL_0e5c;
				}
				goto IL_0ed3;
				IL_0318:
				o__dup130(num9);
				CheckTimeout();
				if (num10 < num11)
				{
					num = --num11;
					span = P_0.Slice(num);
					goto IL_035f;
				}
				goto IL_037a;
				IL_037a:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				ulong num15;
				if ((uint)span.Length < 10u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nQ(), StringComparison.OrdinalIgnoreCase) || (long)((ulong)(-9151314440652587008L << (int)(num15 = (uint)(span[7] - 83))) & (num15 - 64)) >= 0L || !span.Slice(8).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nE(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0467;
				}
				num2 = 4;
				num += 10;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0961:
				CheckTimeout();
				switch (num3)
				{
				case 0:
					break;
				case 1:
					goto IL_08d4;
				default:
					goto IL_097f;
				case 2:
					goto IL_098d;
				}
				goto IL_084f;
				IL_084f:
				num = num7;
				span = P_0.Slice(num);
				o__dup130(num5);
				if ((uint)span.Length < 2u || (span[1] | 0x20) != 116)
				{
					goto IL_08d4;
				}
				num3 = 1;
				num += 2;
				span = P_0.Slice(num);
				goto IL_097f;
				IL_136e:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 10u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nO(), StringComparison.OrdinalIgnoreCase) || ((((c2 = span[9]) | 0x20) != 107) & (c2 != 'K')))
				{
					goto IL_1431;
				}
				num2 = 25;
				num += 10;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_11e5:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nf(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_1268;
				}
				num2 = 22;
				num += 8;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_12eb:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nd(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_136e;
				}
				num2 = 24;
				num += 8;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_035f:
				num9 = Crawlpos();
				num2 = 3;
				goto IL_155f;
				IL_0467:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if (!span.IsEmpty && (span[0] | 0x20) == 109 && (uint)span.Length >= 2u)
				{
					char c3 = span[1];
					if ((uint)c3 <= 86u)
					{
						if (c3 == 'U')
						{
							goto IL_0530;
						}
						if (c3 == 'V')
						{
							goto IL_058e;
						}
					}
					else
					{
						if (c3 == 'u')
						{
							goto IL_0530;
						}
						if (c3 == 'v')
						{
							goto IL_058e;
						}
					}
				}
				goto IL_05bb;
				IL_08d4:
				num = num7;
				span = P_0.Slice(num);
				o__dup130(num5);
				if ((uint)span.Length >= 9u && span.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nZ(), StringComparison.OrdinalIgnoreCase))
				{
					num3 = 2;
					num += 9;
					span = P_0.Slice(num);
					goto IL_097f;
				}
				goto IL_098d;
				IL_10df:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nt(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_1162;
				}
				num2 = 20;
				num += 5;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0f56:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 4u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.na(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0fd9;
				}
				num2 = 17;
				num += 4;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0ed3:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 7u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ng(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0f56;
				}
				num2 = 16;
				num += 7;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0cb3:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nF(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_0d36;
				}
				num2 = 14;
				num += 5;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_098d:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length >= 8u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nN(), StringComparison.OrdinalIgnoreCase))
				{
					num += 8;
					span = P_0.Slice(num);
					num12 = 0;
					while (true)
					{
						U.o(ref runstack, ref num14, Crawlpos(), num);
						num12++;
						int start3 = num;
						if ((uint)span.Length < 2u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nl(), StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						num += 2;
						span = P_0.Slice(num);
						Capture(2, start3, num);
						if (num12 == 0)
						{
							continue;
						}
						goto IL_0b1c;
					}
					goto IL_0ab3;
				}
				goto IL_0b2a;
				IL_0530:
				if ((uint)span.Length >= 5u && span.Slice(2).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nW(), StringComparison.OrdinalIgnoreCase))
				{
					num += 5;
					span = P_0.Slice(num);
					goto IL_05ad;
				}
				goto IL_05bb;
				IL_105c:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 4u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AO(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_10df;
				}
				num2 = 19;
				num += 4;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_1431:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 3u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nH(), StringComparison.OrdinalIgnoreCase))
				{
					o__dup130(0);
					return false;
				}
				num2 = 26;
				num += 3;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_0fd9:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 6u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ne(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_105c;
				}
				num2 = 18;
				num += 6;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_058e:
				num += 2;
				span = P_0.Slice(num);
				goto IL_05ad;
				IL_05ad:
				num2 = 5;
				goto IL_155f;
				IL_05bb:
				num = num6;
				span = P_0.Slice(num);
				o__dup130(num4);
				if ((uint)span.Length < 2u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nk(), StringComparison.OrdinalIgnoreCase))
				{
					goto IL_063e;
				}
				num2 = 6;
				num += 2;
				span = P_0.Slice(num);
				goto IL_155f;
				IL_097f:
				num2 = 9;
				goto IL_155f;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup130(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup127();
		}
	}

	internal static readonly p p__dup128 = new p();

	private p()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.t();
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		internalMatchTimeout = TimeSpan.FromMilliseconds(100L);
		factory = new o();
		capsize = 4;
	}
}
public sealed class P : IEquatable<P>
{
	[CompilerGenerated]
	private  string RF;

	[CompilerGenerated]
	private  string Rx;

	[CompilerGenerated]
	private  DateTimeOffset Rp;

	[CompilerGenerated]
	private  ReminderRepeat Rg;

	[CompilerGenerated]
	private Type QAg
	{
		[CompilerGenerated]
		get
		{
			return typeof(P);
		}
	}

	public P(string P_0, string P_1, DateTimeOffset P_2, ReminderRepeat P_3 = ReminderRepeat.None)
	{
		RF = P_0;
		Rx = P_1;
		Rp = P_2;
		Rg = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return RF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		RF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Rx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Rx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset Q()
	{
		return Rp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		Rp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ReminderRepeat E()
	{
		return Rg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ReminderRepeat P_0)
	{
		Rg = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kv());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kQ());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kE());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(P? P_0, P? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(P? P_0, P? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QAg) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Rx)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(Rp)) * -1521134295 + EqualityComparer<ReminderRepeat>.Default.GetHashCode(Rg);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as P);
	}

	[CompilerGenerated]
	public bool Equals(P? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAg == P_0.QAg && EqualityComparer<string>.Default.Equals(RF, P_0.RF) && EqualityComparer<string>.Default.Equals(Rx, P_0.Rx) && EqualityComparer<DateTimeOffset>.Default.Equals(Rp, P_0.Rp))
			{
				return EqualityComparer<ReminderRepeat>.Default.Equals(Rg, P_0.Rg);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public P W()
	{
		return new P(this);
	}

	[CompilerGenerated]
	private P(P P_0)
	{
		RF = P_0.RF;
		Rx = P_0.Rx;
		Rp = P_0.Rp;
		Rg = P_0.Rg;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out DateTimeOffset P_2, out ReminderRepeat P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}

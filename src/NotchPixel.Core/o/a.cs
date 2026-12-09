using System;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class a : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup2 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup5(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup5(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 3 && num == 0)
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
				int num9 = 0;
				int num10 = 0;
				int num11 = 0;
				int num12 = 0;
				int num13 = 0;
				int num14 = 0;
				int num15 = 0;
				int num16 = 0;
				int num17 = 0;
				int num18 = 0;
				int num19 = 0;
				int num20 = 0;
				int num21 = 0;
				int num22 = 0;
				int num23 = 0;
				int num24 = 0;
				int num25 = 0;
				int num26 = 0;
				int num27 = 0;
				int num28 = 0;
				int num29 = 0;
				int num30 = 0;
				int num31 = 0;
				int num32 = 0;
				int num33 = 0;
				int num34 = 0;
				int num35 = 0;
				int num36 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				if (num != 0)
				{
					return false;
				}
				num8 = num;
				num14 = num;
				int num37 = span.IndexOf('\n');
				if (num37 < 0)
				{
					num37 = span.Length;
				}
				span = span.Slice(num37);
				num += num37;
				num15 = num;
				while (true)
				{
					if (!U.R(P_0, num) || (uint)span.Length < 8u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nN(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_01d8;
					}
					num += 8;
					span = P_0.Slice(num);
					num32 = 0;
					while (true)
					{
						U.o(ref runstack, ref num36, num);
						num32++;
						if ((uint)span.Length < 2u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nl(), StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						num += 2;
						span = P_0.Slice(num);
						if (num32 == 0)
						{
							continue;
						}
						goto IL_0344;
					}
					goto IL_02fd;
					IL_1a69:
					CheckTimeout();
					if (num5 == 0)
					{
						CheckTimeout();
						if (num26 < num27)
						{
							num = --num27;
							span = P_0.Slice(num);
							goto IL_13fd;
						}
						goto IL_140b;
					}
					if (num5 == 1)
					{
						CheckTimeout();
						if (num30 >= num31)
						{
							goto IL_1985;
						}
						num = --num31;
						span = P_0.Slice(num);
						goto IL_1a5b;
					}
					goto IL_1a89;
					IL_0a85:
					if ((uint)span.Length >= 2u && (span[1] | 0x20) == 110)
					{
						num += 2;
						span = P_0.Slice(num);
						goto IL_0ad6;
					}
					goto IL_0c0a;
					IL_1985:
					CheckTimeout();
					switch (num6)
					{
					case 5:
						break;
					case 0:
						goto IL_15f1;
					case 1:
						goto IL_1667;
					case 2:
						goto IL_16dd;
					case 3:
						goto IL_1899;
					case 4:
						goto IL_190f;
					default:
						goto IL_19af;
					}
					goto IL_1484;
					IL_1484:
					CheckTimeout();
					if (num28 >= num29)
					{
						CheckTimeout();
						if (num35 != 0)
						{
							U.o(runstack, ref num36, out num25, out num24);
							CheckTimeout();
							if (num24 < num25)
							{
								num = --num25;
								span = P_0.Slice(num);
								goto IL_1256;
							}
							goto IL_127e;
						}
						goto IL_10bc;
					}
					num = --num29;
					span = P_0.Slice(num);
					goto IL_14be;
					IL_01d8:
					CheckTimeout();
					if (num14 < num15)
					{
						num = --num15;
						span = P_0.Slice(num);
						continue;
					}
					num = num8;
					span = P_0.Slice(num);
					num18 = num;
					int num38 = span.IndexOf('\n');
					if (num38 < 0)
					{
						num38 = span.Length;
					}
					span = span.Slice(num38);
					num += num38;
					num19 = num;
					goto IL_04b1;
					IL_1a5b:
					num5 = 1;
					goto IL_1a89;
					IL_0bd0:
					U.o(ref runstack, ref num36, num20, num21);
					int num39;
					U.o(ref runstack, ref num36, 0, num39);
					goto IL_0da0;
					IL_06fc:
					num = num9;
					span = P_0.Slice(num);
					if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nt(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_0477;
					}
					num3 = 3;
					num += 5;
					span = P_0.Slice(num);
					goto IL_0794;
					IL_140b:
					num = num11;
					span = P_0.Slice(num);
					num28 = num;
					int num40 = span.IndexOf('\n');
					if (num40 < 0)
					{
						num40 = span.Length;
					}
					span = span.Slice(num40);
					num += num40;
					num29 = num;
					goto IL_14be;
					IL_04b1:
					if (!U.R(P_0, num))
					{
						goto IL_0477;
					}
					num9 = num;
					if ((uint)span.Length < 7u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ng(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_0528;
					}
					num3 = 0;
					num += 7;
					span = P_0.Slice(num);
					goto IL_0794;
					IL_0658:
					CheckTimeout();
					if (num4 == 0)
					{
						goto IL_05d8;
					}
					if (num4 != 1)
					{
						goto IL_0678;
					}
					goto IL_0686;
					IL_14be:
					if (!U.R(P_0, num))
					{
						goto IL_1484;
					}
					num12 = num;
					if ((uint)span.Length >= 6u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ns(), StringComparison.OrdinalIgnoreCase))
					{
						num += 6;
						span = P_0.Slice(num);
						int num41;
						for (num41 = 0; (uint)num41 < (uint)span.Length && char.IsWhiteSpace(span[num41]); num41++)
						{
						}
						if (num41 != 0)
						{
							span = span.Slice(num41);
							num += num41;
							if ((uint)span.Length >= 7u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nY(), StringComparison.OrdinalIgnoreCase))
							{
								num6 = 0;
								num += 7;
								span = P_0.Slice(num);
								goto IL_19af;
							}
						}
					}
					goto IL_15f1;
					IL_09d1:
					if ((uint)span.Length >= 4u && span.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nc(), StringComparison.OrdinalIgnoreCase))
					{
						num += 4;
						span = P_0.Slice(num);
						goto IL_0ad6;
					}
					goto IL_0c0a;
					IL_0477:
					CheckTimeout();
					if (num18 < num19)
					{
						num = --num19;
						span = P_0.Slice(num);
						goto IL_04b1;
					}
					num = num8;
					span = P_0.Slice(num);
					if ((uint)span.Length >= 4u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AO(), StringComparison.OrdinalIgnoreCase))
					{
						num += 4;
						span = P_0.Slice(num);
						num33 = 0;
						goto IL_0813;
					}
					goto IL_0e1f;
					IL_02fd:
					if (--num32 < 0)
					{
						goto IL_01d8;
					}
					num = runstack[--num36];
					span = P_0.Slice(num);
					goto IL_0344;
					IL_10bc:
					CheckTimeout();
					if (num22 >= num23)
					{
						goto IL_0f96;
					}
					num = --num23;
					span = P_0.Slice(num);
					goto IL_10f6;
					IL_1256:
					U.o(ref runstack, ref num36, num24, num25);
					if (num35 == 0)
					{
						goto IL_10ff;
					}
					goto IL_12e1;
					IL_12e1:
					num11 = num;
					char c2;
					if (!span.IsEmpty && !(((c2 = span[0]) != '"') & (c2 != '\'') & (c2 != '“')))
					{
						num++;
						span = P_0.Slice(num);
						num26 = num;
						int num42 = span.IndexOf('\n');
						if (num42 < 0)
						{
							num42 = span.Length;
						}
						span = span.Slice(num42);
						num += num42;
						num27 = num;
						goto IL_13fd;
					}
					goto IL_140b;
					IL_0e1f:
					num = num8;
					span = P_0.Slice(num);
					num34 = 0;
					while (true)
					{
						U.o(ref runstack, ref num36, num);
						num34++;
						if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nS(), StringComparison.OrdinalIgnoreCase) || ((((c2 = span[2]) | 0x20) != 107) & (c2 != 'K')) || !span.Slice(3).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kB(), StringComparison.OrdinalIgnoreCase))
						{
							break;
						}
						num += 5;
						span = P_0.Slice(num);
						int num43;
						for (num43 = 0; (uint)num43 < (uint)span.Length && char.IsWhiteSpace(span[num43]); num43++)
						{
						}
						if (num43 == 0)
						{
							break;
						}
						span = span.Slice(num43);
						num += num43;
						if (num34 == 0)
						{
							continue;
						}
						goto IL_0fdd;
					}
					goto IL_0f96;
					IL_097b:
					if ((uint)span.Length >= 2u && (span[1] | 0x20) == 116)
					{
						num += 2;
						span = P_0.Slice(num);
						goto IL_0ad6;
					}
					goto IL_0c0a;
					IL_0f96:
					if (--num34 >= 0)
					{
						num = runstack[--num36];
						span = P_0.Slice(num);
						goto IL_0fdd;
					}
					num = num8;
					span = P_0.Slice(num);
					if ((uint)span.Length >= 5u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nF(), StringComparison.OrdinalIgnoreCase))
					{
						num += 5;
						span = P_0.Slice(num);
						int num44;
						for (num44 = 0; (uint)num44 < (uint)span.Length && char.IsWhiteSpace(span[num44]); num44++)
						{
						}
						if (num44 != 0)
						{
							span = span.Slice(num44);
							num += num44;
							if ((uint)span.Length >= 5u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ni(), StringComparison.OrdinalIgnoreCase) && !((((c2 = span[4]) | 0x20) != 107) & (c2 != 'K')))
							{
								num2 = 4;
								num += 5;
								span = P_0.Slice(num);
								goto IL_1ee9;
							}
						}
					}
					goto IL_1c09;
					IL_1667:
					num = num12;
					span = P_0.Slice(num);
					if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.VD(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_16dd;
					}
					num6 = 2;
					num += 5;
					span = P_0.Slice(num);
					goto IL_19af;
					IL_0fdd:
					if ((uint)span.Length >= 4u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nK(), StringComparison.OrdinalIgnoreCase))
					{
						num += 4;
						span = P_0.Slice(num);
						num22 = num;
						int num45;
						for (num45 = 0; (uint)num45 < (uint)span.Length && char.IsWhiteSpace(span[num45]); num45++)
						{
						}
						if (num45 != 0)
						{
							span = span.Slice(num45);
							num += num45;
							num23 = num;
							num22++;
							goto IL_10f6;
						}
					}
					goto IL_0f96;
					IL_05d8:
					num = num10;
					span = P_0.Slice(num);
					if ((uint)span.Length >= 7u && span.Slice(3).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nu(), StringComparison.OrdinalIgnoreCase))
					{
						num4 = 1;
						num += 7;
						span = P_0.Slice(num);
						goto IL_0678;
					}
					goto IL_0686;
					IL_0528:
					num = num9;
					span = P_0.Slice(num);
					if ((uint)span.Length >= 3u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nI(), StringComparison.OrdinalIgnoreCase))
					{
						num10 = num;
						if ((uint)span.Length < 4u || (span[3] | 0x20) != 116)
						{
							goto IL_05d8;
						}
						num4 = 0;
						num += 4;
						span = P_0.Slice(num);
						goto IL_0678;
					}
					goto IL_0686;
					IL_15f1:
					num = num12;
					span = P_0.Slice(num);
					if ((uint)span.Length < 4u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nL(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_1667;
					}
					num6 = 1;
					num += 4;
					span = P_0.Slice(num);
					goto IL_19af;
					IL_0344:
					if (!U.o(P_0, num))
					{
						goto IL_02fd;
					}
					num16 = num;
					int num46 = span.IndexOf('\n');
					if (num46 < 0)
					{
						num46 = span.Length;
					}
					span = span.Slice(num46);
					num += num46;
					num17 = num;
					goto IL_03f0;
					IL_13fd:
					num5 = 0;
					goto IL_1a89;
					IL_1a89:
					num2 = 3;
					goto IL_1ee9;
					IL_0dfa:
					CheckTimeout();
					if (num33 != 0)
					{
						CheckTimeout();
						num39 = runstack[--num36];
						int num47 = runstack[--num36];
						if (num47 == 0)
						{
							U.o(runstack, ref num36, out num21, out num20);
							CheckTimeout();
							if (num20 < num21)
							{
								num = --num21;
								span = P_0.Slice(num);
								goto IL_0bd0;
							}
							goto IL_0c0a;
						}
						if (num47 != 1)
						{
							goto IL_0da0;
						}
						goto IL_0dae;
					}
					goto IL_0e1f;
					IL_16dd:
					num = num12;
					span = P_0.Slice(num);
					if (!span.IsEmpty && (span[0] | 0x20) == 115 && (uint)span.Length >= 2u)
					{
						char c3 = span[1];
						if ((uint)c3 <= 79u)
						{
							if (c3 == 'E')
							{
								goto IL_1832;
							}
							if (c3 == 'O')
							{
								goto IL_1794;
							}
						}
						else
						{
							if (c3 == 'e')
							{
								goto IL_1832;
							}
							if (c3 == 'o')
							{
								goto IL_1794;
							}
						}
					}
					goto IL_1899;
					IL_0794:
					num2 = 1;
					goto IL_1ee9;
					IL_0772:
					CheckTimeout();
					switch (num3)
					{
					case 3:
						break;
					case 0:
						goto IL_0528;
					case 1:
						goto IL_0658;
					case 2:
						goto IL_06fc;
					default:
						goto IL_0794;
					}
					goto IL_0477;
					IL_0e11:
					num2 = 2;
					goto IL_1ee9;
					IL_127e:
					if (--num35 < 0)
					{
						goto IL_10bc;
					}
					num = runstack[--num36];
					span = P_0.Slice(num);
					goto IL_12e1;
					IL_03f0:
					num2 = 0;
					goto IL_1ee9;
					IL_0c0a:
					num = num39;
					span = P_0.Slice(num);
					int num48;
					for (num48 = 0; (uint)num48 < (uint)span.Length && char.IsWhiteSpace(span[num48]); num48++)
					{
					}
					if (num48 != 0)
					{
						span = span.Slice(num48);
						num += num48;
						if ((uint)span.Length >= 4u && char.IsDigit(span[0]) && char.IsDigit(span[1]) && char.IsDigit(span[2]) && char.IsDigit(span[3]))
						{
							U.o(ref runstack, ref num36, 1, num39);
							num += 4;
							span = P_0.Slice(num);
							goto IL_0da0;
						}
					}
					goto IL_0dae;
					IL_1c09:
					num = num8;
					span = P_0.Slice(num);
					if ((uint)span.Length < 4u || !char.IsDigit(span[0]) || !char.IsDigit(span[1]) || !char.IsDigit(span[2]) || !char.IsDigit(span[3]))
					{
						return false;
					}
					num += 4;
					span = P_0.Slice(num);
					int num49;
					for (num49 = 0; (uint)num49 < (uint)span.Length && char.IsWhiteSpace(span[num49]); num49++)
					{
					}
					if (num49 == 0)
					{
						return false;
					}
					span = span.Slice(num49);
					num += num49;
					num13 = num;
					if ((uint)span.Length < 4u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.na(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_1d96;
					}
					num7 = 0;
					num += 4;
					span = P_0.Slice(num);
					goto IL_1eb1;
					IL_1794:
					if ((uint)span.Length >= 10u && span.Slice(2).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ny(), StringComparison.OrdinalIgnoreCase) && !((((c2 = span[9]) | 0x20) != 107) & (c2 != 'K')))
					{
						num += 10;
						span = P_0.Slice(num);
						goto IL_188b;
					}
					goto IL_1899;
					IL_0dae:
					if (--num33 >= 0)
					{
						num = runstack[--num36];
						span = P_0.Slice(num);
						goto IL_0e11;
					}
					goto IL_0e1f;
					IL_0678:
					num3 = 1;
					goto IL_0794;
					IL_0a2f:
					if ((uint)span.Length >= 2u && (span[1] | 0x20) == 110)
					{
						num += 2;
						span = P_0.Slice(num);
						goto IL_0ad6;
					}
					goto IL_0c0a;
					IL_1832:
					if ((uint)span.Length >= 6u && span.Slice(2).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nr(), StringComparison.OrdinalIgnoreCase))
					{
						num += 6;
						span = P_0.Slice(num);
						goto IL_188b;
					}
					goto IL_1899;
					IL_0686:
					num = num9;
					span = P_0.Slice(num);
					if ((uint)span.Length < 3u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nw(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_06fc;
					}
					num3 = 2;
					num += 3;
					span = P_0.Slice(num);
					goto IL_0794;
					IL_10ff:
					U.o(ref runstack, ref num36, num);
					num35++;
					if ((uint)span.Length >= 3u && span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nV(), StringComparison.OrdinalIgnoreCase))
					{
						num += 3;
						span = P_0.Slice(num);
						num24 = num;
						int num50;
						for (num50 = 0; (uint)num50 < (uint)span.Length && char.IsWhiteSpace(span[num50]); num50++)
						{
						}
						if (num50 != 0)
						{
							span = span.Slice(num50);
							num += num50;
							num25 = num;
							num24++;
							goto IL_1256;
						}
					}
					goto IL_127e;
					IL_188b:
					num6 = 3;
					goto IL_19af;
					IL_1899:
					num = num12;
					span = P_0.Slice(num);
					if ((uint)span.Length < 7u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nT(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_190f;
					}
					num6 = 4;
					num += 7;
					span = P_0.Slice(num);
					goto IL_19af;
					IL_0ad6:
					if (!span.IsEmpty && char.IsWhiteSpace(span[0]))
					{
						num++;
						span = P_0.Slice(num);
						num20 = num;
						int num51 = span.IndexOf('\n');
						if (num51 < 0)
						{
							num51 = span.Length;
						}
						span = span.Slice(num51);
						num += num51;
						num21 = num;
						goto IL_0bd0;
					}
					goto IL_0c0a;
					IL_0da0:
					if (num33 == 0)
					{
						goto IL_0813;
					}
					goto IL_0e11;
					IL_1d96:
					num = num13;
					span = P_0.Slice(num);
					if ((uint)span.Length < 6u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ne(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_1e0c;
					}
					num7 = 1;
					num += 6;
					span = P_0.Slice(num);
					goto IL_1eb1;
					IL_190f:
					num = num12;
					span = P_0.Slice(num);
					if ((uint)span.Length < 5u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nq(), StringComparison.OrdinalIgnoreCase))
					{
						goto IL_1484;
					}
					num6 = 5;
					num += 5;
					span = P_0.Slice(num);
					goto IL_19af;
					IL_0813:
					U.o(ref runstack, ref num36, num);
					num33++;
					num39 = num;
					int num52;
					for (num52 = 0; (uint)num52 < (uint)span.Length && char.IsWhiteSpace(span[num52]); num52++)
					{
					}
					if (num52 != 0)
					{
						span = span.Slice(num52);
						num += num52;
						if (!span.IsEmpty)
						{
							char c3 = span[0];
							if ((uint)c3 <= 79u)
							{
								if ((uint)c3 <= 70u)
								{
									if (c3 == 'A')
									{
										goto IL_097b;
									}
									if (c3 == 'F')
									{
										goto IL_09d1;
									}
								}
								else
								{
									if (c3 == 'I')
									{
										goto IL_0a2f;
									}
									if (c3 == 'O')
									{
										goto IL_0a85;
									}
								}
							}
							else if ((uint)c3 <= 102u)
							{
								if (c3 == 'a')
								{
									goto IL_097b;
								}
								if (c3 == 'f')
								{
									goto IL_09d1;
								}
							}
							else
							{
								if (c3 == 'i')
								{
									goto IL_0a2f;
								}
								if (c3 == 'o')
								{
									goto IL_0a85;
								}
							}
						}
					}
					goto IL_0c0a;
					IL_1e0c:
					num = num13;
					span = P_0.Slice(num);
					if ((uint)span.Length < 3u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nw(), StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					num7 = 2;
					num += 3;
					span = P_0.Slice(num);
					goto IL_1eb1;
					IL_10f6:
					num35 = 0;
					goto IL_10ff;
					IL_19af:
					if (!U.v(P_0, num))
					{
						goto IL_1985;
					}
					num30 = num;
					int num53 = span.IndexOf('\n');
					if (num53 < 0)
					{
						num53 = span.Length;
					}
					span = span.Slice(num53);
					num += num53;
					num31 = num;
					goto IL_1a5b;
					IL_1eb1:
					num2 = 5;
					goto IL_1ee9;
					IL_1ee9:
					while (true)
					{
						if (num < P_0.Length - 1 || ((uint)num < (uint)P_0.Length && P_0[num] != '\n'))
						{
							CheckTimeout();
							switch (num2)
							{
							case 0:
								break;
							case 1:
								goto IL_0772;
							case 2:
								goto IL_0dfa;
							case 3:
								goto IL_1a69;
							case 4:
								goto IL_1c09;
							case 5:
								goto IL_1e88;
							default:
								continue;
							}
							break;
						}
						runtextpos = num;
						Capture(0, start, num);
						return true;
					}
					CheckTimeout();
					if (num16 >= num17)
					{
						goto IL_02fd;
					}
					num = --num17;
					span = P_0.Slice(num);
					goto IL_03f0;
					IL_1e88:
					CheckTimeout();
					switch (num7)
					{
					case 0:
						break;
					case 1:
						goto IL_1e0c;
					case 2:
						return false;
					default:
						goto IL_1eb1;
					}
					goto IL_1d96;
				}
				return false;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup2();
		}
	}

	internal static readonly a a__dup3 = new a();

	private a()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.f();
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		internalMatchTimeout = TimeSpan.FromMilliseconds(100L);
		factory = new o();
		capsize = 1;
	}
}
internal sealed class A : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup8 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup10(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup10(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 17)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.u);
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
				if (readOnlySpan.IsEmpty || !char.IsAsciiLetterOrDigit(readOnlySpan[0]))
				{
					return false;
				}
				int num2 = readOnlySpan.Slice(1).IndexOfAnyExcept(U.S);
				if (num2 < 0)
				{
					num2 = readOnlySpan.Length - 1;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				char c2;
				if ((uint)readOnlySpan.Length < 17u || readOnlySpan[1] != '_' || (((uint)((c2 = readOnlySpan[2]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[3]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[4]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[5]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[6]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[7]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[8]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[9]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[10]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[11]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[12]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[13]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || (((uint)((c2 = readOnlySpan[14]) - 48) > 9u) & ((uint)(c2 - 97) > 25u)) || readOnlySpan[15] != '!' || !char.IsAsciiLetterOrDigit(readOnlySpan[16]))
				{
					return false;
				}
				int num3 = readOnlySpan.Slice(17).IndexOfAnyExcept(U.K);
				if (num3 < 0)
				{
					num3 = readOnlySpan.Length - 17;
				}
				readOnlySpan = readOnlySpan.Slice(num3);
				num += num3;
				Capture(0, start, runtextpos = num + 17);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup8();
		}
	}

	internal static readonly A A__dup9 = new A();

	private A()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.U();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}

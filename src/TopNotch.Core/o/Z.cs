using System;
using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;
internal sealed class Z : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup319 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup321(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup321(ReadOnlySpan<char> P_0)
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
						if ((uint)(num2 + 3) >= (uint)readOnlySpan.Length)
						{
							break;
						}
						if ((readOnlySpan[num2 + 1] | 0x20) == 104 && (readOnlySpan[num2 + 3] | 0x20) == 109)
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
				if ((uint)readOnlySpan.Length < 5u || readOnlySpan[0] != '<' || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ji(), StringComparison.OrdinalIgnoreCase))
				{
					o__dup322(0);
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
						o__dup322(0);
						return false;
					}
					num = runstack[--num3];
					o__dup322(runstack[--num3]);
					readOnlySpan = P_0.Slice(num);
					goto IL_023e;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup322(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup319();
		}
	}

	internal static readonly Z Z__dup320 = new Z();

	private Z()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.M();
		roptions = RegexOptions.IgnoreCase;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}
public sealed class z
{
	private double RQ;

	private double RE;

	[CompilerGenerated]
	private TimerPhase RW;

	[CompilerGenerated]
	private bool Rk;

	[CompilerGenerated]
	private int RB = 1500;

	[CompilerGenerated]
	private int RX = 300;

	[CompilerGenerated]
	private int RZ;

	public const int RN = 1;

	public const int Rl = 180;

	[SpecialName]
	[CompilerGenerated]
	public TimerPhase o()
	{
		return RW;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(TimerPhase P_0)
	{
		RW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Rk;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		Rk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return RB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		RB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return RX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		RX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return RZ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(int P_0)
	{
		RZ = P_0;
	}

	[SpecialName]
	public bool W()
	{
		if (o() != TimerPhase.Idle)
		{
			return !v();
		}
		return false;
	}

	[SpecialName]
	public bool k()
	{
		return o() != TimerPhase.Idle;
	}

	[SpecialName]
	public int B()
	{
		if (o() != TimerPhase.Break)
		{
			return R();
		}
		return Q();
	}

	public void o(double P_0, TimerPhase P_1 = TimerPhase.Focus)
	{
		o(P_1);
		o(false);
		RQ = P_0 + (double)B();
	}

	public void o(double P_0)
	{
		if (W())
		{
			RE = Math.Max(0.0, RQ - P_0);
			o(true);
		}
	}

	public void v(double P_0)
	{
		if (o() != TimerPhase.Idle && v())
		{
			o(false);
			RQ = P_0 + RE;
		}
	}

	public void R(double P_0)
	{
		if (o() == TimerPhase.Idle)
		{
			o(P_0, TimerPhase.Focus);
		}
		else if (v())
		{
			v(P_0);
		}
		else
		{
			o(P_0);
		}
	}

	public void X()
	{
		o(TimerPhase.Idle);
		o(false);
		R(0);
	}

	public double Q(double P_0)
	{
		if (o() == TimerPhase.Idle)
		{
			return R();
		}
		if (v())
		{
			return RE;
		}
		return Math.Max(0.0, RQ - P_0);
	}

	public float E(double P_0)
	{
		if (B() > 0)
		{
			return 1f - (float)(Q(P_0) / (double)B());
		}
		return 1f;
	}

	public TimerPhase? W(double P_0)
	{
		if (!W() || P_0 < RQ)
		{
			return null;
		}
		TimerPhase timerPhase = o();
		if (timerPhase == TimerPhase.Focus)
		{
			int num = E();
			R(num + 1);
			o(P_0, TimerPhase.Break);
		}
		else
		{
			o(TimerPhase.Idle);
		}
		return timerPhase;
	}

	public static int o(int P_0, bool P_1)
	{
		P_0 = Math.Clamp(P_0, 1, 180);
		if (P_1)
		{
			int num = ((P_0 < 10) ? 1 : ((P_0 < 60) ? 5 : 15));
			return Math.Min(180, (P_0 / num + 1) * num);
		}
		int num2 = ((P_0 <= 10) ? 1 : ((P_0 <= 60) ? 5 : 15));
		int val = ((P_0 % num2 == 0) ? (P_0 - num2) : (P_0 - P_0 % num2));
		return Math.Max(1, val);
	}

	public static string k(double P_0)
	{
		int num = (int)Math.Ceiling(Math.Max(0.0, P_0));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num / 60, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
		defaultInterpolatedStringHandler.AppendFormatted(num % 60, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}
}

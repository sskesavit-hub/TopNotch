using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class B : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup11 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup13(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup13(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 23)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.y);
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
				if (!span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.T()))
				{
					o__dup14(0);
					return false;
				}
				num += 21;
				span = P_0.Slice(num);
				num2 = num;
				int num3 = span.IndexOf('"');
				if (num3 < 0)
				{
					num3 = span.Length;
				}
				if (num3 == 0)
				{
					o__dup14(0);
					return false;
				}
				span = span.Slice(num3);
				num += num3;
				Capture(1, num2, num);
				if (span.IsEmpty || span[0] != '"')
				{
					o__dup14(0);
					return false;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup14(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup11();
		}
	}

	internal static readonly B B__dup12 = new B();

	private B()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.l();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 2;
	}
}
public  struct b(bool P_0, long P_1) : IEquatable<b>
{
	[CompilerGenerated]
	private  bool vS = P_0;

	[CompilerGenerated]
	private  long vK = P_1;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return vK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		vK = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WO());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WH());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WU());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(b P_0, b P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(b P_0, b P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(vS) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(vK);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is b)
		{
			return Equals((b)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(b P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(vS, P_0.vS))
		{
			return EqualityComparer<long>.Default.Equals(vK, P_0.vK);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out long P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

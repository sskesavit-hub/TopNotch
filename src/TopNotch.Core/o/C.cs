using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class C : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup1 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup6(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup6(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 3)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.I);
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
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				ReadOnlySpan<char> span = P_0.Slice(num);
				num2 = num;
				int num9 = span.IndexOfAnyExcept(U.I);
				if (num9 < 0)
				{
					num9 = span.Length;
				}
				if (num9 == 0)
				{
					o__dup7(0);
					return false;
				}
				span = span.Slice(num9);
				num += num9;
				Capture(1, num2, num);
				int num10;
				for (num10 = 0; (uint)num10 < (uint)span.Length && char.IsWhiteSpace(span[num10]); num10++)
				{
				}
				span = span.Slice(num10);
				num += num10;
				if (span.IsEmpty || span[0] != '=')
				{
					o__dup7(0);
					return false;
				}
				num++;
				span = P_0.Slice(num);
				num7 = num;
				int num11;
				for (num11 = 0; (uint)num11 < (uint)span.Length && char.IsWhiteSpace(span[num11]); num11++)
				{
				}
				span = span.Slice(num11);
				num += num11;
				num8 = num;
				while (true)
				{
					num6 = Crawlpos();
					int num12 = num;
					int num13 = Crawlpos();
					if (!span.IsEmpty && span[0] == '"')
					{
						num++;
						span = P_0.Slice(num);
						num3 = num;
						int num14 = span.IndexOf('"');
						if (num14 < 0)
						{
							num14 = span.Length;
						}
						span = span.Slice(num14);
						num += num14;
						Capture(2, num3, num);
						if (!span.IsEmpty && span[0] == '"')
						{
							num++;
							span = P_0.Slice(num);
							break;
						}
					}
					num = num12;
					span = P_0.Slice(num);
					o__dup7(num13);
					if (!span.IsEmpty && span[0] == '\'')
					{
						num++;
						span = P_0.Slice(num);
						num4 = num;
						int num15 = span.IndexOf('\'');
						if (num15 < 0)
						{
							num15 = span.Length;
						}
						span = span.Slice(num15);
						num += num15;
						Capture(3, num4, num);
						if (!span.IsEmpty && span[0] == '\'')
						{
							num++;
							span = P_0.Slice(num);
							break;
						}
					}
					num = num12;
					span = P_0.Slice(num);
					o__dup7(num13);
					num5 = num;
					int num16;
					for (num16 = 0; (uint)num16 < (uint)span.Length; num16++)
					{
						char c2;
						if (!(((c2 = span[num16]) < '\u0080') ? ((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jJ()[(int)c2 >> 4] & (1 << (c2 & 0xF))) != 0) : RegexRunner.CharInClass(c2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jn())))
						{
							break;
						}
					}
					if (num16 == 0)
					{
						o__dup7(num6);
						if (U.c)
						{
							CheckTimeout();
						}
						if (num7 >= num8)
						{
							o__dup7(0);
							return false;
						}
						num = --num8;
						span = P_0.Slice(num);
						continue;
					}
					span = span.Slice(num16);
					num += num16;
					Capture(4, num5, num);
					break;
				}
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup7(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup1();
		}
	}

	internal static readonly C C__dup4 = new C();

	private C()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.x();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 5;
	}
}
public sealed class c : IEquatable<c>
{
	[CompilerGenerated]
	private  string q;

	[CompilerGenerated]
	private  TimeSpan i;

	[CompilerGenerated]
	private  bool b;

	[CompilerGenerated]
	private Type QAM
	{
		[CompilerGenerated]
		get
		{
			return typeof(c);
		}
	}

	public c(string P_0, TimeSpan P_1, bool P_2)
	{
		q = P_0;
		i = P_1;
		b = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return q;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		q = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TimeSpan R()
	{
		return i;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TimeSpan P_0)
	{
		i = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return b;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		b = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.b());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.n());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.J());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.m());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(c? P_0, c? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(c? P_0, c? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAM) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(q)) * -1521134295 + EqualityComparer<TimeSpan>.Default.GetHashCode(i)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(b);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as c);
	}

	[CompilerGenerated]
	public bool Equals(c? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAM == P_0.QAM && EqualityComparer<string>.Default.Equals(q, P_0.q) && EqualityComparer<TimeSpan>.Default.Equals(i, P_0.i))
			{
				return EqualityComparer<bool>.Default.Equals(b, P_0.b);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public c E()
	{
		return new c(this);
	}

	[CompilerGenerated]
	private c(c P_0)
	{
		q = P_0.q;
		i = P_0.i;
		b = P_0.b;
	}

	[CompilerGenerated]
	public void o(out string P_0, out TimeSpan P_1, out bool P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

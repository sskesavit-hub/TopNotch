using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;
internal sealed class N : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup159 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				while (o__dup161(P_0) && !v(P_0) && runtextpos != P_0.Length)
				{
					runtextpos++;
					if (U.c)
					{
						CheckTimeout();
					}
				}
			}

			private bool o__dup161(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 10)
				{
					int num2 = P_0.Slice(num).IndexOfAny(U.L);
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
				ReadOnlySpan<char> span = P_0.Slice(num);
				if ((uint)span.Length < 9u || !span.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.r()) || !span.Slice(2).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jb(), StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				int num2 = span.Slice(9).IndexOf('>');
				if (num2 < 0)
				{
					num2 = span.Length - 9;
				}
				span = span.Slice(num2);
				num += num2;
				if ((uint)span.Length < 10u || span[9] != '>')
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 10);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup159();
		}
	}

	internal static readonly N N__dup160 = new N();

	private N()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.D();
		roptions = RegexOptions.IgnoreCase;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public  struct n(float P_0, bool P_1, PetAction P_2, int P_3) : IEquatable<n>
{
	[CompilerGenerated]
	private  float vY = P_0;

	[CompilerGenerated]
	private  bool vL = P_1;

	[CompilerGenerated]
	private  PetAction vy = P_2;

	[CompilerGenerated]
	private  int vr = P_3;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return vY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		vY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public PetAction R()
	{
		return vy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(PetAction P_0)
	{
		vy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return vr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vr = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WI());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wu());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WS());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WK());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WV());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(n P_0, n P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(n P_0, n P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<float>.Default.GetHashCode(vY) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vL)) * -1521134295 + EqualityComparer<PetAction>.Default.GetHashCode(vy)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vr);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is n)
		{
			return Equals((n)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(n P_0)
	{
		if (EqualityComparer<float>.Default.Equals(vY, P_0.vY) && EqualityComparer<bool>.Default.Equals(vL, P_0.vL) && EqualityComparer<PetAction>.Default.Equals(vy, P_0.vy))
		{
			return EqualityComparer<int>.Default.Equals(vr, P_0.vr);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out bool P_1, out PetAction P_2, out int P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}

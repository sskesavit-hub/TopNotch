using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using v;

namespace o;
internal sealed class g : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup31 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup36(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup36(ReadOnlySpan<char> P_0)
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
				int num2 = 0;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if (num != 0)
				{
					o__dup37(0);
					return false;
				}
				int num3;
				for (num3 = 0; (uint)num3 < (uint)readOnlySpan.Length && char.IsWhiteSpace(readOnlySpan[num3]); num3++)
				{
				}
				readOnlySpan = readOnlySpan.Slice(num3);
				num += num3;
				char c2;
				if (readOnlySpan.IsEmpty || (((c2 = readOnlySpan[0]) != '(') & (c2 != '[')))
				{
					o__dup37(0);
					return false;
				}
				int num4;
				for (num4 = 1; (uint)num4 < (uint)readOnlySpan.Length && char.IsWhiteSpace(readOnlySpan[num4]); num4++)
				{
				}
				readOnlySpan = readOnlySpan.Slice(num4);
				num += num4;
				num2 = num;
				if (readOnlySpan.IsEmpty)
				{
					o__dup37(0);
					return false;
				}
				switch (readOnlySpan[0])
				{
				case 'W':
				case 'w':
					if ((uint)readOnlySpan.Length < 4u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nU(), StringComparison.OrdinalIgnoreCase))
					{
						o__dup37(0);
						return false;
					}
					num += 4;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'F':
				case 'f':
					if ((uint)readOnlySpan.Length < 4u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nc(), StringComparison.OrdinalIgnoreCase))
					{
						o__dup37(0);
						return false;
					}
					num += 4;
					readOnlySpan = P_0.Slice(num);
					break;
				case 'P':
				case 'p':
					if ((uint)readOnlySpan.Length < 4u || !readOnlySpan.Slice(1).StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.nh(), StringComparison.OrdinalIgnoreCase))
					{
						o__dup37(0);
						return false;
					}
					if ((uint)readOnlySpan.Length > 4u && readOnlySpan[4] == '.')
					{
						readOnlySpan = readOnlySpan.Slice(1);
						num++;
					}
					num += 4;
					readOnlySpan = P_0.Slice(num);
					break;
				default:
					o__dup37(0);
					return false;
				}
				Capture(1, num2, num);
				if (readOnlySpan.IsEmpty || !char.IsWhiteSpace(readOnlySpan[0]))
				{
					o__dup37(0);
					return false;
				}
				Capture(0, start, runtextpos = num + 1);
				return true;
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[CompilerGenerated]
			private void o__dup37(int P_0)
			{
				while (Crawlpos() > P_0)
				{
					Uncapture();
				}
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup31();
		}
	}

	internal static readonly g g__dup35 = new g();

	private g()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.w();
		roptions = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
		internalMatchTimeout = TimeSpan.FromMilliseconds(100L);
		factory = new o();
		capsize = 2;
	}
}
public sealed class G : IEquatable<G>
{
	[CompilerGenerated]
	private  string RC;

	[CompilerGenerated]
	private  bool RM;

	[CompilerGenerated]
	private  double RD;

	[CompilerGenerated]
	private Type QAp
	{
		[CompilerGenerated]
		get
		{
			return typeof(G);
		}
	}

	public G(string P_0, bool P_1, double P_2)
	{
		RC = P_0;
		RM = P_1;
		RD = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return RC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		RC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return RM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		RM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return RD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		RD = P_0;
	}

	public static (IReadOnlyList<G> Alerts, string Symbols) v(string P_0)
	{
		List<G> list = new List<G>();
		List<string> list2 = new List<string>();
		string[] array = P_0.Split(new char[3] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		foreach (string text in array)
		{
			int num2 = text.IndexOfAny(new char[2] { '>', '<' });
			if (num2 <= 0)
			{
				list2.Add(text.ToUpperInvariant());
				continue;
			}
			string text2 = text.Substring(0, num2).ToUpperInvariant();
			list2.Add(text2);
			if (double.TryParse(text.Substring(num2 + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 0.0)
			{
				list.Add(new G(text2, text[num2] == '>', result));
			}
		}
		return (Alerts: list, Symbols: string.Join(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RM(), list2));
	}

	public bool o(vC P_0)
	{
		if (string.Equals(R(P_0.v()), v(), StringComparison.OrdinalIgnoreCase))
		{
			if (!R())
			{
				return P_0.R() <= Q();
			}
			return P_0.R() >= Q();
		}
		return false;
	}

	public static string R(string P_0)
	{
		if (!P_0.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wb(), StringComparison.Ordinal))
		{
			return P_0;
		}
		return P_0.Substring(0, P_0.Length - 2);
	}

	public string v(vC P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 4);
		defaultInterpolatedStringHandler.AppendFormatted(R(P_0.v()));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wj());
		defaultInterpolatedStringHandler.AppendFormatted(R() ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WJ() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wn());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw());
		defaultInterpolatedStringHandler.AppendFormatted(vM.o__dup423(Q()));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wm());
		defaultInterpolatedStringHandler.AppendFormatted(vM.o__dup423(P_0.R()));
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wz());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WG());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WP());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ko());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(G? P_0, G? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(G? P_0, G? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAp) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RC)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RM)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RD);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as G);
	}

	[CompilerGenerated]
	public bool Equals(G? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAp == P_0.QAp && EqualityComparer<string>.Default.Equals(RC, P_0.RC) && EqualityComparer<bool>.Default.Equals(RM, P_0.RM))
			{
				return EqualityComparer<double>.Default.Equals(RD, P_0.RD);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public G E()
	{
		return new G(this);
	}

	[CompilerGenerated]
	private G(G P_0)
	{
		RC = P_0.RC;
		RM = P_0.RM;
		RD = P_0.RD;
	}

	[CompilerGenerated]
	public void o(out string P_0, out bool P_1, out double P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

using System;
using System.CodeDom.Compiler;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;
internal sealed class Q : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup131 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup133(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup133(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 2 && num == 0)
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
				if (readOnlySpan.IsEmpty || readOnlySpan[0] != '@')
				{
					return false;
				}
				num++;
				readOnlySpan = P_0.Slice(num);
				int num2;
				for (num2 = 0; num2 < 100 && (uint)num2 < (uint)readOnlySpan.Length; num2++)
				{
					char c2;
					if (!(((c2 = readOnlySpan[num2]) < '\u0080') ? ((AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jT()[(int)c2 >> 4] & (1 << (c2 & 0xF))) != 0) : RegexRunner.CharInClass(c2, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jr())))
					{
						break;
					}
				}
				if (num2 == 0)
				{
					return false;
				}
				readOnlySpan = readOnlySpan.Slice(num2);
				num += num2;
				if ((uint)num < (uint)P_0.Length)
				{
					return false;
				}
				runtextpos = num;
				Capture(0, start, num);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup131();
		}
	}

	internal static readonly Q Q__dup132 = new Q();

	private Q()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.B();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public static class q
{
	private static readonly (string Host, string? Path, string Service)[] vc = new (string, string, string)[16]
	{
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ej(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.En(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EJ()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ej(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Em(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EJ()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ej(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ez(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EJ()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EG(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.En(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EJ()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EP(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wo(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wv()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.EP(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WR(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wv()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WQ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WR(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wv()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WE(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WW()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wk(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WB()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WX(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WZ()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WN(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wl(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WZ()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WC(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WM()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WD(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WF()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wx(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wp()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wg(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wa()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.We(), null, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wt())
	};

	private static Regex o()
	{
		return O.O__dup124;
	}

	public static string o(params string?[] texts)
	{
		foreach (string text in texts)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			foreach (Match item in o().Matches(text))
			{
				string text2 = item.Value.TrimEnd(new char[4] { '.', ',', ';', '>' });
				if (o(text2) != null)
				{
					return text2;
				}
			}
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	public static string? o(string P_0)
	{
		if (!Uri.TryCreate(P_0, UriKind.Absolute, out Uri result) || result.Scheme != Uri.UriSchemeHttps)
		{
			return null;
		}
		(string, string, string)[] array = vc;
		for (int num = 0; num < array.Length; num++)
		{
			var (text, text2, result2) = array[num];
			if ((result.Host.Equals(text, StringComparison.OrdinalIgnoreCase) || result.Host.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rm() + text, StringComparison.OrdinalIgnoreCase)) && ((text2 == null) ? (result.AbsolutePath.Length > 1) : result.AbsolutePath.StartsWith(text2, StringComparison.OrdinalIgnoreCase)))
			{
				return result2;
			}
		}
		return null;
	}
}

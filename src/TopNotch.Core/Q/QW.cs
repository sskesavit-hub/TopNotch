using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;
using o;

namespace Q;

public static class QW
{
	public static string? o(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		Match match = o().Match(P_0.Trim());
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}

	public static string o(string P_0, string P_1 = "131.0.0.0")
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(114, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wT());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wq());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wi());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static Regex o()
	{
		return global::o.o.o__dup118;
	}
}
public static class Qw
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, bool> wq;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v wi = new v();

		public static Func<string, string> wb;

		public static Func<string, bool> wj;

		internal string o(string P_0)
		{
			return P_0.Trim();
		}

		internal bool v__dup531(string P_0)
		{
			return P_0.Length > 0;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string wn;

		internal bool o(string P_0)
		{
			return wn.EndsWith(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	public static readonly IReadOnlyList<ClipFilter> NB = new _003C_003Ez__ReadOnlyArray<ClipFilter>(new ClipFilter[7]
	{
		ClipFilter.All,
		ClipFilter.Text,
		ClipFilter.Links,
		ClipFilter.Images,
		ClipFilter.Files,
		ClipFilter.Pinned,
		ClipFilter.Snippets
	});

	private const int NX = 24;

	private static readonly string[] NZ = new string[19]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xC(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fE(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fW(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dA(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dd(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dO(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dH(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fB(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fX(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dU(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dc(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fk(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dh(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dI(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.du(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dS(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dK(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dV(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ds()
	};

	public static bool o__dup527(ClipFilter P_0, ClipType P_1, bool P_2, IReadOnlyList<string>? files, bool P_4)
	{
		bool flag = files != null && files.Count > 0;
		switch (P_0)
		{
		case ClipFilter.All:
			return true;
		case ClipFilter.Text:
		{
			bool flag2 = !P_2 && !flag;
			if (flag2)
			{
				bool flag3;
				switch (P_1)
				{
				case ClipType.Text:
				case ClipType.Colour:
				case ClipType.Code:
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = flag3;
			}
			return flag2;
		}
		case ClipFilter.Links:
			return !P_2 && !flag && P_1 == ClipType.Link;
		case ClipFilter.Images:
			return P_2 || (flag && files.All(v__dup529));
		case ClipFilter.Files:
			return flag || (!P_2 && P_1 == ClipType.Path);
		case ClipFilter.Pinned:
			return P_4;
		default:
			return false;
		}
	}

	public static bool o__dup528(string P_0)
	{
		string text = P_0.Trim();
		if (text.Length == 0)
		{
			return true;
		}
		if (text.Length > 2048 || text.Contains('\n') || text.Contains(' '))
		{
			return false;
		}
		if (!text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.de(), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.i(), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dt(), StringComparison.OrdinalIgnoreCase) && !text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dw(), StringComparison.OrdinalIgnoreCase))
		{
			return v__dup529(text.Split('?', '#')[0]);
		}
		return true;
	}

	public static bool v__dup529(string P_0)
	{
		return NZ.Any((string value) => P_0.EndsWith(value, StringComparison.OrdinalIgnoreCase));
	}

	public static string R__dup530(string P_0)
	{
		string text = (from text2 in P_0.Split('\n')
			select text2.Trim()).FirstOrDefault((string text2) => text2.Length > 0) ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		text = string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));
		if (text.Length > 24)
		{
			return text.Substring(0, 23).TrimEnd() + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.df();
		}
		return text;
	}
}

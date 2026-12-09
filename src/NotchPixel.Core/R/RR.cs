using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Store;

namespace R;

public  struct RR(int P_0, RatingWin P_1, bool P_2, string P_3, string? LastPromptedVersion, DateTimeOffset? P_5, bool P_6) : IEquatable<RR>
{
	[CompilerGenerated]
	private  int WR = P_0;

	[CompilerGenerated]
	private  RatingWin WQ = P_1;

	[CompilerGenerated]
	private  bool WE = P_2;

	[CompilerGenerated]
	private  string WW = P_3;

	[CompilerGenerated]
	private readonly string? Wk = LastPromptedVersion;

	[CompilerGenerated]
	private  DateTimeOffset? WB = P_5;

	[CompilerGenerated]
	private  bool WX = P_6;

	public string? QAs
	{
		[CompilerGenerated]
		get
		{
			return Wk;
		}
		[CompilerGenerated]
		init
		{
			Wk = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int o()
	{
		return WR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		WR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public RatingWin v()
	{
		return WQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(RatingWin P_0)
	{
		WQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return WE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		WE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return WW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		WW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? W()
	{
		return WB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset? P_0)
	{
		WB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return WX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		WX = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pM());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pD());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pF());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.px());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pp());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pg());
		P_0.Append((object?)QAs);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pa());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pe());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RR P_0, RR P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RR P_0, RR P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<int>.Default.GetHashCode(WR) * -1521134295 + EqualityComparer<RatingWin>.Default.GetHashCode(WQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(WE)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WW)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Wk)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(WB)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(WX);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RR)
		{
			return Equals((RR)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RR P_0)
	{
		if (EqualityComparer<int>.Default.Equals(WR, P_0.WR) && EqualityComparer<RatingWin>.Default.Equals(WQ, P_0.WQ) && EqualityComparer<bool>.Default.Equals(WE, P_0.WE) && EqualityComparer<string>.Default.Equals(WW, P_0.WW) && EqualityComparer<string>.Default.Equals(Wk, P_0.Wk) && EqualityComparer<DateTimeOffset?>.Default.Equals(WB, P_0.WB))
		{
			return EqualityComparer<bool>.Default.Equals(WX, P_0.WX);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out int P_0, out RatingWin P_1, out bool P_2, out string P_3, out string? LastPromptedVersion, out DateTimeOffset? P_5, out bool P_6)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		LastPromptedVersion = QAs;
		P_5 = W();
		P_6 = k();
	}
}
public static class Rr
{
	private static readonly (string Id, string Process)[] Xo = new (string, string)[3]
	{
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eD(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eF()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ex(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ep()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eg(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ea())
	};

	public static bool o(string P_0, string P_1, string P_2)
	{
		string text = R(P_1);
		if (text.Length == 0)
		{
			return false;
		}
		string text2 = P_2.ToLowerInvariant();
		foreach (string item in o(P_0))
		{
			if (item == text)
			{
				return true;
			}
		}
		string text3 = v(P_0);
		if (text3 != null)
		{
			return o(text2, text3);
		}
		return false;
	}

	private static bool o(string P_0, string P_1)
	{
		if (P_0.Contains(P_1, StringComparison.Ordinal))
		{
			return true;
		}
		int num = P_1.LastIndexOf('_');
		string text = P_1.Substring(0, num);
		string text2 = P_1.Substring(num + 1);
		if (text2.Length > 0 && P_0.Contains(text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.el(), StringComparison.Ordinal))
		{
			return P_0.Contains(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eC() + text2, StringComparison.Ordinal);
		}
		return false;
	}

	public static IReadOnlyList<string> o(string P_0)
	{
		string text = P_0.Trim().ToLowerInvariant();
		if (text.Length == 0)
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		(string, string)[] xo = Xo;
		for (int i = 0; i < xo.Length; i++)
		{
			var (value, item) = xo[i];
			if (text.StartsWith(value, StringComparison.Ordinal))
			{
				list.Add(item);
			}
		}
		int num = text.IndexOf('!');
		if (num >= 0)
		{
			list.Add(R(text.Substring(num + 1)));
			return list;
		}
		int num2 = text.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eM(), StringComparison.Ordinal);
		if (num2 > 0)
		{
			list.Add(R(text.Substring(0, num2)));
			return list;
		}
		list.Add(R(text));
		return list;
	}

	public static string? v(string P_0)
	{
		string text = P_0.Trim().ToLowerInvariant();
		int num = text.IndexOf('!');
		if (num <= 0)
		{
			return null;
		}
		string text2 = text.Substring(0, num);
		if (!text2.Contains('_'))
		{
			return null;
		}
		return text2;
	}

	private static string R(string P_0)
	{
		string text = P_0.Trim().ToLowerInvariant();
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.Ordinal))
		{
			string text2 = text;
			text = text2.Substring(0, text2.Length - 4);
		}
		return text;
	}
}

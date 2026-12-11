using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Media;

namespace R;

public sealed class Rj : IEquatable<Rj>
{
	[CompilerGenerated]
	private  LyricsQueryKind XD;

	[CompilerGenerated]
	private  string XF;

	[CompilerGenerated]
	private  string Xx;

	[CompilerGenerated]
	private  string Xp;

	[CompilerGenerated]
	private  string Xg;

	[CompilerGenerated]
	private  string Xa;

	[CompilerGenerated]
	private Type QAy
	{
		[CompilerGenerated]
		get
		{
			return typeof(Rj);
		}
	}

	public Rj(LyricsQueryKind P_0, string P_1, string P_2, string P_3, string P_4, string P_5 = "")
	{
		XD = P_0;
		XF = P_1;
		Xx = P_2;
		Xp = P_3;
		Xg = P_4;
		Xa = P_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public LyricsQueryKind v()
	{
		return XD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(LyricsQueryKind P_0)
	{
		XD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return XF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		XF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Xx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Xx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return Xp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		Xp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return Xg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		Xg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string k()
	{
		return Xa;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		Xa = P_0;
	}

	[SpecialName]
	public bool B()
	{
		bool flag = Q().Length > 0;
		if (flag)
		{
			flag = v() switch
			{
				LyricsQueryKind.Get => R().Length > 0, 
				LyricsQueryKind.Anywhere => k().Length > 0, 
				_ => true, 
			};
		}
		return flag;
	}

	[SpecialName]
	internal string X()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
		defaultInterpolatedStringHandler.AppendFormatted(v());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xl());
		defaultInterpolatedStringHandler.AppendFormatted(R());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xl());
		defaultInterpolatedStringHandler.AppendFormatted(Q());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xl());
		defaultInterpolatedStringHandler.AppendFormatted(E());
		return defaultInterpolatedStringHandler.ToStringAndClear().ToUpperInvariant();
	}

	public string o(TimeSpan P_0)
	{
		switch (v())
		{
		case LyricsQueryKind.Get:
		{
			string text2 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.to() + W(R()) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tv() + W(Q());
			if (E().Length > 0)
			{
				text2 = text2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tR() + W(E());
			}
			if (P_0 > TimeSpan.Zero)
			{
				text2 = text2 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tQ() + ((int)Math.Round(P_0.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
			}
			return text2;
		}
		case LyricsQueryKind.Search:
		{
			string text = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tE() + W(Q());
			if (R().Length > 0)
			{
				text = text + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tW() + W(R());
			}
			return text;
		}
		default:
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tk() + W(Q());
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tB());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tX());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xt());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tZ());
		P_0.Append((object?)E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tN());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tl());
		P_0.Append((object?)k());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tC());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Rj? P_0, Rj? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Rj? P_0, Rj? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(QAy) * -1521134295 + EqualityComparer<LyricsQueryKind>.Default.GetHashCode(XD)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(XF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Xx)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Xp)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Xg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Xa);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Rj);
	}

	[CompilerGenerated]
	public bool Equals(Rj? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAy == P_0.QAy && EqualityComparer<LyricsQueryKind>.Default.Equals(XD, P_0.XD) && EqualityComparer<string>.Default.Equals(XF, P_0.XF) && EqualityComparer<string>.Default.Equals(Xx, P_0.Xx) && EqualityComparer<string>.Default.Equals(Xp, P_0.Xp) && EqualityComparer<string>.Default.Equals(Xg, P_0.Xg))
			{
				return EqualityComparer<string>.Default.Equals(Xa, P_0.Xa);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Rj Z()
	{
		return new Rj(this);
	}

	[CompilerGenerated]
	private Rj(Rj P_0)
	{
		XD = P_0.XD;
		XF = P_0.XF;
		Xx = P_0.Xx;
		Xp = P_0.Xp;
		Xg = P_0.Xg;
		Xa = P_0.Xa;
	}

	[CompilerGenerated]
	public void o(out LyricsQueryKind P_0, out string P_1, out string P_2, out string P_3, out string P_4, out string P_5)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
	}

	[CompilerGenerated]
	internal static string W(string P_0)
	{
		return Uri.EscapeDataString(P_0);
	}
}
public static class RJ
{
	[CompilerGenerated]
	private sealed class o
	{
		public string wZ;

		internal bool o__dup137(string P_0)
		{
			return v(P_0) == v(wZ);
		}
	}

	public const string Xf = "all";

	public const string XA = "only";

	public const string Xd = "except";

	private static readonly Dictionary<string, string> XO = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tD()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ti(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ep()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tb(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.eD()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tj(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tp()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tn(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tx()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tJ(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tm()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tz(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tG()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tG(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tP()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wo(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wv()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wR(),
		[AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wQ()] = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wE()
	};

	public static string o__dup134(string? value)
	{
		if ((!(value == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tr()) && !(value == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tT())) || 1 == 0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tq();
		}
		return value;
	}

	public static bool o__dup135(string P_0, IReadOnlyCollection<string> P_1, string P_2)
	{
		bool flag = P_1.Any((string text2) => v(text2) == v(P_2));
		string text = o__dup134(P_0);
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tr()))
		{
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.tT())
			{
				return !flag;
			}
			return true;
		}
		return (P_1.Count == 0) | flag;
	}

	public static string v(string P_0)
	{
		string text = P_0.Trim().ToLowerInvariant();
		if (!text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.Ordinal))
		{
			return text;
		}
		string text2 = text;
		return text2.Substring(0, text2.Length - 4);
	}

	public static string R(string P_0)
	{
		string text = v(P_0);
		if (text.Length == 0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		string key = text.Split('!')[0].Split('_')[0];
		if (XO.TryGetValue(text, out string value) || XO.TryGetValue(key, out value))
		{
			return value;
		}
		string text2 = P_0.Trim().Split('!')[0].Split('_')[0];
		if (text2.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.OrdinalIgnoreCase))
		{
			string text3 = text2;
			return Q(text3.Substring(0, text3.Length - 4));
		}
		int num = text2.LastIndexOf('.');
		return Q((num >= 0 && num < text2.Length - 1) ? text2.Substring(num + 1) : text2);
	}

	private static string Q(string P_0)
	{
		if (P_0.Length != 0)
		{
			return char.ToUpperInvariant(P_0[0]) + P_0.Substring(1);
		}
		return P_0;
	}
}

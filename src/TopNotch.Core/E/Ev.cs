using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Deck;
using NotchPixel.Core.Integrations;

namespace E;

public sealed class Ev : IEquatable<Ev>
{
	[CompilerGenerated]
	private sealed class o
	{
		public IReadOnlyDictionary<string, string> fc;

		internal string? o__dup572(string P_0)
		{
			if (!fc.TryGetValue(P_0, out string value))
			{
				return null;
			}
			return value;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public JsonElement fh;

		internal string? o(string P_0)
		{
			if (!fh.TryGetProperty(P_0, out var value) || value.ValueKind == JsonValueKind.Null)
			{
				return null;
			}
			return value.ToString();
		}
	}

	[CompilerGenerated]
	private  string Ct;

	[CompilerGenerated]
	private  string Cw;

	[CompilerGenerated]
	private  string Cf;

	[CompilerGenerated]
	private  string CA;

	[CompilerGenerated]
	private  float? Cd;

	[CompilerGenerated]
	private  TileState CO;

	[CompilerGenerated]
	private  int CH;

	[CompilerGenerated]
	private  bool CU;

	[CompilerGenerated]
	private  bool Cc;

	public const int Ch = 32;

	public const int CI = 24;

	public const int Cu = 18;

	public const int CS = 60;

	public const int CK = 600;

	public const int CV = 86400;

	[CompilerGenerated]
	private Type QdZ
	{
		[CompilerGenerated]
		get
		{
			return typeof(Ev);
		}
	}

	public Ev(string P_0, string P_1, string P_2, string P_3, float? P_4, TileState P_5, int P_6, bool P_7, bool P_8)
	{
		Ct = P_0;
		Cw = P_1;
		Cf = P_2;
		CA = P_3;
		Cd = P_4;
		CO = P_5;
		CH = P_6;
		CU = P_7;
		Cc = P_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v__dup559()
	{
		return Ct;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup562(string P_0)
	{
		Ct = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Cw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup560(string P_0)
	{
		Cw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Cf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		Cf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return CA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		CA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? W()
	{
		return Cd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup563(float? P_0)
	{
		Cd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TileState k()
	{
		return CO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup564(TileState P_0)
	{
		CO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int B()
	{
		return CH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup565(int P_0)
	{
		CH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X()
	{
		return CU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup566(bool P_0)
	{
		CU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Z()
	{
		return Cc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup561(bool P_0)
	{
		Cc = P_0;
	}

	public static Ev? o__dup567(IReadOnlyDictionary<string, string> P_0)
	{
		return o__dup568((string key) => (!P_0.TryGetValue(key, out string value)) ? null : value);
	}

	public static Ev? E(string P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			JsonElement fh = jsonDocument.RootElement;
			if (fh.ValueKind != JsonValueKind.Object)
			{
				return null;
			}
			return o__dup568((string propertyName) => (!fh.TryGetProperty(propertyName, out var value) || value.ValueKind == JsonValueKind.Null) ? null : value.ToString());
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static Ev? o__dup568(Func<string, string?> field)
	{
		string text = W(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kH()));
		if (text == null)
		{
			return null;
		}
		bool flag = k(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hz()));
		string text2 = o__dup569(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uf()), 24);
		string text3 = o__dup569(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hG()), 18);
		string text4 = o__dup569(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hP()), 60);
		if (!flag && text2.Length == 0 && text3.Length == 0)
		{
			return null;
		}
		if (text2.Length == 0)
		{
			text2 = text;
		}
		float? num = null;
		if (float.TryParse(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Io()), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && float.IsFinite(result))
		{
			num = Math.Clamp((result > 1f) ? (result / 100f) : result, 0f, 1f);
		}
		string text5 = (field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wf()) ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()).Trim().ToLowerInvariant();
		char c;
		if (text5 != null)
		{
			switch (text5.Length)
			{
			case 4:
				break;
			case 5:
				goto IL_020d;
			case 7:
				goto IL_024e;
			case 3:
				goto IL_028f;
			case 2:
				goto IL_02c2;
			case 6:
				goto IL_03ca;
			default:
				goto IL_043c;
			}
			c = text5[0];
			if ((uint)c <= 103u)
			{
				if (c != 'f')
				{
					if (c == 'g' && text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IR())
					{
						goto IL_0412;
					}
				}
				else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IW())
				{
					goto IL_042e;
				}
			}
			else if (c != 'p')
			{
				if (c == 'w' && text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IE())
				{
					goto IL_0420;
				}
			}
			else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IQ())
			{
				goto IL_0412;
			}
		}
		goto IL_043c;
		IL_024e:
		c = text5[0];
		if (c != 'f')
		{
			if (c != 'p')
			{
				if (c == 'w' && text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IZ())
				{
					goto IL_0420;
				}
			}
			else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IX())
			{
				goto IL_0412;
			}
		}
		else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IN())
		{
			goto IL_042e;
		}
		goto IL_043c;
		IL_03ca:
		if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qx())
		{
			goto IL_0420;
		}
		goto IL_043c;
		IL_0420:
		TileState tileState = TileState.Warn;
		goto IL_0445;
		IL_020d:
		c = text5[0];
		if (c != 'a')
		{
			if (c != 'e')
			{
				if (c == 'g' && text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qa())
				{
					goto IL_0412;
				}
			}
			else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IB())
			{
				goto IL_042e;
			}
		}
		else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ik())
		{
			goto IL_0420;
		}
		goto IL_043c;
		IL_0412:
		tileState = TileState.Good;
		goto IL_0445;
		IL_028f:
		c = text5[0];
		if (c != 'b')
		{
			if (c == 'r' && text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QN())
			{
				goto IL_042e;
			}
		}
		else if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Il())
		{
			goto IL_042e;
		}
		goto IL_043c;
		IL_042e:
		tileState = TileState.Bad;
		goto IL_0445;
		IL_043c:
		tileState = TileState.Neutral;
		goto IL_0445;
		IL_0445:
		TileState tileState2 = tileState;
		int num2 = (int.TryParse(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IC()), out var result2) ? Math.Clamp(result2, 1, 86400) : 600);
		return new Ev(text, text2, text3, text4, num, tileState2, num2, k(field(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IM())), flag);
		IL_02c2:
		if (text5 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Iv())
		{
			goto IL_0412;
		}
		goto IL_043c;
	}

	private static string? W(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		string text = P_0.Trim().ToLowerInvariant();
		if (text.Length > 32)
		{
			text = text.Substring(0, 32);
		}
		string text2 = text;
		foreach (char c in text2)
		{
			bool flag = char.IsAsciiLetterOrDigit(c);
			if (!flag)
			{
				bool flag2 = ((c == '-' || c == '.' || c == '_') ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				return null;
			}
		}
		return text;
	}

	private static bool k(string? P_0)
	{
		if (P_0 != null)
		{
			if (!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wd()) && !P_0.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ID(), StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IF(), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	private static string o__dup569(string? text, int P_1)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		string text2 = text.Replace('\r', ' ').Replace('\n', ' ').Trim();
		if (text2.Length > P_1)
		{
			return text2.Substring(0, P_1);
		}
		return text2;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ix());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup570(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup570(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)v__dup559());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xt());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vB());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dT());
		P_0.Append((object?)E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xd());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wI());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ip());
		P_0.Append(B().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ig());
		P_0.Append(X().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ia());
		P_0.Append(Z().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ev? P_0, Ev? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ev? P_0, Ev? P_1)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(QdZ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Ct)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Cw)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Cf)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CA)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(Cd)) * -1521134295 + EqualityComparer<TileState>.Default.GetHashCode(CO)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CH)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(CU)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Cc);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Ev);
	}

	[CompilerGenerated]
	public bool Equals(Ev? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdZ == P_0.QdZ && EqualityComparer<string>.Default.Equals(Ct, P_0.Ct) && EqualityComparer<string>.Default.Equals(Cw, P_0.Cw) && EqualityComparer<string>.Default.Equals(Cf, P_0.Cf) && EqualityComparer<string>.Default.Equals(CA, P_0.CA) && EqualityComparer<float?>.Default.Equals(Cd, P_0.Cd) && EqualityComparer<TileState>.Default.Equals(CO, P_0.CO) && EqualityComparer<int>.Default.Equals(CH, P_0.CH) && EqualityComparer<bool>.Default.Equals(CU, P_0.CU))
			{
				return EqualityComparer<bool>.Default.Equals(Cc, P_0.Cc);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Ev N()
	{
		return new Ev(this);
	}

	[CompilerGenerated]
	private Ev(Ev P_0)
	{
		Ct = P_0.Ct;
		Cw = P_0.Cw;
		Cf = P_0.Cf;
		CA = P_0.CA;
		Cd = P_0.Cd;
		CO = P_0.CO;
		CH = P_0.CH;
		CU = P_0.CU;
		Cc = P_0.Cc;
	}

	[CompilerGenerated]
	public void o__dup571(out string P_0, out string P_1, out string P_2, out string P_3, out float? P_4, out TileState P_5, out int P_6, out bool P_7, out bool P_8)
	{
		P_0 = v__dup559();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
		P_8 = Z();
	}
}
public sealed class EV
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string AR;

		[CompilerGenerated]
		private  DeckPendingPhone AQ;

		[CompilerGenerated]
		private  DateTimeOffset AE;

		[CompilerGenerated]
		private  bool? AW;

		[CompilerGenerated]
		private Type QdI
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, DeckPendingPhone P_1, DateTimeOffset P_2, bool? P_3 = null)
		{
			AR = P_0;
			AQ = P_1;
			AE = P_2;
			AW = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return AR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup649(string P_0)
		{
			AR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public DeckPendingPhone R()
		{
			return AQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup650(DeckPendingPhone P_0)
		{
			AQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public DateTimeOffset Q()
		{
			return AE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup651(DateTimeOffset P_0)
		{
			AE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool? E()
		{
			return AW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup652(bool? P_0)
		{
			AW = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jN());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup653(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup653(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
			P_0.Append((object?)v());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jl());
			P_0.Append(R());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jC());
			P_0.Append(Q().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jM());
			P_0.Append(E().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(QdI) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AR)) * -1521134295 + EqualityComparer<DeckPendingPhone>.Default.GetHashCode(AQ)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(AE)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(AW);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && QdI == P_0.QdI && EqualityComparer<string>.Default.Equals(AR, P_0.AR) && EqualityComparer<DeckPendingPhone>.Default.Equals(AQ, P_0.AQ) && EqualityComparer<DateTimeOffset>.Default.Equals(AE, P_0.AE))
				{
					return EqualityComparer<bool?>.Default.Equals(AW, P_0.AW);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o W()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			AR = P_0.AR;
			AQ = P_0.AQ;
			AE = P_0.AE;
			AW = P_0.AW;
		}

		[CompilerGenerated]
		public void o__dup654(out string P_0, out DeckPendingPhone P_1, out DateTimeOffset P_2, out bool? P_3)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public DeckDevice Ak;

		public DeckDevice AB;

		internal DeckDevice o(DeckDevice P_0)
		{
			if ((object)P_0 != Ak)
			{
				return P_0;
			}
			return AB;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string AX;

		internal bool o(DeckDevice P_0)
		{
			return P_0.Id != AX;
		}
	}

	[CompilerGenerated]
	private Func<DateTimeOffset> Fi;

	public static readonly TimeSpan Fb = TimeSpan.FromMinutes(2L);

	public static readonly TimeSpan Fj = TimeSpan.FromMinutes(2L);

	private const int Fn = 32;

	private const int FJ = 1000000;

	private readonly object Fm;

	private IReadOnlyList<DeckDevice> Fz;

	private string? FG;

	private string? FP;

	private DateTimeOffset xo;

	private o? xv;

	[CompilerGenerated]
	private Action? xR;

	public string? QdF
	{
		get
		{
			lock (Fm)
			{
				return (FG != null && Fi() < xo) ? FP : null;
			}
		}
	}

	public DeckPendingPhone? Qdx
	{
		get
		{
			lock (Fm)
			{
				o o2 = xv;
				return ((object)o2 != null && !o2.E().HasValue && Fi() - o2.Q() < Fj) ? o2.R() : null;
			}
		}
	}

	public EV(Func<DateTimeOffset> P_0, IEnumerable<DeckDevice>? devices = null)
	{
		Fi = P_0;
		Fm = new object();
		List<DeckDevice> list = new List<DeckDevice>();
		list.AddRange(devices ?? Array.Empty<DeckDevice>());
		Fz = new _003C_003Ez__ReadOnlyList<DeckDevice>(list);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup613(Action? P_0)
	{
		Action action = xR;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref xR, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup619(Action? P_0)
	{
		Action action = xR;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref xR, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public IReadOnlyList<DeckDevice> o__dup614()
	{
		lock (Fm)
		{
			return Fz;
		}
	}

	[SpecialName]
	public bool v__dup620()
	{
		lock (Fm)
		{
			return FG != null && Fi() < xo;
		}
	}

	public string E()
	{
		string text = k();
		lock (Fm)
		{
			FG = text;
			FP = RandomNumberGenerator.GetInt32(1000000).ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sr(), CultureInfo.InvariantCulture);
			xo = Fi() + Fb;
		}
		xR?.Invoke();
		return text;
	}

	public void W()
	{
		lock (Fm)
		{
			FG = null;
			FP = null;
			o o2 = xv;
			if ((object)o2 != null && !o2.E().HasValue)
			{
				o o3 = xv.W();
				o3.o__dup652(false);
				xv = o3;
			}
		}
		xR?.Invoke();
	}

	public string? o__dup615(string P_0, string P_1, string P_2)
	{
		string text;
		lock (Fm)
		{
			string fG = FG;
			if (fG == null)
			{
				goto IL_0070;
			}
			string fP = FP;
			if (fP == null || Fi() >= xo)
			{
				goto IL_0070;
			}
			if (!(o__dup618(P_0, fG) | o__dup618(P_0, fP)))
			{
				return null;
			}
			FG = null;
			FP = null;
			text = k();
			xv = new o(text, new DeckPendingPhone(P_1, P_2), Fi());
			goto end_IL_0016;
			IL_0070:
			return null;
			end_IL_0016:;
		}
		xR?.Invoke();
		return text;
	}

	public void o__dup616(bool P_0)
	{
		lock (Fm)
		{
			o o2 = xv;
			if ((object)o2 == null || o2.E().HasValue)
			{
				return;
			}
			o o3 = o2.W();
			o3.o__dup652(P_0);
			xv = o3;
		}
		xR?.Invoke();
	}

	public EK o__dup617(string P_0)
	{
		EK result;
		lock (Fm)
		{
			o o2 = xv;
			if ((object)o2 == null || !o__dup618(P_0, o2.v()))
			{
				return new EK(DeckPollState.Expired);
			}
			if (!o2.E().HasValue && Fi() - o2.Q() >= Fj)
			{
				xv = null;
				return new EK(DeckPollState.Expired);
			}
			if (!o2.E().HasValue)
			{
				return new EK(DeckPollState.Waiting);
			}
			xv = null;
			if (o2.E() == false)
			{
				return new EK(DeckPollState.Refused);
			}
			string text = k();
			DeckDevice deckDevice = new DeckDevice(k().Substring(0, 12), o2.R().Name, Q(text), Fi(), Fi());
			IReadOnlyList<DeckDevice> fz = Fz;
			int num = 0;
			DeckDevice[] array = new DeckDevice[1 + fz.Count];
			foreach (DeckDevice item in fz)
			{
				array[num] = item;
				num++;
			}
			array[num] = deckDevice;
			Fz = new _003C_003Ez__ReadOnlyArray<DeckDevice>(array);
			result = new EK(DeckPollState.Approved, text);
		}
		xR?.Invoke();
		return result;
	}

	public DeckDevice? v__dup621(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		byte[] bytes = Encoding.ASCII.GetBytes(Q(P_0));
		lock (Fm)
		{
			DeckDevice Ak = null;
			foreach (DeckDevice item in Fz)
			{
				if (CryptographicOperations.FixedTimeEquals(bytes, Encoding.ASCII.GetBytes(item.TokenHash)))
				{
					Ak = item;
				}
			}
			if ((object)Ak == null)
			{
				return null;
			}
			DeckDevice AB = Ak with
			{
				LastSeen = Fi()
			};
			List<DeckDevice> list = new List<DeckDevice>();
			list.AddRange(Fz.Select((DeckDevice deckDevice) => ((object)deckDevice != Ak) ? deckDevice : AB));
			Fz = new _003C_003Ez__ReadOnlyList<DeckDevice>(list);
			return AB;
		}
	}

	public void R__dup622(string P_0)
	{
		lock (Fm)
		{
			List<DeckDevice> list = new List<DeckDevice>();
			list.AddRange(Fz.Where((DeckDevice deckDevice) => deckDevice.Id != P_0));
			Fz = new _003C_003Ez__ReadOnlyList<DeckDevice>(list);
		}
		xR?.Invoke();
	}

	private static string k()
	{
		return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).Replace('+', '-').Replace('/', '_')
			.TrimEnd('=');
	}

	private static string Q(string P_0)
	{
		return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(P_0)));
	}

	private static bool o__dup618(string P_0, string P_1)
	{
		return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(P_0), Encoding.UTF8.GetBytes(P_1));
	}
}

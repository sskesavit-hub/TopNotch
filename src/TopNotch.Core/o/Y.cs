using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;

public static class Y
{
	public  struct o(string P_0, string P_1, string P_2) : IEquatable<o>
	{
		[CompilerGenerated]
		private  string aJ = P_0;

		[CompilerGenerated]
		private  string am = P_1;

		[CompilerGenerated]
		private  string az = P_2;

		[SpecialName]
		[CompilerGenerated]
		public string o__dup245()
		{
			return aJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup246(string P_0)
		{
			aJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return am;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string P_0)
		{
			am = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R()
		{
			return az;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(string P_0)
		{
			az = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bD());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup247(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup247(StringBuilder P_0)
		{
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vv());
			P_0.Append((object?)o__dup245());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bF());
			P_0.Append((object?)v());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.J());
			P_0.Append((object?)R());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o P_0, o P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o P_0, o P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<string>.Default.GetHashCode(aJ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(am)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(az);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is o)
			{
				return Equals((o)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(o P_0)
		{
			if (EqualityComparer<string>.Default.Equals(aJ, P_0.aJ) && EqualityComparer<string>.Default.Equals(am, P_0.am))
			{
				return EqualityComparer<string>.Default.Equals(az, P_0.az);
			}
			return false;
		}

		[CompilerGenerated]
		public void o__dup248(out string P_0, out string P_1, out string P_2)
		{
			P_0 = o__dup245();
			P_1 = v();
			P_2 = R();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string aG;

		internal bool o((string Key, string Name, string Hex) c)
		{
			return c.Key == aG;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string aP;

		internal bool o((string Key, string Name, string Hex) c)
		{
			return c.Key == aP;
		}
	}

	public const int vX = 50;

	public const int vZ = 300;

	public const int vN = 100;

	public const int vl = 10;

	public const string vC = "white";

	public const string vM = "black";

	public const string vD = "accent";

	public static readonly IReadOnlyList<(string Key, string Name, string? Hex)> vF = new _003C_003Ez__ReadOnlyArray<(string, string, string)>(new (string, string, string)[12]
	{
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RP(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qo(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qv()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QR(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QQ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QE()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QW(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qk(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QB()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QX(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QZ(), null),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QN(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ql(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QC()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QM(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QD(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QF()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qx(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qp(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qg()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qa(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qe(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qt()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qw(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qf(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QA()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qd(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QO(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QH()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QU(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qc(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qh()),
		(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QI(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qu(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QS())
	});

	private static readonly CultureInfo vx = CultureInfo.GetCultureInfo(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QK());

	public static o o__dup239(DateTimeOffset P_0, TimeFormatMode P_1, CultureInfo P_2)
	{
		TimeFormatMode timeFormatMode = ((!K.o__dup107(P_1, P_2)) ? TimeFormatMode.Hour12 : TimeFormatMode.Hour24);
		string text = P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rq(), vx).ToUpperInvariant();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
		defaultInterpolatedStringHandler.AppendFormatted(P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ri(), vx));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rb());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rj(), vx).ToUpperInvariant());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rn());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RJ(), vx));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rm());
		return new o(text, defaultInterpolatedStringHandler.ToStringAndClear(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rz() + K.o__dup108(P_0, timeFormatMode, vx).ToUpperInvariant() + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RG());
	}

	public static int o__dup240(int P_0)
	{
		return Math.Clamp(P_0, 50, 300);
	}

	public static int o__dup241(int P_0, int P_1)
	{
		return o__dup240((int)Math.Round((double)o__dup240(P_0) / 10.0) * 10 + P_1 * 10);
	}

	public static string o__dup242(string? key)
	{
		string text = key?.Trim() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		string aG = text.ToLowerInvariant();
		if (vF.Any(((string Key, string Name, string Hex) tuple) => tuple.Key == aG))
		{
			return aG;
		}
		if (o__dup243().IsMatch(text))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rr() + text.TrimStart('#').ToUpperInvariant();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RP();
	}

	public static string? v__dup244(string? P_0)
	{
		string aP = o__dup242(P_0);
		if (!aP.StartsWith('#'))
		{
			return vF.First(((string Key, string Name, string Hex) tuple) => tuple.Key == aP).Hex;
		}
		return aP;
	}

	private static Regex o__dup243()
	{
		return d.d__dup22;
	}
}
public sealed class y : IEquatable<y>
{
	[CompilerGenerated]
	private  string vp;

	[CompilerGenerated]
	private  DateTimeOffset vg;

	[CompilerGenerated]
	private  DateTimeOffset va;

	[CompilerGenerated]
	private  bool ve;

	[CompilerGenerated]
	private  string vt;

	[CompilerGenerated]
	private Type QAF
	{
		[CompilerGenerated]
		get
		{
			return typeof(y);
		}
	}

	public y(string P_0, DateTimeOffset P_1, DateTimeOffset P_2, bool P_3, string P_4 = "")
	{
		vp = P_0;
		vg = P_1;
		va = P_2;
		ve = P_3;
		vt = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset R()
	{
		return vg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		vg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset Q()
	{
		return va;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(DateTimeOffset P_0)
	{
		va = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return ve;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		ve = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return vt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vt = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QV());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qs());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QY());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QL());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qy());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qr());
		P_0.Append((object?)W());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(y? P_0, y? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(y? P_0, y? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(QAF) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vp)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(vg)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(va)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ve)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vt);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as y);
	}

	[CompilerGenerated]
	public bool Equals(y? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAF == P_0.QAF && EqualityComparer<string>.Default.Equals(vp, P_0.vp) && EqualityComparer<DateTimeOffset>.Default.Equals(vg, P_0.vg) && EqualityComparer<DateTimeOffset>.Default.Equals(va, P_0.va) && EqualityComparer<bool>.Default.Equals(ve, P_0.ve))
			{
				return EqualityComparer<string>.Default.Equals(vt, P_0.vt);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public y k()
	{
		return new y(this);
	}

	[CompilerGenerated]
	private y(y P_0)
	{
		vp = P_0.vp;
		vg = P_0.vg;
		va = P_0.va;
		ve = P_0.ve;
		vt = P_0.vt;
	}

	[CompilerGenerated]
	public void o(out string P_0, out DateTimeOffset P_1, out DateTimeOffset P_2, out bool P_3, out string P_4)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
	}
}

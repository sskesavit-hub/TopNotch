using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Integrations;

namespace Q;

public  struct Qp(string? P_0, string? P_1) : IEquatable<Qp>
{
	[CompilerGenerated]
	private  string? Zj = P_0;

	[CompilerGenerated]
	private  string? Zn = P_1;

	[SpecialName]
	[CompilerGenerated]
	public string? o()
	{
		return Zj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string? P_0)
	{
		Zj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? v()
	{
		return Zn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string? P_0)
	{
		Zn = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AW());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ak());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.AB());
		P_0.Append((object?)v());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qp P_0, Qp P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qp P_0, Qp P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(Zj) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Zn);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Qp)
		{
			return Equals((Qp)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Qp P_0)
	{
		if (EqualityComparer<string>.Default.Equals(Zj, P_0.Zj))
		{
			return EqualityComparer<string>.Default.Equals(Zn, P_0.Zn);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string? P_0, out string? P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public sealed class QP : IEquatable<QP>
{
	[CompilerGenerated]
	private  string CN;

	[CompilerGenerated]
	private  string Cl;

	[CompilerGenerated]
	private  string CC;

	[CompilerGenerated]
	private  string CM;

	[CompilerGenerated]
	private  float? CD;

	[CompilerGenerated]
	private  TileState CF;

	[CompilerGenerated]
	private  DateTimeOffset Cx;

	[CompilerGenerated]
	private  DateTimeOffset Cp;

	[CompilerGenerated]
	private Type QdX
	{
		[CompilerGenerated]
		get
		{
			return typeof(QP);
		}
	}

	public QP(string P_0, string P_1, string P_2, string P_3, float? P_4, TileState P_5, DateTimeOffset P_6, DateTimeOffset P_7)
	{
		CN = P_0;
		Cl = P_1;
		CC = P_2;
		CM = P_3;
		CD = P_4;
		CF = P_5;
		Cx = P_6;
		Cp = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return CN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		CN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Cl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Cl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return CC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		CC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return CM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		CM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? W()
	{
		return CD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float? P_0)
	{
		CD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TileState k()
	{
		return CF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TileState P_0)
	{
		CF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset B()
	{
		return Cx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		Cx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset X()
	{
		return Cp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(DateTimeOffset P_0)
	{
		Cp = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hn());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)v());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hJ());
		P_0.Append(B().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hm());
		P_0.Append(X().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QP? P_0, QP? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QP? P_0, QP? P_1)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(QdX) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CN)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Cl)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CC)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CM)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(CD)) * -1521134295 + EqualityComparer<TileState>.Default.GetHashCode(CF)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(Cx)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(Cp);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QP);
	}

	[CompilerGenerated]
	public bool Equals(QP? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdX == P_0.QdX && EqualityComparer<string>.Default.Equals(CN, P_0.CN) && EqualityComparer<string>.Default.Equals(Cl, P_0.Cl) && EqualityComparer<string>.Default.Equals(CC, P_0.CC) && EqualityComparer<string>.Default.Equals(CM, P_0.CM) && EqualityComparer<float?>.Default.Equals(CD, P_0.CD) && EqualityComparer<TileState>.Default.Equals(CF, P_0.CF) && EqualityComparer<DateTimeOffset>.Default.Equals(Cx, P_0.Cx))
			{
				return EqualityComparer<DateTimeOffset>.Default.Equals(Cp, P_0.Cp);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QP Z()
	{
		return new QP(this);
	}

	[CompilerGenerated]
	private QP(QP P_0)
	{
		CN = P_0.CN;
		Cl = P_0.Cl;
		CC = P_0.CC;
		CM = P_0.CM;
		CD = P_0.CD;
		CF = P_0.CF;
		Cx = P_0.Cx;
		Cp = P_0.Cp;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out string P_3, out float? P_4, out TileState P_5, out DateTimeOffset P_6, out DateTimeOffset P_7)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
	}
}

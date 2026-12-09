using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public  struct Qj(bool P_0, bool P_1, bool P_2, double P_3, double P_4, string P_5) : IEquatable<Qj>
{
	[CompilerGenerated]
	private  bool lr = P_0;

	[CompilerGenerated]
	private  bool lT = P_1;

	[CompilerGenerated]
	private  bool lq = P_2;

	[CompilerGenerated]
	private  double li = P_3;

	[CompilerGenerated]
	private  double lb = P_4;

	[CompilerGenerated]
	private  string lj = P_5;

	public static readonly Qj ln = new Qj(false, false, false, 0.0, 0.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return lr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		lr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return lT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		lT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return lq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		lq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return li;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		li = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return lb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		lb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return lj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		lj = P_0;
	}

	[SpecialName]
	public bool k()
	{
		if (o())
		{
			if (!v())
			{
				return R();
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UU());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uc());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uh());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UI());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.On());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uu());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.US());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UK());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qj P_0, Qj P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qj P_0, Qj P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<bool>.Default.GetHashCode(lr) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lq)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(li)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(lb)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(lj);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Qj)
		{
			return Equals((Qj)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Qj P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(lr, P_0.lr) && EqualityComparer<bool>.Default.Equals(lT, P_0.lT) && EqualityComparer<bool>.Default.Equals(lq, P_0.lq) && EqualityComparer<double>.Default.Equals(li, P_0.li) && EqualityComparer<double>.Default.Equals(lb, P_0.lb))
		{
			return EqualityComparer<string>.Default.Equals(lj, P_0.lj);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out bool P_2, out double P_3, out double P_4, out string P_5)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
	}
}
public sealed class QJ : IEquatable<QJ>
{
	[CompilerGenerated]
	private  string lm;

	[CompilerGenerated]
	private  long lz;

	[CompilerGenerated]
	private  bool lG;

	[CompilerGenerated]
	private Type QdW
	{
		[CompilerGenerated]
		get
		{
			return typeof(QJ);
		}
	}

	public QJ(string P_0, long P_1, bool P_2)
	{
		lm = P_0;
		lz = P_1;
		lG = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return lm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		lm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long R()
	{
		return lz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		lz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return lG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		lG = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cX());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xz());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cZ());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cN());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QJ? P_0, QJ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QJ? P_0, QJ? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QdW) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(lm)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(lz)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lG);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QJ);
	}

	[CompilerGenerated]
	public bool Equals(QJ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdW == P_0.QdW && EqualityComparer<string>.Default.Equals(lm, P_0.lm) && EqualityComparer<long>.Default.Equals(lz, P_0.lz))
			{
				return EqualityComparer<bool>.Default.Equals(lG, P_0.lG);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QJ E()
	{
		return new QJ(this);
	}

	[CompilerGenerated]
	private QJ(QJ P_0)
	{
		lm = P_0.lm;
		lz = P_0.lz;
		lG = P_0.lG;
	}

	[CompilerGenerated]
	public void o(out string P_0, out long P_1, out bool P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

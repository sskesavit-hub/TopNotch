using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public static class EN
{
	public static readonly Guid CG = new Guid(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Iq());

	public static readonly Guid CP = new Guid(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ii());

	public const ushort Mo = 42;

	public const ushort Mv = 1;

	public static bool o(Guid P_0, ushort P_1)
	{
		if (P_1 != 42 || !(P_0 == CG))
		{
			if (P_1 == 1)
			{
				return P_0 == CP;
			}
			return false;
		}
		return true;
	}
}
public sealed class En : IEquatable<En>
{
	[CompilerGenerated]
	private  IReadOnlyList<string> pM;

	[CompilerGenerated]
	private  int pD;

	[CompilerGenerated]
	private  int pF;

	[CompilerGenerated]
	private  int px;

	[CompilerGenerated]
	private  int pp;

	[CompilerGenerated]
	private  int pg;

	public static readonly En pa = new En(Array.Empty<string>(), 0, 0, 0, 0, 0);

	[CompilerGenerated]
	private Type Qdt
	{
		[CompilerGenerated]
		get
		{
			return typeof(En);
		}
	}

	public En(IReadOnlyList<string> P_0, int P_1, int P_2, int P_3, int P_4, int P_5)
	{
		pM = P_0;
		pD = P_1;
		pF = P_2;
		px = P_3;
		pp = P_4;
		pg = P_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> v()
	{
		return pM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<string> P_0)
	{
		pM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return pD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		pD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return pF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		pF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return px;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(int P_0)
	{
		px = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int W()
	{
		return pp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(int P_0)
	{
		pp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int k()
	{
		return pg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(int P_0)
	{
		pg = P_0;
	}

	[SpecialName]
	public bool B()
	{
		if (v().Count == 0 && R() == 0 && Q() == 0 && E() == 0 && W() == 0)
		{
			return k() == 0;
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rs());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rY());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rL());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ry());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rr());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rT());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rq());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ri());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(En? P_0, En? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(En? P_0, En? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(Qdt) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(pM)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pD)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pF)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(px)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pp)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pg);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as En);
	}

	[CompilerGenerated]
	public bool Equals(En? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdt == P_0.Qdt && EqualityComparer<IReadOnlyList<string>>.Default.Equals(pM, P_0.pM) && EqualityComparer<int>.Default.Equals(pD, P_0.pD) && EqualityComparer<int>.Default.Equals(pF, P_0.pF) && EqualityComparer<int>.Default.Equals(px, P_0.px) && EqualityComparer<int>.Default.Equals(pp, P_0.pp))
			{
				return EqualityComparer<int>.Default.Equals(pg, P_0.pg);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public En X()
	{
		return new En(this);
	}

	[CompilerGenerated]
	private En(En P_0)
	{
		pM = P_0.pM;
		pD = P_0.pD;
		pF = P_0.pF;
		px = P_0.px;
		pp = P_0.pp;
		pg = P_0.pg;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<string> P_0, out int P_1, out int P_2, out int P_3, out int P_4, out int P_5)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
	}
}

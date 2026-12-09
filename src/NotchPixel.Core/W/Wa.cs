using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct Wa(Wp P_0, Wp P_1, Wp P_2, Wp P_3, Wp P_4) : IEquatable<Wa>
{
	[CompilerGenerated]
	private  Wp gT = P_0;

	[CompilerGenerated]
	private  Wp gq = P_1;

	[CompilerGenerated]
	private  Wp gi = P_2;

	[CompilerGenerated]
	private  Wp gb = P_3;

	[CompilerGenerated]
	private  Wp gj = P_4;

	public static readonly Wp gn = new Wp(0, 0, 0);

	public static readonly Wp gJ = new Wp(byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private const double gm = 0.18;

	private const double gz = 4.5;

	[SpecialName]
	[CompilerGenerated]
	public Wp o()
	{
		return gT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Wp P_0)
	{
		gT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wp v()
	{
		return gq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Wp P_0)
	{
		gq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wp R()
	{
		return gi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Wp P_0)
	{
		gi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wp Q()
	{
		return gb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Wp P_0)
	{
		gb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wp E()
	{
		return gj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(Wp P_0)
	{
		gj = P_0;
	}

	public static Wa o(Wp P_0, Wp P_1)
	{
		Wp wp = W(P_0);
		Wp wp2 = Wg.o(P_0, (wp == gn) ? gJ : gn, 0.18);
		if (wp2 == P_0)
		{
			wp2 = Wg.o(P_0, wp, 0.18);
		}
		return new Wa(P_0, wp, wp2, W(wp2), v(P_0, P_1));
	}

	public static Wp W(Wp P_0)
	{
		if (!(Wg.o(P_0, gn) >= Wg.o(P_0, gJ)))
		{
			return gJ;
		}
		return gn;
	}

	private static Wp v(Wp P_0, Wp P_1)
	{
		Wp wp = P_0;
		int num = 1;
		while (Wg.o(wp, P_1) < 4.5 && num <= 20)
		{
			wp = Wg.o(P_0, gJ, (double)num * 0.05);
			num++;
		}
		return wp;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iJ());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.im());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iz());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iG());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iP());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wa P_0, Wa P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wa P_0, Wa P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Wp>.Default.GetHashCode(gT) * -1521134295 + EqualityComparer<Wp>.Default.GetHashCode(gq)) * -1521134295 + EqualityComparer<Wp>.Default.GetHashCode(gi)) * -1521134295 + EqualityComparer<Wp>.Default.GetHashCode(gb)) * -1521134295 + EqualityComparer<Wp>.Default.GetHashCode(gj);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Wa)
		{
			return Equals((Wa)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Wa P_0)
	{
		if (EqualityComparer<Wp>.Default.Equals(gT, P_0.gT) && EqualityComparer<Wp>.Default.Equals(gq, P_0.gq) && EqualityComparer<Wp>.Default.Equals(gi, P_0.gi) && EqualityComparer<Wp>.Default.Equals(gb, P_0.gb))
		{
			return EqualityComparer<Wp>.Default.Equals(gj, P_0.gj);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out Wp P_0, out Wp P_1, out Wp P_2, out Wp P_3, out Wp P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}

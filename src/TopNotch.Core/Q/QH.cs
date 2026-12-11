using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public  struct QH(int P_0, int P_1, int P_2, int P_3) : IEquatable<QH>
{
	[CompilerGenerated]
	private  int Nc = P_0;

	[CompilerGenerated]
	private  int Nh = P_1;

	[CompilerGenerated]
	private  int NI = P_2;

	[CompilerGenerated]
	private  int Nu = P_3;

	[SpecialName]
	[CompilerGenerated]
	public int o()
	{
		return Nc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Nc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return Nh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		Nh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return NI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(int P_0)
	{
		NI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return Nu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(int P_0)
	{
		Nu = P_0;
	}

	[SpecialName]
	public int E()
	{
		return o() + R();
	}

	[SpecialName]
	public int W()
	{
		return v() + Q();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OK());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BM());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BD());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bp());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bg());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BF());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bx());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QH P_0, QH P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QH P_0, QH P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<int>.Default.GetHashCode(Nc) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Nh)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(NI)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Nu);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is QH)
		{
			return Equals((QH)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(QH P_0)
	{
		if (EqualityComparer<int>.Default.Equals(Nc, P_0.Nc) && EqualityComparer<int>.Default.Equals(Nh, P_0.Nh) && EqualityComparer<int>.Default.Equals(NI, P_0.NI))
		{
			return EqualityComparer<int>.Default.Equals(Nu, P_0.Nu);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out int P_0, out int P_1, out int P_2, out int P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
public  struct Qh(bool P_0, bool P_1, bool P_2, bool P_3, bool P_4, bool P_5, double P_6) : IEquatable<Qh>
{
	[CompilerGenerated]
	private  bool NS = P_0;

	[CompilerGenerated]
	private  bool NK = P_1;

	[CompilerGenerated]
	private  bool NV = P_2;

	[CompilerGenerated]
	private  bool Ns = P_3;

	[CompilerGenerated]
	private  bool NY = P_4;

	[CompilerGenerated]
	private  bool NL = P_5;

	[CompilerGenerated]
	private  double Ny = P_6;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return NS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		NS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return NK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		NK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return NV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		NV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return Ns;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		Ns = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return NY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(bool P_0)
	{
		NY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return NL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(bool P_0)
	{
		NL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double k()
	{
		return Ny;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		Ny = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OV());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Os());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OY());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OL());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oy());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Or());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.OT());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oq());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qh P_0, Qh P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qh P_0, Qh P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<bool>.Default.GetHashCode(NS) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NK)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NV)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ns)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NY)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NL)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Ny);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Qh)
		{
			return Equals((Qh)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Qh P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(NS, P_0.NS) && EqualityComparer<bool>.Default.Equals(NK, P_0.NK) && EqualityComparer<bool>.Default.Equals(NV, P_0.NV) && EqualityComparer<bool>.Default.Equals(Ns, P_0.Ns) && EqualityComparer<bool>.Default.Equals(NY, P_0.NY) && EqualityComparer<bool>.Default.Equals(NL, P_0.NL))
		{
			return EqualityComparer<double>.Default.Equals(Ny, P_0.Ny);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out bool P_2, out bool P_3, out bool P_4, out bool P_5, out double P_6)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
		P_6 = k();
	}
}

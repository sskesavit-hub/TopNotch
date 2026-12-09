using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public  struct QY(ulong P_0, uint P_1, bool P_2, bool P_3, bool P_4, ulong P_5, ulong P_6) : IEquatable<QY>
{
	[CompilerGenerated]
	private  ulong lv = P_0;

	[CompilerGenerated]
	private  uint lR = P_1;

	[CompilerGenerated]
	private  bool lQ = P_2;

	[CompilerGenerated]
	private  bool lE = P_3;

	[CompilerGenerated]
	private  bool lW = P_4;

	[CompilerGenerated]
	private  ulong lk = P_5;

	[CompilerGenerated]
	private  ulong lB = P_6;

	[SpecialName]
	[CompilerGenerated]
	public ulong o()
	{
		return lv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ulong P_0)
	{
		lv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint v()
	{
		return lR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(uint P_0)
	{
		lR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return lQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		lQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return lE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		lE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return lW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		lW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong W()
	{
		return lk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(ulong P_0)
	{
		lk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong k()
	{
		return lB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(ulong P_0)
	{
		lB = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uo());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uv());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UR());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UQ());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UE());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UW());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uk());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UB());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QY P_0, QY P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QY P_0, QY P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<ulong>.Default.GetHashCode(lv) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(lR)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lE)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(lW)) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(lk)) * -1521134295 + EqualityComparer<ulong>.Default.GetHashCode(lB);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is QY)
		{
			return Equals((QY)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(QY P_0)
	{
		if (EqualityComparer<ulong>.Default.Equals(lv, P_0.lv) && EqualityComparer<uint>.Default.Equals(lR, P_0.lR) && EqualityComparer<bool>.Default.Equals(lQ, P_0.lQ) && EqualityComparer<bool>.Default.Equals(lE, P_0.lE) && EqualityComparer<bool>.Default.Equals(lW, P_0.lW) && EqualityComparer<ulong>.Default.Equals(lk, P_0.lk))
		{
			return EqualityComparer<ulong>.Default.Equals(lB, P_0.lB);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out ulong P_0, out uint P_1, out bool P_2, out bool P_3, out bool P_4, out ulong P_5, out ulong P_6)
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
public static class Qy
{
	public const int ll = 2;

	public const int lC = 15;

	public const int lM = 5;

	public static int o(int P_0)
	{
		return Math.Clamp(P_0, 2, 15);
	}
}

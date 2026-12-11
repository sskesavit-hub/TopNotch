using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public  struct ED(int P_0, long P_1, int P_2, int P_3, string P_4) : IEquatable<ED>
{
	[CompilerGenerated]
	private  int MA = P_0;

	[CompilerGenerated]
	private  long Md = P_1;

	[CompilerGenerated]
	private  int MO = P_2;

	[CompilerGenerated]
	private  int MH = P_3;

	[CompilerGenerated]
	private  string MU = P_4;

	[SpecialName]
	[CompilerGenerated]
	public int o()
	{
		return MA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		MA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long v()
	{
		return Md;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(long P_0)
	{
		Md = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return MO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		MO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return MH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(int P_0)
	{
		MH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return MU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		MU = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Iz());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ij());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IG());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IP());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uo());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uv());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ED P_0, ED P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ED P_0, ED P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<int>.Default.GetHashCode(MA) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Md)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(MO)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(MH)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(MU);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is ED)
		{
			return Equals((ED)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(ED P_0)
	{
		if (EqualityComparer<int>.Default.Equals(MA, P_0.MA) && EqualityComparer<long>.Default.Equals(Md, P_0.Md) && EqualityComparer<int>.Default.Equals(MO, P_0.MO) && EqualityComparer<int>.Default.Equals(MH, P_0.MH))
		{
			return EqualityComparer<string>.Default.Equals(MU, P_0.MU);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out int P_0, out long P_1, out int P_2, out int P_3, out string P_4)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
	}
}
public sealed class Ed : IEquatable<Ed>
{
	[CompilerGenerated]
	private  int De;

	[CompilerGenerated]
	private  string Dt;

	[CompilerGenerated]
	private  byte[] Dw;

	[CompilerGenerated]
	private  string Df;

	[CompilerGenerated]
	private Type QdC
	{
		[CompilerGenerated]
		get
		{
			return typeof(Ed);
		}
	}

	public Ed(int P_0, string P_1, byte[] P_2, string P_3)
	{
		De = P_0;
		Dt = P_1;
		Dw = P_2;
		Df = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return De;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		De = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Dt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		Dt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte[] Q()
	{
		return Dw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte[] P_0)
	{
		Dw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return Df;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Df = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uh());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uI());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hk());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uw());
		P_0.Append(Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uu());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ed? P_0, Ed? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ed? P_0, Ed? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QdC) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(De)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Dt)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Dw)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Df);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Ed);
	}

	[CompilerGenerated]
	public bool Equals(Ed? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdC == P_0.QdC && EqualityComparer<int>.Default.Equals(De, P_0.De) && EqualityComparer<string>.Default.Equals(Dt, P_0.Dt) && EqualityComparer<byte[]>.Default.Equals(Dw, P_0.Dw))
			{
				return EqualityComparer<string>.Default.Equals(Df, P_0.Df);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Ed W()
	{
		return new Ed(this);
	}

	[CompilerGenerated]
	private Ed(Ed P_0)
	{
		De = P_0.De;
		Dt = P_0.Dt;
		Dw = P_0.Dw;
		Df = P_0.Df;
	}

	[CompilerGenerated]
	public void o(out int P_0, out string P_1, out byte[] P_2, out string P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}

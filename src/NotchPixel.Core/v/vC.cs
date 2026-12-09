using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public sealed class vC : IEquatable<vC>
{
	[CompilerGenerated]
	private  string RG;

	[CompilerGenerated]
	private  double RP;

	[CompilerGenerated]
	private  double Qo;

	[CompilerGenerated]
	private Type QAt
	{
		[CompilerGenerated]
		get
		{
			return typeof(vC);
		}
	}

	public vC(string P_0, double P_1, double P_2)
	{
		RG = P_0;
		RP = P_1;
		Qo = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return RG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		RG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return RP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		RP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return Qo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		Qo = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bq());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WG());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bi());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bb());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vC? P_0, vC? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vC? P_0, vC? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAt) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RG)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(RP)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Qo);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vC);
	}

	[CompilerGenerated]
	public bool Equals(vC? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAt == P_0.QAt && EqualityComparer<string>.Default.Equals(RG, P_0.RG) && EqualityComparer<double>.Default.Equals(RP, P_0.RP))
			{
				return EqualityComparer<double>.Default.Equals(Qo, P_0.Qo);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vC E()
	{
		return new vC(this);
	}

	[CompilerGenerated]
	private vC(vC P_0)
	{
		RG = P_0.RG;
		RP = P_0.RP;
		Qo = P_0.Qo;
	}

	[CompilerGenerated]
	public void o(out string P_0, out double P_1, out double P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
public  struct vc(int P_0, int P_1, bool P_2) : IEquatable<vc>
{
	[CompilerGenerated]
	private  int Qy = P_0;

	[CompilerGenerated]
	private  int Qr = P_1;

	[CompilerGenerated]
	private  bool QT = P_2;

	[SpecialName]
	[CompilerGenerated]
	public int o()
	{
		return Qy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Qy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return Qr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		Qr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return QT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		QT = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xB());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xX());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xZ());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xN());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vc P_0, vc P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vc P_0, vc P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<int>.Default.GetHashCode(Qy) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Qr)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(QT);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vc)
		{
			return Equals((vc)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vc P_0)
	{
		if (EqualityComparer<int>.Default.Equals(Qy, P_0.Qy) && EqualityComparer<int>.Default.Equals(Qr, P_0.Qr))
		{
			return EqualityComparer<bool>.Default.Equals(QT, P_0.QT);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out int P_0, out int P_1, out bool P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}

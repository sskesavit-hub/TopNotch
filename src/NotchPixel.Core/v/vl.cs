using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vl
{
	private const double RJ = 15.0;

	private const double Rm = 125.0;

	private const byte Rz = 128;

	public static double? o(IEnumerable<double> P_0)
	{
		double? num = null;
		foreach (double item in P_0)
		{
			double num2 = item / 10.0 - 273.15;
			if (!(num2 < 15.0) && !(num2 > 125.0) && !(Math.Abs(num2 - 27.85) < 0.2) && (!num.HasValue || num2 > num))
			{
				num = num2;
			}
		}
		return num;
	}

	public static bool o(byte P_0)
	{
		return P_0 != 128;
	}

	public static double? o(ulong P_0)
	{
		double num = (double)P_0 / 10.0;
		if (!(num < 15.0) && !(num > 125.0))
		{
			return num;
		}
		return null;
	}

	public static string o(double P_0, bool P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(Math.Round(P_1 ? (P_0 * 9.0 / 5.0 + 32.0) : P_0), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BT());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static int o(double P_0)
	{
		if (!(P_0 >= 90.0))
		{
			return (P_0 >= 80.0) ? 1 : 0;
		}
		return 2;
	}
}
public sealed class vL : IEquatable<vL>
{
	[CompilerGenerated]
	private  nint QG;

	[CompilerGenerated]
	private  string QP;

	[CompilerGenerated]
	private  string Eo;

	[CompilerGenerated]
	private  bool Ev;

	[CompilerGenerated]
	private  bool ER;

	[CompilerGenerated]
	private  bool EQ;

	[CompilerGenerated]
	private  vJ EE;

	[CompilerGenerated]
	private Type QAh
	{
		[CompilerGenerated]
		get
		{
			return typeof(vL);
		}
	}

	public vL(nint P_0, string P_1, string P_2, bool P_3, bool P_4, bool P_5, vJ P_6 = default(vJ))
	{
		QG = P_0;
		QP = P_1;
		Eo = P_2;
		Ev = P_3;
		ER = P_4;
		EQ = P_5;
		EE = P_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint v()
	{
		return QG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(nint P_0)
	{
		QG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return QP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		QP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return Eo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Eo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return Ev;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Ev = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return ER;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		ER = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return EQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		EQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public vJ B()
	{
		return EE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(vJ P_0)
	{
		EE = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xg());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xa());
		P_0.Append(((object)v()/*cast due to constrained. prefix*/).ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xe());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xt());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xw());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xf());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xA());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xd());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vL? P_0, vL? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vL? P_0, vL? P_1)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(QAh) * -1521134295 + EqualityComparer<nint>.Default.GetHashCode(QG)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QP)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Eo)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ev)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ER)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(EQ)) * -1521134295 + EqualityComparer<vJ>.Default.GetHashCode(EE);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vL);
	}

	[CompilerGenerated]
	public bool Equals(vL? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAh == P_0.QAh && EqualityComparer<nint>.Default.Equals(QG, P_0.QG) && EqualityComparer<string>.Default.Equals(QP, P_0.QP) && EqualityComparer<string>.Default.Equals(Eo, P_0.Eo) && EqualityComparer<bool>.Default.Equals(Ev, P_0.Ev) && EqualityComparer<bool>.Default.Equals(ER, P_0.ER) && EqualityComparer<bool>.Default.Equals(EQ, P_0.EQ))
			{
				return EqualityComparer<vJ>.Default.Equals(EE, P_0.EE);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vL X()
	{
		return new vL(this);
	}

	[CompilerGenerated]
	private vL(vL P_0)
	{
		QG = P_0.QG;
		QP = P_0.QP;
		Eo = P_0.Eo;
		Ev = P_0.Ev;
		ER = P_0.ER;
		EQ = P_0.EQ;
		EE = P_0.EE;
	}

	[CompilerGenerated]
	public void o(out nint P_0, out string P_1, out string P_2, out bool P_3, out bool P_4, out bool P_5, out vJ P_6)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
	}
}

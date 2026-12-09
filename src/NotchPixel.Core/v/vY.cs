using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vY
{
	public const double Qm = 0.25;

	public const double Qz = 1.0 / 3.0;

	public static bool o(int P_0, int P_1, int P_2, int P_3)
	{
		if ((double)P_1 <= (double)P_3 * 0.25)
		{
			return (double)P_0 >= (double)P_2 * (1.0 / 3.0);
		}
		return false;
	}
}
public sealed class vy : IEquatable<vy>
{
	[CompilerGenerated]
	private  string EW;

	[CompilerGenerated]
	private  string Ek;

	[CompilerGenerated]
	private  string EB;

	[CompilerGenerated]
	private Type QAI
	{
		[CompilerGenerated]
		get
		{
			return typeof(vy);
		}
	}

	public vy(string P_0, string P_1, string P_2)
	{
		EW = P_0;
		Ek = P_1;
		EB = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return EW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		EW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Ek;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Ek = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return EB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		EB = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xO());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xH());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xU());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BH());
		P_0.Append((object?)Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vy? P_0, vy? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vy? P_0, vy? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAI) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EW)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Ek)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EB);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vy);
	}

	[CompilerGenerated]
	public bool Equals(vy? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAI == P_0.QAI && EqualityComparer<string>.Default.Equals(EW, P_0.EW) && EqualityComparer<string>.Default.Equals(Ek, P_0.Ek))
			{
				return EqualityComparer<string>.Default.Equals(EB, P_0.EB);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vy E()
	{
		return new vy(this);
	}

	[CompilerGenerated]
	private vy(vy P_0)
	{
		EW = P_0.EW;
		Ek = P_0.Ek;
		EB = P_0.EB;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace E;

public static class Ea
{
	public const int Mn = 1024;

	public const int MJ = 65535;

	public static string o(string? value, string P_1)
	{
		return value ?? P_1;
	}

	public static IReadOnlyList<o> o<o>(IReadOnlyList<o?>? list, IReadOnlyList<o> P_1, Func<o, bool>? keep = null) where o : class
	{
		if (list == null)
		{
			return P_1;
		}
		bool flag = true;
		foreach (o item in list)
		{
			if (item == null || (keep != null && !keep(item)))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return list;
		}
		List<o> list2 = new List<o>(list.Count);
		foreach (o item2 in list)
		{
			if (item2 != null && (keep == null || keep(item2)))
			{
				list2.Add(item2);
			}
		}
		return list2.ToArray();
	}

	public static int o(int P_0, int P_1)
	{
		if (P_0 < 1024 || P_0 > 65535)
		{
			return P_1;
		}
		return P_0;
	}

	public static IReadOnlyList<string> o(string P_0, Func<string, bool> P_1)
	{
		if (P_1(P_0) || !P_1(P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uC()))
		{
			return Array.Empty<string>();
		}
		if (!P_1(P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uM()))
		{
			return new _003C_003Ez__ReadOnlySingleElementList<string>(P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uC());
		}
		return new _003C_003Ez__ReadOnlyArray<string>(new string[2]
		{
			P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uC(),
			P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uM()
		});
	}

	public static bool o(DateTime P_0, DateTime P_1)
	{
		return P_1 > P_0;
	}

	public static string o(string P_0, DateTime P_1)
	{
		return P_0 + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uD() + P_1.ToString(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uF(), CultureInfo.InvariantCulture);
	}
}
public sealed class EA : IEquatable<EA>
{
	[CompilerGenerated]
	private  string DC;

	[CompilerGenerated]
	private  string DM;

	[CompilerGenerated]
	private  string DD;

	[CompilerGenerated]
	private  string DF;

	[CompilerGenerated]
	private  string Dx;

	[CompilerGenerated]
	private  byte[] Dp;

	[CompilerGenerated]
	private  string Dg;

	[CompilerGenerated]
	private  string Da;

	[CompilerGenerated]
	private Type Qdl
	{
		[CompilerGenerated]
		get
		{
			return typeof(EA);
		}
	}

	public EA(string P_0, string P_1, string P_2, string P_3, string P_4, byte[] P_5, string P_6, string P_7)
	{
		DC = P_0;
		DM = P_1;
		DD = P_2;
		DF = P_3;
		Dx = P_4;
		Dp = P_5;
		Dg = P_6;
		Da = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return DC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		DC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return DM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		DM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return DD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		DD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return DF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		DF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return Dx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		Dx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte[] k()
	{
		return Dp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte[] P_0)
	{
		Dp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string B()
	{
		return Dg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(string P_0)
	{
		Dg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string X()
	{
		return Da;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(string P_0)
	{
		Da = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ud());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hv());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HR());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uO());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hk());
		P_0.Append((object?)E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uH());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Uw());
		P_0.Append(k());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uU());
		P_0.Append((object?)B());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.uc());
		P_0.Append((object?)X());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EA? P_0, EA? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EA? P_0, EA? P_1)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(Qdl) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DC)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DM)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DD)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Dx)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(Dp)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Dg)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Da);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EA);
	}

	[CompilerGenerated]
	public bool Equals(EA? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdl == P_0.Qdl && EqualityComparer<string>.Default.Equals(DC, P_0.DC) && EqualityComparer<string>.Default.Equals(DM, P_0.DM) && EqualityComparer<string>.Default.Equals(DD, P_0.DD) && EqualityComparer<string>.Default.Equals(DF, P_0.DF) && EqualityComparer<string>.Default.Equals(Dx, P_0.Dx) && EqualityComparer<byte[]>.Default.Equals(Dp, P_0.Dp) && EqualityComparer<string>.Default.Equals(Dg, P_0.Dg))
			{
				return EqualityComparer<string>.Default.Equals(Da, P_0.Da);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EA Z()
	{
		return new EA(this);
	}

	[CompilerGenerated]
	private EA(EA P_0)
	{
		DC = P_0.DC;
		DM = P_0.DM;
		DD = P_0.DD;
		DF = P_0.DF;
		Dx = P_0.Dx;
		Dp = P_0.Dp;
		Dg = P_0.Dg;
		Da = P_0.Da;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out string P_3, out string P_4, out byte[] P_5, out string P_6, out string P_7)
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

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace o;

public  struct I(bool P_0, double P_1, string P_2) : IEquatable<I>
{
	[CompilerGenerated]
	private  bool J = P_0;

	[CompilerGenerated]
	private  double m = P_1;

	[CompilerGenerated]
	private  string z = P_2;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return J;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		J = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return m;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		m = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return z;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		z = P_0;
	}

	public static I v(string P_0)
	{
		return new I(false, double.NaN, P_0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vW());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vk());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vB());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(I P_0, I P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(I P_0, I P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(J) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(m)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(z);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is I)
		{
			return Equals((I)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(I P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(J, P_0.J) && EqualityComparer<double>.Default.Equals(m, P_0.m))
		{
			return EqualityComparer<string>.Default.Equals(z, P_0.z);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out double P_1, out string P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}
public static class i
{
	public const string vh = "read";

	public const string vI = "toggle";

	public const string vu = "quit";

	public static string o(bool P_0, bool P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ww());
		defaultInterpolatedStringHandler.AppendFormatted(P_0 ? 1 : 0);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw());
		defaultInterpolatedStringHandler.AppendFormatted(P_1 ? 1 : 0);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static (bool Available, bool On)? o(string? line)
	{
		string[] array = line?.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		if (array != null && array.Length == 3 && array[0] == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wf())
		{
			string text = array[1];
			string text2 = array[2];
			bool flag = ((text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA() || text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wd()) ? true : false);
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3 = ((text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA() || text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wd()) ? true : false);
				flag2 = flag3;
			}
			if (!flag2)
			{
				return null;
			}
			return (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wd(), text2 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wd());
		}
		return null;
	}
}

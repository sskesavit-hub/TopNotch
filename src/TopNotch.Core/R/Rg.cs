using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace R;

public static class Rg
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tj = new o();

		internal string o__dup80(int P_0)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aw() + P_0;
		}
	}

	public const int kW = 6;

	private const string kk = "launch-slot-";

	public static readonly IReadOnlyList<string> kB = (from P_0 in Enumerable.Range(1, 6)
		select AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aw() + P_0).ToArray();

	public static bool o__dup79(string P_0, out int P_1)
	{
		P_1 = -1;
		if (P_0 == null || !P_0.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aw(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!int.TryParse(P_0.AsSpan(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aw().Length), NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		if (result < 1 || result > 6)
		{
			return false;
		}
		P_1 = result - 1;
		return true;
	}
}
public  struct RG(string P_0, bool P_1) : IEquatable<RG>
{
	[CompilerGenerated]
	private  string XL = P_0;

	[CompilerGenerated]
	private  bool Xy = P_1;

	[SpecialName]
	[CompilerGenerated]
	public string o()
	{
		return XL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		XL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Xy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Xy = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wD());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)o());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wF());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RG P_0, RG P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RG P_0, RG P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(XL) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Xy);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RG)
		{
			return Equals((RG)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RG P_0)
	{
		if (EqualityComparer<string>.Default.Equals(XL, P_0.XL))
		{
			return EqualityComparer<bool>.Default.Equals(Xy, P_0.Xy);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out string P_0, out bool P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

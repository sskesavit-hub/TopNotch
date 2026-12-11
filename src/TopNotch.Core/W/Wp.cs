using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct Wp(byte P_0, byte P_1, byte P_2) : IEquatable<Wp>
{
	[CompilerGenerated]
	private  byte gL = P_0;

	[CompilerGenerated]
	private  byte gy = P_1;

	[CompilerGenerated]
	private  byte gr = P_2;

	[SpecialName]
	[CompilerGenerated]
	public byte o()
	{
		return gL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte P_0)
	{
		gL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte v()
	{
		return gy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(byte P_0)
	{
		gy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte R()
	{
		return gr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(byte P_0)
	{
		gr = P_0;
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Rr());
		defaultInterpolatedStringHandler.AppendFormatted(o(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		defaultInterpolatedStringHandler.AppendFormatted(v(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		defaultInterpolatedStringHandler.AppendFormatted(R(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RT());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BW());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bk());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BB());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wp P_0, Wp P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wp P_0, Wp P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<byte>.Default.GetHashCode(gL) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(gy)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(gr);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Wp)
		{
			return Equals((Wp)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Wp P_0)
	{
		if (EqualityComparer<byte>.Default.Equals(gL, P_0.gL) && EqualityComparer<byte>.Default.Equals(gy, P_0.gy))
		{
			return EqualityComparer<byte>.Default.Equals(gr, P_0.gr);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out byte P_0, out byte P_1, out byte P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}

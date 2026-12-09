using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public  struct WM(bool P_0, bool P_1, bool P_2) : IEquatable<WM>
{
	[CompilerGenerated]
	private  bool gI = P_0;

	[CompilerGenerated]
	private  bool gu = P_1;

	[CompilerGenerated]
	private  bool gS = P_2;

	public static readonly WM gK = new WM(false, false, false);

	public string Qdd
	{
		get
		{
			WM wM = this;
			if (!wM.R())
			{
				if (wM.v())
				{
					if (wM.o())
					{
						return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iy();
					}
					return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ir();
				}
				if (wM.o())
				{
					return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iT();
				}
				return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
			}
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iL();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return gI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		gI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return gu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		gu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return gS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		gS = P_0;
	}

	[SpecialName]
	public bool Q()
	{
		if (!o() && !v())
		{
			return R();
		}
		return true;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iq());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ii());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ib());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IT());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xp());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sZ());
		P_0.Append((object?)Qdd);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WM P_0, WM P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WM P_0, WM P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(gI) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(gu)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(gS);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WM)
		{
			return Equals((WM)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WM P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(gI, P_0.gI) && EqualityComparer<bool>.Default.Equals(gu, P_0.gu))
		{
			return EqualityComparer<bool>.Default.Equals(gS, P_0.gS);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out bool P_2)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
	}
}

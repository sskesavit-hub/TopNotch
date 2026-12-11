using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Store;

namespace R;

public readonly struct Ro : IEquatable<Ro>
{
	public static readonly Ro EJ = new Ro(LicenseKind.Full, null);

	public static readonly Ro Em = new Ro(LicenseKind.TrialEnded, null);

	public static readonly Ro Ez = new Ro(LicenseKind.NotFromStore, null);

	[CompilerGenerated]
	private readonly LicenseKind EG;

	[CompilerGenerated]
	private readonly int? EP;

	private Ro(LicenseKind P_0, int? P_1)
	{
		EG = P_0;
		EP = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public LicenseKind o()
	{
		return EG;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? v()
	{
		return EP;
	}

	[SpecialName]
	public bool R()
	{
		return o() == LicenseKind.Full;
	}

	[SpecialName]
	public bool Q()
	{
		return o() == LicenseKind.Trial;
	}

	[SpecialName]
	public bool E()
	{
		return o() == LicenseKind.TrialEnded;
	}

	[SpecialName]
	public bool W()
	{
		return o() == LicenseKind.NotFromStore;
	}

	[SpecialName]
	public bool k()
	{
		LicenseKind licenseKind = o();
		if ((uint)(licenseKind - 2) <= 1u)
		{
			return true;
		}
		return false;
	}

	public static Ro o(int? P_0)
	{
		int? num;
		if (P_0.HasValue)
		{
			int valueOrDefault = P_0.GetValueOrDefault();
			num = Math.Max(1, valueOrDefault);
		}
		else
		{
			num = null;
		}
		return new Ro(LicenseKind.Trial, num);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pB());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pX());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pZ());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pQ());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pN());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pl());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pC());
		P_0.Append(k().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ro P_0, Ro P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ro P_0, Ro P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<LicenseKind>.Default.GetHashCode(EG) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(EP);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Ro)
		{
			return Equals((Ro)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Ro P_0)
	{
		if (EqualityComparer<LicenseKind>.Default.Equals(EG, P_0.EG))
		{
			return EqualityComparer<int?>.Default.Equals(EP, P_0.EP);
		}
		return false;
	}
}
public static class RO
{
	private const long kL = 8589934592L;

	public static bool o(int P_0, long P_1)
	{
		if (P_0 > 4)
		{
			if (P_1 > 0)
			{
				return P_1 <= 9126805504L;
			}
			return false;
		}
		return true;
	}
}

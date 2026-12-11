using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Deck;
using NotchPixel.Core.Input;

namespace E;

public  struct Ek(LockKey P_0, bool P_1) : IEquatable<Ek>
{
	[CompilerGenerated]
	private  LockKey CT = P_0;

	[CompilerGenerated]
	private  bool Cq = P_1;

	[SpecialName]
	[CompilerGenerated]
	public LockKey o()
	{
		return CT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(LockKey P_0)
	{
		CT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Cq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Cq = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Is());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IY());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.IL());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ek P_0, Ek P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ek P_0, Ek P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<LockKey>.Default.GetHashCode(CT) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Cq);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Ek)
		{
			return Equals((Ek)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Ek P_0)
	{
		if (EqualityComparer<LockKey>.Default.Equals(CT, P_0.CT))
		{
			return EqualityComparer<bool>.Default.Equals(Cq, P_0.Cq);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out LockKey P_0, out bool P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public  struct EK(DeckPollState P_0, string? P_1 = null) : IEquatable<EK>
{
	[CompilerGenerated]
	private  DeckPollState FT = P_0;

	[CompilerGenerated]
	private  string? Fq = P_1;

	[SpecialName]
	[CompilerGenerated]
	public DeckPollState o()
	{
		return FT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DeckPollState P_0)
	{
		FT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? v()
	{
		return Fq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string? P_0)
	{
		Fq = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sY());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sL());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sy());
		P_0.Append((object?)v());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EK P_0, EK P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EK P_0, EK P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<DeckPollState>.Default.GetHashCode(FT) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Fq);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is EK)
		{
			return Equals((EK)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(EK P_0)
	{
		if (EqualityComparer<DeckPollState>.Default.Equals(FT, P_0.FT))
		{
			return EqualityComparer<string>.Default.Equals(Fq, P_0.Fq);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out DeckPollState P_0, out string? P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

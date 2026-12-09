using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace W;

public sealed class Wc : IEquatable<Wc>
{
	[CompilerGenerated]
	private  string sU;

	[CompilerGenerated]
	private  string sc;

	[CompilerGenerated]
	private  string sh;

	[CompilerGenerated]
	private Type Qdr
	{
		[CompilerGenerated]
		get
		{
			return typeof(Wc);
		}
	}

	public Wc(string P_0, string P_1, string P_2 = "")
	{
		sU = P_0;
		sc = P_1;
		sh = P_2;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return sU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		sU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return sc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		sc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return sh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		sh = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NT());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nq());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nb());
		P_0.Append((object?)Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wc? P_0, Wc? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wc? P_0, Wc? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(Qdr) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sU)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sh);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Wc);
	}

	[CompilerGenerated]
	public bool Equals(Wc? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdr == P_0.Qdr && EqualityComparer<string>.Default.Equals(sU, P_0.sU) && EqualityComparer<string>.Default.Equals(sc, P_0.sc))
			{
				return EqualityComparer<string>.Default.Equals(sh, P_0.sh);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Wc E()
	{
		return new Wc(this);
	}

	[CompilerGenerated]
	private Wc(Wc P_0)
	{
		sU = P_0.sU;
		sc = P_0.sc;
		sh = P_0.sh;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

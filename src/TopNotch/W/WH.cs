using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace W;

public sealed class WH : IEquatable<WH>
{
	[CompilerGenerated]
	private  string sf;

	[CompilerGenerated]
	private  string sA;

	[CompilerGenerated]
	private Type QdL
	{
		[CompilerGenerated]
		get
		{
			return typeof(WH);
		}
	}

	public WH(string P_0, string P_1)
	{
		sf = P_0;
		sA = P_1;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return sf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		sf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return sA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		sA = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NK());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NV());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ns());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WH? P_0, WH? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WH? P_0, WH? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QdL) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sf)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sA);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WH);
	}

	[CompilerGenerated]
	public bool Equals(WH? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdL == P_0.QdL && EqualityComparer<string>.Default.Equals(sf, P_0.sf))
			{
				return EqualityComparer<string>.Default.Equals(sA, P_0.sA);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WH Q()
	{
		return new WH(this);
	}

	[CompilerGenerated]
	private WH(WH P_0)
	{
		sf = P_0.sf;
		sA = P_0.sA;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
public sealed class Wh : IEquatable<Wh>
{
	[CompilerGenerated]
	private int sI;

	[CompilerGenerated]
	private DateOnly? su;

	[CompilerGenerated]
	private int sS;

	[CompilerGenerated]
	private int sK;

	[CompilerGenerated]
	private string sV;

	[CompilerGenerated]
	private DateTimeOffset? ss;

	[CompilerGenerated]
	private bool sY;

	[CompilerGenerated]
	private Type QdT
	{
		[CompilerGenerated]
		get
		{
			return typeof(Wh);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return sI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		sI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateOnly? R()
	{
		return su;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateOnly? P_0)
	{
		su = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return sS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		sS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return sK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(int P_0)
	{
		sK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return sV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		sV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset? k()
	{
		return ss;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset? P_0)
	{
		ss = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return sY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		sY = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nj());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nn());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NJ());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nm());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nz());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NG());
		P_0.Append((object?)W());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NP());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lo());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wh? P_0, Wh? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wh? P_0, Wh? P_1)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(QdT) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(sI)) * -1521134295 + EqualityComparer<DateOnly?>.Default.GetHashCode(su)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(sS)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(sK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(sV)) * -1521134295 + EqualityComparer<DateTimeOffset?>.Default.GetHashCode(ss)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sY);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Wh);
	}

	[CompilerGenerated]
	public bool Equals(Wh? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdT == P_0.QdT && EqualityComparer<int>.Default.Equals(sI, P_0.sI) && EqualityComparer<DateOnly?>.Default.Equals(su, P_0.su) && EqualityComparer<int>.Default.Equals(sS, P_0.sS) && EqualityComparer<int>.Default.Equals(sK, P_0.sK) && EqualityComparer<string>.Default.Equals(sV, P_0.sV) && EqualityComparer<DateTimeOffset?>.Default.Equals(ss, P_0.ss))
			{
				return EqualityComparer<bool>.Default.Equals(sY, P_0.sY);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Wh X()
	{
		return new Wh(this);
	}

	[CompilerGenerated]
	private Wh(Wh P_0)
	{
		sI = P_0.sI;
		su = P_0.su;
		sS = P_0.sS;
		sK = P_0.sK;
		sV = P_0.sV;
		ss = P_0.ss;
		sY = P_0.sY;
	}

	public Wh()
	{
		sV = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		
	}
}

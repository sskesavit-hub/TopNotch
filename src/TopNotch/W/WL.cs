using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace W;

public sealed class WL : IEquatable<WL>
{
	[CompilerGenerated]
	private  string jK;

	[CompilerGenerated]
	private  string jV;

	[CompilerGenerated]
	private Type QOY
	{
		[CompilerGenerated]
		get
		{
			return typeof(WL);
		}
	}

	public WL(string P_0, string P_1)
	{
		jK = P_0;
		jV = P_1;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return jK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		jK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return jV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		jV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.am());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.az());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WL? P_0, WL? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WL? P_0, WL? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QOY) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(jK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(jV);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WL);
	}

	[CompilerGenerated]
	public bool Equals(WL? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOY == P_0.QOY && EqualityComparer<string>.Default.Equals(jK, P_0.jK))
			{
				return EqualityComparer<string>.Default.Equals(jV, P_0.jV);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WL Q()
	{
		return new WL(this);
	}

	[CompilerGenerated]
	private WL(WL P_0)
	{
		jK = P_0.jK;
		jV = P_0.jV;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}

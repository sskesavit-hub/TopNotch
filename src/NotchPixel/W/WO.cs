using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel;

namespace W;

public sealed class WO : IEquatable<WO>
{
	[CompilerGenerated]
	private  string st;

	[CompilerGenerated]
	private  AppBehaviour sw;

	[CompilerGenerated]
	private Type QdY
	{
		[CompilerGenerated]
		get
		{
			return typeof(WO);
		}
	}

	public WO(string P_0, AppBehaviour P_1)
	{
		st = P_0;
		sw = P_1;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return st;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		st = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public AppBehaviour R()
	{
		return sw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(AppBehaviour P_0)
	{
		sw = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nh());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nu());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NS());
		P_0.Append(R().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WO? P_0, WO? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WO? P_0, WO? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QdY) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(st)) * -1521134295 + EqualityComparer<AppBehaviour>.Default.GetHashCode(sw);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WO);
	}

	[CompilerGenerated]
	public bool Equals(WO? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdY == P_0.QdY && EqualityComparer<string>.Default.Equals(st, P_0.st))
			{
				return EqualityComparer<AppBehaviour>.Default.Equals(sw, P_0.sw);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WO Q()
	{
		return new WO(this);
	}

	[CompilerGenerated]
	private WO(WO P_0)
	{
		st = P_0.st;
		sw = P_0.sw;
	}

	[CompilerGenerated]
	public void o(out string P_0, out AppBehaviour P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}

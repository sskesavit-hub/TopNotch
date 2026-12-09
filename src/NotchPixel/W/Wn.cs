using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;

namespace W;

public sealed class Wn : IEquatable<Wn>
{
	[CompilerGenerated]
	private  bool Jb;

	[CompilerGenerated]
	private  bool Jj;

	[CompilerGenerated]
	private  SKImage? Jn;

	[CompilerGenerated]
	private  string? JJ;

	public static readonly Wn Jm = new Wn(false, false, null, null);

	[CompilerGenerated]
	private Type QOi
	{
		[CompilerGenerated]
		get
		{
			return typeof(Wn);
		}
	}

	public Wn(bool P_0, bool P_1, SKImage? P_2, string? P_3)
	{
		Jb = P_0;
		Jj = P_1;
		Jn = P_2;
		JJ = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return Jb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Jb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return Jj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		Jj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKImage? Q()
	{
		return Jn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKImage? P_0)
	{
		Jn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? E()
	{
		return JJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string? P_0)
	{
		JJ = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eJ());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.em());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ez());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eG());
		P_0.Append(Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eP());
		P_0.Append((object?)E());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wn? P_0, Wn? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wn? P_0, Wn? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QOi) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Jb)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Jj)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(Jn)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(JJ);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Wn);
	}

	[CompilerGenerated]
	public bool Equals(Wn? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOi == P_0.QOi && EqualityComparer<bool>.Default.Equals(Jb, P_0.Jb) && EqualityComparer<bool>.Default.Equals(Jj, P_0.Jj) && EqualityComparer<SKImage>.Default.Equals(Jn, P_0.Jn))
			{
				return EqualityComparer<string>.Default.Equals(JJ, P_0.JJ);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Wn W()
	{
		return new Wn(this);
	}

	[CompilerGenerated]
	private Wn(Wn original)
	{
		Jb = original.Jb;
		Jj = original.Jj;
		Jn = original.Jn;
		JJ = original.JJ;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out bool P_1, out SKImage? P_2, out string? P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}

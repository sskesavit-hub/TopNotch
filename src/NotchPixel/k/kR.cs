using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;

namespace k;

public  struct kR(float P_0, bool P_1) : IEquatable<kR>
{
	[CompilerGenerated]
	private  float mA = P_0;

	[CompilerGenerated]
	private  bool md = P_1;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return mA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		mA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return md;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		md = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wv());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wR());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ei());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kR P_0, kR P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kR P_0, kR P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(mA) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(md);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kR)
		{
			return Equals((kR)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kR P_0)
	{
		if (EqualityComparer<float>.Default.Equals(mA, P_0.mA))
		{
			return EqualityComparer<bool>.Default.Equals(md, P_0.md);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out bool P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
public sealed class kr : IEquatable<kr>
{
	[CompilerGenerated]
	private  string vRz;

	[CompilerGenerated]
	private  string vRG;

	[CompilerGenerated]
	private readonly SKImage? vRP;

	public static readonly kr vQo = new kr(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null);

	[CompilerGenerated]
	private Type QHX
	{
		[CompilerGenerated]
		get
		{
			return typeof(kr);
		}
	}

	public SKImage? QHZ
	{
		[CompilerGenerated]
		get
		{
			return vRP;
		}
		[CompilerGenerated]
		init
		{
			vRP = value;
		}
	}

	public kr(string P_0, string P_1, SKImage? Icon)
	{
		vRz = P_0;
		vRG = P_1;
		vRP = Icon;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vRz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vRz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vRG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vRG = P_0;
	}

	[SpecialName]
	public bool E()
	{
		return v().Length == 0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hn());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.es());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
		P_0.Append(QHZ);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HJ());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kr? P_0, kr? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kr? P_0, kr? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QHX) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vRz)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vRG)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(vRP);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as kr);
	}

	[CompilerGenerated]
	public bool Equals(kr? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHX == P_0.QHX && EqualityComparer<string>.Default.Equals(vRz, P_0.vRz) && EqualityComparer<string>.Default.Equals(vRG, P_0.vRG))
			{
				return EqualityComparer<SKImage>.Default.Equals(vRP, P_0.vRP);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public kr W()
	{
		return new kr(this);
	}

	[CompilerGenerated]
	private kr(kr P_0)
	{
		vRz = P_0.vRz;
		vRG = P_0.vRG;
		vRP = P_0.vRP;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out SKImage? Icon)
	{
		P_0 = v();
		P_1 = R();
		Icon = QHZ;
	}
}

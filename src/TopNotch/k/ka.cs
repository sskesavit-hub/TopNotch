using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using Z;
using v;

namespace k;

internal sealed class ka : IEquatable<ka>
{
	[CompilerGenerated]
	private  SKFont PC;

	[CompilerGenerated]
	private  ushort[] PM;

	[CompilerGenerated]
	private  SKPoint[] PD;

	[CompilerGenerated]
	private  float PF;

	[CompilerGenerated]
	private Type QOm
	{
		[CompilerGenerated]
		get
		{
			return typeof(ka);
		}
	}

	public ka(SKFont P_0, ushort[] P_1, SKPoint[] P_2, float P_3)
	{
		PC = P_0;
		PM = P_1;
		PD = P_2;
		PF = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public SKFont v()
	{
		return PC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKFont P_0)
	{
		PC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort[] R()
	{
		return PM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ushort[] P_0)
	{
		PM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKPoint[] Q()
	{
		return PD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKPoint[] P_0)
	{
		PD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float E()
	{
		return PF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		PF = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fu());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fS());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fK());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fV());
		P_0.Append(Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ka? P_0, ka? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ka? P_0, ka? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QOm) * -1521134295 + EqualityComparer<SKFont>.Default.GetHashCode(PC)) * -1521134295 + EqualityComparer<ushort[]>.Default.GetHashCode(PM)) * -1521134295 + EqualityComparer<SKPoint[]>.Default.GetHashCode(PD)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(PF);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as ka);
	}

	[CompilerGenerated]
	public bool Equals(ka? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOm == P_0.QOm && EqualityComparer<SKFont>.Default.Equals(PC, P_0.PC) && EqualityComparer<ushort[]>.Default.Equals(PM, P_0.PM) && EqualityComparer<SKPoint[]>.Default.Equals(PD, P_0.PD))
			{
				return EqualityComparer<float>.Default.Equals(PF, P_0.PF);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public ka W()
	{
		return new ka(this);
	}

	[CompilerGenerated]
	private ka(ka P_0)
	{
		PC = P_0.PC;
		PM = P_0.PM;
		PD = P_0.PD;
		PF = P_0.PF;
	}

	[CompilerGenerated]
	public void o(out SKFont P_0, out ushort[] P_1, out SKPoint[] P_2, out float P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
internal static class kA
{
	private const uint voa = uint.MaxValue;

	[DllImport("user32.dll", EntryPoint = "GetDC")]
	private static extern nint o(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
	private static extern int o(nint P_0, nint P_1);

	[DllImport("gdi32.dll", EntryPoint = "GetPixel")]
	private static extern uint o(nint P_0, int P_1, int P_2);

	public static vv? o()
	{
		if (!ZV.o__dup100907(out ZU zU))
		{
			return null;
		}
		nint num = o(0);
		if (num == 0)
		{
			return null;
		}
		try
		{
			uint num2 = o(num, zU.vrf, zU.vrA);
			return (num2 == uint.MaxValue) ? ((vv?)null) : new vv?(vv.o(num2));
		}
		finally
		{
			o(0, num);
		}
	}
}

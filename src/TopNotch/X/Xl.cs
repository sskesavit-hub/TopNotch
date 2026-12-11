using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;

namespace X;

public  struct Xl(bool P_0, float P_1, bool P_2, double P_3) : IEquatable<Xl>
{
	[CompilerGenerated]
	private  bool vOu = P_0;

	[CompilerGenerated]
	private  float vOS = P_1;

	[CompilerGenerated]
	private  bool vOK = P_2;

	[CompilerGenerated]
	private  double vOV = P_3;

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vOu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vOu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return vOS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		vOS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vOK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vOK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return vOV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vOV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GT());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wF());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gq());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ei());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gi());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xl P_0, Xl P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xl P_0, Xl P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<bool>.Default.GetHashCode(vOu) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vOS)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vOK)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vOV);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xl)
		{
			return Equals((Xl)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xl P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(vOu, P_0.vOu) && EqualityComparer<float>.Default.Equals(vOS, P_0.vOS) && EqualityComparer<bool>.Default.Equals(vOK, P_0.vOK))
		{
			return EqualityComparer<double>.Default.Equals(vOV, P_0.vOV);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out float P_1, out bool P_2, out double P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}
internal static class XL
{
	private static volatile int vuX = -1;

	private const uint vuZ = 74u;

	private const uint vuN = 8202u;

	private const uint vul = 8210u;

	private const uint vuC = 2u;

	private const uint vuM = 0u;

	private const uint vuD = 1u;

	[SpecialName]
	public static SKPixelGeometry o()
	{
		int num = vuX;
		if (num < 0)
		{
			num = (vuX = (int)R());
		}
		return (SKPixelGeometry)num;
	}

	public static void v()
	{
		vuX = -1;
	}

	private static SKPixelGeometry R()
	{
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 1u;
		if (!o(74u, 0u, ref num, 0u) || num == 0)
		{
			return SKPixelGeometry.Unknown;
		}
		if (!o(8202u, 0u, ref num2, 0u) || num2 != 2)
		{
			return SKPixelGeometry.Unknown;
		}
		o(8210u, 0u, ref num3, 0u);
		if (num3 != 0)
		{
			return SKPixelGeometry.RgbHorizontal;
		}
		return SKPixelGeometry.BgrHorizontal;
	}

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
	private static extern bool o(uint P_0, uint P_1, ref uint P_2, uint P_3);
}

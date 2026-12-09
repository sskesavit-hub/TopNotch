using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using Z;

namespace X;

public  struct XN(XW P_0, SKRect P_1) : IEquatable<XN>
{
	[CompilerGenerated]
	private  XW vOh = P_0;

	[CompilerGenerated]
	private  SKRect vOI = P_1;

	[SpecialName]
	[CompilerGenerated]
	public XW o()
	{
		return vOh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(XW P_0)
	{
		vOh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKRect v()
	{
		return vOI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKRect P_0)
	{
		vOI = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GL());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gy());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gr());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XN P_0, XN P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XN P_0, XN P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<XW>.Default.GetHashCode(vOh) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(vOI);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is XN)
		{
			return Equals((XN)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(XN P_0)
	{
		if (EqualityComparer<XW>.Default.Equals(vOh, P_0.vOh))
		{
			return EqualityComparer<SKRect>.Default.Equals(vOI, P_0.vOI);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out XW P_0, out SKRect P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
internal static class Xn
{
	private static readonly object vSF = new object();

	private static readonly HashSet<nint> vSx = new HashSet<nint>();

	private static volatile bool vSp;

	[SpecialName]
	public static bool o()
	{
		return vSp;
	}

	public static bool o(bool P_0)
	{
		if (vSp == P_0)
		{
			return false;
		}
		vSp = P_0;
		return true;
	}

	public static void o(nint P_0, bool P_1)
	{
		if (P_0 == 0)
		{
			return;
		}
		lock (vSF)
		{
			if (P_1)
			{
				vSx.Add(P_0);
			}
			else
			{
				vSx.Remove(P_0);
			}
		}
		o(P_0);
	}

	public static void o(nint P_0)
	{
		if (P_0 != 0)
		{
			bool flag;
			lock (vSF)
			{
				flag = vSx.Contains(P_0);
			}
			ZV.v__dup100965(P_0, (vSp | flag) ? 17u : 0u);
		}
	}

	public static void v(nint P_0)
	{
		lock (vSF)
		{
			vSx.Remove(P_0);
		}
	}
}

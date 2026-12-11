using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Taskbar;
using SkiaSharp;
using v;

namespace W;

internal  struct Wr(vi P_0, TaskbarButton P_1, bool P_2, SKRectI P_3) : IEquatable<Wr>
{
	[CompilerGenerated]
	private  vi jb = P_0;

	[CompilerGenerated]
	private  TaskbarButton jj = P_1;

	[CompilerGenerated]
	private  bool jn = P_2;

	[CompilerGenerated]
	private  SKRectI jJ = P_3;

	[SpecialName]
	[CompilerGenerated]
	public vi o()
	{
		return jb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(vi P_0)
	{
		jb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public TaskbarButton v()
	{
		return jj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(TaskbarButton P_0)
	{
		jj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return jn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		jn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKRectI Q()
	{
		return jJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKRectI P_0)
	{
		jJ = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eW());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ek());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eB());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eX());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eZ());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wr P_0, Wr P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wr P_0, Wr P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<vi>.Default.GetHashCode(jb) * -1521134295 + EqualityComparer<TaskbarButton>.Default.GetHashCode(jj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(jn)) * -1521134295 + EqualityComparer<SKRectI>.Default.GetHashCode(jJ);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Wr)
		{
			return Equals((Wr)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Wr P_0)
	{
		if (EqualityComparer<vi>.Default.Equals(jb, P_0.jb) && EqualityComparer<TaskbarButton>.Default.Equals(jj, P_0.jj) && EqualityComparer<bool>.Default.Equals(jn, P_0.jn))
		{
			return EqualityComparer<SKRectI>.Default.Equals(jJ, P_0.jJ);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out vi P_0, out TaskbarButton P_1, out bool P_2, out SKRectI P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}

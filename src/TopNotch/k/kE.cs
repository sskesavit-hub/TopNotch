using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NAudio.CoreAudioApi;
using SkiaSharp;
using W;

namespace k;

internal static class kE
{
	public static void o(AudioSessionControl P_0, string P_1)
	{
		try
		{
			P_0.Dispose();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
		finally
		{
			GC.SuppressFinalize(P_0);
		}
	}
}
internal  struct ke(ka P_0, float P_1, int P_2, SKColor P_3) : IEquatable<ke>
{
	[CompilerGenerated]
	private  ka Px = P_0;

	[CompilerGenerated]
	private  float Pp = P_1;

	[CompilerGenerated]
	private  int Pg = P_2;

	[CompilerGenerated]
	private  SKColor Pa = P_3;

	[SpecialName]
	[CompilerGenerated]
	public ka o()
	{
		return Px;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ka P_0)
	{
		Px = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Pp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Pp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return Pg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Pg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKColor Q()
	{
		return Pa;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(SKColor P_0)
	{
		Pa = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fs());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fY());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gG());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fL());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fy());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ke P_0, ke P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ke P_0, ke P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<ka>.Default.GetHashCode(Px) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Pp)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Pg)) * -1521134295 + EqualityComparer<SKColor>.Default.GetHashCode(Pa);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is ke)
		{
			return Equals((ke)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(ke P_0)
	{
		if (EqualityComparer<ka>.Default.Equals(Px, P_0.Px) && EqualityComparer<float>.Default.Equals(Pp, P_0.Pp) && EqualityComparer<int>.Default.Equals(Pg, P_0.Pg))
		{
			return EqualityComparer<SKColor>.Default.Equals(Pa, P_0.Pa);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out ka P_0, out float P_1, out int P_2, out SKColor P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}

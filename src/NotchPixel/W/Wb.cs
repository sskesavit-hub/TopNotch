using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace W;

public  struct Wb(int P_0, int P_1, string? P_2, float P_3) : IEquatable<Wb>
{
	[CompilerGenerated]
	private  int JI = P_0;

	[CompilerGenerated]
	private  int Ju = P_1;

	[CompilerGenerated]
	private  string? JS = P_2;

	[CompilerGenerated]
	private  float JK = P_3;

	public static readonly Wb JV = new Wb(-1, -1, null, 0f);

	[CompilerGenerated]
	private  int Js = -1;

	[CompilerGenerated]
	private  IReadOnlyDictionary<int, float>? JY = null;

	[SpecialName]
	[CompilerGenerated]
	public int o()
	{
		return JI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		JI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return Ju;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		Ju = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string? R()
	{
		return JS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string? P_0)
	{
		JS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return JK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		JK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return Js;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(int P_0)
	{
		Js = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyDictionary<int, float>? W()
	{
		return JY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyDictionary<int, float>? P_0)
	{
		JY = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eS());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eK());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eV());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.es());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eY());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eL());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ey());
		P_0.Append(W());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wb P_0, Wb P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wb P_0, Wb P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<int>.Default.GetHashCode(JI) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Ju)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(JS)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(JK)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Js)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<int, float>>.Default.GetHashCode(JY);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Wb)
		{
			return Equals((Wb)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Wb P_0)
	{
		if (EqualityComparer<int>.Default.Equals(JI, P_0.JI) && EqualityComparer<int>.Default.Equals(Ju, P_0.Ju) && EqualityComparer<string>.Default.Equals(JS, P_0.JS) && EqualityComparer<float>.Default.Equals(JK, P_0.JK) && EqualityComparer<int>.Default.Equals(Js, P_0.Js))
		{
			return EqualityComparer<IReadOnlyDictionary<int, float>>.Default.Equals(JY, P_0.JY);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out int P_0, out int P_1, out string? P_2, out float P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}

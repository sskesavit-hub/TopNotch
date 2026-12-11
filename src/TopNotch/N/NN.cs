using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;

namespace N;

internal sealed class NN : IEquatable<NN>
{
	[CompilerGenerated]
	private  Func<Rect> vGs;

	[CompilerGenerated]
	private  string vGY;

	[CompilerGenerated]
	private  string vGL;

	[CompilerGenerated]
	private readonly Action? vGy;

	[CompilerGenerated]
	private Type QUJ
	{
		[CompilerGenerated]
		get
		{
			return typeof(NN);
		}
	}

	public Action? QUm
	{
		[CompilerGenerated]
		get
		{
			return vGy;
		}
		[CompilerGenerated]
		init
		{
			vGy = value;
		}
	}

	public NN(Func<Rect> P_0, string P_1, string P_2, Action? OnShow = null)
	{
		vGs = P_0;
		vGY = P_1;
		vGL = P_2;
		vGy = OnShow;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<Rect> v()
	{
		return vGs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<Rect> P_0)
	{
		vGs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vGY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vGY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vGL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vGL = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUN());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUl());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.an());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hm());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUC());
		P_0.Append(QUm);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(NN? P_0, NN? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(NN? P_0, NN? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QUJ) * -1521134295 + EqualityComparer<Func<Rect>>.Default.GetHashCode(vGs)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vGY)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vGL)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(vGy);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as NN);
	}

	[CompilerGenerated]
	public bool Equals(NN? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUJ == P_0.QUJ && EqualityComparer<Func<Rect>>.Default.Equals(vGs, P_0.vGs) && EqualityComparer<string>.Default.Equals(vGY, P_0.vGY) && EqualityComparer<string>.Default.Equals(vGL, P_0.vGL))
			{
				return EqualityComparer<Action>.Default.Equals(vGy, P_0.vGy);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public NN W()
	{
		return new NN(this);
	}

	[CompilerGenerated]
	private NN(NN P_0)
	{
		vGs = P_0.vGs;
		vGY = P_0.vGY;
		vGL = P_0.vGL;
		vGy = P_0.vGy;
	}

	[CompilerGenerated]
	public void o(out Func<Rect> P_0, out string P_1, out string P_2, out Action? OnShow)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		OnShow = QUm;
	}
}

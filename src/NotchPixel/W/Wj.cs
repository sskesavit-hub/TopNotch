using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using k;
using v;

namespace W;

public  struct Wj(kG P_0, float P_1, bool P_2, bool P_3, int P_4, bool P_5) : IEquatable<Wj>
{
	[CompilerGenerated]
	private  kG JL = P_0;

	[CompilerGenerated]
	private  float Jy = P_1;

	[CompilerGenerated]
	private  bool Jr = P_2;

	[CompilerGenerated]
	private  bool JT = P_3;

	[CompilerGenerated]
	private  int Jq = P_4;

	[CompilerGenerated]
	private  bool Ji = P_5;

	[SpecialName]
	[CompilerGenerated]
	public kG o()
	{
		return JL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(kG P_0)
	{
		JL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Jy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		Jy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return Jr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Jr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return JT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		JT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return Jq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		Jq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return Ji;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		Ji = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.er());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eT());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eq());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ei());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eb());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ej());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.en());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Wj P_0, Wj P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Wj P_0, Wj P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<kG>.Default.GetHashCode(JL) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Jy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Jr)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(JT)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Jq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ji);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Wj)
		{
			return Equals((Wj)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Wj P_0)
	{
		if (EqualityComparer<kG>.Default.Equals(JL, P_0.JL) && EqualityComparer<float>.Default.Equals(Jy, P_0.Jy) && EqualityComparer<bool>.Default.Equals(Jr, P_0.Jr) && EqualityComparer<bool>.Default.Equals(JT, P_0.JT) && EqualityComparer<int>.Default.Equals(Jq, P_0.Jq))
		{
			return EqualityComparer<bool>.Default.Equals(Ji, P_0.Ji);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out kG P_0, out float P_1, out bool P_2, out bool P_3, out int P_4, out bool P_5)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
	}
}
public sealed class WJ : IEquatable<WJ>
{
	[CompilerGenerated]
	private  IReadOnlyList<vr> Jz;

	[CompilerGenerated]
	private  IReadOnlyDictionary<string, SKImage> JG;

	[CompilerGenerated]
	private  IReadOnlyList<WY> JP;

	[CompilerGenerated]
	private  bool mo;

	[CompilerGenerated]
	private  Wj mv;

	[CompilerGenerated]
	private  Wn mR;

	[CompilerGenerated]
	private  DateTime mQ;

	[CompilerGenerated]
	private  Func<string, bool> mE;

	[CompilerGenerated]
	private Type QOb
	{
		[CompilerGenerated]
		get
		{
			return typeof(WJ);
		}
	}

	public WJ(IReadOnlyList<vr> P_0, IReadOnlyDictionary<string, SKImage> P_1, IReadOnlyList<WY> P_2, bool P_3, Wj P_4, Wn P_5, DateTime P_6, Func<string, bool> P_7)
	{
		Jz = P_0;
		JG = P_1;
		JP = P_2;
		mo = P_3;
		mv = P_4;
		mR = P_5;
		mQ = P_6;
		mE = P_7;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vr> v()
	{
		return Jz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<vr> P_0)
	{
		Jz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyDictionary<string, SKImage> R()
	{
		return JG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyDictionary<string, SKImage> P_0)
	{
		JG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WY> Q()
	{
		return JP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<WY> P_0)
	{
		JP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return mo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		mo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wj W()
	{
		return mv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Wj P_0)
	{
		mv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wn k()
	{
		return mR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Wn P_0)
	{
		mR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTime B()
	{
		return mQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTime P_0)
	{
		mQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<string, bool> X()
	{
		return mE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<string, bool> P_0)
	{
		mE = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.to());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tv());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ev());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eo());
		P_0.Append(Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tR());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tQ());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tE());
		P_0.Append(k());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tW());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tk());
		P_0.Append(X());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WJ? P_0, WJ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WJ? P_0, WJ? P_1)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(QOb) * -1521134295 + EqualityComparer<IReadOnlyList<vr>>.Default.GetHashCode(Jz)) * -1521134295 + EqualityComparer<IReadOnlyDictionary<string, SKImage>>.Default.GetHashCode(JG)) * -1521134295 + EqualityComparer<IReadOnlyList<WY>>.Default.GetHashCode(JP)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(mo)) * -1521134295 + EqualityComparer<Wj>.Default.GetHashCode(mv)) * -1521134295 + EqualityComparer<Wn>.Default.GetHashCode(mR)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(mQ)) * -1521134295 + EqualityComparer<Func<string, bool>>.Default.GetHashCode(mE);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WJ);
	}

	[CompilerGenerated]
	public bool Equals(WJ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOb == P_0.QOb && EqualityComparer<IReadOnlyList<vr>>.Default.Equals(Jz, P_0.Jz) && EqualityComparer<IReadOnlyDictionary<string, SKImage>>.Default.Equals(JG, P_0.JG) && EqualityComparer<IReadOnlyList<WY>>.Default.Equals(JP, P_0.JP) && EqualityComparer<bool>.Default.Equals(mo, P_0.mo) && EqualityComparer<Wj>.Default.Equals(mv, P_0.mv) && EqualityComparer<Wn>.Default.Equals(mR, P_0.mR) && EqualityComparer<DateTime>.Default.Equals(mQ, P_0.mQ))
			{
				return EqualityComparer<Func<string, bool>>.Default.Equals(mE, P_0.mE);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WJ Z()
	{
		return new WJ(this);
	}

	[CompilerGenerated]
	private WJ(WJ P_0)
	{
		Jz = P_0.Jz;
		JG = P_0.JG;
		JP = P_0.JP;
		mo = P_0.mo;
		mv = P_0.mv;
		mR = P_0.mR;
		mQ = P_0.mQ;
		mE = P_0.mE;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<vr> P_0, out IReadOnlyDictionary<string, SKImage> P_1, out IReadOnlyList<WY> P_2, out bool P_3, out Wj P_4, out Wn P_5, out DateTime P_6, out Func<string, bool> P_7)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
	}
}

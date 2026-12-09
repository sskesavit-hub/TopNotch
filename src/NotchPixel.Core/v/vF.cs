using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public sealed class vF : IEquatable<vF>
{
	[CompilerGenerated]
	private  string QE;

	[CompilerGenerated]
	private  string QW;

	[CompilerGenerated]
	private  bool Qk;

	[CompilerGenerated]
	private Type QAw
	{
		[CompilerGenerated]
		get
		{
			return typeof(vF);
		}
	}

	public vF(string P_0, string P_1, bool P_2 = false)
	{
		QE = P_0;
		QW = P_1;
		Qk = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return QE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		QE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return QW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		QW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return Qk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		Qk = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XV());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.kR());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xs());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vF? P_0, vF? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vF? P_0, vF? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAw) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QE)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QW)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Qk);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vF);
	}

	[CompilerGenerated]
	public bool Equals(vF? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAw == P_0.QAw && EqualityComparer<string>.Default.Equals(QE, P_0.QE) && EqualityComparer<string>.Default.Equals(QW, P_0.QW))
			{
				return EqualityComparer<bool>.Default.Equals(Qk, P_0.Qk);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vF E()
	{
		return new vF(this);
	}

	[CompilerGenerated]
	private vF(vF P_0)
	{
		QE = P_0.QE;
		QW = P_0.QW;
		Qk = P_0.Qk;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out bool P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
public  struct vf(float P_0, float P_1, float P_2, float P_3) : IEquatable<vf>
{
	[CompilerGenerated]
	private  float QA = P_0;

	[CompilerGenerated]
	private  float Qd = P_1;

	[CompilerGenerated]
	private  float QO = P_2;

	[CompilerGenerated]
	private  float QH = P_3;

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return QA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		QA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float v()
	{
		return Qd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		Qd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return QO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		QO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return QH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(float P_0)
	{
		QH = P_0;
	}

	[SpecialName]
	public float E()
	{
		return o() + R();
	}

	[SpecialName]
	public float W()
	{
		return v() + Q();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Zo());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wu());
		P_0.Append(o().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Zv());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bp());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bg());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BF());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bx());
		P_0.Append(W().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vf P_0, vf P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vf P_0, vf P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<float>.Default.GetHashCode(QA) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Qd)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(QO)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(QH);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is vf)
		{
			return Equals((vf)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(vf P_0)
	{
		if (EqualityComparer<float>.Default.Equals(QA, P_0.QA) && EqualityComparer<float>.Default.Equals(Qd, P_0.Qd) && EqualityComparer<float>.Default.Equals(QO, P_0.QO))
		{
			return EqualityComparer<float>.Default.Equals(QH, P_0.QH);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float P_1, out float P_2, out float P_3)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;

namespace E;

public static class Ej
{
	public static AgentToolKind o(AgentState P_0, string P_1)
	{
		if (P_0 == AgentState.Waiting)
		{
			return AgentToolKind.Asking;
		}
		if (P_1.Length == 0 || P_1 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ym())
		{
			return AgentToolKind.Thinking;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rI(), StringComparison.Ordinal))
		{
			return AgentToolKind.Editing;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ru(), StringComparison.Ordinal))
		{
			return AgentToolKind.Reading;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rS(), StringComparison.Ordinal))
		{
			return AgentToolKind.Command;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rK(), StringComparison.Ordinal))
		{
			return AgentToolKind.Searching;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yE(), StringComparison.Ordinal))
		{
			return AgentToolKind.Web;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rV(), StringComparison.Ordinal))
		{
			return AgentToolKind.Subagent;
		}
		if (P_1.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.yJ(), StringComparison.Ordinal))
		{
			return AgentToolKind.Planning;
		}
		return AgentToolKind.Other;
	}

	public static (int Working, int Waiting, int Done, int Errors) o(IEnumerable<Ey> sessions)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (Ey session in sessions)
		{
			switch (session.E())
			{
			case AgentState.Working:
			case AgentState.Unknown:
				num++;
				break;
			case AgentState.Waiting:
				num2++;
				break;
			case AgentState.Done:
				num3++;
				break;
			case AgentState.Error:
				num4++;
				break;
			}
		}
		return (Working: num, Waiting: num2, Done: num3, Errors: num4);
	}
}
public sealed class EJ : IEquatable<EJ>
{
	[CompilerGenerated]
	private  string pe;

	[CompilerGenerated]
	private  string pt;

	[CompilerGenerated]
	private  string pw;

	[CompilerGenerated]
	private  En pf;

	[CompilerGenerated]
	private  string pA;

	[CompilerGenerated]
	private readonly IReadOnlyList<Em>? pd;

	[CompilerGenerated]
	private  int pO;

	[CompilerGenerated]
	private  int pH;

	public static readonly EJ pU = new EJ(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), En.pa, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());

	[CompilerGenerated]
	private Type Qdw
	{
		[CompilerGenerated]
		get
		{
			return typeof(EJ);
		}
	}

	public IReadOnlyList<Em>? Qdf
	{
		[CompilerGenerated]
		get
		{
			return pd;
		}
		[CompilerGenerated]
		init
		{
			pd = value;
		}
	}

	public EJ(string P_0, string P_1, string P_2, En P_3, string P_4 = "", IReadOnlyList<Em>? Steps = null, int P_6 = 0, int P_7 = 0)
	{
		pe = P_0;
		pt = P_1;
		pw = P_2;
		pf = P_3;
		pA = P_4;
		pd = Steps;
		pO = P_6;
		pH = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return pe;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		pe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return pt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		pt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return pw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		pw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public En E()
	{
		return pf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(En P_0)
	{
		pf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return pA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		pA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int B()
	{
		return pO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		pO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int X()
	{
		return pH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		pH = P_0;
	}

	[SpecialName]
	public string Z()
	{
		if (v().Length <= 0)
		{
			return W();
		}
		return v();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rb());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Qs());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rj());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rn());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rJ());
		P_0.Append(E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rm());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rz());
		P_0.Append(Qdf);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rG());
		P_0.Append(B().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rP());
		P_0.Append(X().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BH());
		P_0.Append((object?)Z());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EJ? P_0, EJ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EJ? P_0, EJ? P_1)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(Qdw) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(pe)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(pt)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(pw)) * -1521134295 + EqualityComparer<En>.Default.GetHashCode(pf)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(pA)) * -1521134295 + EqualityComparer<IReadOnlyList<Em>>.Default.GetHashCode(pd)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pO)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pH);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EJ);
	}

	[CompilerGenerated]
	public bool Equals(EJ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdw == P_0.Qdw && EqualityComparer<string>.Default.Equals(pe, P_0.pe) && EqualityComparer<string>.Default.Equals(pt, P_0.pt) && EqualityComparer<string>.Default.Equals(pw, P_0.pw) && EqualityComparer<En>.Default.Equals(pf, P_0.pf) && EqualityComparer<string>.Default.Equals(pA, P_0.pA) && EqualityComparer<IReadOnlyList<Em>>.Default.Equals(pd, P_0.pd) && EqualityComparer<int>.Default.Equals(pO, P_0.pO))
			{
				return EqualityComparer<int>.Default.Equals(pH, P_0.pH);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EJ N()
	{
		return new EJ(this);
	}

	[CompilerGenerated]
	private EJ(EJ P_0)
	{
		pe = P_0.pe;
		pt = P_0.pt;
		pw = P_0.pw;
		pf = P_0.pf;
		pA = P_0.pA;
		pd = P_0.pd;
		pO = P_0.pO;
		pH = P_0.pH;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out En P_3, out string P_4, out IReadOnlyList<Em>? Steps, out int P_6, out int P_7)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		Steps = Qdf;
		P_6 = B();
		P_7 = X();
	}
}

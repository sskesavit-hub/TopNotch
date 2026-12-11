using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;
using NotchPixel.Core.Diagnostics;

namespace E;

public sealed class El
{
	public const double MR = 0.1;

	private const double MQ = 0.5;

	private const double ME = 0.25;

	private readonly long MW;

	private readonly EM Mk;

	private volatile HashSet<int> MB = new HashSet<int>();

	private long MX;

	private long MZ;

	private bool MN;

	[CompilerGenerated]
	private FpsState Ml;

	[CompilerGenerated]
	private double? MC;

	[CompilerGenerated]
	private int MM;

	public El(long P_0)
	{
		MW = P_0;
		Mk = new EM(P_0);
	}

	[SpecialName]
	[CompilerGenerated]
	public FpsState o()
	{
		return Ml;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(FpsState P_0)
	{
		Ml = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? v()
	{
		return MC;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(double? P_0)
	{
		MC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return MM;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(int P_0)
	{
		MM = P_0;
	}

	[SpecialName]
	public IReadOnlyCollection<int> Q()
	{
		return MB;
	}

	[SpecialName]
	public bool E()
	{
		FpsState fpsState = o();
		bool flag = ((fpsState == FpsState.Running || fpsState == FpsState.Unavailable) ? true : false);
		return !flag;
	}

	public void o(IEnumerable<int> P_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in P_0)
		{
			if (item > 0)
			{
				hashSet.Add(item);
			}
		}
		HashSet<int> mB = MB;
		if (!hashSet.SetEquals(mB))
		{
			MB = hashSet;
			if (!hashSet.Overlaps(mB))
			{
				o((double?)null);
				o(0);
				MN = false;
			}
		}
	}

	public bool o(int P_0, Guid P_1, ushort P_2, ulong P_3, long P_4)
	{
		if (!EN.o(P_1, P_2))
		{
			return false;
		}
		if (o() != FpsState.Running || P_4 < MZ)
		{
			return false;
		}
		Mk.o__dup365(P_0, P_3, P_4);
		return true;
	}

	public void o(long P_0)
	{
		if (o() != FpsState.Running || (MN && (double)(P_0 - MX) < 0.1 * (double)MW))
		{
			return;
		}
		MX = P_0;
		MN = true;
		EC? eC = Mk.o__dup366(MB, P_0);
		EC valueOrDefault;
		double value;
		if (eC.HasValue)
		{
			valueOrDefault = eC.GetValueOrDefault();
			double? num = v();
			if (num.HasValue)
			{
				double valueOrDefault2 = num.GetValueOrDefault();
				if (valueOrDefault.o() == R())
				{
					value = o(valueOrDefault2, valueOrDefault.R());
					goto IL_0130;
				}
			}
			value = valueOrDefault.R();
			goto IL_0130;
		}
		o((double?)null);
		o(0);
		return;
		IL_0130:
		o(value);
		o(valueOrDefault.o());
	}

	public static double o(double P_0, double P_1)
	{
		if (Math.Abs(P_1 - P_0) > Math.Max(1.0, P_0 * 0.25))
		{
			return P_1;
		}
		return P_0 + (P_1 - P_0) * 0.5;
	}

	public void v(long P_0)
	{
		Mk.v();
		MZ = P_0;
		MN = false;
		o((double?)null);
		o(0);
		o(FpsState.Running);
	}

	public void W()
	{
		o(FpsState.NeedsPermission);
	}

	public void o(bool P_0)
	{
		o(P_0 ? FpsState.NeedsPermission : FpsState.Unavailable);
	}

	public void k()
	{
		if (o() != FpsState.Unavailable)
		{
			o(FpsState.Off);
		}
		Mk.v();
		o((double?)null);
		o(0);
	}
}
public sealed class EL : IEquatable<EL>
{
	[CompilerGenerated]
	private  AgentKind xO;

	[CompilerGenerated]
	private  string xH;

	[CompilerGenerated]
	private  string xU;

	[CompilerGenerated]
	private  AgentSignalKind xc;

	[CompilerGenerated]
	private  string xh;

	[CompilerGenerated]
	private  int? xI;

	[CompilerGenerated]
	private  string xu;

	[CompilerGenerated]
	private  string xS;

	[CompilerGenerated]
	private Type Qdp
	{
		[CompilerGenerated]
		get
		{
			return typeof(EL);
		}
	}

	public EL(AgentKind P_0, string P_1, string P_2, AgentSignalKind P_3, string P_4 = "", int? P_5 = null, string P_6 = "", string P_7 = "")
	{
		xO = P_0;
		xH = P_1;
		xU = P_2;
		xc = P_3;
		xh = P_4;
		xI = P_5;
		xu = P_6;
		xS = P_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public AgentKind v()
	{
		return xO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(AgentKind P_0)
	{
		xO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return xH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		xH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return xU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		xU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public AgentSignalKind E()
	{
		return xc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(AgentSignalKind P_0)
	{
		xc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return xh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		xh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? k()
	{
		return xI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int? P_0)
	{
		xI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string B()
	{
		return xu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		xu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string X()
	{
		return xS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		xS = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yo());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yv());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YR());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wL());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wP());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dT());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YQ());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YE());
		P_0.Append((object?)B());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sZ());
		P_0.Append((object?)X());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EL? P_0, EL? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EL? P_0, EL? P_1)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(Qdp) * -1521134295 + EqualityComparer<AgentKind>.Default.GetHashCode(xO)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xH)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xU)) * -1521134295 + EqualityComparer<AgentSignalKind>.Default.GetHashCode(xc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xh)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(xI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xu)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xS);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as EL);
	}

	[CompilerGenerated]
	public bool Equals(EL? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdp == P_0.Qdp && EqualityComparer<AgentKind>.Default.Equals(xO, P_0.xO) && EqualityComparer<string>.Default.Equals(xH, P_0.xH) && EqualityComparer<string>.Default.Equals(xU, P_0.xU) && EqualityComparer<AgentSignalKind>.Default.Equals(xc, P_0.xc) && EqualityComparer<string>.Default.Equals(xh, P_0.xh) && EqualityComparer<int?>.Default.Equals(xI, P_0.xI) && EqualityComparer<string>.Default.Equals(xu, P_0.xu))
			{
				return EqualityComparer<string>.Default.Equals(xS, P_0.xS);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public EL Z()
	{
		return new EL(this);
	}

	[CompilerGenerated]
	private EL(EL P_0)
	{
		xO = P_0.xO;
		xH = P_0.xH;
		xU = P_0.xU;
		xc = P_0.xc;
		xh = P_0.xh;
		xI = P_0.xI;
		xu = P_0.xu;
		xS = P_0.xS;
	}

	[CompilerGenerated]
	public void o(out AgentKind P_0, out string P_1, out string P_2, out AgentSignalKind P_3, out string P_4, out int? P_5, out string P_6, out string P_7)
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

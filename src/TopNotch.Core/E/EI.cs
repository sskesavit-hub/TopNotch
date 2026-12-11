using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;

namespace E;

public sealed class EI(Action<string> P_0, Func<TimeSpan, Action, IDisposable> P_1)
{
	[CompilerGenerated]
	private sealed class o
	{
		public EI Ao;

		public int Av;

		internal void o__dup419()
		{
			Ao.o__dup418(Av);
		}
	}

	[CompilerGenerated]
	private Action<string> FK = P_0;

	[CompilerGenerated]
	private Func<TimeSpan, Action, IDisposable> FV = P_1;

	public static readonly TimeSpan Fs = TimeSpan.FromSeconds(20L);

	private readonly object FY = new object();

	private IReadOnlySet<string> FL = new HashSet<string>();

	private IDisposable? Fy;

	private int Fr;

	public void o__dup416(string P_0)
	{
		lock (FY)
		{
			FL = new HashSet<string>(FL) { P_0 };
			Q();
		}
	}

	public void v(string P_0)
	{
		lock (FY)
		{
			HashSet<string> hashSet = new HashSet<string>(FL);
			hashSet.Remove(P_0);
			FL = hashSet;
			if (hashSet.Count == 0)
			{
				R();
			}
		}
	}

	public void o__dup417()
	{
		lock (FY)
		{
			if (FL.Count > 0)
			{
				Q();
			}
		}
	}

	public void v()
	{
		IReadOnlySet<string> fL;
		lock (FY)
		{
			fL = FL;
			FL = new HashSet<string>();
			R();
		}
		foreach (string item in fL)
		{
			FK(item);
		}
	}

	private void R()
	{
		Fr++;
		Fy?.Dispose();
		Fy = null;
	}

	private void Q()
	{
		R();
		int Av = Fr;
		Fy = FV(Fs, () =>
		{
			o__dup418(Av);
		});
	}

	private void o__dup418(int P_0)
	{
		lock (FY)
		{
			if (P_0 != Fr)
			{
				return;
			}
		}
		v();
	}
}
public sealed class Ei : IEquatable<Ei>
{
	[CompilerGenerated]
	private  KeyStepKind pB;

	[CompilerGenerated]
	private  string pX;

	[CompilerGenerated]
	private  int pZ;

	public static readonly Ei pN = new Ei(KeyStepKind.Enter, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());

	public static readonly Ei pl = new Ei(KeyStepKind.Escape, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());

	[CompilerGenerated]
	private Type Qde
	{
		[CompilerGenerated]
		get
		{
			return typeof(Ei);
		}
	}

	public Ei(KeyStepKind P_0, string P_1 = "", int P_2 = 0)
	{
		pB = P_0;
		pX = P_1;
		pZ = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public KeyStepKind v()
	{
		return pB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(KeyStepKind P_0)
	{
		pB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return pX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		pX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return pZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		pZ = P_0;
	}

	public static Ei v(string P_0)
	{
		return new Ei(KeyStepKind.Type, P_0);
	}

	public static Ei v(int P_0)
	{
		return new Ei(KeyStepKind.Pause, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), P_0);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.rU());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xK());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xb());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ei? P_0, Ei? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ei? P_0, Ei? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(Qde) * -1521134295 + EqualityComparer<KeyStepKind>.Default.GetHashCode(pB)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(pX)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(pZ);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Ei);
	}

	[CompilerGenerated]
	public bool Equals(Ei? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qde == P_0.Qde && EqualityComparer<KeyStepKind>.Default.Equals(pB, P_0.pB) && EqualityComparer<string>.Default.Equals(pX, P_0.pX))
			{
				return EqualityComparer<int>.Default.Equals(pZ, P_0.pZ);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Ei E()
	{
		return new Ei(this);
	}

	[CompilerGenerated]
	private Ei(Ei P_0)
	{
		pB = P_0.pB;
		pX = P_0.pX;
		pZ = P_0.pZ;
	}

	[CompilerGenerated]
	public void o(out KeyStepKind P_0, out string P_1, out int P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

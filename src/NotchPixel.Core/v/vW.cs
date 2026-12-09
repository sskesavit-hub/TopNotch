using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public sealed class vW : IEquatable<vW>
{
	[CompilerGenerated]
	private  bool RK;

	[CompilerGenerated]
	private  ImmutableHashSet<string> RV;

	private static readonly ImmutableHashSet<string> Rs = ImmutableHashSet.Create((IEqualityComparer<string>?)StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private static readonly vW RY = new vW(false, Rs);

	[CompilerGenerated]
	private Type QAe
	{
		[CompilerGenerated]
		get
		{
			return typeof(vW);
		}
	}

	public vW(bool P_0, ImmutableHashSet<string> P_1)
	{
		RK = P_0;
		RV = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return RK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		RK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ImmutableHashSet<string> R()
	{
		return RV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ImmutableHashSet<string> P_0)
	{
		RV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static vW Q()
	{
		return RY;
	}

	public vW E()
	{
		if (!v())
		{
			vW vW2 = B();
			vW2.o(true);
			return vW2;
		}
		return this;
	}

	public vW W()
	{
		return Q();
	}

	public bool o(string P_0)
	{
		return R().Contains(P_0);
	}

	public vW v(string P_0)
	{
		return new vW(true, R().Contains(P_0) ? R().Remove(P_0) : R().Add(P_0));
	}

	public vW o(IEnumerable<string> P_0)
	{
		return new vW(true, Rs.Union(P_0));
	}

	public vW k()
	{
		vW vW2 = B();
		vW2.o(Rs);
		return vW2;
	}

	public bool o(IReadOnlyList<string> P_0)
	{
		if (P_0.Count > 0)
		{
			return P_0.All(R().Contains);
		}
		return false;
	}

	public vW v(IReadOnlyList<string> P_0)
	{
		if (P_0.Count == 0)
		{
			if (!v() && R().IsEmpty)
			{
				return this;
			}
			return Q();
		}
		ImmutableHashSet<string> immutableHashSet = R().Intersect(P_0);
		if (immutableHashSet.Count != R().Count)
		{
			vW vW2 = B();
			vW2.o(immutableHashSet);
			return vW2;
		}
		return this;
	}

	public IReadOnlyList<string> o(IReadOnlyList<string> P_0, string P_1)
	{
		if (!v())
		{
			return new _003C_003Ez__ReadOnlySingleElementList<string>(P_1);
		}
		ImmutableHashSet<string> immutableHashSet = R().Add(P_1);
		List<string> list = new List<string>();
		list.AddRange(P_0.Where(immutableHashSet.Contains));
		return new _003C_003Ez__ReadOnlyList<string>(list);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bt());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bw());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Bf());
		P_0.Append(R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vW? P_0, vW? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vW? P_0, vW? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAe) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RK)) * -1521134295 + EqualityComparer<ImmutableHashSet<string>>.Default.GetHashCode(RV);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vW);
	}

	[CompilerGenerated]
	public bool Equals(vW? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAe == P_0.QAe && EqualityComparer<bool>.Default.Equals(RK, P_0.RK))
			{
				return EqualityComparer<ImmutableHashSet<string>>.Default.Equals(RV, P_0.RV);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vW B()
	{
		return new vW(this);
	}

	[CompilerGenerated]
	private vW(vW P_0)
	{
		RK = P_0.RK;
		RV = P_0.RV;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out ImmutableHashSet<string> P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
public static class vw
{
	public static bool o(nint P_0, ReadOnlySpan<nint> P_1, Func<nint, nint, bool> liesUnder)
	{
		if (P_1.Length == 0)
		{
			return false;
		}
		nint num = 0;
		bool flag = false;
		ReadOnlySpan<nint> readOnlySpan = P_1;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			nint num2 = readOnlySpan[i];
			if (num2 == P_0 || num2 == 0)
			{
				return false;
			}
			if (num2 != num)
			{
				num = num2;
				flag = liesUnder(P_0, num2);
			}
			if (flag)
			{
				return false;
			}
		}
		return true;
	}
}

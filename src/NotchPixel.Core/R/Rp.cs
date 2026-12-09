using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using Q;

namespace R;

public static class Rp
{
	public static bool o(string? P_0)
	{
		if (P_0 != null)
		{
			if (!P_0.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ap(), StringComparison.OrdinalIgnoreCase))
			{
				return P_0.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ag(), StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return false;
	}

	public static bool o(string? P_0, string? P_1)
	{
		if ((!(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aa()) && !(P_0 == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ae())) || 1 == 0)
		{
			return P_1?.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.at(), StringComparison.OrdinalIgnoreCase) ?? false;
		}
		return true;
	}
}
public sealed class RP : IEquatable<RP>
{
	[CompilerGenerated]
	private  Qo Xr;

	[CompilerGenerated]
	private  IReadOnlyList<string> XT;

	[CompilerGenerated]
	private  IReadOnlyList<string> Xq;

	[CompilerGenerated]
	private Type QAr
	{
		[CompilerGenerated]
		get
		{
			return typeof(RP);
		}
	}

	public RP(Qo P_0, IReadOnlyList<string> P_1, IReadOnlyList<string> P_2)
	{
		Xr = P_0;
		XT = P_1;
		Xq = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Qo v()
	{
		return Xr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Qo P_0)
	{
		Xr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> R()
	{
		return XT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<string> P_0)
	{
		XT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> Q()
	{
		return Xq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(IReadOnlyList<string> P_0)
	{
		Xq = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wx());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wp());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wg());
		P_0.Append(R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wa());
		P_0.Append(Q());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RP? P_0, RP? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RP? P_0, RP? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QAr) * -1521134295 + EqualityComparer<Qo>.Default.GetHashCode(Xr)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(XT)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Xq);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as RP);
	}

	[CompilerGenerated]
	public bool Equals(RP? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAr == P_0.QAr && EqualityComparer<Qo>.Default.Equals(Xr, P_0.Xr) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(XT, P_0.XT))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(Xq, P_0.Xq);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public RP E()
	{
		return new RP(this);
	}

	[CompilerGenerated]
	private RP(RP P_0)
	{
		Xr = P_0.Xr;
		XT = P_0.XT;
		Xq = P_0.Xq;
	}

	[CompilerGenerated]
	public void o(out Qo P_0, out IReadOnlyList<string> P_1, out IReadOnlyList<string> P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public sealed class QM : IEquatable<QM>
{
	[CompilerGenerated]
	private sealed class o
	{
		public QC wr;

		internal bool o__dup329(QC P_0)
		{
			if (P_0.v() == wr.v())
			{
				return P_0.R() == wr.R();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public Func<QC, bool> wT;

		internal bool o(QC P_0)
		{
			return !wT(P_0);
		}
	}

	[CompilerGenerated]
	private  IReadOnlyList<QC> Zs;

	public static readonly QM ZY = new QM(Array.Empty<QC>());

	[CompilerGenerated]
	private Type QAj
	{
		[CompilerGenerated]
		get
		{
			return typeof(QM);
		}
	}

	public QM(IReadOnlyList<QC> P_0)
	{
		Zs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<QC> v__dup323()
	{
		return Zs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup324(IReadOnlyList<QC> P_0)
	{
		Zs = P_0;
	}

	public QM o__dup325(QC P_0, int P_1)
	{
		if (P_0.R().Length > 0 && v__dup323().Any((QC qC) => qC.v() == P_0.v() && qC.R() == P_0.R()))
		{
			return this;
		}
		int count = Math.Max(0, v__dup323().Count + 1 - P_1);
		List<QC> list = new List<QC>();
		list.AddRange(v__dup323().Skip(count));
		list.Add(P_0);
		return new QM(new _003C_003Ez__ReadOnlyList<QC>(list));
	}

	public QM o__dup326(Func<QC, bool> P_0)
	{
		if (!v__dup323().Any(P_0))
		{
			return this;
		}
		List<QC> list = new List<QC>();
		list.AddRange(from arg in v__dup323()
			where !P_0(arg)
			select arg);
		return new QM(new _003C_003Ez__ReadOnlyList<QC>(list));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fA());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup327(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup327(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fd());
		P_0.Append(v__dup323());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QM? P_0, QM? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(QM? P_0, QM? P_1)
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
		return EqualityComparer<Type>.Default.GetHashCode(QAj) * -1521134295 + EqualityComparer<IReadOnlyList<QC>>.Default.GetHashCode(Zs);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QM);
	}

	[CompilerGenerated]
	public bool Equals(QM? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAj == P_0.QAj)
			{
				return EqualityComparer<IReadOnlyList<QC>>.Default.Equals(Zs, P_0.Zs);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QM R()
	{
		return new QM(this);
	}

	[CompilerGenerated]
	private QM(QM P_0)
	{
		Zs = P_0.Zs;
	}

	[CompilerGenerated]
	public void o__dup328(out IReadOnlyList<QC> P_0)
	{
		P_0 = v__dup323();
	}
}
public sealed class Qm : IEquatable<Qm>
{
	[CompilerGenerated]
	private  string lP;

	[CompilerGenerated]
	private  string Co;

	[CompilerGenerated]
	private readonly IReadOnlyList<string>? Cv;

	public static readonly Qm CR = new Qm(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());

	[CompilerGenerated]
	private Type Qdk
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qm);
		}
	}

	public IReadOnlyList<string>? QdB
	{
		[CompilerGenerated]
		get
		{
			return Cv;
		}
		[CompilerGenerated]
		init
		{
			Cv = value;
		}
	}

	public Qm(string P_0 = "", string P_1 = "", IReadOnlyList<string>? Clips = null)
	{
		lP = P_0;
		Co = P_1;
		Cv = Clips;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return lP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		lP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Co;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Co = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cl());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cC());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cM());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cD());
		P_0.Append(QdB);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qm? P_0, Qm? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qm? P_0, Qm? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(Qdk) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(lP)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Co)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Cv);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qm);
	}

	[CompilerGenerated]
	public bool Equals(Qm? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdk == P_0.Qdk && EqualityComparer<string>.Default.Equals(lP, P_0.lP) && EqualityComparer<string>.Default.Equals(Co, P_0.Co))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(Cv, P_0.Cv);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qm E()
	{
		return new Qm(this);
	}

	[CompilerGenerated]
	private Qm(Qm P_0)
	{
		lP = P_0.lP;
		Co = P_0.Co;
		Cv = P_0.Cv;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out IReadOnlyList<string>? Clips)
	{
		P_0 = v();
		P_1 = R();
		Clips = QdB;
	}
}

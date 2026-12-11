using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public sealed class Qt : IEquatable<Qt>
{
	[CompilerGenerated]
	private  string NW;

	[CompilerGenerated]
	private  string Nk;

	[CompilerGenerated]
	private Type QAG
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qt);
		}
	}

	public Qt(string P_0, string P_1)
	{
		NW = P_0;
		Nk = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return NW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		NW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return Nk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		Nk = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.da());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xz());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vX());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qt? P_0, Qt? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qt? P_0, Qt? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAG) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(NW)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Nk);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qt);
	}

	[CompilerGenerated]
	public bool Equals(Qt? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAG == P_0.QAG && EqualityComparer<string>.Default.Equals(NW, P_0.NW))
			{
				return EqualityComparer<string>.Default.Equals(Nk, P_0.Nk);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qt Q()
	{
		return new Qt(this);
	}

	[CompilerGenerated]
	private Qt(Qt P_0)
	{
		NW = P_0.NW;
		Nk = P_0.Nk;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}
public sealed class QT<o> : IEquatable<QT<o>> where o : class
{
	[CompilerGenerated]
	private  IReadOnlyList<o> le;

	[CompilerGenerated]
	private  int lt;

	public const int lw = 9;

	public static readonly QT<o> Empty = new QT<o>(Array.Empty<o>(), 0);

	[CompilerGenerated]
	private Type Qdv
	{
		[CompilerGenerated]
		get
		{
			return typeof(QT<o>);
		}
	}

	public o? QdR
	{
		get
		{
			if (v().Count != 0)
			{
				return v()[Math.Clamp(R(), 0, v().Count - 1)];
			}
			return null;
		}
	}

	public QT(IReadOnlyList<o> P_0, int P_1)
	{
		le = P_0;
		lt = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<o> v()
	{
		return le;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup573(IReadOnlyList<o> P_0)
	{
		le = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return lt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup574(int P_0)
	{
		lt = P_0;
	}

	[SpecialName]
	public int Q()
	{
		return v().Count;
	}

	[SpecialName]
	public bool E()
	{
		return v().Count > 1;
	}

	public static QT<o> o__dup575(o P_0)
	{
		return new QT<o>(new _003C_003Ez__ReadOnlySingleElementList<o>(P_0), 0);
	}

	public QT<o> v(o P_0)
	{
		List<o> list = new List<o>(Math.Min(v().Count + 1, 9)) { P_0 };
		for (int i = 0; i < v().Count; i++)
		{
			if (list.Count >= 9)
			{
				break;
			}
			list.Add(v()[i]);
		}
		return new QT<o>(list, 0);
	}

	public bool v(int P_0)
	{
		if (P_0 != 0)
		{
			return Math.Clamp(R() + Math.Sign(P_0), 0, Math.Max(0, v().Count - 1)) != R();
		}
		return false;
	}

	public QT<o> R(int P_0)
	{
		if (v().Count == 0)
		{
			return this;
		}
		int num = Math.Clamp(R() + P_0, 0, v().Count - 1);
		if (num != R())
		{
			QT<o> qT = B();
			qT.o__dup574(num);
			return qT;
		}
		return this;
	}

	public QT<o> o__dup576(o P_0, o P_1)
	{
		int num = -1;
		for (int i = 0; i < v().Count; i++)
		{
			if (v()[i] == P_0)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return this;
		}
		o[] array = v().ToArray();
		array[num] = P_1;
		QT<o> qT = B();
		qT.o__dup573(array);
		return qT;
	}

	[SpecialName]
	public string k()
	{
		if (v().Count != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Clamp(R(), 0, v().Count - 1) + 1);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ac());
			defaultInterpolatedStringHandler.AppendFormatted(v().Count);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UD());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (this.o__dup577(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup577(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UF());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xy());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ux());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Up());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ug());
		P_0.Append(QdR);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ua());
		P_0.Append((object?)k());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(QT<o>? left, QT<o>? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(QT<o>? left, QT<o>? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(Qdv) * -1521134295 + EqualityComparer<IReadOnlyList<o>>.Default.GetHashCode(le)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(lt);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as QT<o>);
	}

	[CompilerGenerated]
	public bool Equals(QT<o>? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && Qdv == other.Qdv && EqualityComparer<IReadOnlyList<o>>.Default.Equals(le, other.le))
			{
				return EqualityComparer<int>.Default.Equals(lt, other.lt);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public QT<o> B()
	{
		return new QT<o>(this);
	}

	[CompilerGenerated]
	private QT(QT<o> original)
	{
		le = original.le;
		lt = original.lt;
	}

	[CompilerGenerated]
	public void o__dup578(out IReadOnlyList<o> P_0, out int P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}

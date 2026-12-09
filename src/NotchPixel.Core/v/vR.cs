using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace v;

public static class vR
{
	public sealed class o<o__tp2> : IEquatable<o<o__tp2>>
	{
		[CompilerGenerated]
		private  IReadOnlyList<o__tp2> eq;

		[CompilerGenerated]
		private  IReadOnlyList<o__tp2> ei;

		[CompilerGenerated]
		private  int eb;

		[CompilerGenerated]
		private Type QdU
		{
			[CompilerGenerated]
			get
			{
				return typeof(o<o__tp2>);
			}
		}

		public o(IReadOnlyList<o__tp2> P_0, IReadOnlyList<o__tp2> P_1, int P_2)
		{
			eq = P_0;
			ei = P_1;
			eb = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<o__tp2> v()
		{
			return eq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup555(IReadOnlyList<o__tp2> P_0)
		{
			eq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<o__tp2> R()
		{
			return ei;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(IReadOnlyList<o__tp2> P_0)
		{
			ei = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Q()
		{
			return eb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup556(int P_0)
		{
			eb = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bd());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (this.o__dup557(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup557(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.UF());
			P_0.Append(v());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bO());
			P_0.Append(R());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.bH());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o<o__tp2>? left, o<o__tp2>? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(o<o__tp2>? left, o<o__tp2>? right)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(QdU) * -1521134295 + EqualityComparer<IReadOnlyList<o__tp2>>.Default.GetHashCode(eq)) * -1521134295 + EqualityComparer<IReadOnlyList<o__tp2>>.Default.GetHashCode(ei)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(eb);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o<o__tp2>);
		}

		[CompilerGenerated]
		public bool Equals(o<o__tp2>? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && QdU == other.QdU && EqualityComparer<IReadOnlyList<o__tp2>>.Default.Equals(eq, other.eq) && EqualityComparer<IReadOnlyList<o__tp2>>.Default.Equals(ei, other.ei))
				{
					return EqualityComparer<int>.Default.Equals(eb, other.eb);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o<o__tp2> E()
		{
			return new o<o__tp2>(this);
		}

		[CompilerGenerated]
		private o(o<o__tp2> original)
		{
			eq = original.eq;
			ei = original.ei;
			eb = original.eb;
		}

		[CompilerGenerated]
		public void o__dup558(out IReadOnlyList<o__tp2> P_0, out IReadOnlyList<o__tp2> P_1, out int P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
		}
	}

	public static o<T> o__dup554<T>(IReadOnlyList<T> P_0, IReadOnlyList<T> P_1, Func<T, string> P_2, int P_3)
	{
		HashSet<string> hashSet = new HashSet<string>(P_0.Select(P_2), StringComparer.OrdinalIgnoreCase);
		List<T> list = new List<T>();
		foreach (T item in P_1)
		{
			string text = P_2(item);
			if (!string.IsNullOrWhiteSpace(text) && hashSet.Add(text))
			{
				list.Add(item);
			}
		}
		T[] array = list.Concat(P_0).Take(Math.Max(0, P_3)).ToArray();
		T[] array2 = list.Take(array.Length).ToArray();
		return new o<T>(array, array2, list.Count - array2.Length);
	}
}
public sealed class vr : IEquatable<vr>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o tV = new o();

		public static Func<vL, bool> ts;

		public static Func<vL, bool> tY;

		internal bool o__dup584(vL P_0)
		{
			return P_0.E();
		}

		internal bool v(vL P_0)
		{
			return P_0.k();
		}
	}

	[CompilerGenerated]
	private  string EX;

	[CompilerGenerated]
	private  string EZ;

	[CompilerGenerated]
	private readonly string? EN;

	[CompilerGenerated]
	private  IReadOnlyList<vL> El;

	[CompilerGenerated]
	private  bool EC;

	[CompilerGenerated]
	private Type QAu
	{
		[CompilerGenerated]
		get
		{
			return typeof(vr);
		}
	}

	public string? QAS
	{
		[CompilerGenerated]
		get
		{
			return EN;
		}
		[CompilerGenerated]
		init
		{
			EN = value;
		}
	}

	public vr(string P_0, string P_1, string? LaunchPath, IReadOnlyList<vL> P_3, bool P_4)
	{
		EX = P_0;
		EZ = P_1;
		EN = LaunchPath;
		El = P_3;
		EC = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return EX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup579(string P_0)
	{
		EX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return EZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		EZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vL> E()
	{
		return El;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup580(IReadOnlyList<vL> P_0)
	{
		El = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return EC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup581(bool P_0)
	{
		EC = P_0;
	}

	[SpecialName]
	public bool k()
	{
		return E().Count > 0;
	}

	[SpecialName]
	public bool B()
	{
		return E().Any((vL P_0) => P_0.E());
	}

	[SpecialName]
	public bool X()
	{
		return E().Any((vL P_0) => P_0.k());
	}

	[SpecialName]
	public vJ Z()
	{
		return vJ.o(E());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xc());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup582(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup582(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xH());
		P_0.Append((object?)v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.BH());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xU());
		P_0.Append((object?)QAS);
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xh());
		P_0.Append(E());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xI());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xu());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xw());
		P_0.Append(B().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xA());
		P_0.Append(X().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xd());
		P_0.Append(Z().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(vr? P_0, vr? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(vr? P_0, vr? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(QAu) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EX)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EZ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(EN)) * -1521134295 + EqualityComparer<IReadOnlyList<vL>>.Default.GetHashCode(El)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(EC);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as vr);
	}

	[CompilerGenerated]
	public bool Equals(vr? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAu == P_0.QAu && EqualityComparer<string>.Default.Equals(EX, P_0.EX) && EqualityComparer<string>.Default.Equals(EZ, P_0.EZ) && EqualityComparer<string>.Default.Equals(EN, P_0.EN) && EqualityComparer<IReadOnlyList<vL>>.Default.Equals(El, P_0.El))
			{
				return EqualityComparer<bool>.Default.Equals(EC, P_0.EC);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public vr N()
	{
		return new vr(this);
	}

	[CompilerGenerated]
	private vr(vr P_0)
	{
		EX = P_0.EX;
		EZ = P_0.EZ;
		EN = P_0.EN;
		El = P_0.El;
		EC = P_0.EC;
	}

	[CompilerGenerated]
	public void o__dup583(out string P_0, out string P_1, out string? LaunchPath, out IReadOnlyList<vL> P_3, out bool P_4)
	{
		P_0 = v();
		P_1 = R();
		LaunchPath = QAS;
		P_3 = E();
		P_4 = W();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using R;

namespace Q;

public sealed class Qo : IEquatable<Qo>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o wN = new o();

		public static Func<RG, bool> wl;

		public static Func<RG, string> wC;

		public static Func<RG, string> wM;

		public static Func<RG, string> wD;

		public static Func<RG, string> wF;

		public static Func<RG, string> wx;

		internal bool o__dup388(RG P_0)
		{
			return !P_0.v();
		}

		internal string v(RG P_0)
		{
			return P_0.o();
		}

		internal string R(RG P_0)
		{
			return P_0.o();
		}

		internal string Q(RG P_0)
		{
			return P_0.o();
		}

		internal string E(RG P_0)
		{
			return P_0.o();
		}

		internal string W(RG P_0)
		{
			return P_0.o();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string wp;

		public Qo wg;

		public IReadOnlyList<RG> wa;

		internal bool o(RG P_0)
		{
			if (P_0.v())
			{
				if (!Xj.Equals(P_0.o(), wp))
				{
					return wg.R__dup386().Contains(P_0.o(), Xj);
				}
				return true;
			}
			return false;
		}

		internal bool o(string P_0)
		{
			return !wa.Any((RG rG) => Xj.Equals(rG.o(), P_0));
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string we;

		internal bool o(RG P_0)
		{
			return Xj.Equals(P_0.o(), we);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public Qo wt;

		public IReadOnlyList<RG> ww;

		internal bool o(RG P_0)
		{
			if (P_0.v())
			{
				return wt.R__dup386().Contains(P_0.o(), Xj);
			}
			return false;
		}

		internal bool o(string P_0)
		{
			return !ww.Any((RG rG) => Xj.Equals(rG.o(), P_0));
		}

		internal bool v(RG P_0)
		{
			if (!P_0.v())
			{
				return !wt.R__dup386().Contains(P_0.o(), Xj);
			}
			return false;
		}

		internal bool R(RG P_0)
		{
			if (!P_0.v())
			{
				return wt.R__dup386().Contains(P_0.o(), Xj);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string wf;

		internal bool o(RG P_0)
		{
			return Xj.Equals(P_0.o(), wf);
		}
	}

	[CompilerGenerated]
	private  bool Xi;

	[CompilerGenerated]
	private  IReadOnlyList<string> Xb;

	private static readonly StringComparer Xj = StringComparer.OrdinalIgnoreCase;

	public static readonly Qo Xn = new Qo(false, Array.Empty<string>());

	[CompilerGenerated]
	private Type QAT
	{
		[CompilerGenerated]
		get
		{
			return typeof(Qo);
		}
	}

	public Qo(bool P_0, IReadOnlyList<string> P_1)
	{
		Xi = P_0;
		Xb = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v__dup378()
	{
		return Xi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup379(bool P_0)
	{
		Xi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> R__dup386()
	{
		return Xb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup380(IReadOnlyList<string> P_0)
	{
		Xb = P_0;
	}

	public RP o__dup381(bool P_0, string P_1, IReadOnlyList<RG> P_2)
	{
		if (!P_0)
		{
			string[] array = (from rG in P_2
				where !rG.v()
				select rG.o()).ToArray();
			List<string> list = new List<string>();
			list.AddRange(R__dup386().Union(array, Xj));
			return new RP(new Qo(true, new _003C_003Ez__ReadOnlyList<string>(list)), array, Array.Empty<string>());
		}
		string[] array2 = (from rG in P_2
			where rG.v() && (Xj.Equals(rG.o(), P_1) || R__dup386().Contains(rG.o(), Xj))
			select rG.o()).ToArray();
		string[] array3 = (from y in R__dup386()
			where !P_2.Any((RG rG) => Xj.Equals(rG.o(), y))
			select y).ToArray();
		return new RP(new Qo(false, array3), Array.Empty<string>(), array2);
	}

	public RP o__dup382(IReadOnlyList<RG> P_0)
	{
		if (!v__dup378())
		{
			string[] array = (from rG in P_0
				where rG.v() && R__dup386().Contains(rG.o(), Xj)
				select rG.o()).ToArray();
			string[] array2 = (from y in R__dup386()
				where !P_0.Any((RG rG) => Xj.Equals(rG.o(), y))
				select y).ToArray();
			return new RP((array2.Length == R__dup386().Count) ? this : new Qo(false, array2), Array.Empty<string>(), array);
		}
		string[] array3 = (from rG in P_0
			where !rG.v() && !R__dup386().Contains(rG.o(), Xj)
			select rG.o()).ToArray();
		string[] array4 = (from rG in P_0
			where !rG.v() && R__dup386().Contains(rG.o(), Xj)
			select rG.o()).ToArray();
		if (array3.Length == 0 && array4.Length == 0)
		{
			return new RP(this, Array.Empty<string>(), Array.Empty<string>());
		}
		List<string> list = new List<string>();
		list.AddRange(R__dup386().Except(array4, Xj).Union(array3, Xj));
		return new RP(new Qo(true, new _003C_003Ez__ReadOnlyList<string>(list)), array3, Array.Empty<string>());
	}

	public Qo o__dup383(string P_0, bool P_1)
	{
		if (!v__dup378() || P_1 || !R__dup386().Contains(P_0, Xj))
		{
			return this;
		}
		return new Qo(false, R__dup386());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.we());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup384(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup384(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wt());
		P_0.Append(v__dup378().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ww());
		P_0.Append(R__dup386());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Qo? P_0, Qo? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Qo? P_0, Qo? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QAT) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Xi)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Xb);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Qo);
	}

	[CompilerGenerated]
	public bool Equals(Qo? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAT == P_0.QAT && EqualityComparer<bool>.Default.Equals(Xi, P_0.Xi))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(Xb, P_0.Xb);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Qo Q__dup387()
	{
		return new Qo(this);
	}

	[CompilerGenerated]
	private Qo(Qo P_0)
	{
		Xi = P_0.Xi;
		Xb = P_0.Xb;
	}

	[CompilerGenerated]
	public void o__dup385(out bool P_0, out IReadOnlyList<string> P_1)
	{
		P_0 = v__dup378();
		P_1 = R__dup386();
	}
}
public static class QO
{
	public const int NA = 0;

	public const int Nd = 100;

	public const int NO = 50;

	private const float NH = 4f;

	private const float NU = 0.7f;

	public static int o(int P_0)
	{
		return Math.Clamp(P_0, 0, 100);
	}

	public static float v(int P_0)
	{
		return MathF.Pow(4f, (float)(o(P_0) - 50) / 50f);
	}

	public static Qd o(int P_0, float P_1, float P_2 = 1f)
	{
		int num = o(P_0);
		if (num == 50)
		{
			return new Qd(P_1, P_2, 1f);
		}
		float num2 = P_1 * v(num);
		float num3 = ((num2 > P_1) ? (P_2 * P_1 / num2) : P_2);
		float num4 = ((num >= 50) ? 1f : (0.7f + 0.3f * (float)num / 50f));
		return new Qd(num2, num3, num4);
	}
}

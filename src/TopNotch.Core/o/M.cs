using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;
internal sealed class M : Regex
{
	private sealed class o : RegexRunnerFactory
	{
		private sealed class o__dup114 : RegexRunner
		{
			protected override void Scan(ReadOnlySpan<char> P_0)
			{
				if (o__dup121(P_0) && !v(P_0))
				{
					runtextpos = P_0.Length;
				}
			}

			private bool o__dup121(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				if (num <= P_0.Length - 11 && num == 0)
				{
					return true;
				}
				runtextpos = P_0.Length;
				return false;
			}

			private bool v(ReadOnlySpan<char> P_0)
			{
				int num = runtextpos;
				int start = num;
				ReadOnlySpan<char> readOnlySpan = P_0.Slice(num);
				if (num != 0)
				{
					return false;
				}
				char c2;
				if ((uint)readOnlySpan.Length < 11u || (c2 = readOnlySpan[0]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[1]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[2]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[3]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[4]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[5]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[6]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[7]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[8]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[9]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0 || (c2 = readOnlySpan[10]) >= '{' || (AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jy()[(int)c2 >> 4] & (1 << (c2 & 0xF))) == 0)
				{
					return false;
				}
				if (12 < readOnlySpan.Length || (11 < readOnlySpan.Length && readOnlySpan[11] != '\n'))
				{
					return false;
				}
				Capture(0, start, runtextpos = num + 11);
				return true;
			}
		}

		protected override RegexRunner CreateInstance()
		{
			return new o__dup114();
		}
	}

	internal static readonly M M__dup117 = new M();

	private M()
	{
		pattern = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.p();
		roptions = RegexOptions.None;
		Regex.ValidateMatchTimeout(U.U__dup226);
		internalMatchTimeout = U.U__dup226;
		factory = new o();
		capsize = 1;
	}
}
public sealed class m : IEquatable<m>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o eh = new o();

		public static Func<double?, bool> eI;

		public static Func<double?, double> eu;

		public static Func<double?, bool> eS;

		internal bool o__dup144(double? P_0)
		{
			return P_0.HasValue;
		}

		internal double v(double? P_0)
		{
			return P_0.Value;
		}

		internal bool R(double? P_0)
		{
			return !P_0.HasValue;
		}
	}

	[CompilerGenerated]
	private  IReadOnlyList<double?> Ro;

	public const int Rv = 30;

	public static readonly m RR = new m(Array.Empty<double?>());

	[CompilerGenerated]
	private Type QAx
	{
		[CompilerGenerated]
		get
		{
			return typeof(m);
		}
	}

	public m(IReadOnlyList<double?> P_0)
	{
		Ro = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<double?> v()
	{
		return Ro;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup138(IReadOnlyList<double?> P_0)
	{
		Ro = P_0;
	}

	public m o__dup139(double? P_0)
	{
		List<double?> list = new List<double?>();
		list.AddRange(v().Skip(Math.Max(0, v().Count + 1 - 30)));
		list.Add(P_0);
		return new m(new _003C_003Ez__ReadOnlyList<double?>(list));
	}

	[SpecialName]
	public bool R()
	{
		return v().Count > 0;
	}

	[SpecialName]
	public double? Q()
	{
		if (v().Count <= 0)
		{
			return null;
		}
		IReadOnlyList<double?> readOnlyList = v();
		return readOnlyList[readOnlyList.Count - 1];
	}

	[SpecialName]
	private IEnumerable<double> E()
	{
		return from P_0 in v()
			where P_0.HasValue
			select P_0.Value;
	}

	[SpecialName]
	public double? W()
	{
		if (!E().Any())
		{
			return null;
		}
		return E().Average();
	}

	[SpecialName]
	public double? k()
	{
		double[] array = E().ToArray();
		if (array.Length < 2)
		{
			return null;
		}
		double num = 0.0;
		for (int num2 = 1; num2 < array.Length; num2++)
		{
			num += Math.Abs(array[num2] - array[num2 - 1]);
		}
		return num / (double)(array.Length - 1);
	}

	[SpecialName]
	public double B()
	{
		if (v().Count != 0)
		{
			return 100.0 * (double)Enumerable.Count(v(), (double? P_0) => !P_0.HasValue) / (double)v().Count;
		}
		return 0.0;
	}

	[SpecialName]
	public PingQuality X()
	{
		double? num = Q();
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			if (!(B() >= 5.0) && !(valueOrDefault >= 100.0))
			{
				if (!(valueOrDefault >= 50.0))
				{
					return PingQuality.Good;
				}
				return PingQuality.Fair;
			}
			return PingQuality.Bad;
		}
		return PingQuality.Lost;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ws());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
		if (o__dup140(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup140(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WY());
		P_0.Append(v());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WL());
		P_0.Append(R().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wy());
		P_0.Append(Q().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wr());
		P_0.Append(W().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WT());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wq());
		P_0.Append(B().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wi());
		P_0.Append(X().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(m? P_0, m? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(m? P_0, m? P_1)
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
		return EqualityComparer<Type>.Default.GetHashCode(QAx) * -1521134295 + EqualityComparer<IReadOnlyList<double?>>.Default.GetHashCode(Ro);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as m);
	}

	[CompilerGenerated]
	public bool Equals(m? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QAx == P_0.QAx)
			{
				return EqualityComparer<IReadOnlyList<double?>>.Default.Equals(Ro, P_0.Ro);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public m Z()
	{
		return new m(this);
	}

	[CompilerGenerated]
	private m(m P_0)
	{
		Ro = P_0.Ro;
	}

	[CompilerGenerated]
	public void o__dup141(out IReadOnlyList<double?> P_0)
	{
		P_0 = v();
	}
}

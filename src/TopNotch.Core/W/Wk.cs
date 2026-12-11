using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public sealed class Wk
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  long Oj;

		[CompilerGenerated]
		private  double On;

		[CompilerGenerated]
		private  double OJ;

		[CompilerGenerated]
		private  double Om;

		[CompilerGenerated]
		private Type Qdu
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(long P_0, double P_1, double P_2, double P_3)
		{
			Oj = P_0;
			On = P_1;
			OJ = P_2;
			Om = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public long v()
		{
			return Oj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup169(long P_0)
		{
			Oj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double R()
		{
			return On;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup170(double P_0)
		{
			On = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double Q()
		{
			return OJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(double P_0)
		{
			OJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double E()
		{
			return Om;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(double P_0)
		{
			Om = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jH());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup171(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup171(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.SP());
			P_0.Append(v().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xj());
			P_0.Append(R().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wN());
			P_0.Append(Q().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jU());
			P_0.Append(E().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(Qdu) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Oj)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(On)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(OJ)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(Om);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qdu == P_0.Qdu && EqualityComparer<long>.Default.Equals(Oj, P_0.Oj) && EqualityComparer<double>.Default.Equals(On, P_0.On) && EqualityComparer<double>.Default.Equals(OJ, P_0.OJ))
				{
					return EqualityComparer<double>.Default.Equals(Om, P_0.Om);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o W()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			Oj = P_0.Oj;
			On = P_0.On;
			OJ = P_0.OJ;
			Om = P_0.Om;
		}

		[CompilerGenerated]
		public void o__dup172(out long P_0, out double P_1, out double P_2, out double P_3)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v Oz = new v();

		public static Comparison<WW> OG;

		internal int o(WW P_0, WW P_1)
		{
			return P_1.v().CompareTo(P_0.v());
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string OP;

		internal bool o(string P_0)
		{
			return OP.EndsWith(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	public static readonly IReadOnlyList<string> gW = new _003C_003Ez__ReadOnlyArray<string>(new string[5]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iE(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iW(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ik(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iB(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iX()
	});

	private readonly Dictionary<string, o> gk = new Dictionary<string, o>(StringComparer.OrdinalIgnoreCase);

	private readonly List<WW> gB = new List<WW>();

	private readonly List<string> gX = new List<string>();

	private readonly HashSet<string> gZ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> gN = new List<string>();

	private int gl;

	public const double gC = 30.0;

	private const double gM = 5.0;

	[SpecialName]
	public IReadOnlyList<WW> o__dup162()
	{
		return gB;
	}

	[SpecialName]
	public bool v__dup166()
	{
		return gB.Count > 0;
	}

	[SpecialName]
	public bool R__dup168()
	{
		return gl > 0;
	}

	public IReadOnlyList<string> o__dup163(IReadOnlyList<WE> P_0, double P_1)
	{
		gX.Clear();
		gB.Clear();
		gZ.Clear();
		gl = 0;
		foreach (WE item in P_0)
		{
			gZ.Add(item.o());
			double num = 0.0;
			double num2 = P_1;
			if (gk.TryGetValue(item.o(), out o value))
			{
				double num3 = P_1 - value.R();
				if (item.v() > value.v() && num3 > 0.0)
				{
					num = (double)(item.v() - value.v()) / num3;
				}
				else
				{
					num2 = value.E();
					num = ((P_1 - num2 < 5.0) ? value.Q() : 0.0);
				}
			}
			gk[item.o()] = new o(item.v(), P_1, num, num2);
			if (P_1 - num2 >= 30.0)
			{
				gl++;
			}
			else
			{
				gB.Add(new WW(o__dup164(item.o()), item.v(), num));
			}
		}
		gN.Clear();
		foreach (string key in gk.Keys)
		{
			if (!gZ.Contains(key))
			{
				gN.Add(key);
			}
		}
		foreach (string item2 in gN)
		{
			gk.Remove(item2);
			gX.Add(o__dup164(item2));
		}
		gB.Sort((WW wW2, WW wW) => wW.v().CompareTo(wW2.v()));
		return gX;
	}

	public static string o__dup164(string P_0)
	{
		string fileName = Path.GetFileName(P_0);
		foreach (string item in gW)
		{
			if (fileName.EndsWith(item, StringComparison.OrdinalIgnoreCase))
			{
				string text = fileName;
				int length = item.Length;
				return text.Substring(0, text.Length - length);
			}
		}
		return fileName;
	}

	public static bool v__dup167(string P_0)
	{
		return gW.Any((string value) => P_0.EndsWith(value, StringComparison.OrdinalIgnoreCase));
	}

	public static string o__dup165(long P_0)
	{
		if (P_0 >= 1048576)
		{
			if (P_0 >= 1073741824)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted((double)P_0 / 1073741824.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hj());
				defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hO());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler2.AppendFormatted((double)P_0 / 1048576.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hj());
			defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hd());
			return defaultInterpolatedStringHandler2.ToStringAndClear();
		}
		if (P_0 >= 1024)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler3.AppendFormatted((double)P_0 / 1024.0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.WA());
			defaultInterpolatedStringHandler3.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hf());
			return defaultInterpolatedStringHandler3.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(2, 1);
		defaultInterpolatedStringHandler4.AppendFormatted(P_0);
		defaultInterpolatedStringHandler4.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.hw());
		return defaultInterpolatedStringHandler4.ToStringAndClear();
	}
}

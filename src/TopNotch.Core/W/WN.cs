using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace W;

public sealed class WN
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  long Ho;

		[CompilerGenerated]
		private  long Hv;

		[CompilerGenerated]
		private  double HR;

		[CompilerGenerated]
		private  double HQ;

		[CompilerGenerated]
		private  double HE;

		[CompilerGenerated]
		private  double HW;

		[CompilerGenerated]
		private  bool Hk;

		[CompilerGenerated]
		private Type QdS
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(long P_0, long P_1, double P_2, double P_3, double P_4, double P_5, bool P_6)
		{
			Ho = P_0;
			Hv = P_1;
			HR = P_2;
			HQ = P_3;
			HE = P_4;
			HW = P_5;
			Hk = P_6;
		}

		[SpecialName]
		[CompilerGenerated]
		public long v()
		{
			return Ho;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup217(long P_0)
		{
			Ho = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long R()
		{
			return Hv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(long P_0)
		{
			Hv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double Q()
		{
			return HR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup218(double P_0)
		{
			HR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double E()
		{
			return HQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(double P_0)
		{
			HQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double W()
		{
			return HE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(double P_0)
		{
			HE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public double k()
		{
			return HW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(double P_0)
		{
			HW = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool B()
		{
			return Hk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup219(bool P_0)
		{
			Hk = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jH());
			stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
			if (o__dup220(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup220(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jc());
			P_0.Append(v().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.cZ());
			P_0.Append(R().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jh());
			P_0.Append(Q().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Xj());
			P_0.Append(E().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wN());
			P_0.Append(W().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jU());
			P_0.Append(k().ToString());
			P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jI());
			P_0.Append(B().ToString());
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(QdS) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Ho)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(Hv)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(HR)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(HQ)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(HE)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(HW)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Hk);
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
				if ((object)P_0 != null && QdS == P_0.QdS && EqualityComparer<long>.Default.Equals(Ho, P_0.Ho) && EqualityComparer<long>.Default.Equals(Hv, P_0.Hv) && EqualityComparer<double>.Default.Equals(HR, P_0.HR) && EqualityComparer<double>.Default.Equals(HQ, P_0.HQ) && EqualityComparer<double>.Default.Equals(HE, P_0.HE) && EqualityComparer<double>.Default.Equals(HW, P_0.HW))
				{
					return EqualityComparer<bool>.Default.Equals(Hk, P_0.Hk);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o X()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			Ho = P_0.Ho;
			Hv = P_0.Hv;
			HR = P_0.HR;
			HQ = P_0.HQ;
			HE = P_0.HE;
			HW = P_0.HW;
			Hk = P_0.Hk;
		}

		[CompilerGenerated]
		public void o__dup221(out long P_0, out long P_1, out double P_2, out double P_3, out double P_4, out double P_5, out bool P_6)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W();
			P_5 = k();
			P_6 = B();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v HB = new v();

		public static Comparison<WX> HX;

		internal int o(WX P_0, WX P_1)
		{
			return P_1.v().CompareTo(P_0.v());
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string HZ;

		internal bool o(string P_0)
		{
			return HZ.EndsWith(P_0, StringComparison.OrdinalIgnoreCase);
		}
	}

	public static readonly IReadOnlyList<string> gf = new _003C_003Ez__ReadOnlyArray<string>(new string[30]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fZ(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fl(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fN(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iM(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fC(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iD(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iF(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ix(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ip(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ig(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ia(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.xC(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fE(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fW(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dI(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.du(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ie(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.it(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iw(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.@if(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fX(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dU(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.fB(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iA(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.id(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iO(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iH(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.iU(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ic(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ih()
	});

	public const double gA = 6.0;

	private const double gd = 3.0;

	private readonly Dictionary<string, o> gO = new Dictionary<string, o>(StringComparer.OrdinalIgnoreCase);

	private readonly List<WX> gH = new List<WX>();

	private readonly List<WZ> gU = new List<WZ>();

	private readonly HashSet<string> gc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> gh = new List<string>();

	[SpecialName]
	public IReadOnlyList<WX> o__dup209()
	{
		return gH;
	}

	[SpecialName]
	public bool v__dup213()
	{
		return gH.Count > 0;
	}

	public static bool o__dup210(string P_0)
	{
		return gf.Any((string value) => P_0.EndsWith(value, StringComparison.OrdinalIgnoreCase));
	}

	public IReadOnlyList<WZ> o__dup211(IReadOnlyList<WB> P_0, double P_1)
	{
		gU.Clear();
		gH.Clear();
		gc.Clear();
		foreach (WB item in P_0)
		{
			gc.Add(item.o());
			if (!gO.TryGetValue(item.o(), out o value))
			{
				gO[item.o()] = new o(item.v(), item.v(), P_1, P_1, 0.0, P_1, false);
				continue;
			}
			double num = P_1 - value.E();
			bool flag = item.v() > value.R();
			double num2;
			if (flag && num > 0.0)
			{
				num2 = (double)(item.v() - value.R()) / num;
			}
			else
			{
				num2 = ((P_1 - value.k() < 6.0) ? value.W() : 0.0);
			}
			o o2 = value.X();
			o2.v(item.v());
			o2.v(P_1);
			o2.R(num2);
			o2.Q(flag ? P_1 : value.k());
			o2.o__dup219(value.B() | flag);
			o o3 = o2;
			gO[item.o()] = o3;
			if (!o3.B())
			{
				if (P_1 - o3.Q() > 3.0)
				{
					gO.Remove(item.o());
				}
			}
			else if (P_1 - o3.k() >= 6.0)
			{
				gO.Remove(item.o());
				gU.Add(new WZ(Path.GetFileName(item.o()), item.v(), o3.k() - o3.Q()));
			}
			else
			{
				gH.Add(new WX(Path.GetFileName(item.o()), item.v(), num2, P_1 - o3.Q()));
			}
		}
		gh.Clear();
		foreach (string key in gO.Keys)
		{
			if (!gc.Contains(key))
			{
				gh.Add(key);
			}
		}
		foreach (string item2 in gh)
		{
			gO.Remove(item2);
		}
		gH.Sort((WX wX2, WX wX) => wX.v().CompareTo(wX2.v()));
		return gU;
	}

	[SpecialName]
	public IReadOnlyList<string> R__dup215()
	{
		return gO.Keys.ToList();
	}

	public bool v__dup214(string P_0)
	{
		return gO.ContainsKey(P_0);
	}

	public static string o__dup212(double P_0)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Max(0.0, P_0));
		if (!(timeSpan.TotalHours >= 1.0))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Minutes);
			defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
			defaultInterpolatedStringHandler.AppendFormatted(timeSpan.Seconds, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 3);
		defaultInterpolatedStringHandler2.AppendFormatted((int)timeSpan.TotalHours);
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
		defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.Minutes, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		defaultInterpolatedStringHandler2.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
		defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.Seconds, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.P());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}
}

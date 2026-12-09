using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;

namespace E;

public sealed class EM
{
	[DefaultMember("Item")]
	private sealed class o
	{
		private readonly long[] fS = new long[1024];

		private int fK;

		[CompilerGenerated]
		private int fV;

		[CompilerGenerated]
		private long fs = long.MinValue;

		[SpecialName]
		[CompilerGenerated]
		public int o__dup368()
		{
			return fV;
		}

		[SpecialName]
		[CompilerGenerated]
		private void o__dup369(int P_0)
		{
			fV = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long v()
		{
			return fs;
		}

		[SpecialName]
		[CompilerGenerated]
		private void o__dup370(long P_0)
		{
			fs = P_0;
		}

		[SpecialName]
		public long v(int P_0)
		{
			return fS[P_0];
		}

		public void v(long P_0)
		{
			fS[fK] = P_0;
			fK = (fK + 1) % 1024;
			if (o__dup368() < 1024)
			{
				int num = o__dup368();
				o__dup369(num + 1);
			}
			if (P_0 > v())
			{
				o__dup370(P_0);
			}
		}
	}

	private const int Mp = 1024;

	public const double Mg = 1.0;

	public const double Ma = 2.0;

	private const double Me = 5.0;

	private readonly long Mt;

	private readonly Dictionary<(int Pid, ulong Swapchain), o> Mw = new Dictionary<(int, ulong), o>();

	private readonly object Mf = new object();

	public EM(long P_0)
	{
		if (P_0 <= 0)
		{
			throw new ArgumentOutOfRangeException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Im());
		}
		Mt = P_0;
	}

	[SpecialName]
	public int o__dup364()
	{
		lock (Mf)
		{
			return Mw.Count;
		}
	}

	public void o__dup365(int P_0, ulong P_1, long P_2)
	{
		lock (Mf)
		{
			if (!Mw.TryGetValue((P_0, P_1), out o value))
			{
				value = (Mw[(P_0, P_1)] = new o());
			}
			value.v(P_2);
		}
	}

	public void v()
	{
		lock (Mf)
		{
			Mw.Clear();
		}
	}

	public EC? o__dup366(IReadOnlyCollection<int> P_0, long P_1)
	{
		EC? result = null;
		long num = P_1 - (long)(5.0 * (double)Mt);
		lock (Mf)
		{
			List<(int, ulong)> list = null;
			foreach (var (tuple2, o3) in Mw)
			{
				int item = tuple2.Item1;
				ulong item2 = tuple2.Item2;
				o o4 = o3;
				if (o4.v() < num)
				{
					(list ?? (list = new List<(int, ulong)>())).Add((item, item2));
				}
				else
				{
					if (!P_0.Contains(item))
					{
						continue;
					}
					double? num2 = o__dup367(o4, P_1);
					if (num2.HasValue)
					{
						double valueOrDefault = num2.GetValueOrDefault();
						if (!result.HasValue || valueOrDefault > result.Value.R())
						{
							result = new EC(item, item2, valueOrDefault);
						}
					}
				}
			}
			if (list != null)
			{
				foreach (var item3 in list)
				{
					Mw.Remove(item3);
				}
			}
		}
		return result;
	}

	private double? o__dup367(o P_0, long P_1)
	{
		long val = P_1 - (long)(2.0 * (double)Mt);
		long num = Math.Max(P_0.v(), val);
		long num2 = num - (long)(1.0 * (double)Mt);
		int num3 = 0;
		long num4 = 0L;
		long num5 = 0L;
		for (int i = 0; i < P_0.o__dup368(); i++)
		{
			long num6 = P_0.v(i);
			if (num6 > num2 && num6 <= num)
			{
				if (num3 == 0 || num6 < num4)
				{
					num4 = num6;
				}
				if (num3 == 0 || num6 > num5)
				{
					num5 = num6;
				}
				num3++;
			}
		}
		if (num3 == 0)
		{
			return null;
		}
		double num7 = num - num2;
		if (num3 == 1)
		{
			return (double)(num3 * Mt) / num7;
		}
		double num8 = num5 - num4;
		if (num8 <= 0.0)
		{
			return (double)(num3 * Mt) / num7;
		}
		double num9 = num8 / (double)(num3 - 1);
		double num10 = num - num5;
		return (num10 > num9) ? ((double)(num3 * Mt) / (num8 + num10)) : ((double)((num3 - 1) * Mt) / num8);
	}
}
public sealed class Em : IEquatable<Em>
{
	[CompilerGenerated]
	private  AgentToolKind pc;

	[CompilerGenerated]
	private  string ph;

	[CompilerGenerated]
	private Type QdA
	{
		[CompilerGenerated]
		get
		{
			return typeof(Em);
		}
	}

	public Em(AgentToolKind P_0, string P_1)
	{
		pc = P_0;
		ph = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public AgentToolKind v()
	{
		return pc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(AgentToolKind P_0)
	{
		pc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return ph;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		ph = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.To());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Tv());
		P_0.Append((object?)R());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Em? P_0, Em? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Em? P_0, Em? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(QdA) * -1521134295 + EqualityComparer<AgentToolKind>.Default.GetHashCode(pc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ph);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Em);
	}

	[CompilerGenerated]
	public bool Equals(Em? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QdA == P_0.QdA && EqualityComparer<AgentToolKind>.Default.Equals(pc, P_0.pc))
			{
				return EqualityComparer<string>.Default.Equals(ph, P_0.ph);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Em Q()
	{
		return new Em(this);
	}

	[CompilerGenerated]
	private Em(Em P_0)
	{
		pc = P_0.pc;
		ph = P_0.ph;
	}

	[CompilerGenerated]
	public void o(out AgentToolKind P_0, out string P_1)
	{
		P_0 = v();
		P_1 = R();
	}
}

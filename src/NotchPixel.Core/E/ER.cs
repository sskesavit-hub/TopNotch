using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;

namespace E;

public static class ER
{
	public static bool o(string? appId, out Guid P_1, out string P_2)
	{
		P_1 = Guid.Empty;
		P_2 = AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		if (string.IsNullOrEmpty(appId) || appId[0] != '{')
		{
			return false;
		}
		int num = appId.IndexOf('}');
		if (num < 2 || num + 2 >= appId.Length || appId[num + 1] != '\\')
		{
			return false;
		}
		if (!Guid.TryParse(appId.AsSpan(1, num - 1), out P_1))
		{
			return false;
		}
		P_2 = appId.Substring(num + 2);
		return P_2.Length > 0;
	}

	public static bool o(string? P_0)
	{
		if (!string.IsNullOrWhiteSpace(P_0) && P_0.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.OrdinalIgnoreCase) && P_0.IndexOfAny(Path.GetInvalidPathChars()) < 0)
		{
			return Path.IsPathFullyQualified(P_0);
		}
		return false;
	}
}
public sealed class Er
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o dX = new o();

		public static Func<Ey, int> dZ;

		public static Func<Ey, DateTimeOffset> dN;

		public static Func<Ey, bool> dl;

		public static Func<Ey, bool> dC;

		public static Func<Ey, DateTimeOffset> dM;

		public static Func<Ey, DateTimeOffset> dD;

		public static Func<Ey, bool> dF;

		internal int o__dup519(Ey P_0)
		{
			return P_0.M();
		}

		internal DateTimeOffset v(Ey P_0)
		{
			return P_0.B();
		}

		internal bool R(Ey P_0)
		{
			return P_0.E() != AgentState.Listening;
		}

		internal bool Q(Ey P_0)
		{
			return P_0.E() == AgentState.Waiting;
		}

		internal DateTimeOffset E(Ey P_0)
		{
			return P_0.B();
		}

		internal DateTimeOffset W(Ey P_0)
		{
			return P_0.B();
		}

		internal bool k(Ey P_0)
		{
			AgentState agentState = P_0.E();
			if ((uint)(agentState - 1) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public IReadOnlyCollection<string> dx;

		internal int o(Ey P_0)
		{
			return Er.o__dup515(P_0, dx);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public EL dp;

		public Ey dg;

		internal bool o(Ey P_0)
		{
			if (P_0.v() == dp.v())
			{
				return P_0.R() == dp.R();
			}
			return false;
		}

		internal bool v(Ey P_0)
		{
			return (object)P_0 != dg;
		}
	}

	public static readonly TimeSpan xb = TimeSpan.FromSeconds(4L);

	public static readonly TimeSpan xj = TimeSpan.FromMinutes(10L);

	public static readonly TimeSpan xn = TimeSpan.FromHours(3);

	public const int xJ = 8;

	public static readonly Er xm = new Er(Array.Empty<Ey>());

	[CompilerGenerated]
	private readonly IReadOnlyList<Ey> xz;

	public Ey? Qda => v__dup518().FirstOrDefault((Ey P_0) => P_0.E() != AgentState.Listening);

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Ey> o__dup513()
	{
		return xz;
	}

	private Er(IReadOnlyList<Ey> P_0)
	{
		xz = P_0;
	}

	[SpecialName]
	public IReadOnlyList<Ey> v__dup518()
	{
		List<Ey> list = new List<Ey>();
		list.AddRange(from P_0 in o__dup513()
			orderby P_0.M(), P_0.B() descending
			select P_0);
		return new _003C_003Ez__ReadOnlyList<Ey>(list);
	}

	[SpecialName]
	public bool Q()
	{
		return o__dup513().Any((Ey P_0) => P_0.E() == AgentState.Waiting);
	}

	public IReadOnlyList<Ey> o__dup514(IReadOnlyCollection<string>? unseen)
	{
		List<Ey> list = new List<Ey>();
		list.AddRange(from P_0 in o__dup513()
			orderby o__dup515(P_0, unseen), P_0.B() descending
			select P_0);
		return new _003C_003Ez__ReadOnlyList<Ey>(list);
	}

	private static int o__dup515(Ey P_0, IReadOnlyCollection<string>? unseen)
	{
		switch (P_0.E())
		{
		case AgentState.Waiting:
			return 0;
		case AgentState.Error:
			return 1;
		case AgentState.Done:
			return 2;
		case AgentState.Listening:
			if (unseen != null && unseen.Contains(P_0.l()))
			{
				return 2;
			}
			break;
		case AgentState.Working:
			return 3;
		case AgentState.Unknown:
			return 4;
		}
		return 5;
	}

	public Er o__dup516(EL P_0, DateTimeOffset P_1)
	{
		if (P_0.R().Length == 0)
		{
			return this;
		}
		Ey dg = o__dup513().FirstOrDefault((Ey ey) => ey.v() == P_0.v() && ey.R() == P_0.R());
		IEnumerable<Ey> enumerable = from ey in o__dup513()
			where (object)ey != dg
			select ey;
		if (P_0.E() == AgentSignalKind.End)
		{
			List<Ey> list = new List<Ey>();
			list.AddRange(enumerable);
			return new Er(new _003C_003Ez__ReadOnlyList<Ey>(list));
		}
		AgentState agentState;
		switch (P_0.E())
		{
		case AgentSignalKind.Start:
		case AgentSignalKind.Idle:
			agentState = AgentState.Listening;
			break;
		case AgentSignalKind.Prompt:
		case AgentSignalKind.Tool:
			agentState = AgentState.Working;
			break;
		case AgentSignalKind.Waiting:
			agentState = AgentState.Waiting;
			break;
		case AgentSignalKind.Done:
			agentState = AgentState.Done;
			break;
		default:
			agentState = AgentState.Error;
			break;
		}
		AgentState agentState2 = agentState;
		DateTimeOffset dateTimeOffset = (((object)dg != null && dg.E() == agentState2) ? dg.k() : P_1);
		string text;
		if (P_0.W().Length > 0)
		{
			text = P_0.W();
		}
		else
		{
			text = (((object)dg != null && dg.E() == agentState2) ? dg.W() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
		}
		string text2 = ((P_0.Q().Length > 0) ? P_0.Q() : (dg?.Q() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		string text3 = ((P_0.B().Length > 0) ? P_0.B() : (dg?.Z() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		Ey element = new Ey(P_0.v(), P_0.R(), text2, agentState2, text, dateTimeOffset, P_1, P_0.k() ?? dg?.X(), text3, (P_0.X().Length > 0) ? P_0.X() : (dg?.N() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ()));
		IEnumerable<Ey> collection = (from ey in enumerable.Append(element)
			orderby ey.B() descending
			select ey).Take(8);
		List<Ey> list2 = new List<Ey>();
		list2.AddRange(collection);
		return new Er(new _003C_003Ez__ReadOnlyList<Ey>(list2));
	}

	public Er o__dup517(DateTimeOffset P_0)
	{
		bool flag = false;
		List<Ey> list = new List<Ey>(o__dup513().Count);
		foreach (Ey item in o__dup513())
		{
			if (P_0 - item.B() > xn)
			{
				flag = true;
				continue;
			}
			Ey ey = item;
			if ((object)ey == null)
			{
				goto IL_0148;
			}
			AgentState agentState = ey.E();
			Ey ey3;
			if (agentState != AgentState.Working)
			{
				if (agentState != AgentState.Done || !(P_0 - item.k() >= xb))
				{
					goto IL_0148;
				}
				Ey ey2 = item.D();
				ey2.o(AgentState.Listening);
				ey2.o(P_0);
				ey2.R(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
				ey3 = ey2;
			}
			else
			{
				if (!(P_0 - item.B() >= xj))
				{
					goto IL_0148;
				}
				Ey ey4 = item.D();
				ey4.o(AgentState.Unknown);
				ey4.o(P_0);
				ey3 = ey4;
			}
			goto IL_0150;
			IL_0148:
			ey3 = item;
			goto IL_0150;
			IL_0150:
			Ey ey5 = ey3;
			flag |= (object)ey5 != item;
			list.Add(ey5);
		}
		if (!flag)
		{
			return this;
		}
		return new Er(list);
	}

	public Er E()
	{
		List<Ey> list = new List<Ey>();
		list.AddRange(o__dup513().Where((Ey P_0) =>
		{
			AgentState agentState = P_0.E();
			return (uint)(agentState - 1) <= 1u;
		}));
		return new Er(new _003C_003Ez__ReadOnlyList<Ey>(list));
	}
}

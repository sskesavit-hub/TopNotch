using System.Collections.Generic;
using NotchPixel.Core.Rules;

namespace R;

public static class RX
{
	public const int Ww = -1;

	private const int Wf = -2005270524;

	private const int WA = -2147467262;

	public static int o(IReadOnlyList<RB> P_0, bool P_1 = true)
	{
		int num = -1;
		for (int i = 0; i < P_0.Count; i++)
		{
			RB rB = P_0[i];
			if (rB.v())
			{
				if (!rB.o())
				{
					return i;
				}
				if (P_1 && num == -1)
				{
					num = i;
				}
			}
		}
		return num;
	}

	public static bool o(int P_0)
	{
		if (P_0 == -2147467262 || P_0 == -2005270524)
		{
			return true;
		}
		return false;
	}
}
public static class Rx
{
	public static RF o(RD P_0)
	{
		bool flag = P_0.o() == Cover.Fullscreen;
		bool flag2 = P_0.v() == RuleBehaviour.Game || (!P_0.v().HasValue && P_0.R());
		bool flag3 = P_0.Q() && !P_0.v().HasValue;
		bool flag4 = P_0.k();
		RuleBehaviour? ruleBehaviour;
		if (flag4)
		{
			ruleBehaviour = P_0.v();
			bool flag5 = ((!ruleBehaviour.HasValue || ruleBehaviour == RuleBehaviour.Game) ? true : false);
			flag4 = flag5;
		}
		bool flag6 = flag4;
		bool flag7 = (P_0.l() & flag) && !P_0.v().HasValue;
		bool flag8 = !P_0.Z() && (flag2 | flag3 | flag6 | flag7) && P_0.E() && P_0.W();
		ruleBehaviour = P_0.v();
		if (ruleBehaviour.HasValue)
		{
			RuleBehaviour valueOrDefault = ruleBehaviour.GetValueOrDefault();
			if ((uint)valueOrDefault <= 1u)
			{
				flag4 = true;
				goto IL_01ea;
			}
		}
		flag4 = false;
		goto IL_01ea;
		IL_01ea:
		bool flag9 = flag4;
		bool flag10 = !P_0.X() && (P_0.N() || P_0.v() == RuleBehaviour.Hide || (flag && !flag8 && P_0.B() && !flag9) || (P_0.Z() && (flag | flag2)));
		return new RF(flag8 && !P_0.X(), P_0.v() == RuleBehaviour.Slim, (P_0.o() == Cover.Covered || (flag && !flag8)) && P_0.v() != RuleBehaviour.Normal, flag10);
	}
}

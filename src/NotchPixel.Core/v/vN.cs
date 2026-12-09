using System;
using System.Collections.Generic;
using NotchPixel.Core.Taskbar;
using NotchPixel.Core.Widgets;

namespace v;

public static class vN
{
	public static AirBand o(int P_0)
	{
		if (P_0 <= 200)
		{
			if (P_0 <= 100)
			{
				if (P_0 <= 50)
				{
					return AirBand.Good;
				}
				return AirBand.Moderate;
			}
			if (P_0 <= 150)
			{
				return AirBand.SensitiveGroups;
			}
			return AirBand.Unhealthy;
		}
		if (P_0 <= 300)
		{
			return AirBand.VeryUnhealthy;
		}
		return AirBand.Hazardous;
	}
}
public static class vn
{
	public const float Ef = 10f;

	public const float EA = 2f;

	public static vj o(IReadOnlyList<vi> P_0)
	{
		List<vb> list = new List<vb>(P_0.Count);
		float num = 10f;
		for (int i = 0; i < P_0.Count; i++)
		{
			if (i > 0)
			{
				num += 2f;
			}
			list.Add(new vb(P_0[i], num));
			num += P_0[i].v();
		}
		return new vj(list, num + 10f);
	}

	public static int o(vj P_0, float P_1)
	{
		for (int i = 0; i < P_0.v().Count; i++)
		{
			vb vb2 = P_0.v()[i];
			if (!(P_1 < vb2.v()) && !(P_1 >= vb2.v() + vb2.o().v()))
			{
				if (vb2.o().o() != TaskbarSlotKind.Divider)
				{
					return i;
				}
				return -1;
			}
		}
		return -1;
	}

	public static float o(float P_0, float P_1)
	{
		return MathF.Max(0f, (P_0 - P_1) / 2f);
	}
}

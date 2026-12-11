using System;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace v;

public static class vE
{
	public const float Rc = 19f;

	public const float Rh = 28f;

	public const float RI = 3f;

	private const float Ru = 12f;

	private const float RS = 7f;

	public static vQ o(float P_0, float P_1, float P_2)
	{
		float num = P_0 - 12f;
		float num2 = P_1 - 7f - 3f * Math.Clamp(P_2, 0f, 1f);
		return new vQ(num, num2, num + 19f, num2 + 19f);
	}

	public static vQ o(float P_0, float P_1, vQ P_2)
	{
		vQ vQ2 = o(P_0, P_1, 0f);
		vQ vQ3 = o(P_0, P_1, 1f);
		return new vQ(vQ2.o() - 4.5f, vQ3.v() - 4.5f, vQ2.R() + 4.5f, vQ2.Q() + 4.5f).v(P_2);
	}
}
public static class ve
{
	public const string Qa = "minimal";

	public const string Qe = "colourful";

	private static volatile WeatherStyle Qt;

	[SpecialName]
	public static WeatherStyle o()
	{
		return Qt;
	}

	[SpecialName]
	public static void o(WeatherStyle P_0)
	{
		Qt = P_0;
	}

	public static WeatherStyle o(string? P_0)
	{
		if (!string.Equals(P_0?.Trim(), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XG(), StringComparison.OrdinalIgnoreCase))
		{
			return WeatherStyle.Minimal;
		}
		return WeatherStyle.Colourful;
	}

	public static string v(WeatherStyle P_0)
	{
		if (P_0 != WeatherStyle.Minimal)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XG();
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.XP();
	}
}

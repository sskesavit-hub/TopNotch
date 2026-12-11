using System;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Rules;

namespace R;

public static class Ra
{
	public const string kX = "black";

	public const string kZ = "glass";

	public const string kN = "none";

	public static StripBackground o(string? P_0)
	{
		string text = P_0?.Trim().ToLowerInvariant();
		if (!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.af()))
		{
			if (text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aA())
			{
				return StripBackground.None;
			}
			return StripBackground.Black;
		}
		return StripBackground.Glass;
	}

	public static string o(StripBackground P_0)
	{
		return P_0 switch
		{
			StripBackground.Glass => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.af(), 
			StripBackground.None => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aA(), 
			_ => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.QR(), 
		};
	}

	public static IslandSurface o(StripBackground P_0, bool P_1, bool P_2, bool P_3, bool P_4)
	{
		if ((P_2 & P_3) && P_0 == StripBackground.None)
		{
			return IslandSurface.Clear;
		}
		if (P_1 && (P_2 | P_4) && P_0 != StripBackground.Glass)
		{
			return IslandSurface.Black;
		}
		return IslandSurface.Theme;
	}

	public static bool o(StripBackground P_0, bool P_1, bool P_2)
	{
		if (P_1 | P_2)
		{
			return P_0 == StripBackground.Glass;
		}
		return true;
	}
}
public static class RA
{
	public const int kO = 100;

	public static float o(int P_0)
	{
		return (float)Math.Clamp(P_0, 0, 100) / 100f;
	}

	public static float o(float P_0, float P_1, float P_2, bool P_3, float P_4)
	{
		float num = Math.Clamp(P_4, 0f, 1f);
		float num2 = P_0 / 2f * num;
		float num3 = P_2 * num;
		if (P_3)
		{
			num2 = MathF.Min(num2, num3);
		}
		return num2 + (num3 - num2) * Math.Clamp(P_1, 0f, 1f);
	}

	public static float o(float P_0, float P_1, float P_2)
	{
		return MathF.Max(P_0, P_1 - P_2);
	}
}

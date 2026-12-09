using System;

namespace W;

public static class Wg
{
	public static double o(Wp P_0)
	{
		return 0.2126 * o(P_0.o()) + 0.7152 * o(P_0.v()) + 0.0722 * o(P_0.R());
	}

	public static double o(Wp P_0, Wp P_1)
	{
		double num = o(P_0) + 0.05;
		double num2 = o(P_1) + 0.05;
		if (!(num > num2))
		{
			return num2 / num;
		}
		return num / num2;
	}

	public static Wp o(Wp P_0, Wp P_1, double P_2)
	{
		return new Wp((byte)Math.Round((double)(int)P_0.o() + (double)(P_1.o() - P_0.o()) * P_2), (byte)Math.Round((double)(int)P_0.v() + (double)(P_1.v() - P_0.v()) * P_2), (byte)Math.Round((double)(int)P_0.R() + (double)(P_1.R() - P_0.R()) * P_2));
	}

	private static double o(byte P_0)
	{
		double num = (double)(int)P_0 / 255.0;
		if (!(num <= 0.04045))
		{
			return Math.Pow((num + 0.055) / 1.055, 2.4);
		}
		return num / 12.92;
	}
}

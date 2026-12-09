using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Rules;

namespace R;

public static class RW
{
	public static string o(string? input)
	{
		if (string.IsNullOrWhiteSpace(input))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
		string text = input.Trim();
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (text.EndsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.pA(), StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			text = text2.Substring(0, text2.Length - 4);
		}
		return text.ToLowerInvariant();
	}

	public static RuleBehaviour? o(IEnumerable<(string? Process, RuleBehaviour Behaviour)> rules, string P_1)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return null;
		}
		string text = o(P_1);
		if (text.Length == 0)
		{
			return null;
		}
		foreach (var (input, value) in rules)
		{
			if (o(input) == text)
			{
				return value;
			}
		}
		return null;
	}
}
public sealed class Rw
{
	private readonly int kp;

	private readonly double kg;

	private double ka;

	private float ke;

	private float kt;

	private bool kw;

	public Rw(int P_0, int P_1, int P_2)
	{
		if (P_0 <= 0 || P_2 <= 0)
		{
			throw new ArgumentOutOfRangeException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aH());
		}
		if (P_1 <= 0)
		{
			throw new ArgumentOutOfRangeException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.aU());
		}
		kp = P_1;
		kg = (double)P_0 / (double)P_2;
	}

	public float[] o(ReadOnlySpan<float> P_0)
	{
		int num = P_0.Length / kp;
		if (num == 0)
		{
			return Array.Empty<float>();
		}
		List<float> list = new List<float>((int)((double)num / kg + 2.0) * 2);
		while (true)
		{
			int num2 = (int)Math.Floor(ka);
			float num3 = (float)(ka - (double)num2);
			if (num2 > num - 1 || (num2 == num - 1 && num3 > 1E-06f))
			{
				break;
			}
			if (num2 < 0 && !kw)
			{
				ka = 0.0;
				continue;
			}
			float num4;
			float num5;
			if (num2 >= 0)
			{
				(num4, num5) = o(P_0, num2);
			}
			else
			{
				float num6 = ke;
				float num7 = kt;
				num5 = num7;
				num4 = num6;
			}
			float num8;
			float num9;
			if (num3 > 1E-06f)
			{
				(num8, num9) = o(P_0, num2 + 1);
			}
			else
			{
				float num10 = num4;
				float num7 = num5;
				num9 = num7;
				num8 = num10;
			}
			list.Add(num4 + (num8 - num4) * num3);
			list.Add(num5 + (num9 - num5) * num3);
			ka += kg;
		}
		(float, float) tuple3 = o(P_0, num - 1);
		ke = tuple3.Item1;
		kt = tuple3.Item2;
		kw = true;
		ka -= num;
		return list.ToArray();
	}

	private (float Left, float Right) o(ReadOnlySpan<float> P_0, int P_1)
	{
		int num = P_1 * kp;
		if (kp != 1)
		{
			return (Left: P_0[num], Right: P_0[num + 1]);
		}
		return (Left: P_0[num], Right: P_0[num]);
	}
}

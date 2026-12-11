using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Widgets;

namespace o;

public static class j
{
	private const string vV = "windows.data.bluelightreduction.bluelightreductionstate";

	private const string vs = "windows.data.bluelightreduction.bluelightreductionstateperdevice";

	[SpecialName]
	private static ReadOnlySpan<byte> o()
	{
		return new byte[4] { 67, 66, 1, 0 };
	}

	[SpecialName]
	private static ReadOnlySpan<byte> v()
	{
		return new byte[4] { 10, 2, 1, 0 };
	}

	[SpecialName]
	private static ReadOnlySpan<byte> R()
	{
		return new byte[2] { 42, 6 };
	}

	[SpecialName]
	private static ReadOnlySpan<byte> Q()
	{
		return new byte[3] { 42, 43, 14 };
	}

	[SpecialName]
	private static ReadOnlySpan<byte> E()
	{
		return new byte[2] { 16, 0 };
	}

	public static b? o(ReadOnlySpan<byte> P_0)
	{
		int num = 0;
		if (!o(P_0, ref num, o()) || !o(P_0, ref num, v()))
		{
			return null;
		}
		if (o(P_0, ref num, R()))
		{
			long? num2 = o(P_0, ref num);
			if (num2.HasValue)
			{
				long valueOrDefault = num2.GetValueOrDefault();
				if (o(P_0, ref num, Q()))
				{
					num2 = o(P_0, ref num);
					if (num2.HasValue)
					{
						long valueOrDefault2 = num2.GetValueOrDefault();
						if (valueOrDefault2 > P_0.Length - num)
						{
							return null;
						}
						ReadOnlySpan<byte> span = P_0.Slice(num, (int)valueOrDefault2);
						if (!span.StartsWith(o()))
						{
							return null;
						}
						return new b(span.Slice(o().Length).StartsWith(E()), valueOrDefault);
					}
				}
				return null;
			}
		}
		return null;
	}

	public static b? o(IEnumerable<byte[]?> records)
	{
		b? result = null;
		foreach (byte[] record in records)
		{
			if (record == null)
			{
				continue;
			}
			b? b2 = o(record);
			if (!b2.HasValue)
			{
				continue;
			}
			b valueOrDefault = b2.GetValueOrDefault();
			if (result.HasValue)
			{
				b valueOrDefault2 = result.GetValueOrDefault();
				if (valueOrDefault.v() <= valueOrDefault2.v())
				{
					continue;
				}
			}
			result = valueOrDefault;
		}
		return result;
	}

	public static string[] o(IEnumerable<string> P_0)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (string item in P_0)
		{
			int num = item.IndexOf('$');
			if (num >= 0)
			{
				string text = item.Substring(num + 1);
				if (text.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wc(), StringComparison.OrdinalIgnoreCase))
				{
					list.Add(item + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ES() + text);
				}
				else if (text.Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Wh(), StringComparison.OrdinalIgnoreCase))
				{
					list2.Add(item + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ES() + text);
				}
			}
		}
		List<string> list3 = list2;
		int num2 = 0;
		string[] array = new string[list.Count + list3.Count];
		Span<string> span = CollectionsMarshal.AsSpan(list);
		span.CopyTo(new Span<string>(array).Slice(num2, span.Length));
		num2 += span.Length;
		Span<string> span2 = CollectionsMarshal.AsSpan(list3);
		span2.CopyTo(new Span<string>(array).Slice(num2, span2.Length));
		num2 += span2.Length;
		return array;
	}

	private static bool o(ReadOnlySpan<byte> P_0, ref int P_1, ReadOnlySpan<byte> P_2)
	{
		if (!P_0.Slice(P_1).StartsWith(P_2))
		{
			return false;
		}
		P_1 += P_2.Length;
		return true;
	}

	private static long? o(ReadOnlySpan<byte> P_0, ref int P_1)
	{
		long num = 0L;
		for (int num2 = 0; num2 < 9; num2++)
		{
			if (P_1 >= P_0.Length)
			{
				break;
			}
			byte b2 = P_0[P_1++];
			num |= (long)(b2 & 0x7F) << 7 * num2;
			if ((b2 & 0x80) == 0)
			{
				return num;
			}
		}
		return null;
	}
}
public sealed class J
{
	public const float vT = 8f;

	public const float vq = 0.016f;

	private const double vi = 120.0;

	private readonly Random vb;

	private PetAction vj;

	private double vn;

	private double vJ;

	private float vm = 0.5f;

	private float vz;

	private bool vG = true;

	private double vP = double.NaN;

	public J(int P_0 = 1)
	{
		vb = new Random(P_0);
	}

	public n o(double P_0)
	{
		if (double.IsNaN(vP))
		{
			o(PetAction.Sit, P_0, 2.0, 4.0);
		}
		else if (P_0 - vP > 120.0)
		{
			o(PetAction.Sleep, P_0, 20.0, 50.0);
		}
		vP = P_0;
		for (int num = 0; num < 16; num++)
		{
			if (!(P_0 >= vJ))
			{
				break;
			}
			R(vJ);
		}
		return v(P_0);
	}

	private n v(double P_0)
	{
		double num = P_0 - vn;
		int num2 = (int)(num * 8.0);
		return vj switch
		{
			PetAction.Walk => new n(o(num2), vG, PetAction.Walk, num2 % 4), 
			PetAction.Sleep => new n(vm, vG, PetAction.Sleep, (int)(num / 0.8) % 3), 
			_ => new n(vm, vG, vj, (num2 % 23 == 11) ? 1 : 0), 
		};
	}

	private float o(int P_0)
	{
		float num = Math.Min((float)P_0 * 0.016f, Math.Abs(vz - vm));
		if (!vG)
		{
			return vm - num;
		}
		return vm + num;
	}

	private void R(double P_0)
	{
		if (vj == PetAction.Walk)
		{
			vm = vz;
		}
		double num = vb.NextDouble();
		switch (vj)
		{
		case PetAction.Sleep:
			o(PetAction.Sit, P_0, 2.0, 4.0);
			return;
		case PetAction.Walk:
			o((num < 0.5) ? PetAction.Look : PetAction.Sit, P_0, 2.0, 5.0);
			return;
		}
		if (num < 0.55)
		{
			Q(P_0);
		}
		else if (num < 0.7)
		{
			o(PetAction.Look, P_0, 2.0, 4.0);
		}
		else if (num < 0.86)
		{
			o(PetAction.Sit, P_0, 3.0, 6.0);
		}
		else
		{
			o(PetAction.Sleep, P_0, 20.0, 50.0);
		}
	}

	private void o(PetAction P_0, double P_1, double P_2, double P_3)
	{
		vj = P_0;
		vn = P_1;
		vJ = P_1 + P_2 + vb.NextDouble() * (P_3 - P_2);
		if (P_0 == PetAction.Look && vb.NextDouble() < 0.5)
		{
			vG = !vG;
		}
	}

	private void Q(double P_0)
	{
		float num;
		do
		{
			num = (float)vb.NextDouble();
		}
		while (Math.Abs(num - vm) < 0.25f);
		vz = num;
		vG = num > vm;
		vj = PetAction.Walk;
		vn = P_0;
		double num2 = Math.Ceiling(Math.Abs(num - vm) / 0.016f);
		vJ = P_0 + num2 / 8.0;
	}
}

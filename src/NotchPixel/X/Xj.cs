using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using Z;

namespace X;

internal static class Xj
{
	public static readonly bool vSD = true;
}
internal static class XJ
{
	private const int vSg = 2;

	private const int vSa = 4;

	private static readonly HashSet<string> vSe = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZH(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZU(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZc(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZh(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZu(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZS(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZV(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZs()
	};

	[DllImport("iphlpapi.dll", EntryPoint = "GetExtendedTcpTable", SetLastError = true)]
	private static extern uint o(nint P_0, ref int P_1, bool P_2, int P_3, int P_4, uint P_5);

	public static int? o(IPEndPoint? P_0, int P_1)
	{
		if (P_0 == null || !IPAddress.IsLoopback(P_0.Address))
		{
			return null;
		}
		try
		{
			return o(P_0.Port, P_1);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZd() + ex.Message);
			return null;
		}
	}

	public static int? o(int P_0)
	{
		try
		{
			return R(P_0);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZd() + ex.Message);
			return null;
		}
	}

	private static int? o(int P_0, int P_1)
	{
		int cb = 0;
		o(0, ref cb, false, 2, 4, 0u);
		nint num = Marshal.AllocHGlobal(cb);
		try
		{
			if (o(num, ref cb, false, 2, 4, 0u) != 0)
			{
				return null;
			}
			int num2 = Marshal.ReadInt32(num);
			for (int i = 0; i < num2; i++)
			{
				nint num3 = num + 4 + i * 24;
				int num4 = v(Marshal.ReadInt32(num3 + 8));
				int num5 = v(Marshal.ReadInt32(num3 + 16));
				if (num4 == P_0 && num5 == P_1)
				{
					return Marshal.ReadInt32(num3 + 20);
				}
			}
			return null;
		}
		finally
		{
			Marshal.FreeHGlobal(num);
		}
	}

	private static int v(int P_0)
	{
		return ((P_0 & 0xFF) << 8) | ((P_0 >> 8) & 0xFF);
	}

	private static int? R(int P_0)
	{
		Dictionary<int, (int, string)> dictionary = ZF.o__dup100280();
		int num = P_0;
		for (int i = 0; i < 10; i++)
		{
			if (!dictionary.TryGetValue(num, out var value))
			{
				return null;
			}
			if (!vSe.Contains(value.Item2))
			{
				return num;
			}
			if (value.Item1 == num || value.Item1 <= 4)
			{
				return null;
			}
			num = value.Item1;
		}
		return null;
	}
}

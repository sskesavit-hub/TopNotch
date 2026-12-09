using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using Q;
using W;

namespace Z;

internal static class ZN
{
	private const int vsj = 1352;

	private const int vsn = 8;

	private const int vsJ = 1128;

	private const int vsm = 1152;

	private const int vsz = 1156;

	private const int vsG = 1208;

	private const int vsP = 1280;

	private static bool vYo;

	public unsafe static IReadOnlyList<QY> o()
	{
		int num = o(out var num2);
		if (num != 0)
		{
			if (!vYo)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCU());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			vYo = true;
			return Array.Empty<QY>();
		}
		try
		{
			uint num3 = *(uint*)num2;
			QY[] array = new QY[num3];
			for (int i = 0; i < num3; i++)
			{
				byte* ptr = (byte*)(num2 + 8 + (nint)((long)i * 1352L));
				byte b = ptr[1152];
				array[i] = new QY(*(ulong*)ptr, ((uint*)ptr)[282], (b & 1) != 0, (b & 2) != 0, ((int*)ptr)[289] == 1, ((ulong*)ptr)[151], ((ulong*)ptr)[160]);
			}
			return array;
		}
		finally
		{
			o(num2);
		}
	}

	[DllImport("iphlpapi.dll", EntryPoint = "GetIfTable2")]
	private static extern int o(out nint P_0);

	[DllImport("iphlpapi.dll", EntryPoint = "FreeMibTable")]
	private static extern void o(nint P_0);
}
internal static class Zn
{
	private struct o
	{
		public uint QQz;

		public uint QQG;

		public nint QQP;
	}

	private const uint vjB = 66u;

	private const uint vjX = 4162u;

	private const uint vjZ = 1u;

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
	private static extern bool o__dup100610(uint P_0, uint P_1, ref o P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
	private static extern bool o__dup100611(uint P_0, uint P_1, out bool P_2, uint P_3);

	public static int o__dup100612()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDv());
			return (registryKey?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDR()) is int num && num >= 100 && num <= 225) ? num : 100;
		}
		catch (Exception ex) when ((ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDQ() + ex.Message);
			return 100;
		}
	}

	public static bool v()
	{
		o o2 = new o
		{
			QQz = (uint)Marshal.SizeOf<o>()
		};
		if (o__dup100610(66u, o2.QQz, ref o2, 0u))
		{
			return (o2.QQG & 1) != 0;
		}
		return false;
	}

	public static bool R()
	{
		if (o__dup100611(4162u, 0u, out var flag, 0u))
		{
			return !flag;
		}
		return false;
	}
}

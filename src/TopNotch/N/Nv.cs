using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace N;

internal static class Nv
{
	private struct o
	{
		public int Qab;

		public int Qaj;

		public uint Qan;

		public int QaJ;
	}

	private struct v
	{
		public int Qam;

		public nint Qaz;

		public int QaG;
	}

	private const int vmC = 20;

	private const int vmM = 33;

	private const int vmD = 38;

	private const int vmF = 2;

	private const int vmx = 3;

	private const int vmp = 4;

	private const int vmg = 19;

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
	private static extern int o__dup100614(nint P_0, int P_1, ref int P_2, int P_3);

	[DllImport("user32.dll", EntryPoint = "SetWindowCompositionAttribute")]
	private static extern int o__dup100615(nint P_0, ref v P_1);

	[SpecialName]
	public static bool o__dup100616()
	{
		return Environment.OSVersion.Version.Build >= 22000;
	}

	[SpecialName]
	private static bool v__dup100618()
	{
		return Environment.OSVersion.Version.Build >= 22621;
	}

	public static bool o__dup100617(Window P_0, uint P_1)
	{
		if (!(PresentationSource.FromVisual(P_0) is HwndSource hwndSource))
		{
			return false;
		}
		hwndSource.CompositionTarget.BackgroundColor = Colors.Transparent;
		nint handle = hwndSource.Handle;
		int num = 1;
		o__dup100614(handle, 20, ref num, 4);
		if (o__dup100616())
		{
			int num2 = 2;
			o__dup100614(handle, 33, ref num2, 4);
		}
		if (v__dup100618())
		{
			int num3 = 3;
			if (o__dup100614(handle, 38, ref num3, 4) == 0)
			{
				return true;
			}
		}
		o structure = new o
		{
			Qab = 4,
			Qaj = 2,
			Qan = P_1
		};
		int num4 = Marshal.SizeOf<o>();
		nint num5 = Marshal.AllocHGlobal(num4);
		try
		{
			Marshal.StructureToPtr(structure, num5, fDeleteOld: false);
			v v2 = new v
			{
				Qam = 19,
				Qaz = num5,
				QaG = num4
			};
			return o__dup100615(handle, ref v2) != 0;
		}
		finally
		{
			Marshal.FreeHGlobal(num5);
		}
	}
}

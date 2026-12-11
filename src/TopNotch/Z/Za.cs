using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace Z;

internal static class Za
{
	private struct o
	{
		public Guid QRr;

		public uint QRT;
	}

	[ComImport]
	[Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface v
	{
		int o(out uint P_0);

		int o(uint P_0, out o P_1);

		int o(ref o P_0, nint P_1);

		int v(ref o P_0, nint P_1);

		int o();
	}

	[ComImport]
	[Guid("0000010b-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface R
	{
		void o(out Guid P_0);

		[PreserveSig]
		int o();

		void o([MarshalAs(UnmanagedType.LPWStr)] string P_0, int P_1);

		void o([MarshalAs(UnmanagedType.LPWStr)] string P_0, [MarshalAs(UnmanagedType.Bool)] bool P_1);

		void o([MarshalAs(UnmanagedType.LPWStr)] string P_0);

		void o([MarshalAs(UnmanagedType.LPWStr)] out string P_0);
	}

	[ComImport]
	[Guid("00021401-0000-0000-C000-000000000046")]
	private class Q
	{
	}

	private static readonly Guid vyQ = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCP());

	private const uint vyE = 5u;

	private const int vyW = 32;

	private const int vyk = 2;

	private static IEnumerable<string> o__dup100003()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
		yield return Path.Combine(folderPath, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYP());
		yield return Path.Combine(folderPath, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLo());
		yield return Path.Combine(folderPath, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLv());
		yield return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLR());
	}

	public static void v__dup100005()
	{
		foreach (string item in o__dup100003())
		{
			if (File.Exists(item))
			{
				try
				{
					o__dup100004(item);
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCG() + Path.GetFileName(item) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z() + ex.Message);
				}
			}
		}
	}

	private static void o__dup100004(string P_0)
	{
		object obj = new Q();
		nint num = IntPtr.Zero;
		try
		{
			((R)obj).o(P_0, 2);
			v v2 = (v)obj;
			num = Marshal.AllocCoTaskMem(32);
			for (int i = 0; i < 32; i++)
			{
				Marshal.WriteByte(num, i, 0);
			}
			o o2 = new o
			{
				QRr = vyQ,
				QRT = 5u
			};
			if (v2.v(ref o2, num) == 0 && v2.o() == 0)
			{
				((R)obj).o(P_0, true);
			}
		}
		finally
		{
			if (num != IntPtr.Zero)
			{
				Marshal.FreeCoTaskMem(num);
			}
			Marshal.ReleaseComObject(obj);
		}
	}
}
internal static class ZA
{
	private delegate bool o(nint P_0, nint P_1);

	[CompilerGenerated]
	private sealed class v
	{
		public Dictionary<int, nint> QQZ;

		internal bool o(nint P_0, nint P_1)
		{
			if (!ZA.o__dup100068(P_0) || ZA.o__dup100069(P_0, 4u) != 0)
			{
				return true;
			}
			ZA.o__dup100067(P_0, out uint key);
			QQZ.TryAdd((int)key, P_0);
			return true;
		}
	}

	private const int vrB = 12;

	private const uint vrX = 4u;

	private const int vrZ = 9;

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	private static extern bool o__dup100066(o P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o__dup100067(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	private static extern bool o__dup100068(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindow")]
	private static extern nint o__dup100069(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "IsIconic")]
	private static extern bool v__dup100073(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	private static extern bool o__dup100070(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool R(nint P_0);

	public static bool o__dup100071(int P_0)
	{
		try
		{
			nint num = R(P_0);
			if (num == 0)
			{
				return false;
			}
			if (v__dup100073(num))
			{
				o__dup100070(num, 9);
			}
			return R(num);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vML() + ex.Message);
			return false;
		}
	}

	public static string v__dup100074(int P_0)
	{
		try
		{
			nint num = R(P_0);
			if (num == 0)
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			o__dup100067(num, out var processId);
			using Process process = Process.GetProcessById((int)processId);
			if (process.ProcessName.Equals(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMy(), StringComparison.OrdinalIgnoreCase))
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			string text = process.MainModule?.FileName;
			FileVersionInfo fileVersionInfo = ((text == null) ? null : FileVersionInfo.GetVersionInfo(text));
			string text2 = fileVersionInfo?.FileDescription;
			object obj;
			if (text2 == null || text2.Length <= 0)
			{
				string text3 = fileVersionInfo?.ProductName;
				obj = ((text3 != null && text3.Length > 0) ? text3 : process.ProcessName);
			}
			else
			{
				obj = text2;
			}
			return ((string)obj).Trim();
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception || ex is IOException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMr() + ex.Message);
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
	}

	private static nint R(int P_0)
	{
		Dictionary<int, (int, string)> dictionary = ZF.o__dup100280();
		Dictionary<int, nint> dictionary2 = o__dup100072();
		int num = P_0;
		for (int i = 0; i < 12; i++)
		{
			if (num <= 4)
			{
				break;
			}
			if (dictionary2.TryGetValue(num, out var value))
			{
				return value;
			}
			foreach (var (key, tuple2) in dictionary)
			{
				if (tuple2.Item1 == num && tuple2.Item2.Equals(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZK(), StringComparison.OrdinalIgnoreCase) && dictionary2.TryGetValue(key, out var value2))
				{
					return value2;
				}
			}
			if (!dictionary.TryGetValue(num, out var value3) || value3.Item1 == num)
			{
				break;
			}
			num = value3.Item1;
		}
		return 0;
	}

	private static Dictionary<int, nint> o__dup100072()
	{
		Dictionary<int, nint> QQZ = new Dictionary<int, nint>();
		o__dup100066((nint P_0, nint P_1) =>
		{
			if (!o__dup100068(P_0) || o__dup100069(P_0, 4u) != 0)
			{
				return true;
			}
			o__dup100067(P_0, out var key);
			QQZ.TryAdd((int)key, P_0);
			return true;
		}, 0);
		return QQZ;
	}
}

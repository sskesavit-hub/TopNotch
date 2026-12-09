using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using W;
using k;

namespace Z;

internal static class ZF
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct o
	{
		public uint QRF;

		public uint QRx;

		public uint QRp;

		public nuint QRg;

		public uint QRa;

		public uint QRe;

		public uint QRt;

		public int QRw;

		public uint QRf;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string QRA;
	}

	private const uint vLI = 2u;

	private const int vLu = 64;

	[DllImport("kernel32.dll", EntryPoint = "CreateToolhelp32Snapshot", SetLastError = true)]
	private static extern nint o__dup100277(uint P_0, uint P_1);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "Process32FirstW")]
	private static extern bool o__dup100278(nint P_0, ref o P_1);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "Process32NextW")]
	private static extern bool v(nint P_0, ref o P_1);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	private static extern bool o__dup100279(nint P_0);

	public static Dictionary<int, (int Parent, string Exe)> o__dup100280()
	{
		Dictionary<int, (int, string)> dictionary = new Dictionary<int, (int, string)>();
		nint num = o__dup100277(2u, 0u);
		if (num == 0 || num == -1)
		{
			return dictionary;
		}
		try
		{
			o o2 = new o
			{
				QRF = (uint)Marshal.SizeOf<o>()
			};
			if (o__dup100278(num, ref o2))
			{
				do
				{
					dictionary[(int)o2.QRp] = ((int)o2.QRt, o2.QRA);
				}
				while (v(num, ref o2));
			}
		}
		finally
		{
			o__dup100279(num);
		}
		return dictionary;
	}

	public static IReadOnlyList<int> o__dup100281(int P_0)
	{
		List<int> list = new List<int> { P_0 };
		if (P_0 <= 0)
		{
			return list;
		}
		nint num = o__dup100277(2u, 0u);
		if (num == 0 || num == -1)
		{
			return list;
		}
		try
		{
			List<(int, int)> list2 = new List<(int, int)>();
			o o2 = new o
			{
				QRF = (uint)Marshal.SizeOf<o>()
			};
			if (o__dup100278(num, ref o2))
			{
				do
				{
					list2.Add(((int)o2.QRt, (int)o2.QRp));
				}
				while (v(num, ref o2));
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (list.Count >= 64)
				{
					break;
				}
				int num2 = list[i];
				foreach (var (num3, num4) in list2)
				{
					if (num3 == num2 && num4 != num2 && !list.Contains(num4))
					{
						list.Add(num4);
					}
				}
			}
		}
		finally
		{
			o__dup100279(num);
		}
		return list;
	}
}
internal sealed class Zf : IDisposable
{
	public enum Mode
	{
		Normal,
		AutoHide,
		Hidden
	}

	private delegate void v(nint P_0, uint P_1, nint P_2, int P_3, int P_4, uint P_5, uint P_6);

	private struct R
	{
		public uint QRP;

		public nint QQo;

		public uint QQv;

		public uint QQR;

		public Zc QQQ;

		public nint QQE;
	}

	private delegate bool Q(nint P_0, nint P_1);

	[Serializable]
	[CompilerGenerated]
	private sealed class E
	{
		public static readonly E QQW = new E();

		public static Func<nint, bool> QQk;

		internal bool o(nint P_0)
		{
			return v__dup100429(P_0) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT();
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public uint QQB;

		public List<nint> QQX;

		internal bool o(nint P_0, nint P_1)
		{
			string text = v__dup100429(P_0);
			bool flag = ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi()) ? true : false);
			if (flag && Zf.o(P_0, out uint num) != 0 && num != QQB)
			{
				QQX.Add(P_0);
			}
			return true;
		}
	}

	private const uint vyK = 4u;

	private const uint vyV = 10u;

	private const int vys = 1;

	private const int vyY = 0;

	private const int vyL = 8;

	private Mode vyy;

	private int? vyr;

	private readonly HashSet<nint> vyT = new HashSet<nint>();

	public const string vyq = "--taskbar-guard";

	private bool vyi;

	private const string vyb = "Local\\TopNotch.SingleInstance";

	private bool vyj;

	private static readonly nint vyn = -1;

	private const uint vyJ = 1u;

	private const uint vym = 2u;

	private const uint vyz = 16u;

	private const uint vyG = 16384u;

	private readonly HashSet<nint> vyP = new HashSet<nint>();

	private nint vro;

	private uint vrv;

	private v? vrR;

	private const uint vrQ = 32770u;

	private const uint vrE = 0u;

	private const int vrW = 0;

	[ThreadStatic]
	private static char[]? vrk;

	[SpecialName]
	private static string o()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMd());
	}

	[SpecialName]
	public bool v__dup100428()
	{
		return vyy == Mode.Hidden;
	}

	public void o(Mode P_0, bool P_1)
	{
		try
		{
			if (P_0 != Mode.Normal)
			{
				int? num = vyr;
				if (!num.HasValue)
				{
					vyr = k();
					File.WriteAllText(o(), vyr.Value.ToString(CultureInfo.InvariantCulture));
					W__dup100436();
				}
			}
			if (P_0 != vyy)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aB());
				defaultInterpolatedStringHandler.AppendFormatted(vyy);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XX());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (vyy == Mode.Hidden && P_0 != Mode.Hidden)
			{
				vyj = true;
			}
			switch (P_0)
			{
			case Mode.Hidden:
				o(true);
				Z();
				break;
			case Mode.AutoHide:
				N();
				o(true);
				break;
			default:
				if (vyy != Mode.Normal)
				{
					Q__dup100432();
				}
				break;
			}
			vyy = P_0;
			if (P_0 == Mode.Hidden)
			{
				vyj = false;
			}
			else if (vyj && !P_1)
			{
				l();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aB() + ex.Message);
		}
	}

	public void R__dup100430()
	{
		bool num = vyj || vyy == Mode.Hidden;
		Q__dup100432();
		if (num)
		{
			l();
		}
	}

	private void Q__dup100432()
	{
		N();
		vyy = Mode.Normal;
		int? num = vyr;
		if (!num.HasValue)
		{
			return;
		}
		o(vyr.Value);
		vyr = null;
		try
		{
			File.Delete(o());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMO() + ex.Message);
		}
	}

	public static void E__dup100434()
	{
		try
		{
			if (!File.Exists(o()))
			{
				return;
			}
			string s = File.ReadAllText(o()).Trim();
			foreach (nint item in F())
			{
				o(item, 0, true);
				if (!R__dup100431(item) && (v__dup100429(item) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT() || x()))
				{
					o(item, 8);
				}
			}
			C();
			if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				o(result);
			}
			File.Delete(o());
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMH());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMU() + ex.Message);
		}
	}

	public void Dispose()
	{
		R__dup100430();
	}

	private void W__dup100436()
	{
		if (vyi)
		{
			return;
		}
		string processPath = Environment.ProcessPath;
		if (processPath == null)
		{
			return;
		}
		vyi = true;
		try
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ng());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			Process.Start(new ProcessStartInfo(processPath, defaultInterpolatedStringHandler.ToStringAndClear())
			{
				UseShellExecute = false,
				CreateNoWindow = true
			})?.Dispose();
		}
		catch (Exception ex) when ((ex is Win32Exception || ex is InvalidOperationException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMc() + ex.Message);
		}
	}

	public static int o(string[] P_0)
	{
		if (P_0.Length < 2 || !int.TryParse(P_0[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 2;
		}
		int? num = null;
		try
		{
			using Process process = Process.GetProcessById(result);
			try
			{
				_ = process.Handle;
			}
			catch (Win32Exception)
			{
			}
			ZV.B__dup100994(ZV.Q__dup100982());
			process.WaitForExit();
			try
			{
				num = process.ExitCode;
			}
			catch (Exception ex2) when ((ex2 is InvalidOperationException || ex2 is Win32Exception) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMh() + ex2.Message);
			}
		}
		catch (ArgumentException)
		{
		}
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault != 0 && kO.o__dup101235(result))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMI());
				defaultInterpolatedStringHandler.AppendFormatted(result);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMu());
				defaultInterpolatedStringHandler.AppendFormatted(kd.o__dup100355(valueOrDefault));
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (Mutex.TryOpenExisting(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NA(), out Mutex result2))
		{
			result2.Dispose();
			return 0;
		}
		E__dup100434();
		return 0;
	}

	private static void o(bool P_0)
	{
		int num = k();
		int num2 = (P_0 ? (num | 1) : (num & -2));
		if (num2 != num)
		{
			o(num2);
		}
	}

	private static int k()
	{
		R r = new R
		{
			QRP = (uint)Marshal.SizeOf<R>(),
			QQo = B()
		};
		return (int)o(4u, ref r);
	}

	private static void o(int P_0)
	{
		R r = new R
		{
			QRP = (uint)Marshal.SizeOf<R>(),
			QQo = B(),
			QQE = P_0
		};
		o(10u, ref r);
	}

	private static nint B()
	{
		return F().FirstOrDefault((nint P_0) => v__dup100429(P_0) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT());
	}

	public static nint X()
	{
		return B();
	}

	private void Z()
	{
		foreach (nint item in F())
		{
			if (vyP.Add(item))
			{
				o(item);
			}
			if (R__dup100431(item))
			{
				o(item, 0);
				vyT.Add(item);
			}
		}
		M();
	}

	private void N()
	{
		D();
		foreach (nint item in vyP)
		{
			if (Q__dup100433(item))
			{
				o(item, 0, true);
			}
		}
		vyP.Clear();
		foreach (nint item2 in vyT)
		{
			if (Q__dup100433(item2) && !R__dup100431(item2))
			{
				o(item2, 8);
			}
		}
		vyT.Clear();
	}

	private void l()
	{
		vyj = false;
		C();
	}

	private static void C()
	{
		foreach (nint item in F())
		{
			o(item, vyn, 0, 0, 0, 0, 16403u);
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMS());
	}

	private static void o(nint P_0)
	{
		nint num = o(0, 0, 0, 0);
		if (o(P_0, num, true) == 0)
		{
			E__dup100435(num);
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMK());
		}
	}

	private void M()
	{
		nint num = B();
		if (num != 0 && o(num, out var num2) != 0 && (num2 != vrv || vro == 0))
		{
			D();
			vrR = o;
			vro = o(32770u, 32770u, 0, vrR, num2, 0u, 0u);
			vrv = ((vro != 0) ? num2 : 0u);
		}
	}

	private void D()
	{
		if (vro != 0)
		{
			W__dup100437(vro);
		}
		vro = 0;
		vrv = 0u;
	}

	private void o(nint P_0, uint P_1, nint P_2, int P_3, int P_4, uint P_5, uint P_6)
	{
		try
		{
			if (P_3 == 0 && vyy == Mode.Hidden && vyP.Contains(P_2))
			{
				o(P_2, 0);
				vyT.Add(P_2);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMV() + ex.Message);
		}
	}

	private static List<nint> F()
	{
		List<nint> QQX = new List<nint>();
		uint QQB = (uint)Environment.ProcessId;
		o((nint P_0, nint P_1) =>
		{
			string text = v__dup100429(P_0);
			bool flag = ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi()) ? true : false);
			if (flag && o(P_0, out var num) != 0 && num != QQB)
			{
				QQX.Add(P_0);
			}
			return true;
		}, 0);
		return QQX;
	}

	private static string v__dup100429(nint P_0)
	{
		char[] array = vrk ?? (vrk = new char[32]);
		int val = o(P_0, array, array.Length);
		Span<char> span = array.AsSpan(0, Math.Max(0, val));
		if (!((ReadOnlySpan<char>)span).SequenceEqual((ReadOnlySpan<char>)A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT()))
		{
			if (!((ReadOnlySpan<char>)span).SequenceEqual((ReadOnlySpan<char>)A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi()))
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi();
		}
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT();
	}

	private static bool x()
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMs());
		return registryKey?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMY()) is int num && num != 0;
	}

	[DllImport("shell32.dll", EntryPoint = "SHAppBarMessage")]
	private static extern nuint o(uint P_0, ref R P_1);

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	private static extern bool o(Q P_0, nint P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassNameW")]
	private static extern int o(nint P_0, char[] P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	private static extern bool R__dup100431(nint P_0);

	[DllImport("user32.dll", EntryPoint = "IsWindow")]
	private static extern bool Q__dup100433(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindowAsync")]
	private static extern bool o(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowRgn")]
	private static extern int o(nint P_0, nint P_1, bool P_2);

	[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
	private static extern bool o(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

	[DllImport("gdi32.dll", EntryPoint = "CreateRectRgn")]
	private static extern nint o(int P_0, int P_1, int P_2, int P_3);

	[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
	private static extern bool E__dup100435(nint P_0);

	[DllImport("user32.dll", EntryPoint = "SetWinEventHook")]
	private static extern nint o(uint P_0, uint P_1, nint P_2, v P_3, uint P_4, uint P_5, uint P_6);

	[DllImport("user32.dll", EntryPoint = "UnhookWinEvent")]
	private static extern bool W__dup100437(nint P_0);
}

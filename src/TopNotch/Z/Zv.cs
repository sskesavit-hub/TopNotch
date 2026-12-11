using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using W;

namespace Z;

internal static class Zv
{
	private delegate bool o(nint P_0, nint P_1);

	[CompilerGenerated]
	private static class v
	{
		public static Func<nint, uint> Qoc;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R Qoh = new R();

		public static Func<uint, bool> QoI;

		internal bool o(uint P_0)
		{
			return P_0 != 0;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public uint Qou;

		public uint QoS;

		internal bool o(nint P_0, nint P_1)
		{
			Zv.o__dup100798(P_0, out uint num);
			if (num != 0 && num != Qou)
			{
				QoS = num;
				return false;
			}
			return true;
		}
	}

	private const string vKy = "HKEY_CURRENT_USER\\Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced\\TaskbarDeveloperSettings";

	private static readonly HashSet<string> vKr = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNe(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNa(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNt(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNw(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNf(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNA(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNO()
	};

	[SpecialName]
	public static bool o__dup100794()
	{
		try
		{
			return Registry.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNM(), 0) is int num && num != 0;
		}
		catch (Exception ex) when ((ex is SecurityException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return false;
		}
	}

	public static int o__dup100795(IEnumerable<nint> P_0)
	{
		int num = 0;
		foreach (uint item in (from num2 in P_0.Select(o__dup100797)
			where num2 != 0
			select num2).Distinct())
		{
			if (o__dup100796(item))
			{
				num++;
			}
		}
		return num;
	}

	private static bool o__dup100796(uint P_0)
	{
		try
		{
			using Process process = Process.GetProcessById((int)P_0);
			string processName = process.ProcessName;
			if (process.Id == Environment.ProcessId || vKr.Contains(processName))
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vND() + processName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNF());
				return false;
			}
			process.Kill();
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vND() + processName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNx());
			return true;
		}
		catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception || ex is NotSupportedException) ? true : false)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(39, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNp());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNg());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
	}

	private static uint o__dup100797(nint P_0)
	{
		o__dup100798(P_0, out var Qou);
		if (Qou == 0 || !v__dup100800(Qou))
		{
			return Qou;
		}
		uint QoS = 0u;
		o__dup100799(P_0, (nint num, nint num3) =>
		{
			o__dup100798(num, out var num2);
			if (num2 != 0 && num2 != Qou)
			{
				QoS = num2;
				return false;
			}
			return true;
		}, 0);
		return QoS;
	}

	private static bool v__dup100800(uint P_0)
	{
		try
		{
			using Process process = Process.GetProcessById((int)P_0);
			return string.Equals(process.ProcessName, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNa(), StringComparison.OrdinalIgnoreCase);
		}
		catch (ArgumentException)
		{
			return false;
		}
	}

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o__dup100798(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "EnumChildWindows")]
	private static extern bool o__dup100799(nint P_0, o P_1, nint P_2);
}
internal static class ZV
{
	public struct o
	{
		public uint QQN;

		public uint QQl;

		public nint QQC;

		public ZU QQM;
	}

	public delegate bool v(nint P_0, nint P_1, ref Zc P_2, nint P_3);

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct R
	{
		public uint QQD;

		public nint QQF;

		public uint QQx;

		public uint QQp;

		public uint QQg;

		public nint QQa;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string QQe;

		public uint QQt;

		public uint QQw;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string QQf;

		public uint QQA;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string QQd;

		public uint QQO;

		public Guid QQH;

		public nint QQU;
	}

	public struct Q
	{
		public bool QQc;

		public uint QQh;

		public uint QQI;

		public nint QQu;

		public nint QQS;
	}

	public struct E
	{
		public uint QQK;

		public int QQV;

		public int QQs;

		public ushort QQY;

		public ushort QQL;

		public uint QQy;

		public uint QQr;

		public int QQT;

		public int QQq;

		public uint QQi;

		public uint QQb;
	}

	public delegate void W(nint P_0, uint P_1, nint P_2, int P_3, int P_4, uint P_5, uint P_6);

	public delegate bool k(nint P_0, nint P_1);

	[Serializable]
	[CompilerGenerated]
	private sealed class B
	{
		public static readonly B QQj = new B();

		public static Comparison<Zu> QQn;

		public static Predicate<Zu> QQJ;

		internal int o(Zu P_0, Zu P_1)
		{
			return P_0.vrm.vrd.CompareTo(P_1.vrm.vrd);
		}

		internal bool o(Zu P_0)
		{
			return (P_0.vrG & 1) != 0;
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public List<Zu> QQm;

		internal bool o(nint P_0, nint P_1, ref Zc P_2, nint P_3)
		{
			Zu item = new Zu
			{
				vrJ = (uint)Marshal.SizeOf<Zu>()
			};
			if (ZV.o__dup100915(P_0, ref item))
			{
				QQm.Add(item);
			}
			return true;
		}
	}

	public const uint vTX = 2147483648u;

	public const uint vTZ = 8u;

	public const uint vTN = 32u;

	public const uint vTl = 128u;

	public const uint vTC = 134217728u;

	public const uint vTM = 524288u;

	public const uint vTD = 2097152u;

	public const uint vTF = 2u;

	public const uint vTx = 5u;

	public const uint vTp = 7u;

	public const uint vTg = 8u;

	public const uint vTa = 15u;

	public const uint vTe = 256u;

	public const uint vTt = 257u;

	public const uint vTw = 258u;

	public const uint vTf = 260u;

	public const uint vTA = 261u;

	public const uint vTd = 16u;

	public const uint vTO = 22u;

	public const uint vTH = 128u;

	public const nint vTU = 0;

	public const nint vTc = 1;

	public const uint vTh = 18u;

	public const uint vTI = 26u;

	public const uint vTu = 20u;

	public const uint vTS = 126u;

	public const uint vTK = 132u;

	public const uint vTV = 32u;

	public const uint vTs = 512u;

	public const int vTY = 32512;

	public const int vTL = 32649;

	public const int vTy = 32513;

	public const int vTr = 32642;

	public const int vTT = 32643;

	public const int vTq = 32644;

	public const int vTi = 32645;

	public const int vTb = 32646;

	public const uint vTj = 513u;

	public const uint vTn = 515u;

	public const uint vTJ = 514u;

	public const uint vTm = 517u;

	public const uint vTz = 522u;

	public const uint vTG = 526u;

	public const uint vTP = 533u;

	public const uint vqo = 675u;

	public const uint vqv = 736u;

	public const uint vqR = 536u;

	public const uint vqQ = 786u;

	public const uint vqE = 32769u;

	public const uint vqW = 32770u;

	public const uint vqk = 131u;

	public const uint vqB = 36u;

	public const uint vqX = 161u;

	public const int vqZ = -1;

	public const int vqN = 2;

	public const int vql = 1;

	public const uint vqC = 2u;

	public const int vqM = 0;

	public const int vqD = 5;

	public const int vqF = 4;

	public static readonly nint vqx = -1;

	public const uint vqp = 1u;

	public const uint vqg = 2u;

	public const uint vqa = 16u;

	public const uint vqe = 4u;

	public const uint vqt = 32u;

	public const uint vqw = 512u;

	public const uint vqf = 1u;

	public const uint vqA = 2u;

	public const uint vqd = 1u;

	public static readonly nint vqO = -4;

	public const uint vqH = 1279u;

	public const uint vqU = uint.MaxValue;

	public const uint vqc = 1u;

	public const int vqh = -20;

	public const int vqI = -16;

	public const uint vqu = 262144u;

	public const uint vqS = 274u;

	public const int vqK = 61488;

	public const uint vqV = 8u;

	public const int vqs = 0;

	public const uint vqY = 33u;

	public const int vqL = 1;

	public const uint vqy = 2u;

	public const uint vqr = 0u;

	public const uint vqT = 31u;

	public const uint vqq = 33u;

	public const int vqi = 3;

	public const uint vqb = 1u;

	public const uint vqj = 17u;

	public const int vqn = 1;

	public const int vqJ = 20;

	public const int vqm = 144;

	public const int vqz = 145;

	public const uint vqG = 2u;

	public const uint vqP = 2u;

	public const uint vio = 2031619u;

	public const uint viv = 4096u;

	public const uint viR = 0u;

	public const uint viQ = 1u;

	public const uint viE = 2u;

	public const uint viW = 1u;

	public const uint vik = 2u;

	public const uint viB = 4u;

	public const uint viX = 32u;

	public const uint viZ = 0u;

	public const uint viN = 2048u;

	public const uint vil = 8u;

	public const uint viC = 1u;

	public const uint viM = 2u;

	public const uint viD = 256u;

	public const uint viF = 514u;

	public const uint vix = 517u;

	public const uint vip = 123u;

	private static nint vig;

	private static nint via;

	public const uint vie = 3u;

	public const uint vit = 23u;

	public const uint viw = 0u;

	public const uint vif = 2u;

	public const uint viA = 14u;

	public const int vid = 1;

	public const int viO = 2;

	public const int viH = 3;

	public const int viU = 4;

	public const int vic = 5;

	public const int vih = 6;

	public const int viI = 7;

	public const uint viu = 3u;

	public const uint viS = 2u;

	private const int viK = -1;

	public const uint viV = 797u;

	public const uint vis = 16384u;

	public const uint viY = 13u;

	public const uint viL = 8u;

	public const uint viy = 15u;

	public const uint vir = 17u;

	public const uint viT = 512u;

	public const uint viq = 2147485650u;

	private const uint vii = 0u;

	private const uint vib = 1u;

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterClassExW", SetLastError = true)]
	public static extern ushort o__dup100896(ref ZI P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateWindowExW", SetLastError = true)]
	public static extern nint o__dup100897(uint P_0, [MarshalAs(UnmanagedType.LPWStr)] string P_1, [MarshalAs(UnmanagedType.LPWStr)] string? lpWindowName, uint P_3, int P_4, int P_5, int P_6, int P_7, nint P_8, nint P_9, nint P_10, nint P_11);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "DefWindowProcW")]
	public static extern nint o__dup100898(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "DestroyWindow")]
	public static extern bool o__dup100899(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	public static extern bool o__dup100900(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
	public static extern bool o__dup100901(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);

	[DllImport("user32.dll", EntryPoint = "SetLayeredWindowAttributes")]
	public static extern bool o__dup100902(nint P_0, uint P_1, byte P_2, uint P_3);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "PeekMessageW")]
	public static extern bool o__dup100903(out Zh P_0, nint P_1, uint P_2, uint P_3, uint P_4);

	[DllImport("user32.dll", EntryPoint = "TranslateMessage")]
	public static extern bool o__dup100904(ref Zh P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "DispatchMessageW")]
	public static extern nint v__dup100960(ref Zh P_0);

	[DllImport("user32.dll", EntryPoint = "PostQuitMessage")]
	public static extern void o__dup100905(int P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "PostMessageW")]
	public static extern bool v__dup100961(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("kernel32.dll", EntryPoint = "WaitForSingleObject", SetLastError = true)]
	public static extern uint o__dup100906(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "GetCursorPos")]
	public static extern bool o__dup100907(out ZU P_0);

	[DllImport("user32.dll", EntryPoint = "GetClipCursor")]
	public static extern bool o__dup100908(out Zc P_0);

	[DllImport("user32.dll", EntryPoint = "GetCursorInfo", SetLastError = true)]
	public static extern bool o__dup100909(ref o P_0);

	public static bool o__dup100910()
	{
		o o2 = new o
		{
			QQN = (uint)Marshal.SizeOf<o>()
		};
		if (!o__dup100909(ref o2))
		{
			return true;
		}
		if ((o2.QQl & 1) != 0)
		{
			return o2.QQC != 0;
		}
		return false;
	}

	[DllImport("user32.dll", EntryPoint = "LoadCursorW", SetLastError = true)]
	public static extern nint o__dup100911(nint P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "SetCursor")]
	public static extern nint v__dup100962(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ValidateRect")]
	public static extern bool v__dup100963(nint P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "SetFocus")]
	public static extern nint R__dup100974(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetFocus")]
	public static extern nint v__dup100964();

	[DllImport("user32.dll", EntryPoint = "SetWindowDisplayAffinity", SetLastError = true)]
	public static extern bool v__dup100965(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "ShowWindowAsync")]
	public static extern bool v__dup100966(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "GetAsyncKeyState")]
	public static extern short v__dup100967(int P_0);

	[DllImport("user32.dll", EntryPoint = "GetKeyState")]
	public static extern short R__dup100975(int P_0);

	[DllImport("user32.dll", EntryPoint = "ScreenToClient")]
	public static extern bool o__dup100912(nint P_0, ref ZU P_1);

	[DllImport("user32.dll", EntryPoint = "TrackMouseEvent")]
	public static extern bool o__dup100913(ref ZK P_0);

	[DllImport("user32.dll", EntryPoint = "MonitorFromPoint")]
	public static extern nint o__dup100914(ZU P_0, uint P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")]
	public static extern bool o__dup100915(nint P_0, ref Zu P_1);

	[DllImport("user32.dll", EntryPoint = "EnumDisplayMonitors")]
	public static extern bool o__dup100916(nint P_0, nint P_1, v P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "SetProcessDpiAwarenessContext")]
	public static extern bool Q__dup100981(nint P_0);

	[DllImport("user32.dll", EntryPoint = "WindowFromPoint")]
	public static extern nint o__dup100917(ZU P_0);

	[DllImport("user32.dll", EntryPoint = "GetAncestor")]
	public static extern nint R__dup100976(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "GetDpiForWindow")]
	public static extern uint E__dup100986(nint P_0);

	[DllImport("shcore.dll", EntryPoint = "GetDpiForMonitor")]
	public static extern int o__dup100918(nint P_0, int P_1, out uint P_2, out uint P_3);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
	public static extern nint R__dup100977(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
	public static extern nint o__dup100919(nint P_0, int P_1, nint P_2);

	[DllImport("user32.dll", EntryPoint = "SetCapture")]
	public static extern nint W__dup100989(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
	public static extern bool R__dup100978();

	[DllImport("user32.dll", EntryPoint = "MsgWaitForMultipleObjectsEx")]
	public static extern uint o__dup100920(uint P_0, nint[] P_1, uint P_2, uint P_3, uint P_4);

	[DllImport("kernel32.dll", EntryPoint = "CreateWaitableTimerExW", SetLastError = true)]
	public static extern nint o__dup100921(nint P_0, nint P_1, uint P_2, uint P_3);

	[DllImport("kernel32.dll", EntryPoint = "SetWaitableTimer", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool o__dup100922(nint P_0, ref long P_1, int P_2, nint P_3, nint P_4, [MarshalAs(UnmanagedType.Bool)] bool P_5);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandleW", SetLastError = true)]
	public static extern nint o__dup100923(string? P_0);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
	public static extern bool k__dup100992(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
	public static extern nint o__dup100924(uint P_0, bool P_1, uint P_2);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "QueryFullProcessImageNameW", SetLastError = true)]
	public static extern bool o__dup100925(nint P_0, uint P_1, [Out] char[] P_2, ref uint P_3);

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
	public static extern nint Q__dup100982();

	[DllImport("kernel32.dll", EntryPoint = "TerminateProcess")]
	public static extern bool Q__dup100983(nint P_0, uint P_1);

	[DllImport("psapi.dll", EntryPoint = "EmptyWorkingSet")]
	public static extern bool B__dup100994(nint P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "MessageBoxW")]
	public static extern int o__dup100926(nint P_0, [MarshalAs(UnmanagedType.LPWStr)] string P_1, [MarshalAs(UnmanagedType.LPWStr)] string P_2, uint P_3);

	[DllImport("dcomp.dll", EntryPoint = "DCompositionCreateDevice2", ExactSpelling = true)]
	public static extern int o__dup100927(nint P_0, in Guid iid, out nint P_2);

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
	public static extern int o__dup100928(nint P_0, uint P_1, ref int P_2, int P_3);

	public static List<Zu> E__dup100987()
	{
		List<Zu> QQm = new List<Zu>();
		o__dup100916(0, 0, delegate(nint P_0, nint P_1, ref Zc P_2, nint P_3)
		{
			Zu item = new Zu
			{
				vrJ = (uint)Marshal.SizeOf<Zu>()
			};
			if (o__dup100915(P_0, ref item))
			{
				QQm.Add(item);
			}
			return true;
		}, 0);
		QQm.Sort((Zu P_0, Zu P_1) => P_0.vrm.vrd.CompareTo(P_1.vrm.vrd));
		return QQm;
	}

	public static nint o__dup100929(in Zu info)
	{
		return o__dup100914(new ZU
		{
			vrf = info.vrm.vrd + info.vrm.o() / 2,
			vrA = info.vrm.vrO + info.vrm.v() / 2
		}, 2u);
	}

	public static uint o__dup100930(in Zu info, uint P_1 = 96u)
	{
		nint num = o__dup100929(in info);
		if (num != 0 && o__dup100918(num, 0, out var num2, out var _) == 0 && num2 != 0)
		{
			return num2;
		}
		return P_1;
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindowExW")]
	public static extern nint o__dup100931(nint P_0, nint P_1, string? P_2, string? P_3);

	[DllImport("user32.dll", EntryPoint = "SendMessageW")]
	public static extern nint R__dup100979(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "Shell_NotifyIconW")]
	public static extern bool o__dup100932(uint P_0, ref R P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterWindowMessageW")]
	public static extern uint v__dup100968(string P_0);

	[DllImport("user32.dll", EntryPoint = "CreatePopupMenu")]
	public static extern nint W__dup100990();

	[DllImport("user32.dll", EntryPoint = "DestroyMenu")]
	public static extern bool X__dup100996(nint P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "AppendMenuW")]
	public static extern bool o__dup100933(nint P_0, uint P_1, nuint P_2, [MarshalAs(UnmanagedType.LPWStr)] string? P_3);

	[DllImport("user32.dll", EntryPoint = "TrackPopupMenu")]
	public static extern int o__dup100934(nint P_0, uint P_1, int P_2, int P_3, int P_4, nint P_5, nint P_6);

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	public static extern bool Z(nint P_0);

	[DllImport("user32.dll", EntryPoint = "CreateIconIndirect")]
	public static extern nint o__dup100935(ref Q P_0);

	[DllImport("user32.dll", EntryPoint = "DestroyIcon")]
	public static extern bool N(nint P_0);

	[DllImport("user32.dll", EntryPoint = "CopyIcon")]
	public static extern nint l(nint P_0);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "ExtractIconExW")]
	public static extern uint o__dup100936(string P_0, int P_1, out nint P_2, out nint P_3, uint P_4);

	public static void C(nint P_0)
	{
		if (P_0 == 0)
		{
			return;
		}
		try
		{
			if (vig == 0 && via == 0)
			{
				string processPath = Environment.ProcessPath;
				if (processPath == null || o__dup100936(processPath, 0, out vig, out via, 1u) == 0)
				{
					return;
				}
			}
			if (vig != 0)
			{
				R__dup100979(P_0, 128u, 1, vig);
			}
			if (via != 0)
			{
				R__dup100979(P_0, 128u, 0, via);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMP() + ex.Message);
		}
	}

	[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection")]
	public static extern nint o__dup100937(nint P_0, ref E P_1, uint P_2, out nint P_3, nint P_4, uint P_5);

	[DllImport("gdi32.dll", EntryPoint = "CreateBitmap")]
	public static extern nint o__dup100938(int P_0, int P_1, uint P_2, uint P_3, nint P_4);

	[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
	public static extern bool M(nint P_0);

	[DllImport("user32.dll", EntryPoint = "SetWinEventHook")]
	public static extern nint o__dup100939(uint P_0, uint P_1, nint P_2, W P_3, uint P_4, uint P_5, uint P_6);

	[DllImport("user32.dll", EntryPoint = "UnhookWinEvent")]
	public static extern bool D(nint P_0);

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	public static extern bool o__dup100940(k P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	public static extern nint k__dup100993();

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	public static extern bool o__dup100941(nint P_0, out Zc P_1);

	[DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
	public static extern int Q__dup100984(int P_0);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	public static extern bool F(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowDisplayAffinity")]
	public static extern bool o__dup100942(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindow")]
	public static extern nint E__dup100988(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "IsIconic")]
	public static extern bool x(nint P_0);

	[DllImport("user32.dll", EntryPoint = "IsZoomed")]
	public static extern bool p(nint P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassNameW")]
	public static extern int o__dup100943(nint P_0, [Out] char[] P_1, int P_2);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowTextW")]
	public static extern int v__dup100969(nint P_0, [Out] char[] P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	public static extern uint v__dup100970(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "MonitorFromWindow")]
	public static extern nint W__dup100991(nint P_0, uint P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetMonitorInfoW")]
	private static extern bool o__dup100944(nint P_0, ref Zs P_1);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "EnumDisplaySettingsW")]
	private static extern bool o__dup100945(string? P_0, int P_1, ref ZY P_2);

	public static (string Device, Zc Bounds)? o__dup100946(int P_0, int P_1)
	{
		Zs zs = new Zs
		{
			vij = (uint)Marshal.SizeOf<Zs>()
		};
		nint num = o__dup100914(new ZU
		{
			vrf = P_0,
			vrA = P_1
		}, 2u);
		if (num == 0 || !o__dup100944(num, ref zs))
		{
			return null;
		}
		return (zs.viz, zs.vin);
	}

	public static string v__dup100971(in Zu monitor)
	{
		return g(o__dup100929(in monitor));
	}

	public static string g(nint P_0)
	{
		Zs zs = new Zs
		{
			vij = (uint)Marshal.SizeOf<Zs>()
		};
		if (P_0 == 0 || !o__dup100944(P_0, ref zs))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return zs.viz ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	public static int o__dup100947(List<Zu> P_0, string? device)
	{
		if (!string.IsNullOrEmpty(device))
		{
			for (int i = 0; i < P_0.Count; i++)
			{
				if (string.Equals(v__dup100971(P_0[i]), device, StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
		}
		return Math.Max(0, P_0.FindIndex((Zu zu) => (zu.vrG & 1) != 0));
	}

	public static double a(nint P_0)
	{
		try
		{
			Zs zs = new Zs
			{
				vij = (uint)Marshal.SizeOf<Zs>()
			};
			nint num = W__dup100991(P_0, 2u);
			string obj = ((num != 0 && o__dup100944(num, ref zs)) ? zs.viz : null);
			ZY zY = new ZY
			{
				vbv = (ushort)Marshal.SizeOf<ZY>()
			};
			if (o__dup100945(obj, -1, ref zY) && zY.vba > 1)
			{
				return zY.vba;
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDo() + ex.Message);
		}
		return 60.0;
	}

	[DllImport("dwmapi.dll", EntryPoint = "DwmGetWindowAttribute")]
	public static extern int v__dup100972(nint P_0, uint P_1, out int P_2, int P_3);

	[DllImport("shell32.dll", EntryPoint = "SHQueryUserNotificationState")]
	public static extern int o__dup100948(out int P_0);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "DragQueryFileW")]
	public static extern uint o__dup100949(nint P_0, uint P_1, char[]? P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "OpenClipboard", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool e(nint P_0);

	[DllImport("user32.dll", EntryPoint = "CloseClipboard")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool B__dup100995();

	[DllImport("user32.dll", EntryPoint = "GetClipboardData")]
	public static extern nint o__dup100950(uint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GlobalLock")]
	public static extern nint t(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GlobalUnlock")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool w(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GlobalSize")]
	public static extern nuint f(nint P_0);

	[DllImport("user32.dll", EntryPoint = "RegisterHotKey", SetLastError = true)]
	public static extern bool o__dup100951(nint P_0, int P_1, uint P_2, uint P_3);

	[DllImport("user32.dll", EntryPoint = "UnregisterHotKey")]
	public static extern bool Q__dup100985(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "AddClipboardFormatListener", SetLastError = true)]
	public static extern bool A(nint P_0);

	[DllImport("user32.dll", EntryPoint = "RemoveClipboardFormatListener")]
	public static extern bool d(nint P_0);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RegisterClipboardFormatW")]
	public static extern uint R__dup100980(string P_0);

	[DllImport("user32.dll", EntryPoint = "IsClipboardFormatAvailable")]
	public static extern bool v__dup100973(uint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GetSystemTimes")]
	public static extern bool o__dup100952(out ZL P_0, out ZL P_1, out ZL P_2);

	[DllImport("kernel32.dll", EntryPoint = "GlobalMemoryStatusEx")]
	public static extern bool o__dup100953(ref Zy P_0);

	[DllImport("psapi.dll", EntryPoint = "GetProcessMemoryInfo", SetLastError = true)]
	public static extern bool o__dup100954(nint P_0, ref Zr P_1, uint P_2);

	[DllImport("pdh.dll", EntryPoint = "PdhOpenQueryW")]
	public static extern uint o__dup100955(nint P_0, nint P_1, out nint P_2);

	[DllImport("pdh.dll", CharSet = CharSet.Unicode, EntryPoint = "PdhAddEnglishCounterW")]
	public static extern uint o__dup100956(nint P_0, string P_1, nint P_2, out nint P_3);

	[DllImport("pdh.dll", EntryPoint = "PdhCollectQueryData")]
	public static extern uint O(nint P_0);

	[DllImport("pdh.dll", EntryPoint = "PdhGetFormattedCounterArrayW")]
	public static extern uint o__dup100957(nint P_0, uint P_1, ref uint P_2, out uint P_3, nint P_4);

	[DllImport("pdh.dll", EntryPoint = "PdhCloseQuery")]
	public static extern uint H(nint P_0);

	[DllImport("ole32.dll", EntryPoint = "OleInitialize")]
	public static extern int U(nint P_0);

	[DllImport("ole32.dll", EntryPoint = "OleUninitialize")]
	public static extern void X__dup100997();

	[DllImport("ole32.dll", EntryPoint = "RegisterDragDrop")]
	public static extern int o__dup100958(nint P_0, Zb P_1);

	[DllImport("ole32.dll", EntryPoint = "RevokeDragDrop")]
	public static extern int c(nint P_0);

	[DllImport("ole32.dll", EntryPoint = "DoDragDrop")]
	public static extern int o__dup100959(IDataObject P_0, Zj P_1, uint P_2, out uint P_3);

	public static List<(string Name, double Value)> h(nint P_0)
	{
		List<(string, double)> list = new List<(string, double)>();
		uint num = 0u;
		if (o__dup100957(P_0, 512u, ref num, out var num2, 0) != 2147485650u || num == 0)
		{
			return list;
		}
		nint num3 = Marshal.AllocHGlobal((int)num);
		try
		{
			if (o__dup100957(P_0, 512u, ref num, out var num4, num3) != 0)
			{
				return list;
			}
			int num5 = Marshal.SizeOf<Zq>();
			for (int i = 0; i < num4; i++)
			{
				Zq zq = Marshal.PtrToStructure<Zq>(num3 + i * num5);
				num2 = zq.vjE.vjo;
				if (num2 <= 1)
				{
					list.Add((Marshal.PtrToStringUni(zq.vjQ) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), zq.vjE.vjR));
				}
			}
			return list;
		}
		finally
		{
			Marshal.FreeHGlobal(num3);
		}
	}
}

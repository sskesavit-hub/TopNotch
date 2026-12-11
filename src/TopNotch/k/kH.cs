using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using Z;

namespace k;

internal sealed class kH : IDisposable
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct o
	{
		public nint ROl;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string ROC;
	}

	private struct v
	{
		public int ROM;

		public int ROD;

		public int ROF;

		public int ROx;
	}

	private delegate bool R(nint P_0, nint P_1, ref v P_2, nint P_3);

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q ROp = new Q();

		public static Func<(string Screen, nint Handle, uint Min, uint Max), string> ROg;

		internal string o((string Screen, nint Handle, uint Min, uint Max) m)
		{
			return m.Screen;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public List<nint> ROa;

		internal bool o(nint P_0, nint P_1, ref v P_2, nint P_3)
		{
			ROa.Add(P_0);
			return true;
		}
	}

	private readonly List<(string Screen, nint Handle, uint Min, uint Max)> voc = new List<(string, nint, uint, uint)>();

	private readonly object voh = new object();

	private bool voI;

	[SpecialName]
	public int o__dup100873()
	{
		lock (voh)
		{
			return voc.Count;
		}
	}

	[SpecialName]
	public IReadOnlyList<string> v__dup100883()
	{
		lock (voh)
		{
			List<string> list = new List<string>();
			list.AddRange(voc.Select(((string Screen, nint Handle, uint Min, uint Max) m) => m.Screen).Distinct(StringComparer.OrdinalIgnoreCase));
			return new _003C_003Ez__ReadOnlyList<string>(list);
		}
	}

	public static kH R__dup100884()
	{
		kH kH2 = new kH();
		List<nint> ROa = new List<nint>();
		try
		{
			o__dup100877(0, 0, delegate(nint P_0, nint P_1, ref v P_2, nint P_3)
			{
				ROa.Add(P_0);
				return true;
			}, 0);
			foreach (nint item2 in ROa)
			{
				if (!o__dup100878(item2, out var num) || num == 0)
				{
					continue;
				}
				o[] array = new o[num];
				if (!o__dup100879(item2, num, array))
				{
					continue;
				}
				string item = ZV.g(item2);
				o[] array2 = array;
				for (int num2 = 0; num2 < array2.Length; num2++)
				{
					o o2 = array2[num2];
					if (o__dup100881(o2.ROl, out var num3, out var _, out var num5) && num5 > num3)
					{
						kH2.voc.Add((item, o2.ROl, num3, num5));
					}
					else
					{
						o__dup100880(o2.ROl);
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.du() + ex.Message);
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dS());
		defaultInterpolatedStringHandler.AppendFormatted(kH2.voc.Count);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
		defaultInterpolatedStringHandler.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), kH2.v__dup100883()));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
		WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		return kH2;
	}

	public int? o__dup100874(string P_0)
	{
		lock (voh)
		{
			if (voI)
			{
				return null;
			}
			foreach (var (text, num, num2, num3) in voc)
			{
				if (o__dup100876(text, P_0))
				{
					if (!o__dup100881(num, out var _, out var num5, out var _))
					{
						return null;
					}
					return (int)Math.Round((double)(num5 - num2) * 100.0 / (double)(num3 - num2));
				}
			}
			return null;
		}
	}

	public void o__dup100875(string P_0, int P_1)
	{
		lock (voh)
		{
			if (voI)
			{
				return;
			}
			foreach (var (text, num, num2, num3) in voc)
			{
				if (o__dup100876(text, P_0) && !o__dup100882(num, num2 + (uint)Math.Round((double)((num3 - num2) * Math.Clamp(P_1, 0, 100)) / 100.0)))
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dK() + P_0);
				}
			}
		}
	}

	private static bool o__dup100876(string P_0, string P_1)
	{
		return string.Equals(P_0, P_1, StringComparison.OrdinalIgnoreCase);
	}

	public void Dispose()
	{
		lock (voh)
		{
			if (voI)
			{
				return;
			}
			voI = true;
			foreach (var item in voc)
			{
				o__dup100880(item.Handle);
			}
			voc.Clear();
		}
	}

	[DllImport("user32.dll", EntryPoint = "EnumDisplayMonitors")]
	private static extern bool o__dup100877(nint P_0, nint P_1, R P_2, nint P_3);

	[DllImport("dxva2.dll", EntryPoint = "GetNumberOfPhysicalMonitorsFromHMONITOR", SetLastError = true)]
	private static extern bool o__dup100878(nint P_0, out uint P_1);

	[DllImport("dxva2.dll", EntryPoint = "GetPhysicalMonitorsFromHMONITOR", SetLastError = true)]
	private static extern bool o__dup100879(nint P_0, uint P_1, [Out] o[] P_2);

	[DllImport("dxva2.dll", EntryPoint = "DestroyPhysicalMonitor", SetLastError = true)]
	private static extern bool o__dup100880(nint P_0);

	[DllImport("dxva2.dll", EntryPoint = "GetMonitorBrightness", SetLastError = true)]
	private static extern bool o__dup100881(nint P_0, out uint P_1, out uint P_2, out uint P_3);

	[DllImport("dxva2.dll", EntryPoint = "SetMonitorBrightness", SetLastError = true)]
	private static extern bool o__dup100882(nint P_0, uint P_1);
}
internal sealed class kh : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o ROK = new o();

		public static Func<string, string> ROV;

		public static Func<string, bool> ROs;

		public static ErrorEventHandler ROY;

		internal string o__dup100998(string P_0)
		{
			return P_0.Trim();
		}

		internal bool v(string P_0)
		{
			return P_0.Length > 0;
		}

		internal void o__dup100999(object P_0, ErrorEventArgs P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhU() + P_1.GetException().Message);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string[] ROL;

		public kh ROy;

		internal (string[] paths, List<WB>) o()
		{
			return (paths: ROL, kh.o__dup100890(ROL));
		}

		internal void o(Task<(string[] Paths, List<WB> Files)> _)
		{
			ROy.vve?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public kh ROr;

		public HashSet<string> ROT;

		internal bool o(string P_0)
		{
			if (!ROr.vvC.v__dup214(P_0))
			{
				return ROT.Contains(P_0);
			}
			return false;
		}
	}

	private const double vvN = 0.9;

	private readonly Stopwatch vvl;

	private readonly WN vvC = new WN();

	private readonly List<FileSystemWatcher> vvM = new List<FileSystemWatcher>();

	private readonly HashSet<string> vvD = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly object vvF = new object();

	private double vvx = -10.0;

	private volatile bool vvp;

	private Task<(string[] Paths, List<WB> Files)>? vvg;

	private double vva;

	[CompilerGenerated]
	private Action? vve;

	[CompilerGenerated]
	private Action<WZ>? vvt;

	public kh(Stopwatch P_0)
	{
		vvl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100885(Action? P_0)
	{
		Action action = vve;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vve, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100892(Action? P_0)
	{
		Action action = vve;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vve, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100886(Action<WZ>? P_0)
	{
		Action<WZ> action = vvt;
		Action<WZ> action2;
		do
		{
			action2 = action;
			Action<WZ> value = (Action<WZ>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vvt, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100893(Action<WZ>? P_0)
	{
		Action<WZ> action = vvt;
		Action<WZ> action2;
		do
		{
			action2 = action;
			Action<WZ> value = (Action<WZ>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vvt, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public IReadOnlyList<WX> o__dup100887()
	{
		return vvC.o__dup209();
	}

	[SpecialName]
	public bool v__dup100894()
	{
		return vvC.v__dup213();
	}

	[SpecialName]
	public bool R__dup100895()
	{
		if (!vvp && !vvC.v__dup213() && vvg == null)
		{
			return Q() > 0;
		}
		return true;
	}

	[SpecialName]
	private int Q()
	{
		lock (vvF)
		{
			return vvD.Count;
		}
	}

	public void o__dup100888(IEnumerable<string> P_0)
	{
		W();
		foreach (string item in (from text in P_0
			select text.Trim() into text
			where text.Length > 0
			select text).Distinct(StringComparer.OrdinalIgnoreCase))
		{
			if (!Directory.Exists(item))
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dP() + item);
				continue;
			}
			try
			{
				FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(item)
				{
					NotifyFilter = (NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite),
					IncludeSubdirectories = true
				};
				fileSystemWatcher.Created += o__dup100889;
				fileSystemWatcher.Changed += o__dup100889;
				fileSystemWatcher.Renamed += o__dup100889;
				fileSystemWatcher.Error += (object obj, ErrorEventArgs e) =>
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhU() + e.GetException().Message);
				};
				fileSystemWatcher.EnableRaisingEvents = true;
				vvM.Add(fileSystemWatcher);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oo() + item + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			}
		}
	}

	private void o__dup100889(object P_0, FileSystemEventArgs P_1)
	{
		if (WN.o__dup210(P_1.FullPath))
		{
			bool flag;
			lock (vvF)
			{
				flag = vvD.Add(P_1.FullPath);
			}
			bool flag2 = vvp;
			vvp = true;
			if (flag || !flag2)
			{
				vve?.Invoke();
			}
		}
	}

	public void E()
	{
		Task<(string[], List<WB>)> task = vvg;
		if (task != null && task.IsCompleted)
		{
			vvg = null;
			if (task.IsCompletedSuccessfully)
			{
				o__dup100891(task.Result.Item1, task.Result.Item2, vva);
			}
		}
		if (vvg != null || !R__dup100895())
		{
			return;
		}
		double totalSeconds = vvl.Elapsed.TotalSeconds;
		if (!(totalSeconds - vvx < 0.9))
		{
			vvx = totalSeconds;
			vvp = false;
			string[] ROL;
			lock (vvF)
			{
				ROL = vvD.ToArray();
			}
			vva = totalSeconds;
			vvg = Task.Run(() => (paths: ROL, o__dup100890(ROL)));
			vvg.ContinueWith((Task<(string[] Paths, List<WB> Files)> _) =>
			{
				vve?.Invoke();
			}, TaskScheduler.Default);
		}
	}

	private static List<WB> o__dup100890(string[] P_0)
	{
		List<WB> list = new List<WB>(P_0.Length);
		foreach (string text in P_0)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Exists)
				{
					list.Add(new WB(text, fileInfo.Length));
				}
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) ? true : false)
			{
			}
		}
		return list;
	}

	private void o__dup100891(string[] P_0, List<WB> P_1, double P_2)
	{
		IReadOnlyList<WZ> readOnlyList = vvC.o__dup211(P_1, P_2);
		HashSet<string> ROT = new HashSet<string>(P_0, StringComparer.OrdinalIgnoreCase);
		lock (vvF)
		{
			vvD.RemoveWhere((string text) => !vvC.v__dup214(text) && ROT.Contains(text));
		}
		foreach (WZ item in readOnlyList)
		{
			vvt?.Invoke(item);
		}
	}

	private void W()
	{
		foreach (FileSystemWatcher item in vvM)
		{
			try
			{
				item.EnableRaisingEvents = false;
				item.Dispose();
			}
			catch (Exception)
			{
			}
		}
		vvM.Clear();
		lock (vvF)
		{
			vvD.Clear();
		}
		vvg = null;
	}

	public void Dispose()
	{
		W();
	}
}

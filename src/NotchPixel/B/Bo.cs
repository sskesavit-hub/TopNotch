using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using W;
using Windows.Management.Deployment;
using X;
using Z;
using o;

namespace B;

internal static class Bo
{
	private static class o
	{
		private const string RIx = "Software\\Microsoft\\Windows\\CurrentVersion\\CloudStore\\Store\\DefaultAccount\\Current";

		private const long RIp = 30000L;

		private const long RIg = 3000L;

		private static readonly Zw RIa;

		private static string[] RIe;

		private static long RIt;

		private static long? RIw;

		private static (bool On, long? Before, long Until)? RIf;

		private static bool RIA;

		static o()
		{
			RIa = new Zw(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIb());
			RIe = Array.Empty<string>();
			vWF = true;
		}

		[SpecialName]
		public static bool o__dup100809()
		{
			return RIa.o().HasValue;
		}

		public static bool v()
		{
			b? b2 = Q();
			(bool, long?, long)? rIf = RIf;
			if (rIf.HasValue)
			{
				(bool, long?, long) valueOrDefault = rIf.GetValueOrDefault();
				if (b2?.v() == valueOrDefault.Item2 && Environment.TickCount64 < valueOrDefault.Item3)
				{
					return valueOrDefault.Item1;
				}
			}
			RIf = null;
			return b2?.o() ?? RIa.o() ?? false;
		}

		public static bool? R()
		{
			bool? flag = RIa.o();
			if (flag.HasValue)
			{
				bool valueOrDefault = flag == true;
				bool flag2 = v();
				bool flag3 = !flag2;
				Interlocked.Exchange(ref vWx, Environment.TickCount64);
				if (valueOrDefault == flag3 && !RIa.o(flag2))
				{
					return null;
				}
				if (!RIa.o(flag3))
				{
					return null;
				}
				RIf = (flag3, RIw, Environment.TickCount64 + 3000);
				return flag3;
			}
			return null;
		}

		private static b? Q()
		{
			b? result = j.o(E());
			if (result.HasValue)
			{
				RIw = result.Value.v();
			}
			return result;
		}

		private static List<byte[]?> E()
		{
			List<byte[]> list = new List<byte[]>();
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIj());
				if (registryKey == null)
				{
					return list;
				}
				long tickCount = Environment.TickCount64;
				if (tickCount >= RIt)
				{
					RIe = j.o(registryKey.GetSubKeyNames());
					RIt = tickCount + 30000;
				}
				string[] rIe = RIe;
				foreach (string name in rIe)
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(name);
					list.Add(registryKey2?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIn()) as byte[]);
				}
			}
			catch (Exception ex) when ((ex is SecurityException || ex is UnauthorizedAccessException || ex is IOException) ? true : false)
			{
				if (!RIA)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIJ() + ex.Message);
				}
				RIA = true;
			}
			return list;
		}
	}

	private static class v
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class o
		{
			public static readonly o QwK = new o();

			public static TimerCallback QwV;

			internal void o__dup100815(object? P_0)
			{
				E();
			}
		}

		[CompilerGenerated]
		private sealed class v__dup100790
		{
			public NamedPipeServerStream Qws;

			internal void o()
			{
				Bo.v.o__dup100814(Qws);
			}
		}

		private const long RId = 900L;

		private const long RIO = 30000L;

		private const long RIH = 60000L;

		private const long RIU = 5000L;

		private static readonly object RIc = new object();

		private const int RIh = 10000;

		private static NamedPipeServerStream? RII;

		private static StreamWriter? RIu;

		private static bool RIS;

		private static bool RIK;

		private static long RIV;

		private static long RIs;

		private static long RIY;

		private static volatile bool RIL = true;

		private static volatile bool RIy;

		private static volatile bool RIr;

		private static Timer? RIT;

		private static bool RIq;

		[SpecialName]
		public static bool o__dup100811()
		{
			return RIy;
		}

		[SpecialName]
		public static bool v__dup100810()
		{
			o__dup100812(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hy(), true);
			return RIL;
		}

		public static bool R()
		{
			o__dup100812(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hy(), true);
			return RIr;
		}

		public static bool? Q()
		{
			if (!RIL || !o__dup100812(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hL(), false))
			{
				return null;
			}
			RIr = !RIr;
			return RIr;
		}

		private static bool o__dup100812(string P_0, bool P_1)
		{
			lock (RIc)
			{
				long num = (RIV = Environment.TickCount64);
				if (P_1 && RII != null && num - RIs < 900)
				{
					return true;
				}
				if (RII == null && !o__dup100813(num))
				{
					return false;
				}
				if (!RIS)
				{
					if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hL())
					{
						RIK = true;
					}
					return true;
				}
				try
				{
					RIu.WriteLine(P_0);
					RIs = num;
					return true;
				}
				catch (IOException)
				{
					W();
					return false;
				}
			}
		}

		private static bool o__dup100813(long P_0)
		{
			if (P_0 < RIY)
			{
				return false;
			}
			try
			{
				NamedPipeServerStream Qws = new NamedPipeServerStream(Bo.v__dup100806(Environment.ProcessId), PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
				try
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Np());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
					defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
					Xi.o__dup101285(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				catch
				{
					Qws.Dispose();
					throw;
				}
				RII = Qws;
				RIu = null;
				RIS = false;
				Thread thread = new Thread(() =>
				{
					o__dup100814(Qws);
				});
				thread.IsBackground = true;
				thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIm();
				thread.Start();
				if (RIT == null)
				{
					RIT = new Timer(delegate
					{
						E();
					}, null, 30000L, 30000L);
				}
				return true;
			}
			catch (Exception ex) when ((ex is Win32Exception || ex is IOException || ex is InvalidOperationException) ? true : false)
			{
				RIY = P_0 + 60000;
				RIy = true;
				if (!RIq)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIz() + ex.Message);
				}
				RIq = true;
				return false;
			}
		}

		private static void o__dup100814(NamedPipeServerStream P_0)
		{
			try
			{
				using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(10000))
				{
					P_0.WaitForConnectionAsync(cancellationTokenSource.Token).GetAwaiter().GetResult();
				}
				lock (RIc)
				{
					if (RII != P_0)
					{
						return;
					}
					RIu = new StreamWriter(P_0, null, -1, leaveOpen: true)
					{
						AutoFlush = true
					};
					RIS = true;
					RIu?.WriteLine(RIK ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hL() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hy());
					RIK = false;
				}
				using StreamReader streamReader = new StreamReader(P_0, null, detectEncodingFromByteOrderMarks: true, -1, leaveOpen: true);
				string line;
				while ((line = streamReader.ReadLine()) != null)
				{
					(bool, bool)? tuple = i.o(line);
					if (tuple.HasValue)
					{
						(RIL, RIr) = tuple.GetValueOrDefault();
					}
				}
			}
			catch (Exception ex) when ((ex is IOException || ex is OperationCanceledException || ex is ObjectDisposedException) ? true : false)
			{
				if (ex is OperationCanceledException)
				{
					lock (RIc)
					{
						RIY = Environment.TickCount64 + 60000;
					}
					RIy = true;
					if (!RIq)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIG());
					}
					RIq = true;
				}
			}
			lock (RIc)
			{
				if (RII == P_0)
				{
					RIY = Math.Max(RIY, Environment.TickCount64 + 5000);
					W();
				}
			}
		}

		private static void E()
		{
			lock (RIc)
			{
				if (RII != null && Environment.TickCount64 - RIV >= 30000)
				{
					W();
				}
			}
		}

		private static void W()
		{
			try
			{
				if (RIS)
				{
					RIu?.WriteLine(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hY());
				}
			}
			catch (Exception ex) when ((ex is IOException || ex is ObjectDisposedException) ? true : false)
			{
			}
			try
			{
				RII?.Dispose();
			}
			catch (IOException)
			{
			}
			RII = null;
			RIu = null;
			RIS = false;
			RIK = false;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Process RIi;

		internal void o()
		{
			RIi.WaitForExit();
			Bo.o__dup100802(0);
			Environment.Exit(0);
		}
	}

	public const string vWM = "--nightlight-helper";

	private const long vWD = 5000L;

	private static volatile bool vWF;

	private static long vWx;

	private const long vWp = 4000L;

	[SpecialName]
	private static bool o__dup100801()
	{
		return !Bo.v.o__dup100811();
	}

	[SpecialName]
	public static bool v__dup100805()
	{
		if (!o__dup100801())
		{
			return Bo.o.o__dup100809();
		}
		return Bo.v.v__dup100810();
	}

	public static bool R__dup100807()
	{
		if (!o__dup100801())
		{
			return Bo.o.v();
		}
		return Bo.v.R();
	}

	public static bool? Q()
	{
		if (!o__dup100801())
		{
			return Bo.o.R();
		}
		return Bo.v.Q();
	}

	public static void o__dup100802(int P_0)
	{
		if (vWF)
		{
			long num = Interlocked.Read(in vWx) + 5000 - Environment.TickCount64;
			if (num > 0)
			{
				Thread.Sleep((int)num);
			}
			WA.o__dup100002();
			ZV.Q__dup100983(ZV.Q__dup100982(), (uint)P_0);
		}
	}

	public static int o__dup100803(string[] P_0)
	{
		if (P_0.Length < 2 || !int.TryParse(P_0[1], out var result))
		{
			return 1;
		}
		R__dup100808(result);
		using NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW(), v__dup100806(result), PipeDirection.InOut);
		try
		{
			namedPipeClientStream.Connect(5000);
		}
		catch (TimeoutException)
		{
			return 1;
		}
		try
		{
			using StreamReader streamReader = new StreamReader(namedPipeClientStream, null, detectEncodingFromByteOrderMarks: true, -1, leaveOpen: true);
			using StreamWriter streamWriter = new StreamWriter(namedPipeClientStream, null, -1, leaveOpen: true)
			{
				AutoFlush = true
			};
			long tickCount = Environment.TickCount64;
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				string text2 = text.Trim();
				if (text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hY())
				{
					break;
				}
				if (!(text2 != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hL()) || !(text2 != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hy()))
				{
					bool flag = o__dup100804(tickCount);
					if (flag && text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hL())
					{
						Bo.o.R();
					}
					streamWriter.WriteLine(i.o(flag, flag && Bo.o.v()));
				}
			}
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is ObjectDisposedException) ? true : false)
		{
		}
		o__dup100802(0);
		return 0;
	}

	private static bool o__dup100804(long P_0)
	{
		bool flag = Bo.o.o__dup100809();
		while (!flag && Environment.TickCount64 - P_0 < 4000)
		{
			Thread.Sleep(100);
			
		}
		return flag;
	}

	private static string v__dup100806(int P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hr());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static void R__dup100808(int P_0)
	{
		try
		{
			Process RIi = Process.GetProcessById(P_0);
			Thread thread = new Thread(() =>
			{
				RIi.WaitForExit();
				o__dup100802(0);
				Environment.Exit(0);
			});
			thread.IsBackground = true;
			thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hT();
			thread.Start();
		}
		catch (ArgumentException)
		{
			Environment.Exit(0);
		}
	}
}
internal static class BO
{
	private static readonly ConcurrentDictionary<string, string> vZz = new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private const int vZG = 256;

	public static string o(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		if (vZz.TryGetValue(P_0, out string value))
		{
			return value;
		}
		string text = v(P_0);
		if (vZz.Count >= 256)
		{
			vZz.Clear();
		}
		vZz[P_0] = text;
		return text;
	}

	private static string v(string P_0)
	{
		try
		{
			if (P_0.Contains('\\'))
			{
				if (!File.Exists(P_0))
				{
					return WF.R__dup155(P_0);
				}
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(P_0);
				string text = (versionInfo.FileDescription ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Trim();
				if (text.Length == 0)
				{
					text = (versionInfo.ProductName ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Trim();
				}
				if (text.Length == 0 || text.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KK(), StringComparison.Ordinal))
				{
					return WF.R__dup155(P_0);
				}
				return text;
			}
			if (P_0.Contains('_'))
			{
				return R(P_0) ?? WF.R__dup155(P_0);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KV() + WF.R__dup155(P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
		return WF.R__dup155(P_0);
	}

	private static string? R(string P_0)
	{
		string text = new PackageManager().FindPackagesForUser(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_0).FirstOrDefault()?.DisplayName?.Trim();
		if (!string.IsNullOrEmpty(text) && !text.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ks(), StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return null;
	}

	public static string o(int P_0, string P_1)
	{
		if (P_0 <= 0)
		{
			return P_1;
		}
		nint num = ZV.o__dup100924(4096u, false, (uint)P_0);
		if (num == 0)
		{
			return P_1;
		}
		try
		{
			char[] array = new char[256];
			uint num2 = (uint)array.Length;
			if (o(num, ref num2, array) == 0 && num2 > 1)
			{
				return new string(array, 0, (int)(num2 - 1));
			}
			char[] array2 = new char[1024];
			uint num3 = (uint)array2.Length;
			return (ZV.o__dup100925(num, 0u, array2, ref num3) && num3 != 0) ? new string(array2, 0, (int)num3) : P_1;
		}
		finally
		{
			ZV.k__dup100992(num);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetPackageFamilyName")]
	private static extern int o(nint P_0, ref uint P_1, [Out] char[] P_2);
}

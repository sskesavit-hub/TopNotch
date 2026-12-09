using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using W;
using Windows.ApplicationModel;

namespace Z;

internal static class Zt
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o QRm = new o();

		public static Func<bool> QRz;

		internal bool o__dup100793()
		{
			return Zt.o__dup100792(W());
		}
	}

	private const string vyC = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";

	private const string vyM = "TopNotch";

	private const string vyD = "TopNotchStartup";

	private static volatile int vyF = -1;

	[SpecialName]
	private static string o__dup100791()
	{
		return Environment.ProcessPath ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	[SpecialName]
	private static bool v()
	{
		return o__dup100791().StartsWith(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMv()), StringComparison.OrdinalIgnoreCase);
	}

	public static void R()
	{
		if (ZD.E())
		{
			return;
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMR(), writable: true);
			if (registryKey?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW()) is string { Length: not 0 } text)
			{
				string text2 = text.Trim('"');
				if (!string.Equals(text2, o__dup100791(), StringComparison.OrdinalIgnoreCase) && (v() || !File.Exists(text2)))
				{
					registryKey.SetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m() + o__dup100791() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m());
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMQ() + text2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vME());
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMW() + ex.Message);
		}
	}

	[SpecialName]
	public static bool Q()
	{
		int num = vyF;
		if (num < 0)
		{
			return o__dup100792(W());
		}
		E();
		return num == 1;
	}

	public static void E()
	{
		Task.Run(() => o__dup100792(W()));
	}

	private static bool o__dup100792(bool P_0)
	{
		vyF = (P_0 ? 1 : 0);
		return P_0;
	}

	[SpecialName]
	public static bool W()
	{
		if (ZD.E())
		{
			try
			{
				StartupTaskState state = StartupTask.GetAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMk()).AsTask().GetAwaiter()
					.GetResult()
					.State;
				return (state == StartupTaskState.Enabled || state == StartupTaskState.EnabledByPolicy) ? true : false;
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMB() + ex.Message);
				return false;
			}
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMR());
			return registryKey?.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW()) is string text && text.Length > 0;
		}
		catch
		{
			return false;
		}
	}

	public static bool v(bool P_0)
	{
		return o__dup100792(R(P_0));
	}

	private static bool R(bool P_0)
	{
		if (ZD.E())
		{
			try
			{
				StartupTask result = StartupTask.GetAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMk()).AsTask().GetAwaiter()
					.GetResult();
				if (P_0)
				{
					StartupTaskState result2 = result.RequestEnableAsync().AsTask().GetAwaiter()
						.GetResult();
					return (result2 == StartupTaskState.Enabled || result2 == StartupTaskState.EnabledByPolicy) ? true : false;
				}
				result.Disable();
				return false;
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMX() + ex.Message);
				return W();
			}
		}
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMR(), writable: true);
			if (registryKey == null)
			{
				return false;
			}
			if (P_0)
			{
				registryKey.SetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m() + o__dup100791() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m());
			}
			else
			{
				registryKey.DeleteValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), throwOnMissingValue: false);
			}
			return P_0;
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMZ() + ex2.Message);
			return false;
		}
	}
}
internal struct ZT
{
	public uint vjo;

	public uint vjv;

	public double vjR;
}

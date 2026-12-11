using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace Z;

internal sealed class ZC : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Qvz = new o();

		public static Func<(nint Window, bool Xaml), bool> QvG;

		public static Func<(nint Window, bool Xaml), string> QvP;

		internal bool o__dup100065((nint Window, bool Xaml) h)
		{
			return h.Xaml;
		}

		internal string v((nint Window, bool Xaml) f)
		{
			if (!f.Xaml)
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYi();
			}
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYb();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public (nint Window, bool Xaml) QRo;

		internal bool o((nint Window, bool Xaml) h)
		{
			return h.Window == QRo.Window;
		}
	}

	private const int vYR = 0;

	private const int vYQ = 6;

	private const int vYE = 9;

	private const byte vYW = 175;

	private const byte vYk = 174;

	private const uint vYB = 2u;

	private const int vYX = -20;

	private const int vYZ = 8;

	private const int vYN = 134217728;

	private const uint vYl = 18u;

	private const int vYC = 1200;

	private const int vYM = 400;

	private const double vYD = 2.0;

	private readonly object vYF = new object();

	private readonly List<(nint Window, bool Xaml)> vYx = new List<(nint, bool)>();

	private bool vYp;

	private long vYg;

	private bool vYa;

	private volatile bool vYe;

	private volatile bool vYt;

	private static bool vYw;

	[SpecialName]
	public bool o__dup100051()
	{
		return vYt;
	}

	[SpecialName]
	public bool v__dup100060()
	{
		return vYe;
	}

	public bool R()
	{
		lock (vYF)
		{
			vYp = true;
		}
		List<(nint, bool)> list = W();
		if (list.Count == 0)
		{
			vYt = true;
			try
			{
				o__dup100058(175, 0, 0u, 0u);
				o__dup100058(175, 0, 2u, 0u);
				o__dup100058(174, 0, 0u, 0u);
				o__dup100058(174, 0, 2u, 0u);
				Thread.Sleep(150);
			}
			finally
			{
				vYt = false;
			}
			list = W();
		}
		lock (vYF)
		{
			if (!vYp)
			{
				return false;
			}
			vYg = Environment.TickCount64;
			o__dup100052(list);
			if (list.Count == 0)
			{
				vYa = false;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCI());
				defaultInterpolatedStringHandler.AppendFormatted(Environment.OSVersion.Version.Build);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCu());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCS() + v__dup100061(list));
		return true;
	}

	public void Q()
	{
		bool flag = false;
		lock (vYF)
		{
			if (!vYp)
			{
				return;
			}
			foreach (var item2 in vYx)
			{
				nint item = item2.Window;
				if (!v__dup100062(item))
				{
					flag = true;
				}
				else if (!R(item))
				{
					o__dup100055(item, 6);
				}
			}
			if (vYx.Count > 0 && !flag && vYx.Any(((nint Window, bool Xaml) h) => h.Xaml))
			{
				return;
			}
			long tickCount = Environment.TickCount64;
			if ((double)(tickCount - vYg) < 2000.0)
			{
				return;
			}
			vYg = tickCount;
		}
		List<(nint, bool)> list = W();
		lock (vYF)
		{
			if (!vYp)
			{
				return;
			}
			bool flag2 = list.Any(((nint Window, bool Xaml) f) => !vYx.Any(((nint Window, bool Xaml) h) => h.Window == f.Window));
			if ((list.Count > 0) | flag)
			{
				o__dup100052(list);
			}
			if (list.Count == 0)
			{
				if (!vYa)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(95, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCK());
					defaultInterpolatedStringHandler.AppendFormatted(Environment.OSVersion.Version.Build);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCV());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				vYa = true;
			}
			else if (flag2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCs() + v__dup100061(list));
				vYa = false;
			}
		}
	}

	public void E()
	{
		lock (vYF)
		{
			vYp = false;
			foreach (var (num, flag) in vYx)
			{
				if (v__dup100062(num))
				{
					o__dup100055(num, 9);
					if (flag)
					{
						o__dup100055(num, 0);
					}
				}
			}
			vYx.Clear();
			vYe = false;
		}
	}

	private void o__dup100052(List<(nint Window, bool Xaml)> found)
	{
		foreach (var item2 in found)
		{
			nint item = item2.Window;
			if (!R(item))
			{
				o__dup100055(item, 6);
			}
		}
		vYx.Clear();
		vYx.AddRange(found);
		vYe = found.Count > 0;
	}

	private static string v__dup100061(List<(nint Window, bool Xaml)> found)
	{
		return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), found.Select(((nint Window, bool Xaml) f) => (!f.Xaml) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYi() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYb()));
	}

	private static List<(nint Window, bool Xaml)> W()
	{
		List<(nint, bool)> list = new List<(nint, bool)>();
		nint num = 0;
		while ((num = o__dup100054(0, num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCL(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())) != 0)
		{
			if (o__dup100054(num, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) != 0)
			{
				list.Add((num, false));
				break;
			}
		}
		nint num2 = k();
		if (num2 != 0)
		{
			list.Add((num2, true));
		}
		return list;
	}

	private static nint k()
	{
		o__dup100057(B(), out uint num);
		nint num2 = 0;
		while ((num2 = o__dup100054(0, num2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCy(), null)) != 0)
		{
			o__dup100057(num2, out uint num3);
			if (num != 0 && num3 != num)
			{
				continue;
			}
			int num4 = v__dup100063(num2, -20);
			if ((num4 & 8) == 0 || (num4 & 0x8000000) == 0)
			{
				continue;
			}
			uint? num5 = o__dup100053(num2);
			if (num5.HasValue)
			{
				uint valueOrDefault = num5.GetValueOrDefault();
				if (valueOrDefault != 18)
				{
					continue;
				}
			}
			else
			{
				bool flag = !o__dup100056(num2, out Zc zc);
				if (!flag)
				{
					int num6 = zc.vrH - zc.vrd;
					bool flag2 = ((num6 <= 0 || num6 > 1200) ? true : false);
					flag = flag2;
				}
				bool flag3 = flag;
				if (!flag3)
				{
					int num6 = zc.vrU - zc.vrO;
					bool flag2 = ((num6 <= 0 || num6 > 400) ? true : false);
					flag3 = flag2;
				}
				if (flag3)
				{
					continue;
				}
			}
			return num2;
		}
		return 0;
	}

	private static uint? o__dup100053(nint P_0)
	{
		if (vYw)
		{
			return null;
		}
		try
		{
			uint value;
			return v__dup100064(P_0, out value) ? new uint?(value) : ((uint?)null);
		}
		catch (EntryPointNotFoundException)
		{
			vYw = true;
			return null;
		}
	}

	public void Dispose()
	{
		E();
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindowExW")]
	private static extern nint o__dup100054(nint P_0, nint P_1, string? P_2, string? P_3);

	[DllImport("user32.dll", EntryPoint = "ShowWindowAsync")]
	private static extern bool o__dup100055(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "IsWindow")]
	private static extern bool v__dup100062(nint P_0);

	[DllImport("user32.dll", EntryPoint = "IsIconic")]
	private static extern bool R(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
	private static extern int v__dup100063(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "GetShellWindow")]
	private static extern nint B();

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	private static extern bool o__dup100056(nint P_0, out Zc P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o__dup100057(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowBand")]
	private static extern bool v__dup100064(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "keybd_event")]
	private static extern void o__dup100058(byte P_0, byte P_1, uint P_2, nuint P_3);

	[CompilerGenerated]
	private bool o__dup100059((nint Window, bool Xaml) f)
	{
		return !vYx.Any(((nint Window, bool Xaml) h) => h.Window == f.Window);
	}
}
internal struct Zc
{
	public int vrd;

	public int vrO;

	public int vrH;

	public int vrU;

	[SpecialName]
	public readonly int o()
	{
		return vrH - vrd;
	}

	[SpecialName]
	public readonly int v()
	{
		return vrU - vrO;
	}

	public readonly bool o(int P_0, int P_1)
	{
		if (P_0 >= vrd && P_0 < vrH && P_1 >= vrO)
		{
			return P_1 < vrU;
		}
		return false;
	}
}

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Platform;
using W;
using v;

namespace Z;

internal sealed class ZE : IDisposable
{
	[CompilerGenerated]
	private sealed class o
	{
		public ZE Qom;

		public nint Qoz;

		public Zc QoG;

		public nint QoP;

		internal bool o__dup100234(nint P_0, nint P_1)
		{
			if (P_0 == Qom.vVb)
			{
				return true;
			}
			if (!ZV.F(P_0) || ZV.x(P_0))
			{
				return true;
			}
			if (!ZV.o__dup100941(P_0, out Zc rect))
			{
				return true;
			}
			if (rect.o() <= 0 || rect.v() <= 0)
			{
				return true;
			}
			if (!ZE.o__dup100233(in rect, in Qom.vVq))
			{
				return true;
			}
			if (W(P_0) || Q(P_0) || E(P_0))
			{
				return true;
			}
			if (((ulong)ZV.R__dup100977(P_0, -20) & 0x20uL) != 0L)
			{
				return true;
			}
			if (Qoz == 0)
			{
				Qoz = P_0;
				QoG = rect;
			}
			if (Qom.R(P_0) && R(P_0, in rect) && (!ZV.p(P_0) || ZE.o__dup100230(P_0, in rect)))
			{
				QoP = P_0;
				return false;
			}
			return true;
		}
	}

	private const int vVh = 140;

	private const int vVI = 380;

	private const int vVu = 8;

	private static readonly string[] vVS = new string[4]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZq(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi()
	};

	private static readonly string[] vVK = new string[3]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNi(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNj()
	};

	private static readonly string[] vVV = new string[6]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNn(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNm(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNP()
	};

	private readonly ZV.W vVs;

	private string vVY = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private readonly nint[] vVL;

	private readonly Lock vVy = new Lock();

	private readonly Timer vVr;

	private int vVT;

	private Zc vVq;

	private nint vVi;

	private nint vVb;

	private long vVj;

	private static readonly long vVn = Stopwatch.Frequency / 20;

	private long vVJ;

	private static readonly long vVm = Stopwatch.Frequency / 8;

	private long vVz;

	private static readonly long vVG = Stopwatch.Frequency;

	private nint vVP;

	private Zc vso;

	private int vsv;

	private nint vsR;

	private string vsQ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private Occlusion vsE;

	[CompilerGenerated]
	private bool vsW;

	[CompilerGenerated]
	private string vsk = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private int vsB;

	[CompilerGenerated]
	private string vsX = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private int vsZ;

	[CompilerGenerated]
	private bool vsN;

	[CompilerGenerated]
	private Action<Occlusion>? vsl;

	private const uint vsC = 11u;

	private const uint vsM = 22u;

	private const int vsD = 2;

	[CompilerGenerated]
	private int vsF;

	[SpecialName]
	[CompilerGenerated]
	public Occlusion o__dup100219()
	{
		return vsE;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100220(Occlusion P_0)
	{
		vsE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vsW;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100221(bool P_0)
	{
		vsW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vsk;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100222(string P_0)
	{
		vsk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return vsB;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100223(int P_0)
	{
		vsB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string E()
	{
		return vsX;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(string P_0)
	{
		vsX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int W()
	{
		return vsZ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(int P_0)
	{
		vsZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return vsN;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(bool P_0)
	{
		vsN = P_0;
	}

	[SpecialName]
	public bool B()
	{
		return vu.o(k(), W(), Q(), C());
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100224(Action<Occlusion>? P_0)
	{
		Action<Occlusion> action = vsl;
		Action<Occlusion> action2;
		do
		{
			action2 = action;
			Action<Occlusion> value = (Action<Occlusion>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vsl, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<Occlusion>? P_0)
	{
		Action<Occlusion> action = vsl;
		Action<Occlusion> action2;
		do
		{
			action2 = action;
			Action<Occlusion> value = (Action<Occlusion>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vsl, value, action2);
		}
		while ((object)action != action2);
	}

	public ZE()
	{
		vVs = o__dup100228;
		vVr = new Timer(o__dup100229, null, -1, -1);
		vVL = new nint[3]
		{
			o__dup100225(3u, 3u),
			o__dup100225(11u, 11u),
			o__dup100225(22u, 23u)
		};
	}

	private nint o__dup100225(uint P_0, uint P_1)
	{
		return ZV.o__dup100939(P_0, P_1, 0, vVs, 0u, 0u, 2u);
	}

	private static bool o__dup100226(uint P_0)
	{
		if (P_0 == 3 || P_0 == 11 || P_0 - 22 <= 1)
		{
			return true;
		}
		return false;
	}

	public void o__dup100227(Zc P_0, nint P_1)
	{
		using (vVy.EnterScope())
		{
			vVq = P_0;
			vVb = P_1;
			vVi = ZV.o__dup100914(new ZU
			{
				vrf = (P_0.vrd + P_0.vrH) / 2,
				vrA = (P_0.vrO + P_0.vrU) / 2
			}, 2u);
		}
		R(true);
	}

	private void o__dup100228(nint P_0, uint P_1, nint P_2, int P_3, int P_4, uint P_5, uint P_6)
	{
		if (P_3 != 0 || !o__dup100226(P_1))
		{
			return;
		}
		try
		{
			R(false);
			X();
		}
		catch (Exception value)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNS());
			defaultInterpolatedStringHandler.AppendFormatted(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNl());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private void X()
	{
		Volatile.Write(ref vVT, 2);
		try
		{
			vVr.Change(140, -1);
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private void o__dup100229(object? P_0)
	{
		try
		{
			R(true);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNK() + ex);
		}
		if (Interlocked.Decrement(ref vVT) > 0)
		{
			try
			{
				vVr.Change(380, -1);
			}
			catch (ObjectDisposedException)
			{
			}
		}
	}

	public void Z()
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (timestamp - vVJ < vVm)
		{
			return;
		}
		vVJ = timestamp;
		nint num = ZV.k__dup100993();
		ZV.o__dup100941(num, out Zc a);
		bool flag;
		bool flag2;
		int num2;
		using (vVy.EnterScope())
		{
			flag = num != vVP || !v(in a, in vso);
			flag2 = o__dup100219() == Occlusion.Fullscreen;
			num2 = vsv;
		}
		if (!flag)
		{
			if (!flag2 || (l() == num2 && timestamp - vVz < vVG))
			{
				return;
			}
			vVz = timestamp;
		}
		R(true);
	}

	public void R(bool P_0 = false)
	{
		string text = null;
		Occlusion occlusion;
		using (vVy.EnterScope())
		{
			long timestamp = Stopwatch.GetTimestamp();
			if (!P_0 && timestamp - vVj < vVn)
			{
				return;
			}
			vVj = timestamp;
			string text2 = R();
			string text3 = E();
			occlusion = N();
			if (occlusion == o__dup100219() && text2 == R() && text3 == E())
			{
				return;
			}
			if (occlusion != o__dup100219() && occlusion != Occlusion.Clear)
			{
				text = vVY;
			}
			o__dup100220(occlusion);
		}
		if (text != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNV());
			defaultInterpolatedStringHandler.AppendFormatted(occlusion);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		vsl?.Invoke(occlusion);
	}

	private Occlusion N()
	{
		nint num = ZV.k__dup100993();
		ZV.o__dup100941(num, out Zc zc);
		vVP = num;
		vso = zc;
		vsv = l();
		o__dup100221(vsv == 3 && R(num));
		v(v(num));
		ZV.v__dup100970(num, out var num2);
		v((int)num2);
		v(!ZV.x(num) && R(num) && ZW.o(W(), E(), num));
		var (num3, rect) = M();
		if (num3 == 0)
		{
			o__dup100222(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			o__dup100223(0);
			return Occlusion.Clear;
		}
		var (result, text) = Q(num3, in rect);
		o__dup100222(text);
		vVY = o__dup100232(num3, in rect, text);
		ZV.v__dup100970(num3, out var num4);
		o__dup100223((int)num4);
		if (num4 == (uint)Environment.ProcessId)
		{
			return Occlusion.Clear;
		}
		bool flag = R(num);
		if (flag)
		{
			int num5 = vsv;
			bool flag2 = (uint)(num5 - 3) <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return Occlusion.Fullscreen;
		}
		if (vsv == 2 && R(num3) && o__dup100230(num3, in rect))
		{
			return Occlusion.Fullscreen;
		}
		return result;
	}

	private static bool o__dup100230(nint P_0, in Zc rect)
	{
		nint num = ZV.W__dup100991(P_0, 2u);
		Zu zu = new Zu
		{
			vrJ = (uint)Marshal.SizeOf<Zu>()
		};
		if (ZV.o__dup100915(num, ref zu) && Math.Abs(rect.vrd - zu.vrm.vrd) <= 2 && Math.Abs(rect.vrO - zu.vrm.vrO) <= 2 && Math.Abs(rect.vrH - zu.vrm.vrH) <= 2)
		{
			return Math.Abs(rect.vrU - zu.vrm.vrU) <= 2;
		}
		return false;
	}

	private static bool v(nint P_0, in Zc rect)
	{
		nint num = ZV.W__dup100991(P_0, 2u);
		Zu zu = new Zu
		{
			vrJ = (uint)Marshal.SizeOf<Zu>()
		};
		if (!ZV.o__dup100915(num, ref zu))
		{
			return false;
		}
		int num2 = zu.vrm.vrO - rect.vrO;
		int num3 = Math.Max(zu.vrm.vrd - rect.vrd, rect.vrH - zu.vrm.vrH);
		return num2 > num3 + 2;
	}

	private static bool o__dup100231(nint P_0)
	{
		return ((ulong)ZV.R__dup100977(P_0, -16) & 0x40000uL) != 0;
	}

	private static bool R(nint P_0, in Zc rect)
	{
		nint num = ZV.W__dup100991(P_0, 2u);
		Zu zu = new Zu
		{
			vrJ = (uint)Marshal.SizeOf<Zu>()
		};
		if (ZV.o__dup100915(num, ref zu) && rect.vrd <= zu.vrm.vrd && rect.vrO <= zu.vrm.vrO && rect.vrH >= zu.vrm.vrH)
		{
			return rect.vrU >= zu.vrm.vrU;
		}
		return false;
	}

	private static int l()
	{
		if (ZV.o__dup100948(out int result) != 0)
		{
			return 0;
		}
		return result;
	}

	[SpecialName]
	[CompilerGenerated]
	public int C()
	{
		return vsF;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(int P_0)
	{
		vsF = P_0;
	}

	private (nint Window, Zc Rect) M()
	{
		nint Qoz = 0;
		Zc QoG = default;
		nint QoP = 0;
		ZV.o__dup100940((nint P_0, nint P_1) =>
		{
			if (P_0 == vVb)
			{
				return true;
			}
			if (!ZV.F(P_0) || ZV.x(P_0))
			{
				return true;
			}
			if (!ZV.o__dup100941(P_0, out Zc rect))
			{
				return true;
			}
			if (rect.o() <= 0 || rect.v() <= 0)
			{
				return true;
			}
			if (!o__dup100233(in rect, in vVq))
			{
				return true;
			}
			if (W(P_0) || Q(P_0) || E(P_0))
			{
				return true;
			}
			if (((ulong)ZV.R__dup100977(P_0, -20) & 0x20uL) != 0L)
			{
				return true;
			}
			if (Qoz == 0)
			{
				Qoz = P_0;
				QoG = rect;
			}
			if (R(P_0) && R(P_0, in rect) && (!ZV.p(P_0) || o__dup100230(P_0, in rect)))
			{
				QoP = P_0;
				return false;
			}
			return true;
		}, 0);
		uint num = 0u;
		if (QoP != 0)
		{
			ZV.v__dup100970(QoP, out num);
		}
		R((int)num);
		return (Window: Qoz, Rect: QoG);
	}

	private (Occlusion State, string Process) Q(nint P_0, in Zc rect)
	{
		if (P_0 == 0 || P_0 == vVb)
		{
			return (State: Occlusion.Clear, Process: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		if (W(P_0))
		{
			return (State: Occlusion.Clear, Process: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		ZV.v__dup100970(P_0, out var num);
		if (num == (uint)Environment.ProcessId)
		{
			return (State: Occlusion.Clear, Process: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		string text = v(P_0);
		if (Array.IndexOf(vVV, text) >= 0)
		{
			return (State: Occlusion.Clear, Process: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		if (ZV.x(P_0) || !ZV.F(P_0) || Q(P_0))
		{
			return (State: Occlusion.Clear, Process: text);
		}
		if (!ZV.p(P_0) && R(P_0) && R(P_0, in rect) && (o__dup100230(P_0, in rect) || !o__dup100231(P_0) || v(P_0, in rect)))
		{
			return (State: Occlusion.Fullscreen, Process: text);
		}
		return (State: ((ZV.p(P_0) || rect.vrO <= vVq.vrO + 8) && o__dup100233(in rect, in vVq)) ? Occlusion.Covered : Occlusion.Clear, Process: text);
	}

	private string v(nint P_0)
	{
		if (P_0 == vsR)
		{
			return vsQ;
		}
		vsR = P_0;
		vsQ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		try
		{
			ZV.v__dup100970(P_0, out var num);
			if (num != 0)
			{
				string text = ZW.v((int)num);
				if (text.Length > 0)
				{
					vsQ = Path.GetFileNameWithoutExtension(text).ToLowerInvariant();
				}
				else
				{
					using Process process = Process.GetProcessById((int)num);
					vsQ = process.ProcessName.ToLowerInvariant();
				}
			}
		}
		catch
		{
		}
		return vsQ;
	}

	private bool R(nint P_0)
	{
		if (vVi != 0)
		{
			return ZV.W__dup100991(P_0, 2u) == vVi;
		}
		return true;
	}

	private static bool Q(nint P_0)
	{
		if (ZV.v__dup100972(P_0, 14u, out var num, 4) == 0)
		{
			return num != 0;
		}
		return false;
	}

	private static bool E(nint P_0)
	{
		char[] array = new char[64];
		int num = ZV.o__dup100943(P_0, array, array.Length);
		if (num > 0 && Array.IndexOf(vVK, new string(array, 0, num)) >= 0)
		{
			return true;
		}
		ulong num2 = (ulong)ZV.R__dup100977(P_0, -20);
		if ((num2 & 0x80080) != 524416)
		{
			return (num2 & 0x88) == 136;
		}
		return true;
	}

	private string o__dup100232(nint P_0, in Zc rect, string P_2)
	{
		char[] array = new char[128];
		int val = ZV.o__dup100943(P_0, array, array.Length);
		char[] array2 = new char[128];
		int val2 = ZV.v__dup100969(P_0, array2, array2.Length);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(54, 13);
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNs());
		defaultInterpolatedStringHandler.AppendFormatted(new string(array2, 0, Math.Max(0, val2)));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNY());
		defaultInterpolatedStringHandler.AppendFormatted(new string(array, 0, Math.Max(0, val)));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNL());
		defaultInterpolatedStringHandler.AppendFormatted(rect.vrd);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(rect.vrO);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNy());
		defaultInterpolatedStringHandler.AppendFormatted(rect.vrH);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(rect.vrU);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
		defaultInterpolatedStringHandler.AppendFormatted(ZV.p(P_0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNr() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNT());
		defaultInterpolatedStringHandler.AppendFormatted(vVq.vrd);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(vVq.vrO);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNy());
		defaultInterpolatedStringHandler.AppendFormatted(vVq.vrH);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
		defaultInterpolatedStringHandler.AppendFormatted(vVq.vrU);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNq());
		defaultInterpolatedStringHandler.AppendFormatted(vsv);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static bool W(nint P_0)
	{
		char[] array = new char[64];
		int num = ZV.o__dup100943(P_0, array, array.Length);
		if (num > 0)
		{
			return Array.IndexOf(vVS, new string(array, 0, num)) >= 0;
		}
		return false;
	}

	private static bool o__dup100233(in Zc a, in Zc b)
	{
		if (a.vrd < b.vrH && a.vrH > b.vrd && a.vrO < b.vrU)
		{
			return a.vrU > b.vrO;
		}
		return false;
	}

	private static bool v(in Zc a, in Zc b)
	{
		if (a.vrd == b.vrd && a.vrO == b.vrO && a.vrH == b.vrH)
		{
			return a.vrU == b.vrU;
		}
		return false;
	}

	public void Dispose()
	{
		nint[] array = vVL;
		foreach (nint num in array)
		{
			if (num != 0)
			{
				ZV.D(num);
			}
		}
		vVr.Dispose();
		GC.KeepAlive(vVs);
	}
}
internal static class Ze
{
	private struct o
	{
		public Guid QRn;

		public uint QRJ;
	}

	[ComImport]
	[Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface v
	{
		int o(out uint P_0);

		int o(uint P_0, out o P_1);

		[PreserveSig]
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
	[Guid("000214F9-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface Q
	{
		void o([Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder P_0, int P_1, nint P_2, uint P_3);
	}

	[ComImport]
	[Guid("00021401-0000-0000-C000-000000000046")]
	private class E
	{
	}

	private const int vyB = 1024;

	private const int vyX = 32;

	private const short vyZ = 31;

	private static readonly Guid vyN = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCP());

	private const uint vyl = 5u;

	public static (string Target, string AppId) o__dup100245(string P_0)
	{
		object obj = null;
		try
		{
			obj = new E();
			((R)obj).o(P_0, 0);
			StringBuilder stringBuilder = new StringBuilder(1024);
			((Q)obj).o(stringBuilder, stringBuilder.Capacity, 0, 0u);
			return (Target: Environment.ExpandEnvironmentVariables(stringBuilder.ToString()), AppId: o__dup100246((v)obj));
		}
		catch (Exception ex) when ((ex is COMException || ex is IOException || ex is UnauthorizedAccessException || ex is InvalidCastException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMo() + Path.GetFileName(P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return (Target: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), AppId: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		finally
		{
			if (obj != null)
			{
				Marshal.ReleaseComObject(obj);
			}
		}
	}

	private static string o__dup100246(v P_0)
	{
		o o2 = new o
		{
			QRn = vyN,
			QRJ = 5u
		};
		nint num = Marshal.AllocCoTaskMem(32);
		try
		{
			for (int i = 0; i < 32; i++)
			{
				Marshal.WriteByte(num, i, 0);
			}
			if (P_0.o(ref o2, num) != 0)
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			string? result = ((Marshal.ReadInt16(num) == 31) ? (Marshal.PtrToStringUni(Marshal.ReadIntPtr(num, 8)) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			o__dup100247(num);
			return result;
		}
		finally
		{
			Marshal.FreeCoTaskMem(num);
		}
	}

	[DllImport("ole32.dll", EntryPoint = "PropVariantClear")]
	private static extern int o__dup100247(nint P_0);
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;
using X;

namespace Z;

internal sealed class Zo : IDisposable
{
	private const string vKX = "NotchPixelDrawer";

	private const int vKZ = 1410;

	private readonly nint vKN;

	private static readonly nint vKl = ZV.o__dup100911((nint)0, (nint)32512);

	private static readonly ZH vKC = o;

	private static readonly Dictionary<nint, Zo> vKM = new Dictionary<nint, Zo>();

	private static Zo? vKD;

	private static bool vKF;

	[CompilerGenerated]
	private nint vKx;

	[CompilerGenerated]
	private int vKp;

	[CompilerGenerated]
	private int vKg;

	[CompilerGenerated]
	private uint vKa = 96u;

	[CompilerGenerated]
	private bool vKe;

	[CompilerGenerated]
	private ZU vKt;

	[CompilerGenerated]
	private Action? vKw;

	[CompilerGenerated]
	private Action<int, int>? vKf;

	[CompilerGenerated]
	private Action? vKA;

	private const uint vKd = 3u;

	[CompilerGenerated]
	private Action<ZU, uint>? vKO;

	[CompilerGenerated]
	private Action<ZU, bool>? vKH;

	[CompilerGenerated]
	private Action<ZU, int>? vKU;

	[CompilerGenerated]
	private Action<ZU>? vKc;

	[CompilerGenerated]
	private Action? vKh;

	[CompilerGenerated]
	private Action<int>? vKI;

	[CompilerGenerated]
	private Action<char>? vKu;

	[CompilerGenerated]
	private Action? vKS;

	public Func<ZU, nint>? vKK;

	private bool vKV;

	private bool vKs;

	public ZU vKY = new ZU
	{
		vrf = 200,
		vrA = 120
	};

	private bool vKL;

	[SpecialName]
	[CompilerGenerated]
	public nint o()
	{
		return vKx;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(nint P_0)
	{
		vKx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return vKp;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(int P_0)
	{
		vKp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return vKg;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(int P_0)
	{
		vKg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint Q()
	{
		return vKa;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(uint P_0)
	{
		vKa = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vKe;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		vKe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ZU W()
	{
		return vKt;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(ZU P_0)
	{
		vKt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vKw;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKw, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vKw;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKw, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<int, int>? P_0)
	{
		Action<int, int> action = vKf;
		Action<int, int> action2;
		do
		{
			action2 = action;
			Action<int, int> value = (Action<int, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKf, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<int, int>? P_0)
	{
		Action<int, int> action = vKf;
		Action<int, int> action2;
		do
		{
			action2 = action;
			Action<int, int> value = (Action<int, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKf, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action? P_0)
	{
		Action action = vKA;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKA, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action? P_0)
	{
		Action action = vKA;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKA, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<ZU, uint>? P_0)
	{
		Action<ZU, uint> action = vKO;
		Action<ZU, uint> action2;
		do
		{
			action2 = action;
			Action<ZU, uint> value = (Action<ZU, uint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<ZU, uint>? P_0)
	{
		Action<ZU, uint> action = vKO;
		Action<ZU, uint> action2;
		do
		{
			action2 = action;
			Action<ZU, uint> value = (Action<ZU, uint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<ZU, bool>? P_0)
	{
		Action<ZU, bool> action = vKH;
		Action<ZU, bool> action2;
		do
		{
			action2 = action;
			Action<ZU, bool> value = (Action<ZU, bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKH, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<ZU, bool>? P_0)
	{
		Action<ZU, bool> action = vKH;
		Action<ZU, bool> action2;
		do
		{
			action2 = action;
			Action<ZU, bool> value = (Action<ZU, bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKH, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<ZU, int>? P_0)
	{
		Action<ZU, int> action = vKU;
		Action<ZU, int> action2;
		do
		{
			action2 = action;
			Action<ZU, int> value = (Action<ZU, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKU, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<ZU, int>? P_0)
	{
		Action<ZU, int> action = vKU;
		Action<ZU, int> action2;
		do
		{
			action2 = action;
			Action<ZU, int> value = (Action<ZU, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKU, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<ZU>? P_0)
	{
		Action<ZU> action = vKc;
		Action<ZU> action2;
		do
		{
			action2 = action;
			Action<ZU> value = (Action<ZU>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKc, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<ZU>? P_0)
	{
		Action<ZU> action = vKc;
		Action<ZU> action2;
		do
		{
			action2 = action;
			Action<ZU> value = (Action<ZU>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKc, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(Action? P_0)
	{
		Action action = vKh;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKh, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(Action? P_0)
	{
		Action action = vKh;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKh, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<int>? P_0)
	{
		Action<int> action = vKI;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKI, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<int>? P_0)
	{
		Action<int> action = vKI;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKI, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<char>? P_0)
	{
		Action<char> action = vKu;
		Action<char> action2;
		do
		{
			action2 = action;
			Action<char> value = (Action<char>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKu, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<char>? P_0)
	{
		Action<char> action = vKu;
		Action<char> action2;
		do
		{
			action2 = action;
			Action<char> value = (Action<char>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKu, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(Action? P_0)
	{
		Action action = vKS;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vKS, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action? P_0)
	{
		Action action = vKS;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vKS, value, action2);
		}
		while ((object)action != action2);
	}

	public Zo()
	{
		vKN = ZV.o__dup100923(null);
	}

	private static nint o(nint P_0, uint P_1, nint P_2, nint P_3)
	{
		if (!vKM.TryGetValue(P_0, out Zo value))
		{
			if (vKD == null)
			{
				return ZV.o__dup100898(P_0, P_1, P_2, P_3);
			}
			value = vKD;
			vKM[P_0] = value;
		}
		return value.v(P_0, P_1, P_2, P_3);
	}

	[SpecialName]
	public bool k()
	{
		return vKV;
	}

	[SpecialName]
	public void v(bool P_0)
	{
		if (vKV != P_0)
		{
			vKV = P_0;
			if (o() != 0)
			{
				long num = ZV.R__dup100977(o(), -20);
				num = (P_0 ? (num | 0x8000000) : (num & -134217729));
				ZV.o__dup100919(o(), -20, (nint)num);
			}
		}
	}

	public void B()
	{
		if (o() != 0)
		{
			ZV.Z(o());
		}
	}

	public void o(int P_0, int P_1, int P_2, int P_3)
	{
		o(P_2);
		v(P_3);
		if (!vKF)
		{
			ZI zI = new ZI
			{
				vrV = (uint)Marshal.SizeOf<ZI>(),
				vrY = Marshal.GetFunctionPointerForDelegate(vKC),
				vrr = vKN,
				vrj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNk(),
				vrs = 8u,
				vrq = vKl
			};
			if (ZV.o__dup100896(ref zI) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (lastWin32Error != 1410)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNB());
					defaultInterpolatedStringHandler.AppendFormatted(lastWin32Error);
					throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
			vKF = true;
		}
		uint num = (uint)(0x280088 | (k() ? 134217728 : 0));
		vKD = this;
		try
		{
			o(ZV.o__dup100897(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNk(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNX(), 2147745792u, P_0, P_1, P_2, P_3, 0, 0, vKN, 0));
		}
		finally
		{
			vKD = null;
		}
		if (o() == 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNZ());
			defaultInterpolatedStringHandler2.AppendFormatted(Marshal.GetLastWin32Error());
			throw new InvalidOperationException(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		vKM[o()] = this;
		ZV.o__dup100902(o(), 0u, byte.MaxValue, 2u);
		int num2 = 1;
		ZV.o__dup100928(o(), 33u, ref num2, 4);
		o(ZV.E__dup100986(o()));
	}

	public void R(bool P_0)
	{
		if (o() != 0 && vKs != P_0)
		{
			vKs = P_0;
			nint num = ZV.R__dup100977(o(), -20);
			ZV.o__dup100919(o(), -20, P_0 ? (num | 0x20) : (num & ~(nint)32));
		}
	}

	public void v(int P_0, int P_1, int P_2, int P_3)
	{
		o(P_2);
		v(P_3);
		ZV.o__dup100901(o(), ZV.vqx, P_0, P_1, P_2, P_3, 512u);
	}

	public void o(bool P_0, bool P_1 = true)
	{
		o(P_0);
		if (P_0)
		{
			Xn.o(o());
		}
		P_1 &= !k();
		ZV.o__dup100900(o(), P_0 ? (P_1 ? 5 : 4) : 0);
		if (P_0 & P_1)
		{
			ZV.Z(o());
		}
	}

	public void X()
	{
		ZV.R__dup100978();
		ZV.R__dup100979(o(), 161u, 2, 0);
	}

	public void R(int P_0)
	{
		ZV.R__dup100978();
		ZV.R__dup100979(o(), 161u, P_0, 0);
	}

	private nint v(nint P_0, uint P_1, nint P_2, nint P_3)
	{
		try
		{
			return R(P_0, P_1, P_2, P_3);
		}
		catch (Exception value)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(26, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNN());
			defaultInterpolatedStringHandler.AppendFormatted(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNl());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			if (P_1 == 33 && vKV)
			{
				return 3;
			}
			return ZV.o__dup100898(P_0, P_1, P_2, P_3);
		}
	}

	private nint R(nint P_0, uint P_1, nint P_2, nint P_3)
	{
		switch (P_1)
		{
		case 131u:
			if (P_2 != 0)
			{
				return 0;
			}
			break;
		case 33u:
			if (k())
			{
				return 3;
			}
			break;
		case 36u:
		{
			ZS structure = Marshal.PtrToStructure<ZS>(P_3);
			structure.vTR = vKY;
			Marshal.StructureToPtr(structure, P_3, fDeleteOld: false);
			return 0;
		}
		case 274u:
			if ((P_2 & 0xFFF0) == 61488)
			{
				return 0;
			}
			break;
		case 15u:
			vKw?.Invoke();
			ZV.v__dup100963(P_0, (nint)0);
			return 0;
		case 3u:
			vKA?.Invoke();
			return 0;
		case 5u:
			o((short)(P_3 & 0xFFFF));
			v((short)((P_3 >> 16) & 0xFFFF));
			if (v() > 0 && R() > 0)
			{
				vKf?.Invoke(v(), R());
			}
			return 0;
		case 32u:
		{
			nint num = vKK?.Invoke(W()) ?? 0;
			ZV.v__dup100962((num == 0) ? vKl : num);
			return 1;
		}
		case 512u:
			o(v(P_3));
			if (!vKL)
			{
				ZK zK = new ZK
				{
					vTE = (uint)Marshal.SizeOf<ZK>(),
					vTW = 2u,
					vTk = P_0
				};
				ZV.o__dup100913(ref zK);
				vKL = true;
			}
			vKO?.Invoke(W(), (uint)P_2);
			return 0;
		case 675u:
			vKL = false;
			vKh?.Invoke();
			return 0;
		case 515u:
			o(v(P_3));
			vKc?.Invoke(W());
			return 0;
		case 513u:
			o(v(P_3));
			vKH?.Invoke(W(), arg2: true);
			return 0;
		case 514u:
			o(v(P_3));
			vKH?.Invoke(W(), arg2: false);
			return 0;
		case 522u:
		{
			ZU arg = v(P_3);
			ZV.o__dup100912(P_0, ref arg);
			vKU?.Invoke(arg, (short)((P_2 >> 16) & 0xFFFF));
			return 0;
		}
		case 256u:
		case 260u:
			vKI?.Invoke((int)P_2);
			return 0;
		case 258u:
			vKu?.Invoke((char)P_2);
			return 0;
		case 16u:
			vKS?.Invoke();
			return 0;
		case 736u:
		{
			o((uint)(P_2 & 0xFFFF));
			Zc zc = Marshal.PtrToStructure<Zc>(P_3);
			ZV.o__dup100901(P_0, 0, zc.vrd, zc.vrO, zc.o(), zc.v(), 20u);
			return 0;
		}
		}
		return ZV.o__dup100898(P_0, P_1, P_2, P_3);
	}

	private static ZU v(nint P_0)
	{
		return new ZU
		{
			vrf = (short)(P_0 & 0xFFFF),
			vrA = (short)((P_0 >> 16) & 0xFFFF)
		};
	}

	public void Dispose()
	{
		if (o() != 0)
		{
			vKM.Remove(o());
			Xn.v(o());
			ZV.o__dup100899(o());
		}
		o((nint)0);
	}

	public static void Z()
	{
		foreach (nint key in vKM.Keys)
		{
			Xn.o(key);
		}
	}
}
internal sealed class ZO : IDisposable
{
	private const uint vrF = 1u;

	private static readonly Guid vrx = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMG());

	private ZV.R vrp;

	private nint vrg;

	private bool vra;

	public static readonly uint vre = ZV.v__dup100968(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tB());

	private const uint vrt = 2u;

	private const uint vrw = 50u;

	public void o(nint P_0, string P_1, uint P_2)
	{
		vrg = o(P_2);
		vrp = new ZV.R
		{
			QQD = (uint)Marshal.SizeOf<ZV.R>(),
			QQF = P_0,
			QQx = 1u,
			QQp = 39u,
			QQg = 32770u,
			QQa = vrg,
			QQe = P_1,
			QQf = string.Empty,
			QQd = string.Empty,
			QQH = vrx
		};
		vra = o();
		if (!vra)
		{
			ZV.o__dup100932(2u, ref vrp);
			vra = o();
		}
		if (!vra)
		{
			vrp.QQp &= 4294967263u;
			vrp.QQH = Guid.Empty;
			vra = o();
		}
		v();
	}

	private bool o()
	{
		nint num = ZV.l(vrg);
		vrp.QQa = ((num != 0) ? num : vrg);
		try
		{
			return ZV.o__dup100932(0u, ref vrp);
		}
		finally
		{
			vrp.QQa = vrg;
			if (num != 0)
			{
				ZV.N(num);
			}
		}
	}

	public static void v()
	{
		try
		{
			nint num = ZV.o__dup100931(0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT(), null);
			nint num2 = ((num == 0) ? 0 : ZV.o__dup100931(num, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zq(), null));
			nint num3 = ((num2 == 0) ? 0 : ZV.o__dup100931(num2, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMb(), null));
			o((num3 == 0) ? 0 : ZV.o__dup100931(num3, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMj(), null));
			nint num4 = ZV.o__dup100931(0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMn(), null);
			o((num4 == 0) ? 0 : ZV.o__dup100931(num4, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMj(), null));
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMJ() + ex.Message);
		}
	}

	private static void o(nint P_0)
	{
		if (P_0 == 0 || !ZV.o__dup100941(P_0, out Zc zc))
		{
			return;
		}
		for (int i = 4; i < zc.v(); i += 8)
		{
			for (int j = 4; j < zc.o(); j += 8)
			{
				if (o(P_0, 512u, 0, (i << 16) | (j & 0xFFFF), 2u, 50u, out var _) == 0)
				{
					return;
				}
			}
		}
	}

	[DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW", SetLastError = true)]
	private static extern nint o(nint P_0, uint P_1, nint P_2, nint P_3, uint P_4, uint P_5, out nint P_6);

	public void R()
	{
		if (vrg != 0)
		{
			vra = o();
		}
	}

	public void o(string P_0)
	{
		if (vra)
		{
			vrp.QQe = P_0;
			uint num = ((vrp.QQH != Guid.Empty) ? 32u : 0u);
			uint qQp = vrp.QQp;
			vrp.QQp = 4 | num;
			ZV.o__dup100932(1u, ref vrp);
			vrp.QQp = qQp;
		}
	}

	public static int o(nint P_0, IReadOnlyList<Zd> P_1)
	{
		nint num = ZV.W__dup100990();
		if (num == 0)
		{
			return 0;
		}
		try
		{
			foreach (Zd item in P_1)
			{
				if (item.W())
				{
					ZV.o__dup100933(num, 2048u, 0u, null);
					continue;
				}
				uint num2 = (uint)(0 | (item.Q() ? 8 : 0)) | ((!item.E()) ? 1u : 0u);
				ZV.o__dup100933(num, num2, (nuint)item.v(), item.R());
			}
			ZV.o__dup100907(out ZU zU);
			ZV.Z(P_0);
			return ZV.o__dup100934(num, 258u, zU.vrf, zU.vrA, 0, P_0, 0);
		}
		finally
		{
			ZV.X__dup100996(num);
		}
	}

	private static nint o(int P_0)
	{
		try
		{
			string processPath = Environment.ProcessPath;
			if (processPath == null)
			{
				return 0;
			}
			if (ZV.o__dup100936(processPath, 0, out var num, out var num2, 1u) == 0)
			{
				return 0;
			}
			nint result = ((P_0 > 20) ? num : num2);
			nint num3 = ((P_0 > 20) ? num2 : num);
			if (num3 != 0)
			{
				ZV.N(num3);
			}
			return result;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMm() + ex.Message);
			return 0;
		}
	}

	private static nint o(uint P_0)
	{
		nint num = o(Math.Max(16, (int)MathF.Round((float)(16 * P_0) / 96f)));
		if (num == 0)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMz());
		}
		return num;
	}

	public void Dispose()
	{
		if (vra)
		{
			ZV.o__dup100932(2u, ref vrp);
			vra = false;
		}
		if (vrg != 0)
		{
			ZV.N(vrg);
			vrg = 0;
		}
	}
}

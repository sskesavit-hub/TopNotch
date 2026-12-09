using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using R;
using W;
using v;

namespace Z;

internal sealed class ZM : IDisposable
{
	private const string vYf = "NotchPixel.Overlay";

	private const int vYA = 1410;

	private static readonly ZH vYd = o;

	private static readonly Dictionary<nint, ZM> vYO = new Dictionary<nint, ZM>();

	private static ZM? vYH;

	private static bool vYU;

	private readonly nint vYc;

	private bool vYh;

	private bool vYI = true;

	[CompilerGenerated]
	private nint vYu;

	[CompilerGenerated]
	private int vYS;

	[CompilerGenerated]
	private int vYK;

	[CompilerGenerated]
	private uint vYV = 96u;

	[CompilerGenerated]
	private ZU vYs;

	[CompilerGenerated]
	private bool vYY;

	[CompilerGenerated]
	private bool vYL;

	public Func<int, int, bool>? vYy;

	private static readonly nint vYr = ZV.o__dup100911((nint)0, (nint)32512);

	private static readonly nint vYT = ZV.o__dup100911((nint)0, (nint)32649);

	[CompilerGenerated]
	private Action? vYq;

	[CompilerGenerated]
	private Action? vYi;

	[CompilerGenerated]
	private Action<bool>? vYb;

	[CompilerGenerated]
	private Action<nint>? vYj;

	[CompilerGenerated]
	private Action? vYn;

	[CompilerGenerated]
	private Action? vYJ;

	[CompilerGenerated]
	private Action<int>? vYm;

	[CompilerGenerated]
	private Action<int>? vYz;

	[CompilerGenerated]
	private Action? vYG;

	[CompilerGenerated]
	private Action? vYP;

	[CompilerGenerated]
	private Action? vLo;

	[CompilerGenerated]
	private Action<uint>? vLv;

	[CompilerGenerated]
	private Action<uint>? vLR;

	[CompilerGenerated]
	private Action? vLQ;

	[CompilerGenerated]
	private Action? vLE;

	[CompilerGenerated]
	private Action? vLW;

	[CompilerGenerated]
	private Action? vLk;

	[CompilerGenerated]
	private Action<int>? vLB;

	[CompilerGenerated]
	private Action? vLX;

	[CompilerGenerated]
	private Action? vLZ;

	[CompilerGenerated]
	private uint vLN;

	[CompilerGenerated]
	private Action<int, nint>? vLl;

	[CompilerGenerated]
	private bool vLC = true;

	[CompilerGenerated]
	private Func<int, int, bool>? vLM;

	private const uint vLD = 130u;

	private const int vLF = 64;

	private nint vLx;

	private long vLp;

	private int vLg;

	private const int vLa = 20;

	private const int vLe = 60;

	private const nint vLt = 1;

	private const nint vLw = 61472;

	private const nint vLf = 1;

	[ThreadStatic]
	private static nint vLA;

	[ThreadStatic]
	private static bool vLd;

	[SpecialName]
	[CompilerGenerated]
	public nint o()
	{
		return vYu;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(nint P_0)
	{
		vYu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return vYS;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(int P_0)
	{
		vYS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return vYK;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(int P_0)
	{
		vYK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint Q()
	{
		return vYV;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(uint P_0)
	{
		vYV = P_0;
	}

	[SpecialName]
	public float E()
	{
		return (float)Q() / 96f;
	}

	[SpecialName]
	[CompilerGenerated]
	public ZU W()
	{
		return vYs;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(ZU P_0)
	{
		vYs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return vYY;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		vYY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return vYL;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(bool P_0)
	{
		vYL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vYq;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYq, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vYq;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYq, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action? P_0)
	{
		Action action = vYi;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYi, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action? P_0)
	{
		Action action = vYi;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYi, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<bool>? P_0)
	{
		Action<bool> action = vYb;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYb, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<bool>? P_0)
	{
		Action<bool> action = vYb;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYb, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<nint>? P_0)
	{
		Action<nint> action = vYj;
		Action<nint> action2;
		do
		{
			action2 = action;
			Action<nint> value = (Action<nint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYj, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<nint>? P_0)
	{
		Action<nint> action = vYj;
		Action<nint> action2;
		do
		{
			action2 = action;
			Action<nint> value = (Action<nint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYj, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(Action? P_0)
	{
		Action action = vYn;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYn, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(Action? P_0)
	{
		Action action = vYn;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYn, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(Action? P_0)
	{
		Action action = vYJ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYJ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action? P_0)
	{
		Action action = vYJ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYJ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<int>? P_0)
	{
		Action<int> action = vYm;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYm, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<int>? P_0)
	{
		Action<int> action = vYm;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYm, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action<int>? P_0)
	{
		Action<int> action = vYz;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYz, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action<int>? P_0)
	{
		Action<int> action = vYz;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYz, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void X(Action? P_0)
	{
		Action action = vYG;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYG, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Z(Action? P_0)
	{
		Action action = vYG;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYG, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void N(Action? P_0)
	{
		Action action = vYP;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vYP, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void l(Action? P_0)
	{
		Action action = vYP;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vYP, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(Action? P_0)
	{
		Action action = vLo;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLo, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void M(Action? P_0)
	{
		Action action = vLo;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLo, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<uint>? P_0)
	{
		Action<uint> action = vLv;
		Action<uint> action2;
		do
		{
			action2 = action;
			Action<uint> value = (Action<uint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLv, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<uint>? P_0)
	{
		Action<uint> action = vLv;
		Action<uint> action2;
		do
		{
			action2 = action;
			Action<uint> value = (Action<uint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLv, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action<uint>? P_0)
	{
		Action<uint> action = vLR;
		Action<uint> action2;
		do
		{
			action2 = action;
			Action<uint> value = (Action<uint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLR, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action<uint>? P_0)
	{
		Action<uint> action = vLR;
		Action<uint> action2;
		do
		{
			action2 = action;
			Action<uint> value = (Action<uint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLR, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void D(Action? P_0)
	{
		Action action = vLQ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLQ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void F(Action? P_0)
	{
		Action action = vLQ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLQ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void x(Action? P_0)
	{
		Action action = vLE;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLE, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void p(Action? P_0)
	{
		Action action = vLE;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLE, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void g(Action? P_0)
	{
		Action action = vLW;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLW, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(Action? P_0)
	{
		Action action = vLW;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLW, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void e(Action? P_0)
	{
		Action action = vLk;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLk, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void t(Action? P_0)
	{
		Action action = vLk;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLk, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(Action<int>? P_0)
	{
		Action<int> action = vLB;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLB, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(Action<int>? P_0)
	{
		Action<int> action = vLB;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLB, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void w(Action? P_0)
	{
		Action action = vLX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void f(Action? P_0)
	{
		Action action = vLX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public Action? X()
	{
		return vLZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(Action? P_0)
	{
		vLZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint Z()
	{
		return vLN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(uint P_0)
	{
		vLN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<int, nint>? P_0)
	{
		Action<int, nint> action = vLl;
		Action<int, nint> action2;
		do
		{
			action2 = action;
			Action<int, nint> value = (Action<int, nint>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vLl, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<int, nint>? P_0)
	{
		Action<int, nint> action = vLl;
		Action<int, nint> action2;
		do
		{
			action2 = action;
			Action<int, nint> value = (Action<int, nint>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vLl, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool N()
	{
		return vLC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vLC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<int, int, bool>? l()
	{
		return vLM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Func<int, int, bool>? P_0)
	{
		vLM = P_0;
	}

	public ZM()
	{
		vYc = ZV.o__dup100923(null);
	}

	private static nint o(nint P_0, uint P_1, nint P_2, nint P_3)
	{
		if (!vYO.TryGetValue(P_0, out ZM value))
		{
			if (vYH == null)
			{
				return ZV.o__dup100898(P_0, P_1, P_2, P_3);
			}
			value = vYH;
			vYO[P_0] = value;
		}
		nint result = value.v(P_0, P_1, P_2, P_3);
		if (P_1 == 130)
		{
			vYO.Remove(P_0);
		}
		return result;
	}

	public void o(int P_0, int P_1, int P_2, int P_3)
	{
		o(P_2);
		v(P_3);
		if (!vYU)
		{
			ZI zI = new ZI
			{
				vrV = (uint)Marshal.SizeOf<ZI>(),
				vrY = Marshal.GetFunctionPointerForDelegate(vYd),
				vrr = vYc,
				vrj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCr(),
				vrq = vYr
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
			vYU = true;
		}
		vYH = this;
		try
		{
			o(ZV.o__dup100897(136839336u, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), 2147483648u, P_0, P_1, P_2, P_3, 0, 0, vYc, 0));
		}
		finally
		{
			vYH = null;
		}
		if (o() == 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(23, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNZ());
			defaultInterpolatedStringHandler2.AppendFormatted(Marshal.GetLastWin32Error());
			throw new InvalidOperationException(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		vYO[o()] = this;
		ZV.o__dup100902(o(), 0u, byte.MaxValue, 2u);
		int num = 1;
		ZV.o__dup100928(o(), 33u, ref num, 4);
		o(ZV.E__dup100986(o()));
		ZV.C(o());
		ZV.o__dup100900(o(), 4);
	}

	public void v(int P_0, int P_1, int P_2, int P_3)
	{
		o(P_2);
		v(P_3);
		ZV.o__dup100901(o(), ZV.vqx, P_0, P_1, P_2, P_3, 528u);
	}

	public void C()
	{
		ZV.o__dup100901(o(), ZV.vqx, 0, 0, 0, 0, 531u);
	}

	public bool R(int P_0 = 0)
	{
		if (!ZV.o__dup100941(o(), out Zc zc))
		{
			return false;
		}
		nint num = ZV.E__dup100988(o(), 3u);
		int num2 = 0;
		while (num != 0 && num2 < 64)
		{
			if (ZV.F(num))
			{
				num2++;
				bool flag = (ZV.R__dup100977(num, -20) & 8) != 0;
				bool flag2 = flag && o(num, zc);
				bool flag3 = flag && !flag2 && o(num, zc, P_0);
				if (RM.o(flag, flag2, flag3) && (!flag || R(num)))
				{
					return true;
				}
			}
			num = ZV.E__dup100988(num, 3u);
		}
		return false;
	}

	private static bool o(nint P_0, Zc P_1, int P_2)
	{
		if (P_2 == 0 || !ZV.o__dup100941(P_0, out Zc zc))
		{
			return false;
		}
		if (zc.vrH <= P_1.vrd || zc.vrd >= P_1.vrH || zc.vrU <= P_1.vrO || zc.vrO >= P_1.vrU)
		{
			return false;
		}
		ZV.v__dup100970(P_0, out var num);
		if (num != (uint)P_2 || num == (uint)Environment.ProcessId)
		{
			return false;
		}
		if (ZV.v__dup100972(P_0, 14u, out var num2, 4) == 0)
		{
			return num2 == 0;
		}
		return true;
	}

	private static bool o(nint P_0, Zc P_1)
	{
		if (!ZV.o__dup100941(P_0, out Zc zc))
		{
			return false;
		}
		if (zc.vrH <= P_1.vrd || zc.vrd >= P_1.vrH || zc.vrU <= P_1.vrO || zc.vrO >= P_1.vrU)
		{
			return false;
		}
		ZV.v__dup100970(P_0, out var num);
		if (num == (uint)Environment.ProcessId)
		{
			return false;
		}
		if (ZV.v__dup100972(P_0, 14u, out var num2, 4) == 0 && num2 != 0)
		{
			return false;
		}
		string text = v(P_0);
		if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCT() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCq() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi()) ? true : false)
		{
			return false;
		}
		Zu zu = new Zu
		{
			vrJ = (uint)Marshal.SizeOf<Zu>()
		};
		if (!ZV.o__dup100915(ZV.W__dup100991(P_0, 2u), ref zu))
		{
			return false;
		}
		return vY.o(zc.o(), zc.v(), zu.vrm.o(), zu.vrm.v());
	}

	public bool o(Zc P_0)
	{
		nint num = ZV.E__dup100988(o(), 2u);
		int num2 = 0;
		while (num != 0 && num2 < 64)
		{
			if (ZV.F(num) && ZV.o__dup100941(num, out Zc zc) && zc.vrH > P_0.vrd && zc.vrd < P_0.vrH && zc.vrU > P_0.vrO && zc.vrO < P_0.vrU)
			{
				num2++;
				ZV.v__dup100970(num, out var num3);
				if (num3 != (uint)Environment.ProcessId && (ZV.v__dup100972(num, 14u, out var num4, 4) != 0 || num4 == 0))
				{
					if (ZV.o__dup100942(num, out uint num5))
					{
						return num5 != 0;
					}
					return false;
				}
			}
			num = ZV.E__dup100988(num, 2u);
		}
		return false;
	}

	private static string v(nint P_0)
	{
		char[] array = new char[64];
		int num = ZV.o__dup100943(P_0, array, array.Length);
		if (num <= 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return new string(array, 0, num);
	}

	private bool R(nint P_0)
	{
		long tickCount = Environment.TickCount64;
		if (P_0 != vLx || tickCount - vLp > 60000)
		{
			vLx = P_0;
			vLp = tickCount;
			vLg = 0;
		}
		if (vLg >= 20)
		{
			return false;
		}
		if (++vLg == 20)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCi() + v(P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCb());
		}
		return true;
	}

	public void Q(bool P_0)
	{
		ZV.o__dup100900(o(), P_0 ? 4 : 0);
	}

	public void M()
	{
		ZV.v__dup100961(o(), 32769u, 0, 0);
	}

	public void E(bool P_0)
	{
		if (o() != 0 && vYI != P_0)
		{
			vYI = P_0;
			nint num = ZV.R__dup100977(o(), -20);
			nint num2 = (P_0 ? (num | 0x20) : (num & ~(nint)32));
			ZV.o__dup100919(o(), -20, num2);
		}
	}

	[SpecialName]
	public bool D()
	{
		return vYI;
	}

	public void F()
	{
		nint num = ZV.R__dup100977(o(), -20);
		ZV.o__dup100919(o(), -20, num & ~(nint)134217728);
	}

	public void x()
	{
		ZV.W__dup100989(o());
	}

	public static void p()
	{
		ZV.R__dup100978();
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
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vCj());
			defaultInterpolatedStringHandler.AppendFormatted(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNl());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			if (P_1 == 33)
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
		case 132u:
		{
			if (l() == null)
			{
				return 1;
			}
			ZU zU2 = new ZU
			{
				vrf = (short)(P_3 & 0xFFFF),
				vrA = (short)((P_3 >> 16) & 0xFFFF)
			};
			ZV.o__dup100912(P_0, ref zU2);
			return l()(zU2.vrf, zU2.vrA) ? 1 : (-1);
		}
		case 32u:
		{
			ZU zU = W();
			Func<int, int, bool>? func = vYy;
			ZV.v__dup100962((func != null && func(zU.vrf, zU.vrA)) ? vYT : vYr);
			return 1;
		}
		case 512u:
			o(new ZU
			{
				vrf = (short)(P_3 & 0xFFFF),
				vrA = (short)((P_3 >> 16) & 0xFFFF)
			});
			v((P_2 & 1) != 0);
			o(true);
			if (!vYh)
			{
				ZK zK = new ZK
				{
					vTE = (uint)Marshal.SizeOf<ZK>(),
					vTW = 2u,
					vTk = P_0
				};
				ZV.o__dup100913(ref zK);
				vYh = true;
			}
			vYq?.Invoke();
			return 0;
		case 675u:
			vYh = false;
			o(false);
			vYi?.Invoke();
			return 0;
		case 533u:
			vYJ?.Invoke();
			return 0;
		case 33u:
			vYj?.Invoke(ZV.k__dup100993());
			return ZV.o__dup100898(P_0, P_1, P_2, P_3);
		case 513u:
			vYb?.Invoke(obj: true);
			return 0;
		case 514u:
			vYb?.Invoke(obj: false);
			return 0;
		case 517u:
			vYn?.Invoke();
			return 0;
		case 522u:
			vYm?.Invoke((short)((P_2 >> 16) & 0xFFFF));
			return 0;
		case 526u:
			vYz?.Invoke((short)((P_2 >> 16) & 0xFFFF));
			return 0;
		case 32769u:
			vLk?.Invoke();
			return 0;
		case 32770u:
			vLR?.Invoke((uint)(P_3 & 0xFFFF));
			return 0;
		case 274u:
			if ((P_2 & 0xFFF0) == 61472)
			{
				return 0;
			}
			break;
		case 5u:
			if (P_2 == 1)
			{
				ZV.v__dup100966(P_0, 4);
				return 0;
			}
			break;
		case 736u:
			o((uint)(P_2 & 0xFFFF));
			vLv?.Invoke(Q());
			return 0;
		case 126u:
			vYP?.Invoke();
			return 0;
		case 26u:
			if ((long)P_2 == 20)
			{
				vLo?.Invoke();
			}
			break;
		case 536u:
			vLE?.Invoke();
			return 1;
		case 22u:
			if (P_2 != 0)
			{
				vLW?.Invoke();
			}
			return 0;
		case 16u:
		{
			Action action = X();
			if (action != null)
			{
				action();
			}
			else
			{
				ZV.o__dup100899(P_0);
			}
			return 0;
		}
		case 786u:
			vLB?.Invoke((int)P_2);
			return 0;
		case 797u:
			vLX?.Invoke();
			return 0;
		case 2u:
			vYG?.Invoke();
			if (N())
			{
				ZV.o__dup100905(0);
			}
			return 0;
		}
		if (P_1 == ZO.vre)
		{
			vLQ?.Invoke();
			return 0;
		}
		if (Z() != 0 && P_1 == Z())
		{
			vLl?.Invoke((int)P_2, P_3);
			return 0;
		}
		return ZV.o__dup100898(P_0, P_1, P_2, P_3);
	}

	public bool g()
	{
		Zh zh;
		while (ZV.o__dup100903(out zh, 0, 0u, 0u, 1u))
		{
			if (zh.vrh == 18)
			{
				return false;
			}
			ZV.o__dup100904(ref zh);
			ZV.v__dup100960(ref zh);
		}
		return true;
	}

	public static uint o(nint[] P_0, uint P_1)
	{
		return ZV.o__dup100920((uint)P_0.Length, P_0, P_1, 1279u, 0u);
	}

	public static uint o(double P_0)
	{
		if (P_0 <= 0.5)
		{
			return o(Array.Empty<nint>(), 0u);
		}
		if (!vLd)
		{
			vLd = true;
			vLA = ZV.o__dup100921((nint)0, (nint)0, 2u, 2031619u);
		}
		uint num = (uint)Math.Ceiling(P_0);
		if (vLA == 0)
		{
			return o(Array.Empty<nint>(), num);
		}
		long num2 = -(long)(P_0 * 10000.0);
		if (!ZV.o__dup100922(vLA, ref num2, 0, 0, 0, false))
		{
			return o(Array.Empty<nint>(), num);
		}
		return o(new nint[1] { vLA }, num + 50);
	}

	public void Dispose()
	{
		if (o() != 0)
		{
			nint num = o();
			ZV.o__dup100899(num);
			if (vYO.TryGetValue(num, out ZM value) && value == this)
			{
				vYO.Remove(num);
			}
			o((nint)0);
		}
	}
}
internal static class Zm
{
	public sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string QEo;

		[CompilerGenerated]
		private  string QEv;

		[CompilerGenerated]
		private  bool QER;

		[CompilerGenerated]
		private  bool QEQ;

		[CompilerGenerated]
		private Type Qcd
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, string P_1, bool P_2 = false, bool P_3 = false)
		{
			QEo = P_0;
			QEv = P_1;
			QER = P_2;
			QEQ = P_3;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return QEo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100573(string P_0)
		{
			QEo = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R()
		{
			return QEv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string P_0)
		{
			QEv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return QER;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup100574(bool P_0)
		{
			QER = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool E()
		{
			return QEQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(bool P_0)
		{
			QEQ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup100575(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup100575(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SG());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
			P_0.Append((object?)R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLQ());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLE());
			P_0.Append(E().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(o? P_0, o? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(o? P_0, o? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(Qcd) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QEo)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QEv)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(QER)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(QEQ);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as o);
		}

		[CompilerGenerated]
		public bool Equals(o? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qcd == P_0.Qcd && EqualityComparer<string>.Default.Equals(QEo, P_0.QEo) && EqualityComparer<string>.Default.Equals(QEv, P_0.QEv) && EqualityComparer<bool>.Default.Equals(QER, P_0.QER))
				{
					return EqualityComparer<bool>.Default.Equals(QEQ, P_0.QEQ);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o W()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			QEo = P_0.QEo;
			QEv = P_0.QEv;
			QER = P_0.QER;
			QEQ = P_0.QEQ;
		}

		[CompilerGenerated]
		public void o__dup100576(out string P_0, out string P_1, out bool P_2, out bool P_3)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string QEE;

		internal bool o(o P_0)
		{
			return string.Equals(P_0.v(), QEE, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string QEW;

		internal bool o(o P_0)
		{
			return P_0.v() == QEW;
		}
	}

	public static readonly IReadOnlyList<o> vjg = new _003C_003Ez__ReadOnlyArray<o>(new o[21]
	{
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDK()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDs()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDL()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDy(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDr()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDT()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDi()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDj()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEi(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDn()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ju(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDJ()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDm()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDz()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDG(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDP()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFo()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDe(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFv()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDF(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFR(), true),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDx(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFQ(), true),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDp(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFE(), true, true),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFW()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDD(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFk()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFB()),
		new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFX())
	});

	private static Dictionary<string, string> vja = new Dictionary<string, string>(StringComparer.Ordinal);

	private static bool vje;

	[CompilerGenerated]
	private static o vjt = vjg[0];

	[CompilerGenerated]
	private static Action? vjw;

	[SpecialName]
	[CompilerGenerated]
	public static o o__dup100563()
	{
		return vjt;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void o__dup100564(o P_0)
	{
		vjt = P_0;
	}

	[SpecialName]
	public static int v__dup100568()
	{
		string text = o__dup100563().v();
		if (text != null)
		{
			switch (text.Length)
			{
			case 2:
				switch (text[0])
				{
				case 'j':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDM()))
					{
						break;
					}
					return 12354;
				case 'k':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDD()))
					{
						break;
					}
					return 44032;
				case 't':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDF()))
					{
						break;
					}
					return 3585;
				case 'h':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDx()))
					{
						break;
					}
					return 2325;
				case 'a':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDp()))
					{
						break;
					}
					return 1593;
				case 'r':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDg()))
					{
						break;
					}
					goto IL_0231;
				case 'u':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDa()))
					{
						break;
					}
					goto IL_0231;
				case 'v':
					{
						if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDe()))
						{
							break;
						}
						return 7840;
					}
					IL_0231:
					return 1046;
				}
				break;
			case 7:
				switch (text[6])
				{
				case 's':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDt()))
					{
						break;
					}
					return 20013;
				case 't':
					if (!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDw()))
					{
						break;
					}
					return 32321;
				}
				break;
			}
		}
		return 65;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void o__dup100565(Action? P_0)
	{
		Action action = vjw;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vjw, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void v__dup100569(Action? P_0)
	{
		Action action = vjw;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vjw, value, action2);
		}
		while ((object)action != action2);
	}

	public static void o__dup100566(string P_0)
	{
		string QEE = ((string.IsNullOrWhiteSpace(P_0) || P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FN()) ? R__dup100571() : P_0);
		o o2 = vjg.FirstOrDefault((o o3) => string.Equals(o3.v(), QEE, StringComparison.OrdinalIgnoreCase)) ?? vjg[0];
		if (!vje || !(o2.v() == o__dup100563().v()))
		{
			vje = true;
			vja = ((o2.v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fa()) ? new Dictionary<string, string>(StringComparer.Ordinal) : R__dup100572(o2.v()));
			o__dup100564(o2);
			vjw?.Invoke();
		}
	}

	public static string v__dup100570(string P_0)
	{
		if (!vja.TryGetValue(P_0, out string value) || value.Length <= 0)
		{
			return P_0;
		}
		return value;
	}

	public static string o__dup100567(string P_0, params object[] args)
	{
		try
		{
			return string.Format(CultureInfo.CurrentCulture, v__dup100570(P_0), args);
		}
		catch (FormatException)
		{
			return string.Format(CultureInfo.CurrentCulture, P_0, args);
		}
	}

	private static string R__dup100571()
	{
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		string name = currentUICulture.Name;
		if (name.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDf(), StringComparison.OrdinalIgnoreCase))
		{
			if (!name.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDA(), StringComparison.OrdinalIgnoreCase) && !name.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDd()) && !name.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDO()) && !name.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDH()))
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDt();
			}
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDw();
		}
		if (name.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDU(), StringComparison.OrdinalIgnoreCase))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDc();
		}
		string QEW = currentUICulture.TwoLetterISOLanguageName;
		if (!vjg.Any((o P_0) => P_0.v() == QEW))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fa();
		}
		return QEW;
	}

	private static Dictionary<string, string> R__dup100572(string P_0)
	{
		string name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDh() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDI();
		try
		{
			using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
			if (stream == null)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDu() + P_0);
				return new Dictionary<string, string>(StringComparer.Ordinal);
			}
			Dictionary<string, string> dictionary = JsonSerializer.Deserialize(stream, Zz.R().QUI);
			return (dictionary == null) ? new Dictionary<string, string>(StringComparer.Ordinal) : new Dictionary<string, string>(dictionary, StringComparer.Ordinal);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vDS() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z() + ex.Message);
			return new Dictionary<string, string>(StringComparer.Ordinal);
		}
	}
}

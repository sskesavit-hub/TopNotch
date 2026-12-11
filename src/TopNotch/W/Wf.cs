using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using NotchPixel;
using NotchPixel.Core.Motion;
using NotchPixel.Core.Widgets;
using NotchPixel.Platform;
using NotchPixel.Scene;
using Q;
using R;
using SkiaSharp;
using X;
using Z;

namespace W;

internal sealed class Wf : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Rkj = new o();

		public static Converter<Zu, QH> Rkn;

		internal QH o__dup100146(Zu P_0)
		{
			return Wf.o__dup100139(P_0.vrm);
		}
	}

	private const float Kj = 120f;

	private const float Kn = 40f;

	private const long KJ = 1000L;

	private const double Km = 10.0;

	private const double Kz = 0.25;

	private readonly XR KG;

	private double KP = -1.0;

	private double Vo = -1.0;

	private float Vv = float.NaN;

	private float VR = float.NaN;

	private bool VQ;

	private XW VE = XW.vdm;

	private float VW;

	private float Vk;

	private bool VB;

	private bool VX;

	private bool VZ;

	private double VN = -1.0;

	private bool Vl;

	private double VC = -1.0;

	private bool VM;

	private bool VD;

	[CompilerGenerated]
	private readonly ZM VF = new ZM();

	[CompilerGenerated]
	private readonly XS Vx;

	private bool Vp;

	[CompilerGenerated]
	private bool Vg;

	[CompilerGenerated]
	private readonly XQ Va;

	[CompilerGenerated]
	private readonly XE Ve;

	[CompilerGenerated]
	private readonly ZE Vt;

	[CompilerGenerated]
	private Zu Vw;

	[CompilerGenerated]
	private readonly bool Vf;

	[CompilerGenerated]
	private float VA;

	[CompilerGenerated]
	private float Vd;

	[CompilerGenerated]
	private float VO;

	[CompilerGenerated]
	private bool VH;

	public volatile Occlusion VU;

	public volatile bool Vc;

	private int Vh;

	private int VI;

	private int Vu;

	private int VS;

	[CompilerGenerated]
	private Action<Wf, XW, float, float>? VK;

	[CompilerGenerated]
	private Action<Wf, int>? VV;

	[CompilerGenerated]
	private Action<Wf, int>? Vs;

	[CompilerGenerated]
	private Action<Wf, int>? VY;

	[CompilerGenerated]
	private Func<int, bool>? VL;

	[CompilerGenerated]
	private Action<Wf>? Vy;

	[CompilerGenerated]
	private Action<Wf, int>? Vr;

	[CompilerGenerated]
	private Action<Wf, WidgetTiles>? VT;

	[CompilerGenerated]
	private Action<Wf, XW, float, float>? Vq;

	[CompilerGenerated]
	private RH Vi;

	private XU? Vb;

	private XI? Vj;

	private bool Vn;

	private bool VJ;

	private long Vm;

	[CompilerGenerated]
	private double Vz;

	[CompilerGenerated]
	private readonly Rd VG;

	private bool VP;

	[CompilerGenerated]
	private bool so;

	private double sv;

	private const double sR = 5.0;

	private readonly Rl sQ;

	private int sE;

	private long sW;

	private bool sk;

	private long sB;

	private const long sX = 250L;

	public Func<int, bool>? Qds
	{
		[CompilerGenerated]
		get
		{
			return VL;
		}
		[CompilerGenerated]
		set
		{
			VL = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public ZM o__dup100114()
	{
		return VF;
	}

	[SpecialName]
	[CompilerGenerated]
	public XS v()
	{
		return Vx;
	}

	public void o__dup100115(bool P_0)
	{
		Vp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return Vg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		Vg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public XQ Q()
	{
		return Va;
	}

	[SpecialName]
	[CompilerGenerated]
	public XE E()
	{
		return Ve;
	}

	[SpecialName]
	[CompilerGenerated]
	public ZE W()
	{
		return Vt;
	}

	[SpecialName]
	[CompilerGenerated]
	public Zu k()
	{
		return Vw;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100116(Zu P_0)
	{
		Vw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return Vf;
	}

	[SpecialName]
	[CompilerGenerated]
	public float X()
	{
		return VA;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100117(float P_0)
	{
		VA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Z()
	{
		return Vd;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(float P_0)
	{
		Vd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float N()
	{
		return VO;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(float P_0)
	{
		VO = P_0;
	}

	[SpecialName]
	public float l()
	{
		return Z() - KG.Q() * 2f;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool C()
	{
		return VH;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(bool P_0)
	{
		VH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100118(Action<Wf, XW, float, float>? value)
	{
		Action<Wf, XW, float, float> action = VK;
		Action<Wf, XW, float, float> action2;
		do
		{
			action2 = action;
			Action<Wf, XW, float, float> value2 = (Action<Wf, XW, float, float>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref VK, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<Wf, XW, float, float>? value)
	{
		Action<Wf, XW, float, float> action = VK;
		Action<Wf, XW, float, float> action2;
		do
		{
			action2 = action;
			Action<Wf, XW, float, float> value2 = (Action<Wf, XW, float, float>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref VK, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100119(Action<Wf, int>? value)
	{
		Action<Wf, int> action = VV;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref VV, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<Wf, int>? value)
	{
		Action<Wf, int> action = VV;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref VV, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action<Wf, int>? value)
	{
		Action<Wf, int> action = Vs;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref Vs, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action<Wf, int>? value)
	{
		Action<Wf, int> action = Vs;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref Vs, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(Action<Wf, int>? value)
	{
		Action<Wf, int> action = VY;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref VY, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(Action<Wf, int>? value)
	{
		Action<Wf, int> action = VY;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref VY, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100120(Action<Wf>? value)
	{
		Action<Wf> action = Vy;
		Action<Wf> action2;
		do
		{
			action2 = action;
			Action<Wf> value2 = (Action<Wf>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref Vy, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<Wf>? value)
	{
		Action<Wf> action = Vy;
		Action<Wf> action2;
		do
		{
			action2 = action;
			Action<Wf> value2 = (Action<Wf>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref Vy, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(Action<Wf, int>? value)
	{
		Action<Wf, int> action = Vr;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref Vr, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(Action<Wf, int>? value)
	{
		Action<Wf, int> action = Vr;
		Action<Wf, int> action2;
		do
		{
			action2 = action;
			Action<Wf, int> value2 = (Action<Wf, int>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref Vr, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100121(Action<Wf, WidgetTiles>? value)
	{
		Action<Wf, WidgetTiles> action = VT;
		Action<Wf, WidgetTiles> action2;
		do
		{
			action2 = action;
			Action<Wf, WidgetTiles> value2 = (Action<Wf, WidgetTiles>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref VT, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action<Wf, WidgetTiles>? value)
	{
		Action<Wf, WidgetTiles> action = VT;
		Action<Wf, WidgetTiles> action2;
		do
		{
			action2 = action;
			Action<Wf, WidgetTiles> value2 = (Action<Wf, WidgetTiles>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref VT, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action<Wf, XW, float, float>? value)
	{
		Action<Wf, XW, float, float> action = Vq;
		Action<Wf, XW, float, float> action2;
		do
		{
			action2 = action;
			Action<Wf, XW, float, float> value2 = (Action<Wf, XW, float, float>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref Vq, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action<Wf, XW, float, float>? value)
	{
		Action<Wf, XW, float, float> action = Vq;
		Action<Wf, XW, float, float> action2;
		do
		{
			action2 = action;
			Action<Wf, XW, float, float> value2 = (Action<Wf, XW, float, float>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref Vq, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public SKPoint D()
	{
		return new SKPoint(VW, Vk);
	}

	[SpecialName]
	[CompilerGenerated]
	public RH F()
	{
		return Vi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100122(RH P_0)
	{
		Vi = P_0;
	}

	public Wf(XR P_0, Zu P_1, bool P_2)
	{
		XS xS = new XS();
		xS.R(true);
		xS.Q(true);
		Vx = xS;
		Vt = new ZE();
		VA = 1f;
		VO = 6f;
		Vc = true;
		Vi = RH.o(150);
		Vz = 60.0;
		VG = new Rd();
		sv = double.NegativeInfinity;
		sQ = new Rl();
		
		KG = P_0;
		o__dup100116(P_1);
		Vf = P_2;
		Va = new XQ(P_0);
		Ve = new XE(P_0);
		o__dup100114().R(P_2);
	}

	[SpecialName]
	public bool x()
	{
		return Vj != null;
	}

	public void o__dup100123(bool P_0, double P_1, bool P_2 = false)
	{
		if (P_0 && Vj == null && o__dup100114().o() != 0 && !Vn)
		{
			try
			{
				XI xI = new XI(Vh, VI, Vu, VS);
				xI.o__dup101107(true);
				XI xI2 = xI;
				xI2.o__dup101108(() =>
				{
					Vc = true;
					o__dup100114().M();
				});
				Vj = xI2;
			}
			catch (Exception ex)
			{
				Vn = true;
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NQ() + ex.Message);
			}
		}
		else if (!P_0 && Vj != null)
		{
			Vj.Dispose();
			Vj = null;
			E().QHT = null;
			Vc = true;
		}
		if (Vj != null)
		{
			Vj.R__dup101123(P_1);
			Vj.v__dup101119(P_2 || H() || Vp || (Q().o() == IslandMode.Hidden && !Q().G()));
			Vj.o__dup101112(p());
		}
	}

	private (int X, int Y, int W, int H)? p()
	{
		long tickCount = Environment.TickCount64;
		bool flag = !VJ && !C() && !Q().G() && !E().V();
		if (flag)
		{
			IslandMode islandMode = Q().o();
			bool flag2 = (((uint)islandMode <= 1u || islandMode == IslandMode.Slim) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			Vm = tickCount + 1000;
		}
		if (tickCount < Vm)
		{
			return null;
		}
		Zc zc = o__dup100129(E().o__dup101438(Q(), Z()));
		int num = (int)MathF.Ceiling(40f * X() + 3f * Xu.o().v());
		return Qc.o((Left: zc.vrd, Top: zc.vrO, Right: zc.vrH, Bottom: zc.vrU), (X: Vh, Y: VI, W: Vu, H: VS), num, num);
	}

	public void Q(bool P_0)
	{
		if (P_0 == (Vb != null) || o__dup100114().o() == 0)
		{
			return;
		}
		if (P_0)
		{
			Vb = XU.o__dup102082(o__dup100114().o());
			try
			{
				if (Vb != null)
				{
					g();
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NE() + ex.Message);
				Vb?.Dispose();
				Vb = null;
			}
		}
		else
		{
			Vb.Dispose();
			Vb = null;
		}
		Vc = true;
	}

	private void g()
	{
		(SKRect Rect, float Radius, bool Notch, bool Visible) tuple = E().v__dup101648(Q(), Z());
		SKRect item = tuple.Rect;
		float item2 = tuple.Radius;
		bool item3 = tuple.Notch;
		bool item4 = tuple.Visible;
		SKRect sKRect = new SKRect(item.Left * X(), item.Top * X(), item.Right * X(), item.Bottom * X());
		Vb.o__dup102083(sKRect, item2 * X(), item3, item4 && !H());
	}

	[SpecialName]
	[CompilerGenerated]
	public double a()
	{
		return Vz;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100124(double P_0)
	{
		Vz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Rd e()
	{
		return VG;
	}

	public void o__dup100125(WI P_0)
	{
		v(P_0);
		o__dup100114().o(Vh, VI, Vu, VS);
		o__dup100114().o((Func<int, int, bool>?)o__dup100132);
		o__dup100114().vYy = (int num, int num2) =>
		{
			bool flag = C() && (Q().o() == IslandMode.Expanded || (Q().c() && Q().o() == IslandMode.Hud));
			if (flag)
			{
				IslandHit islandHit = E().R__dup101705((float)num / X(), (float)num2 / X()).o();
				bool flag2 = (uint)islandHit <= 1u;
				flag = !flag2;
			}
			return flag;
		};
		o__dup100114().o((Action<bool>?)k);
		o__dup100114().k(() =>
		{
			if (o__dup100133(VE.o()))
			{
				h();
			}
		});
		o__dup100114().E(() =>
		{
			Vy?.Invoke(this);
		});
		o__dup100114().o((int arg) =>
		{
			VV?.Invoke(this, arg);
		});
		o__dup100114().R((int arg) =>
		{
			Vs?.Invoke(this, arg);
		});
		o__dup100114().o(I);
		v().o__dup102354(o__dup100114().o(), Vu, VS);
		o__dup100124(ZV.a(o__dup100114().o()));
		W().o__dup100224((Occlusion vU) =>
		{
			VU = vU;
			Vc = true;
			o__dup100114().M();
		});
		A();
		Q().vf();
	}

	private void v(WI P_0)
	{
		o__dup100117((float)ZV.o__dup100930(k(), 96u) / 96f * (float)Math.Clamp(P_0.f(), 70, 150) / 100f);
		if (float.TryParse(Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NW()), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result > 0.5f && result < 6f)
		{
			o__dup100117(result);
		}
		float num = Math.Max(1f, P_0.V());
		float num2 = KG.f() * num;
		float val = (float)(k().vrm.vrH - k().vrm.vrd) / X() - KG.Q() * 2f;
		float num3 = Math.Max(num2, Math.Min(R(P_0), val));
		R(P_0.q());
		IslandEdge islandEdge = o__dup100126(P_0.e());
		XE xE = E();
		xE.o__dup101435(islandEdge switch
		{
			IslandEdge.Left => IslandSide.Left, 
			IslandEdge.Right => IslandSide.Right, 
			_ => IslandSide.Top, 
		});
		Q().O(islandEdge != IslandEdge.Top);
		if (islandEdge != IslandEdge.Top)
		{
			o__dup100128(P_0, islandEdge, num3 + N(), num);
			return;
		}
		v(num3 + KG.Q() * 2f);
		int num4 = (int)MathF.Round((num3 - num2) * X() / 2f);
		float num5 = N() + KG.i() * num + KG.Q();
		Vu = (int)MathF.Ceiling(Z() * X());
		VS = (int)MathF.Ceiling(num5 * X());
		Zc vrm = k().vrm;
		int num6 = (int)(((float)P_0.r() - KG.Q()) * X());
		int num7 = (int)(KG.Q() * X());
		Vh = P_0.e() switch
		{
			IslandPosition.Left => vrm.vrd + num6 - num4, 
			IslandPosition.Right => vrm.vrH - Vu - num6 + num4, 
			_ => vrm.vrd + (vrm.o() - Vu) / 2, 
		};
		Vh = Math.Clamp(Vh, vrm.vrd - num7, Math.Max(vrm.vrd, vrm.vrH - Vu + num7));
		VI = vrm.vrO;
	}

	private IslandEdge o__dup100126(IslandPosition P_0)
	{
		IslandEdge islandEdge = v(P_0);
		E(islandEdge != IslandEdge.Top);
		if (!VP)
		{
			return islandEdge;
		}
		return IslandEdge.Top;
	}

	private IslandEdge v(IslandPosition P_0)
	{
		IslandEdge islandEdge = P_0 switch
		{
			IslandPosition.LeftEdge => IslandEdge.Left, 
			IslandPosition.RightEdge => IslandEdge.Right, 
			_ => IslandEdge.Top, 
		};
		if (islandEdge == IslandEdge.Top)
		{
			return islandEdge;
		}
		return RS.o(islandEdge, o__dup100139(k().vrm), ZV.E__dup100987().ConvertAll((Zu zu) => o__dup100139(zu.vrm)));
	}

	[SpecialName]
	[CompilerGenerated]
	public bool t()
	{
		return so;
	}

	[SpecialName]
	[CompilerGenerated]
	private void E(bool P_0)
	{
		so = P_0;
	}

	public void o__dup100127(bool P_0, WI P_1, double P_2)
	{
		if (P_0)
		{
			sv = P_2;
		}
		bool flag = P_0 || (VP && P_2 - sv < 5.0);
		if (VP != flag)
		{
			VP = flag;
			if (t())
			{
				o__dup100131(k(), P_1);
			}
		}
	}

	private void o__dup100128(WI P_0, IslandEdge P_1, float P_2, float P_3)
	{
		v(P_2 + KG.Q() * 2f);
		float num = KG.i() * P_3 + KG.Q() * 2f;
		Vu = (int)MathF.Ceiling(Z() * X());
		VS = (int)MathF.Ceiling(num * X());
		Zc vrz = k().vrz;
		(int X, int Y, int CentreY) tuple = RS.o(P_1, new QH(vrz.vrd, vrz.vrO, vrz.vrH - vrz.vrd, vrz.vrU - vrz.vrO), Vu, VS, (int)(KG.Q() * X()), P_0.b());
		int item = tuple.X;
		int item2 = tuple.Y;
		int item3 = tuple.CentreY;
		int vh = item;
		int vI = item2;
		Vh = vh;
		VI = vI;
		E().Q__dup101731((float)item3 / X());
		E().E__dup101750(num);
	}

	public static float R(WI P_0)
	{
		if (!P_0.RQ())
		{
			return 0f;
		}
		return Eg.o__dup259(P_0.Qdn, P_0.RM());
	}

	public static IslandSide R(IslandPosition P_0)
	{
		return P_0 switch
		{
			IslandPosition.LeftEdge => IslandSide.Left, 
			IslandPosition.RightEdge => IslandSide.Right, 
			_ => IslandSide.Top, 
		};
	}

	[SpecialName]
	public bool w()
	{
		return E().f() != IslandSide.Top;
	}

	private SKRect f()
	{
		if (!w())
		{
			return E().o__dup101439(KG.k(), KG.B(), N(), Z());
		}
		return E().o__dup101439(KG.ve(), KG.vt(), N(), Z());
	}

	private Zc o__dup100129(SKRect P_0)
	{
		return new Zc
		{
			vrd = Vh + (int)MathF.Round(P_0.Left * X()),
			vrO = VI + (int)MathF.Round(P_0.Top * X()),
			vrH = Vh + (int)MathF.Round(P_0.Right * X()),
			vrU = VI + (int)MathF.Round(P_0.Bottom * X())
		};
	}

	private (float Across, float Down) o__dup100130(float P_0, float P_1)
	{
		return E().f() switch
		{
			IslandSide.Left => (Across: P_1, Down: P_0 - KG.Q()), 
			IslandSide.Right => (Across: P_1, Down: Z() - KG.Q() - P_0), 
			_ => (Across: P_0, Down: P_1), 
		};
	}

	private RU v(SKRect P_0)
	{
		var (num, num2) = o__dup100130(P_0.Left, P_0.Top);
		var (num3, num4) = o__dup100130(P_0.Right, P_0.Bottom);
		return new RU(MathF.Min(num, num3), MathF.Min(num2, num4), MathF.Max(num, num3), MathF.Max(num2, num4));
	}

	public void o__dup100131(Zu P_0, WI P_1)
	{
		o__dup100116(P_0);
		v(P_1);
		o__dup100114().v(Vh, VI, Vu, VS);
		try
		{
			v().o__dup102367(Vu, VS);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nk() + ex.Message);
		}
		o__dup100124(ZV.a(o__dup100114().o()));
		Vj?.o__dup101111(Vh, VI, Vu, VS);
		Q().vf();
		A();
		Vc = true;
	}

	private void A()
	{
		W().o__dup100227(d(), o__dup100114().o());
	}

	public Zc d()
	{
		return o__dup100129(f());
	}

	public Zc O()
	{
		return o__dup100129(E().o__dup101438(Q(), Z()));
	}

	[SpecialName]
	public bool H()
	{
		return Vl;
	}

	public void W(bool P_0)
	{
		if (P_0 != Vl)
		{
			Vl = P_0;
			o__dup100114().Q(!P_0);
			if (!P_0)
			{
				o__dup100114().C();
				Vc = true;
			}
		}
	}

	public bool o__dup100132(int P_0, int P_1)
	{
		float num = (float)P_0 / X();
		float num2 = (float)P_1 / X();
		if (Q().o() == IslandMode.Expanded)
		{
			if (Q().B() != CardPanel.Media)
			{
				return E().o__dup101438(Q(), Z()).Contains(num, num2);
			}
			IslandHit islandHit = E().R__dup101705(num, num2).o();
			bool flag = (uint)islandHit <= 1u;
			return !flag;
		}
		return E().o__dup101438(Q(), Z()).Contains(num, num2);
	}

	public SKPoint? U()
	{
		if (!C() || Q().o() != IslandMode.Expanded || !ZV.o__dup100907(out ZU zU))
		{
			return null;
		}
		return new SKPoint((float)(zU.vrf - Vh) / X(), (float)(zU.vrA - VI) / X());
	}

	public XW c()
	{
		if (!o__dup100132(o__dup100114().W().vrf, o__dup100114().W().vrA))
		{
			return XW.vdm;
		}
		return E().R__dup101705((float)o__dup100114().W().vrf / X(), (float)o__dup100114().W().vrA / X());
	}

	private void k(bool P_0)
	{
		float num = (float)o__dup100114().W().vrf / X();
		float num2 = (float)o__dup100114().W().vrA / X();
		if (P_0)
		{
			VQ = o__dup100132(o__dup100114().W().vrf, o__dup100114().W().vrA);
			VE = (VQ ? E().R__dup101705(num, num2) : XW.vdm);
			E().o__dup101481(VE);
			VW = num;
			Vk = num2;
			if (o__dup100133(VE.o()))
			{
				o__dup100114().x();
			}
			Vc = true;
			return;
		}
		E().o__dup101481(XW.vdm);
		XW vE = VE;
		VE = XW.vdm;
		if (o__dup100133(vE.o()))
		{
			ZM.p();
		}
		if (VQ)
		{
			VQ = false;
			VK?.Invoke(this, o__dup100133(vE.o()) ? vE : E().R__dup101705(num, num2), num, num2);
			Vc = true;
		}
	}

	private static bool o__dup100133(IslandHit P_0)
	{
		switch (P_0)
		{
		case IslandHit.Progress:
		case IslandHit.BrightnessSlider:
		case IslandHit.VolumeSlider:
		case IslandHit.MusicVolume:
		case IslandHit.NoticeScrollbar:
			return true;
		default:
			return false;
		}
	}

	private void h()
	{
		if (VQ)
		{
			VQ = false;
			VE = XW.vdm;
			E().o__dup101481(XW.vdm);
			Vc = true;
		}
	}

	private void I()
	{
		if (!VQ)
		{
			return;
		}
		if (!o__dup100114().B())
		{
			h();
			return;
		}
		float num = (float)o__dup100114().W().vrf / X();
		float num2 = (float)o__dup100114().W().vrA / X();
		if (VE.o() == IslandHit.Progress)
		{
			Vc = true;
			return;
		}
		if (VE.o() == IslandHit.Notification)
		{
			int num3 = Qq.o(num2 - Vk);
			if (num3 != 0)
			{
				Func<int, bool>? func = Qds;
				if (func != null && func(num3))
				{
					VQ = false;
					VE = XW.vdm;
					E().o__dup101481(XW.vdm);
					VY?.Invoke(this, num3);
				}
			}
			return;
		}
		IslandHit islandHit = VE.o();
		if (((uint)(islandHit - 26) <= 1u || islandHit == IslandHit.MusicVolume || islandHit == IslandHit.NoticeScrollbar) ? true : false)
		{
			Vq?.Invoke(this, VE, num, num2);
			Vc = true;
			return;
		}
		islandHit = VE.o();
		bool flag = ((islandHit == IslandHit.WidgetSettings || islandHit == IslandHit.PhotoOpen) ? true : false);
		if (flag && VE.v() > 0)
		{
			if (!(MathF.Abs(num - VW) < 8f) || !(MathF.Abs(num2 - Vk) < 8f))
			{
				WidgetTiles arg = (WidgetTiles)VE.v();
				VQ = false;
				VE = XW.vdm;
				E().o__dup101481(XW.vdm);
				VT?.Invoke(this, arg);
			}
		}
		else if (VE.o() == IslandHit.ShelfItem && (!(MathF.Abs(num - VW) < 4f) || !(MathF.Abs(num2 - Vk) < 4f)))
		{
			int arg2 = VE.v();
			VQ = false;
			VE = XW.vdm;
			Vr?.Invoke(this, arg2);
		}
	}

	private bool u()
	{
		int num = (R() ? W().W() : 0);
		if (num == 0 || !ZV.o__dup100908(out Zc zc))
		{
			return false;
		}
		Zc vrm = k().vrm;
		return sQ.o(num, Rl.o(zc.o(), zc.v(), vrm.o(), vrm.v()));
	}

	public bool o__dup100134(double P_0, out bool P_1)
	{
		P_1 = false;
		if (!ZV.o__dup100907(out ZU zU))
		{
			return false;
		}
		float num = (float)(zU.vrf - Vh) / X();
		float num2 = (float)(zU.vrA - VI) / X();
		(float Across, float Down) tuple = o__dup100130(num, num2);
		float item = tuple.Across;
		float item2 = tuple.Down;
		RU rU = v(E().o__dup101438(Q(), Z()));
		RU rU2 = v(f());
		float num3 = (rU2.o() + rU2.R()) / 2f;
		float num4 = (rU2.R() - rU2.o()) / 2f;
		bool flag = Q().o() == IslandMode.Slim;
		bool flag2 = Q().o() == IslandMode.Hidden;
		RU? rU3 = null;
		if (Q().C() && (flag2 || C()))
		{
			rU3 = new RU(num3 - num4, 0f, num3 + num4, KG.vd());
		}
		Rc rc = new Rc(rU, C(), KG.vO(), flag ? new float?(KG.vp()) : ((float?)null), rU3);
		bool flag3 = rc.o(item, item2);
		P_1 = item2 < rU.Q() + 120f && item > rU.o() - 120f && item < rU.R() + 120f;
		VJ = P_1;
		bool flag4 = ZV.o__dup100910();
		if (!flag4 && !u() && (Q().W() || !C()))
		{
			flag3 = false;
		}
		bool flag5 = (ZV.v__dup100967(1) & 0x8000) != 0;
		if (flag5 && !VX && C() && Q().o() == IslandMode.Expanded && !o__dup100132(zU.vrf - Vh, zU.vrA - VI))
		{
			B(false);
			VB = true;
		}
		bool flag6 = MathF.Abs(item - num3) <= num4 && item2 >= 0f && item2 <= rU2.Q();
		if (flag5 && !VX)
		{
			VZ = flag6;
		}
		VX = flag5;
		int num5;
		if ((((flag5 && !VZ) & flag4) && !Q().W() && !C() && !VB && !VQ && Q().o() != IslandMode.Overlay) & flag6)
		{
			num5 = ((!w()) ? 1 : 0);
			if (num5 != 0)
			{
				if (VN < 0.0)
				{
					VN = P_0;
				}
				goto IL_04cb;
			}
		}
		else
		{
			num5 = 0;
		}
		VN = -1.0;
		goto IL_04cb;
		IL_04cb:
		if (num5 != 0 && P_0 - VN >= 0.25)
		{
			B(true);
		}
		if ((flag5 && C()) & flag6 & flag4)
		{
			flag3 = true;
		}
		bool flag7 = !float.IsNaN(Vv) && MathF.Max(MathF.Abs(num - Vv), MathF.Abs(num2 - VR)) > KG.vx();
		Vv = num;
		VR = num2;
		if ((flag3 & flag7) && !C() && Q().W())
		{
			KP = P_0;
		}
		if ((flag3 & flag5) && VZ && !C())
		{
			KP = P_0;
		}
		if (flag3)
		{
			Vo = -1.0;
			if (KP < 0.0)
			{
				KP = P_0;
			}
			double num6;
			if (Q().W())
			{
				num6 = F().R();
			}
			else if (flag2)
			{
				num6 = F().Q();
			}
			else
			{
				num6 = (flag ? F().v() : F().o());
			}
			if (!C() && !VB && P_0 - KP >= num6)
			{
				B(true);
			}
		}
		else
		{
			KP = -1.0;
			VB = false;
			bool flag8 = C() && (VD || (P_0 < VC && !VM));
			if (C() && !flag8)
			{
				if (Vo < 0.0)
				{
					Vo = P_0;
				}
				if (RH.o(Vo, P_0, Q().W() || !flag4))
				{
					B(false);
					VC = -1.0;
				}
			}
			else
			{
				Vo = -1.0;
			}
		}
		if (flag3 && C())
		{
			VM = true;
		}
		return flag3;
	}

	public void B(bool P_0)
	{
		R(P_0);
		Vo = -1.0;
		Q().h(P_0);
		o__dup100114().E(!P_0);
		Vc = true;
	}

	public void X(bool P_0)
	{
		ZV.v__dup100965(o__dup100114().o(), P_0 ? 17u : 0u);
	}

	public void S()
	{
		VD = false;
		VC = -1.0;
		B(false);
		VB = true;
	}

	public void Z(bool P_0)
	{
		VD = P_0;
		VB = false;
		VC = -1.0;
		VM = false;
		B(P_0);
	}

	[SpecialName]
	public bool K()
	{
		return VD;
	}

	public void V()
	{
		VD = false;
		VM = false;
	}

	public void o__dup100135(bool P_0, double P_1)
	{
		VD = false;
		VB = false;
		VC = (P_0 ? (P_1 + 10.0) : (-1.0));
		VM = false;
		B(P_0);
	}

	public void o__dup100136(Action<SKCanvas> P_0)
	{
		Vc = false;
		using Xh xh = Vj?.k() ?? default(Xh);
		if (Vj != null)
		{
			long tickCount = Environment.TickCount64;
			if (tickCount - sB >= 250)
			{
				sB = tickCount;
				sk = o__dup100114().o(O());
			}
			E().QHT = (sk ? null : xh.o());
			E().o__dup101488(new SKPointI(Vh, VI));
		}
		E().R__dup101706(Q());
		v().o__dup102350(E().T());
		try
		{
			v().v(P_0);
			sE = 0;
			if (v().h())
			{
				Vc = true;
			}
			else if (Vb != null)
			{
				g();
			}
		}
		catch (Exception ex)
		{
			Vc = true;
			if (!v().t())
			{
				if (++sE > 120)
				{
					throw;
				}
				if (sE == 1)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NB() + ex.Message);
				}
			}
			else
			{
				Y();
			}
		}
		finally
		{
			E().QHT = null;
		}
	}

	public Xh s()
	{
		return Vj?.k() ?? default(Xh);
	}

	private void Y()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount < sW)
		{
			return;
		}
		sW = tickCount + 1000;
		try
		{
			v().f();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NX() + ex.Message);
		}
	}

	public void Dispose()
	{
		Vb?.Dispose();
		Vb = null;
		Vj?.Dispose();
		Vj = null;
		W().Dispose();
		E().Dispose();
		v().Dispose();
		o__dup100114().Dispose();
	}

	[CompilerGenerated]
	private void L()
	{
		Vc = true;
		o__dup100114().M();
	}

	[CompilerGenerated]
	private bool v(int P_0, int P_1)
	{
		bool flag = C() && (Q().o() == IslandMode.Expanded || (Q().c() && Q().o() == IslandMode.Hud));
		if (flag)
		{
			IslandHit islandHit = E().R__dup101705((float)P_0 / X(), (float)P_1 / X()).o();
			bool flag2 = (uint)islandHit <= 1u;
			flag = !flag2;
		}
		return flag;
	}

	[CompilerGenerated]
	private void y()
	{
		if (o__dup100133(VE.o()))
		{
			h();
		}
	}

	[CompilerGenerated]
	private void r()
	{
		Vy?.Invoke(this);
	}

	[CompilerGenerated]
	private void o__dup100137(int P_0)
	{
		VV?.Invoke(this, P_0);
	}

	[CompilerGenerated]
	private void v(int P_0)
	{
		Vs?.Invoke(this, P_0);
	}

	[CompilerGenerated]
	private void o__dup100138(Occlusion P_0)
	{
		VU = P_0;
		Vc = true;
		o__dup100114().M();
	}

	[CompilerGenerated]
	internal static QH o__dup100139(Zc P_0)
	{
		return new QH(P_0.vrd, P_0.vrO, P_0.vrH - P_0.vrd, P_0.vrU - P_0.vrO);
	}
}

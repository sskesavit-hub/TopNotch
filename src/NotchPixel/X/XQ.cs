using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Integrations;
using NotchPixel.Scene;
using R;
using W;
using Z;

namespace X;

public sealed class XQ
{
	public static readonly CardPanel[] vgM = new CardPanel[13]
	{
		CardPanel.Media,
		CardPanel.Web,
		CardPanel.Notifications,
		CardPanel.Chat,
		CardPanel.Agents,
		CardPanel.Shelf,
		CardPanel.Clipboard,
		CardPanel.Widgets,
		CardPanel.Controls,
		CardPanel.Launcher,
		CardPanel.Deck,
		CardPanel.Tiles,
		CardPanel.Call
	};

	private readonly XR vgD;

	private float vgF;

	private readonly RV vgx;

	private readonly RK vgp;

	private readonly RK vgg;

	private readonly RK vga;

	private readonly RK vge;

	private readonly RV vgt;

	private readonly RK vgw;

	private readonly RK vgf;

	private readonly RK vgA;

	private readonly RK vgd;

	private bool vgO;

	private bool vgH;

	private bool vgU;

	private HudKind vgc;

	private bool vgh;

	private CardPanel vgI;

	private bool vgu;

	private bool vgS;

	[CompilerGenerated]
	private IslandMode vgK;

	[CompilerGenerated]
	private bool vgV;

	[CompilerGenerated]
	private bool vgs;

	[CompilerGenerated]
	private bool vgY;

	[CompilerGenerated]
	private bool vgL;

	[CompilerGenerated]
	private LiveActivity vgy;

	[CompilerGenerated]
	private CardPanel vgr;

	[CompilerGenerated]
	private bool vgT = true;

	[CompilerGenerated]
	private CardPanel vgq;

	private bool vgi;

	[CompilerGenerated]
	private bool vgb = true;

	private bool vgj;

	private float? vgn;

	private bool vgJ;

	[CompilerGenerated]
	private bool vgm = true;

	[CompilerGenerated]
	private bool vgz = true;

	[CompilerGenerated]
	private bool vgG = true;

	[CompilerGenerated]
	private bool vgP = true;

	[CompilerGenerated]
	private bool vao = true;

	[CompilerGenerated]
	private bool vav = true;

	[CompilerGenerated]
	private bool vaR = true;

	[CompilerGenerated]
	private bool vaQ = true;

	[CompilerGenerated]
	private bool vaE = true;

	[CompilerGenerated]
	private bool vaW = true;

	[CompilerGenerated]
	private bool vak;

	[CompilerGenerated]
	private bool vaB;

	[CompilerGenerated]
	private bool vaX;

	[CompilerGenerated]
	private bool vaZ;

	private bool vaN;

	private bool val;

	private bool vaC;

	private bool vaM;

	private float? vaD;

	private bool vaF;

	private float vax = 1f;

	[CompilerGenerated]
	private bool vap;

	[CompilerGenerated]
	private bool vag;

	private readonly RK vaa = new RK(Rs.o(0.42f, 0.86f));

	private readonly RK vae = new RK(Rs.o(0.38f, 1f));

	[CompilerGenerated]
	private CaptureKind? vat;

	[CompilerGenerated]
	private bool vaw;

	[CompilerGenerated]
	private int vaf = -1;

	[CompilerGenerated]
	private int vaA;

	[CompilerGenerated]
	private int vad = 2;

	[CompilerGenerated]
	private float vaO = 1f;

	public XQ(XR P_0)
	{
		vgD = P_0;
		vgF = P_0.vE();
		vgx = new RV(Rs.Bh, new RY(vgD.E(), vgD.W()));
		vgp = new RK(Rs.Bh, vgD.v());
		vgg = new RK(Rs.Bs);
		vga = new RK(Rs.Bs);
		vge = new RK(Rs.Bs);
		vgt = new RV(Rs.Bh, ve());
		vgw = new RK(Rs.Bh, vgD.vk());
		vgf = new RK(Rs.Bh, vgD.vX());
		vgA = new RK(Rs.o(0.25f, 0.5f), 1f);
		vgd = new RK(Rs.o(0.22f, 1f), 1f);
	}

	[SpecialName]
	[CompilerGenerated]
	public IslandMode o()
	{
		return vgK;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(IslandMode P_0)
	{
		vgK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vgV;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(bool P_0)
	{
		vgV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vgs;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(bool P_0)
	{
		vgs = P_0;
	}

	[SpecialName]
	public bool Q()
	{
		if (R() && v() && !c() && k() == LiveActivity.None)
		{
			return !E();
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vgY;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(bool P_0)
	{
		vgY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return vgL;
	}

	[SpecialName]
	[CompilerGenerated]
	private void Q(bool P_0)
	{
		vgL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public LiveActivity k()
	{
		return vgy;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(LiveActivity P_0)
	{
		vgy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public CardPanel B()
	{
		return vgr;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(CardPanel P_0)
	{
		vgr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X()
	{
		return vgT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(bool P_0)
	{
		vgT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public CardPanel Z()
	{
		return vgq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(CardPanel P_0)
	{
		vgq = P_0;
	}

	private CardPanel N()
	{
		if (!X() || !Q(Z()))
		{
			if (!v())
			{
				return CardPanel.Widgets;
			}
			return CardPanel.Media;
		}
		return Z();
	}

	[SpecialName]
	[CompilerGenerated]
	public bool l()
	{
		return vgb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(bool P_0)
	{
		vgb = P_0;
	}

	[SpecialName]
	public bool C()
	{
		return vgj;
	}

	[SpecialName]
	public void k(bool P_0)
	{
		if (vgj != P_0)
		{
			vgj = P_0;
			vD();
		}
	}

	[SpecialName]
	public float M()
	{
		return vgn ?? vgD.E();
	}

	[SpecialName]
	public void o(float P_0)
	{
		if (vgn != P_0)
		{
			vgn = P_0;
			if (o() == IslandMode.Idle)
			{
				vgx.o(D());
			}
		}
	}

	private RY D()
	{
		return o(M(), vgD.W(), vgD.vg(), vgD.va());
	}

	[SpecialName]
	public bool F()
	{
		return vgJ;
	}

	[SpecialName]
	public void B(bool P_0)
	{
		if (vgJ != P_0)
		{
			vgJ = P_0;
			vD();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool x()
	{
		return vgm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X(bool P_0)
	{
		vgm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool p()
	{
		return vgz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Z(bool P_0)
	{
		vgz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool g()
	{
		return vgG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void N(bool P_0)
	{
		vgG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool a()
	{
		return vgP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void l(bool P_0)
	{
		vgP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool e()
	{
		return vao;
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(bool P_0)
	{
		vao = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool t()
	{
		return vav;
	}

	[SpecialName]
	[CompilerGenerated]
	public void M(bool P_0)
	{
		vav = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool w()
	{
		return vaR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void D(bool P_0)
	{
		vaR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool f()
	{
		return vaQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void F(bool P_0)
	{
		vaQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool A()
	{
		return vaE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void x(bool P_0)
	{
		vaE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool d()
	{
		return vaW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void p(bool P_0)
	{
		vaW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool O()
	{
		return vak;
	}

	[SpecialName]
	[CompilerGenerated]
	public void g(bool P_0)
	{
		vak = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool H()
	{
		return vaB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(bool P_0)
	{
		vaB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool U()
	{
		return vaX;
	}

	[SpecialName]
	[CompilerGenerated]
	private void e(bool P_0)
	{
		vaX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool c()
	{
		return vaZ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void t(bool P_0)
	{
		vaZ = P_0;
	}

	[SpecialName]
	private bool h()
	{
		if (c() && vgU && vgc == HudKind.Reminder)
		{
			return !vgO;
		}
		return false;
	}

	[SpecialName]
	public bool I()
	{
		if (c())
		{
			return !h();
		}
		return false;
	}

	public void w(bool P_0)
	{
		if (val != P_0)
		{
			val = P_0;
			vD();
		}
	}

	public void f(bool P_0)
	{
		if (c() != P_0)
		{
			t(P_0);
			vaN = false;
			vD();
			if (o() == IslandMode.Hud)
			{
				v(IslandMode.Hud);
			}
		}
	}

	public void R(CardPanel P_0)
	{
		if (c())
		{
			if (!Q(P_0))
			{
				P_0 = (Q(CardPanel.Shelf) ? CardPanel.Shelf : CardPanel.Clipboard);
			}
			if (Q(P_0))
			{
				o(P_0);
				vgI = P_0;
				vgi = true;
				vaN = true;
				vD();
			}
		}
	}

	public bool Q(CardPanel P_0)
	{
		if (c())
		{
			return E(P_0);
		}
		return P_0 switch
		{
			CardPanel.Media => v(), 
			CardPanel.Shelf => p(), 
			CardPanel.Clipboard => g(), 
			CardPanel.Call => a(), 
			CardPanel.Phone => false, 
			CardPanel.Controls => t(), 
			CardPanel.Launcher => w(), 
			CardPanel.Notifications => A(), 
			CardPanel.Web => d(), 
			CardPanel.Chat => O(), 
			CardPanel.Agents => H(), 
			CardPanel.Deck => f(), 
			CardPanel.Tiles => U(), 
			_ => true, 
		};
	}

	private bool E(CardPanel P_0)
	{
		if (P_0 != CardPanel.Shelf || !p())
		{
			if (P_0 == CardPanel.Clipboard)
			{
				return g();
			}
			return false;
		}
		return true;
	}

	public void A(bool P_0)
	{
		if (U() != P_0)
		{
			e(P_0);
			if (!P_0 && B() == CardPanel.Tiles)
			{
				W(CardPanel.Widgets);
			}
		}
	}

	private void W(CardPanel P_0)
	{
		if (B() != P_0)
		{
			o(P_0);
			vgI = P_0;
			if (o() == IslandMode.Expanded)
			{
				vgx.o(new RY(vgD.f(), B(P_0)));
			}
		}
	}

	[SpecialName]
	public RY u()
	{
		return vgx.v();
	}

	[SpecialName]
	public float S()
	{
		return vgx.v().o();
	}

	[SpecialName]
	public float K()
	{
		return vgx.v().v();
	}

	[SpecialName]
	public float V()
	{
		return vgp.v();
	}

	[SpecialName]
	public bool s()
	{
		return vaM;
	}

	[SpecialName]
	public void d(bool P_0)
	{
		if (vaM != P_0)
		{
			vaM = P_0;
			v(o());
		}
	}

	[SpecialName]
	public float Y()
	{
		return vaD ?? vgD.v();
	}

	[SpecialName]
	public void v(float P_0)
	{
		float num = Math.Max(0f, P_0);
		if (vaD != num)
		{
			vaD = num;
			v(o());
		}
	}

	[SpecialName]
	public bool L()
	{
		return vaF;
	}

	[SpecialName]
	public void O(bool P_0)
	{
		if (vaF != P_0)
		{
			vaF = P_0;
			v(o());
		}
	}

	[SpecialName]
	public float y()
	{
		return vax;
	}

	[SpecialName]
	public void R(float P_0)
	{
		if (vax != P_0)
		{
			vax = P_0;
			if (o() != IslandMode.Expanded)
			{
				va();
			}
		}
	}

	[SpecialName]
	public float r()
	{
		return RA.o(MathF.Min(S(), K()), T(), vgD.d(), c(), y());
	}

	[SpecialName]
	public float T()
	{
		return Math.Clamp(vgg.v(), 0f, 1f);
	}

	[SpecialName]
	public float q()
	{
		return Math.Clamp(vga.v(), 0f, 1f);
	}

	[SpecialName]
	public float i()
	{
		return Math.Clamp(vge.v(), 0f, 1f);
	}

	[SpecialName]
	public float b()
	{
		return (1f - Math.Clamp(T() / 0.3f, 0f, 1f)) * (1f - q()) * (1f - i());
	}

	[SpecialName]
	public float j()
	{
		return Math.Clamp((T() - 0.3f) / 0.5f, 0f, 1f) * Math.Clamp(vgd.v(), 0f, 1f);
	}

	[SpecialName]
	public RY n()
	{
		return vgt.v();
	}

	[SpecialName]
	public float J()
	{
		return vgw.v();
	}

	[SpecialName]
	public float m()
	{
		return vgf.v();
	}

	[SpecialName]
	public float z()
	{
		return vgA.v();
	}

	[SpecialName]
	public bool G()
	{
		if (vgx.Q() && vgp.Q() && vgg.Q() && vga.Q() && vge.Q() && vgt.Q() && vgw.Q() && vgf.Q() && vgA.Q() && vgd.Q() && vaa.Q())
		{
			return !vae.Q();
		}
		return true;
	}

	[SpecialName]
	public bool P()
	{
		if (!v())
		{
			return x();
		}
		return true;
	}

	public void H(bool P_0)
	{
		if (v() != P_0)
		{
			o(P_0);
			if (!P_0 && B() == CardPanel.Media && x())
			{
				W(CardPanel.Widgets);
			}
			if (P_0 && o() != IslandMode.Expanded)
			{
				W(CardPanel.Media);
			}
			vD();
		}
	}

	public void U(bool P_0)
	{
		if (R() != P_0)
		{
			v(P_0);
			vD();
		}
	}

	public void c(bool P_0)
	{
		if (E() != P_0)
		{
			R(P_0);
			vD();
		}
	}

	public void v(LiveActivity P_0)
	{
		if (k() != P_0)
		{
			o(P_0);
			IslandMode islandMode = o();
			vD();
			if (islandMode == o() && o() == IslandMode.Compact)
			{
				v(IslandMode.Compact);
			}
		}
	}

	public void h(bool P_0)
	{
		if (vgO != P_0)
		{
			vgO = P_0;
			if (!P_0)
			{
				vaN = false;
			}
			vD();
		}
	}

	public void I(bool P_0)
	{
		if (vgH != P_0)
		{
			vgH = P_0;
			vD();
		}
	}

	public void u(bool P_0)
	{
		if (vgh != P_0)
		{
			vgh = P_0;
			vD();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vo()
	{
		return vap;
	}

	[SpecialName]
	[CompilerGenerated]
	public void S(bool P_0)
	{
		vap = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vv()
	{
		return vag;
	}

	[SpecialName]
	[CompilerGenerated]
	private void K(bool P_0)
	{
		vag = P_0;
	}

	public void V(bool P_0)
	{
		if (vv() != P_0)
		{
			K(P_0);
			if (o() == IslandMode.Expanded && B() == CardPanel.Widgets)
			{
				v(IslandMode.Expanded);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public CaptureKind? vR()
	{
		return vat;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(CaptureKind? P_0)
	{
		vat = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vQ()
	{
		return vaw;
	}

	[SpecialName]
	[CompilerGenerated]
	private void s(bool P_0)
	{
		vaw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vE()
	{
		return vaf;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(int P_0)
	{
		vaf = P_0;
	}

	[SpecialName]
	public float vW()
	{
		return vaa.v();
	}

	[SpecialName]
	public int vk()
	{
		return (int)MathF.Round(vaa.E());
	}

	[SpecialName]
	public float vB()
	{
		return vae.v();
	}

	[SpecialName]
	public float vX()
	{
		return vae.E();
	}

	public void o(CaptureKind P_0)
	{
		bool flag = !vR().HasValue;
		o((CaptureKind?)P_0);
		o(-1);
		vaa.Q(0f);
		vae.Q(0f);
		if (flag && o() == IslandMode.Expanded && B() == CardPanel.Launcher)
		{
			v(IslandMode.Expanded);
		}
	}

	public void vZ()
	{
		if (vR().HasValue)
		{
			o(null);
			o(-1);
			if (o() == IslandMode.Expanded && B() == CardPanel.Launcher)
			{
				v(IslandMode.Expanded);
			}
		}
	}

	public void vN()
	{
		s(!vQ());
		o(-1);
		vae.Q(0f);
	}

	public void o(int P_0, int P_1)
	{
		if (P_1 > 0)
		{
			int num = Math.Clamp(P_0, 0, P_1 - 1);
			if (num != vk())
			{
				o(-1);
			}
			vaa.R(num);
		}
	}

	public void o(float P_0, float P_1)
	{
		o(-1);
		vae.R(Math.Clamp(P_0, 0f, MathF.Max(0f, P_1)));
	}

	public void v(int P_0)
	{
		o((vE() == P_0) ? (-1) : P_0);
	}

	public void R(int P_0)
	{
		o(P_0);
	}

	public void o(int P_0, float P_1)
	{
		o(-1);
		if (P_0 > 0 && vaa.E() > (float)(P_0 - 1))
		{
			vaa.R(P_0 - 1);
		}
		if (P_0 == 0)
		{
			vaa.Q(0f);
		}
		if (vae.E() > MathF.Max(0f, P_1))
		{
			vae.R(MathF.Max(0f, P_1));
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int vl()
	{
		return vaA;
	}

	[SpecialName]
	[CompilerGenerated]
	private void Q(int P_0)
	{
		vaA = P_0;
	}

	public void E(int P_0)
	{
		if (vl() != P_0)
		{
			Q(P_0);
			if (o() == IslandMode.Expanded && B() == CardPanel.Shelf)
			{
				v(IslandMode.Expanded);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int vC()
	{
		return vad;
	}

	[SpecialName]
	[CompilerGenerated]
	private void W(int P_0)
	{
		vad = P_0;
	}

	public void k(int P_0)
	{
		if (vC() != P_0)
		{
			W(P_0);
			if (o() == IslandMode.Expanded && B() == CardPanel.Widgets)
			{
				v(IslandMode.Expanded);
			}
		}
	}

	public void Y(bool P_0)
	{
		if (W() != P_0)
		{
			Q(P_0);
			vD();
		}
	}

	public void Q(float P_0)
	{
		if (!(Math.Abs(vgF - P_0) < 0.5f))
		{
			vgF = P_0;
			if (o() == IslandMode.Overlay)
			{
				v(IslandMode.Overlay);
			}
		}
	}

	public void o(bool P_0, HudKind P_1)
	{
		if (vgU != P_0 || (P_0 && vgc != P_1))
		{
			vgU = P_0;
			vgc = P_1;
			if ((o() == IslandMode.Hud) & P_0)
			{
				v(IslandMode.Hud);
			}
			else
			{
				vD();
			}
		}
	}

	public void k(CardPanel P_0)
	{
		if (P_0 != B() && Q(P_0))
		{
			if (o() != IslandMode.Expanded)
			{
				o(P_0);
				vgi = true;
			}
			else
			{
				vgI = P_0;
				vgu = true;
				vgd.R(0f);
			}
		}
	}

	public void B(int P_0)
	{
		CardPanel[] array = vgM.Where(Q).ToArray();
		if (array.Length >= 2)
		{
			int num = Array.IndexOf(array, B());
			k(array[((num + P_0) % array.Length + array.Length) % array.Length]);
		}
	}

	public void vM()
	{
		if (!vo() && vgA.v() < 1.02f)
		{
			vgA.R(1.035f);
		}
	}

	private void vD()
	{
		IslandMode islandMode;
		if (vgh && !vgO)
		{
			islandMode = IslandMode.Slim;
		}
		else
		{
			IslandMode islandMode2;
			if (c())
			{
				islandMode2 = vF();
			}
			else
			{
				bool flag = vgU;
				if (flag)
				{
					HudKind hudKind = vgc;
					bool flag2 = (((uint)(hudKind - 7) <= 3u || hudKind == HudKind.Reminder) ? true : false);
					flag = flag2;
				}
				if (flag)
				{
					islandMode2 = IslandMode.Hud;
				}
				else if (vgO && P())
				{
					islandMode2 = IslandMode.Expanded;
				}
				else if (W())
				{
					islandMode2 = (vgU ? IslandMode.Hud : IslandMode.Overlay);
				}
				else
				{
					islandMode2 = ((!vgO) ? (vgU ? IslandMode.Hud : ((C() && k() == LiveActivity.None) ? IslandMode.Hidden : ((vgH && l()) ? IslandMode.Slim : (((v() && !Q()) || E() || k() != LiveActivity.None) ? IslandMode.Compact : IslandMode.Idle)))) : IslandMode.Idle);
				}
			}
			islandMode = islandMode2;
		}
		IslandMode islandMode3 = islandMode;
		if (islandMode3 == IslandMode.Expanded && B() == CardPanel.Media && !v())
		{
			W(CardPanel.Widgets);
		}
		if (islandMode3 != o() || (islandMode3 == IslandMode.Hud && I() != vaC))
		{
			v(islandMode3);
		}
		else if (islandMode3 == IslandMode.Compact && vgx.E() != vp())
		{
			vgx.o(vp());
		}
	}

	private IslandMode vF()
	{
		if (!vaN || !vgO)
		{
			if (!vgO && !h() && !val)
			{
				if (!vgH || !l())
				{
					return IslandMode.Compact;
				}
				return IslandMode.Slim;
			}
			return IslandMode.Hud;
		}
		return IslandMode.Expanded;
	}

	private void v(IslandMode P_0)
	{
		if (P_0 != IslandMode.Expanded && o() == IslandMode.Expanded)
		{
			v(vgu ? vgI : B());
		}
		if (P_0 != IslandMode.Expanded && o() == IslandMode.Expanded && v())
		{
			vgS = true;
		}
		bool flag = vgi;
		if (P_0 == IslandMode.Expanded && o() != IslandMode.Expanded)
		{
			vgS = false;
			if (!vgi)
			{
				o(vgI = N());
			}
			vgi = false;
		}
		if (P_0 == IslandMode.Expanded && o() != IslandMode.Expanded && k() == LiveActivity.Agent && !v() && H() && !flag)
		{
			o(CardPanel.Agents);
		}
		o(P_0);
		bool flag2 = P_0 == IslandMode.Expanded;
		Rs rs = ((flag2 && !vo()) ? Rs.Bc : Rs.Bh);
		vgx.o(rs);
		vgt.o(rs);
		vgw.o(rs);
		vgf.o(rs);
		bool flag3;
		switch (P_0)
		{
		case IslandMode.Idle:
			vgx.o(D());
			va();
			break;
		case IslandMode.Compact:
			vgx.o(vp());
			va();
			break;
		case IslandMode.Slim:
			vgx.o(o(vgD.t(), vgD.w(), vgD.w(), vgD.t()));
			va();
			break;
		case IslandMode.Hud:
		{
			vaC = I();
			RV rV = vgx;
			RY rY;
			if (vaC)
			{
				rY = new RY(vgD.g(), vgD.a());
			}
			else
			{
				RY rY2;
				if (vgc == HudKind.Reminder)
				{
					rY2 = new RY(vgD.x(), vgD.D());
				}
				else
				{
					HudKind hudKind = vgc;
					flag3 = (uint)(hudKind - 7) <= 1u;
					if (flag3)
					{
						rY2 = new RY(vgD.M(), vgD.D());
					}
					else
					{
						rY2 = (vx() ? new RY(vgD.ve(), vgD.vf()) : new RY(vgD.Z(), vgD.N()));
					}
				}
				rY = rY2;
			}
			rV.o(rY);
			va();
			break;
		}
		case IslandMode.Overlay:
			vgx.o(new RY(vgF, vgD.vW()));
			va();
			break;
		case IslandMode.Hidden:
			vgx.o(o(vgD.t(), 0f, 0f, vgD.t()));
			va();
			break;
		case IslandMode.Expanded:
			vgx.o(new RY(vgD.f(), B(B())));
			vgt.o(new RY(vgD.vN(), vgD.vl()));
			vgw.R(vgD.vZ());
			vgf.R(vgD.vC());
			break;
		}
		RK rK = vgp;
		flag3 = ((P_0 == IslandMode.Slim || P_0 == IslandMode.Hidden) ? true : false);
		rK.R((flag3 || s()) ? 0f : Y());
		vgg.R(flag2 ? 1f : 0f);
		vga.R((P_0 == IslandMode.Slim) ? 1f : 0f);
		vge.R((P_0 == IslandMode.Hud) ? 1f : 0f);
	}

	public float B(CardPanel P_0)
	{
		return P_0 switch
		{
			CardPanel.Shelf => vgD.H() + (float)Math.Clamp(vl() - vgD.c(), 0, vgD.h() - vgD.c()) * vgD.U(), 
			CardPanel.Phone => vgD.T(), 
			CardPanel.Controls => vgD.s(), 
			CardPanel.Launcher => (!vR().HasValue) ? vgD.Y() : vgD.L(), 
			CardPanel.Clipboard => vgD.u(), 
			CardPanel.Notifications => vgD.y(), 
			CardPanel.Web => vgD.r(), 
			CardPanel.Tiles => vgD.V(), 
			CardPanel.Widgets => ((vC() == 1) ? vgD.K() : vgD.S()) + (vv() ? vgD.vR() : 0f), 
			CardPanel.Call => vgD.q(), 
			CardPanel.Agents => vgD.vo(), 
			CardPanel.Deck => vgD.vv(), 
			CardPanel.Media => vgD.O(), 
			_ => vgD.A(), 
		};
	}

	private RY o(float P_0, float P_1, float P_2, float P_3)
	{
		if (!L())
		{
			return new RY(P_0, P_1);
		}
		return new RY(P_2, P_3);
	}

	[SpecialName]
	public bool vx()
	{
		bool flag = L();
		if (flag)
		{
			HudKind hudKind = vgc;
			bool flag2 = (uint)hudKind <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return !I();
		}
		return false;
	}

	private RY vp()
	{
		if (!L())
		{
			return new RY(vg(), vgD.B());
		}
		return new RY(vgD.ve(), (v() && !c()) ? vgD.vt() : vgD.vw());
	}

	private float vg()
	{
		if (this != null)
		{
			if (c())
			{
				return vgD.e();
			}
			if (v())
			{
				return F() ? vgD.X() : vgD.k();
			}
			switch (k())
			{
			case LiveActivity.Download:
				return vgD.z();
			case LiveActivity.Export:
				return vgD.z();
			case LiveActivity.Call:
				return vgD.m();
			case LiveActivity.Recording:
				return vgD.G();
			case LiveActivity.Agent:
				return vgD.P();
			}
		}
		return vgD.J();
	}

	private void va()
	{
		vgt.o(ve());
		vgw.R(vgD.vk());
		vgf.R(vgD.vX());
	}

	private RY ve()
	{
		if (!L())
		{
			return new RY(vt(), (vgD.B() - vgD.vk()) / 2f);
		}
		return new RY((vgD.ve() - vgD.vk()) / 2f, (vgD.ve() - vgD.vk()) / 2f);
	}

	[SpecialName]
	public float vt()
	{
		return RA.o(vgD.vB(), RA.o(vgD.B(), 0f, vgD.d(), false, y()), vgD.vX() * Math.Clamp(y(), 0f, 1f));
	}

	[SpecialName]
	[CompilerGenerated]
	public float vw()
	{
		return vaO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(float P_0)
	{
		vaO = P_0;
	}

	public void W(float P_0)
	{
		P_0 *= vw();
		vgx.o(P_0);
		vgp.E(P_0);
		vgg.E(P_0);
		vga.E(P_0);
		vge.E(P_0);
		vgt.o(P_0);
		vgw.E(P_0);
		vgf.E(P_0);
		vgA.E(P_0);
		vgd.E(P_0);
		vaa.E(P_0);
		vae.E(P_0);
		if (vgA.Q() && vgA.E() > 1f)
		{
			vgA.R(1f);
		}
		if (vgS && o() != IslandMode.Expanded && T() < 0.02f)
		{
			vgS = false;
			if (v() && !vgu)
			{
				o(vgI = CardPanel.Media);
			}
		}
		if (vgu && vgd.v() < 0.08f)
		{
			vgu = false;
			o(vgI);
			if (o() == IslandMode.Expanded)
			{
				vgx.o(new RY(vgD.f(), B(B())));
			}
			vgd.R(1f);
		}
	}

	public void vf()
	{
		vgx.v(vgx.E());
		vgp.Q(vgp.E());
		vgg.Q(vgg.E());
		vga.Q(vga.E());
		vge.Q(vge.E());
		vgt.v(vgt.E());
		vgw.Q(vgw.E());
		vgf.Q(vgf.E());
		vgA.Q(1f);
		vgd.Q(1f);
	}
}
internal sealed class Xq : IDisposable
{
	private struct o
	{
		public uint RGD;

		public nint RGF;

		public uint RGx;

		public uint RGp;

		public Zc RGg;

		public nint RGa;
	}

	private const uint vuG = 0u;

	private const uint vuP = 1u;

	private const uint vSo = 2u;

	private const uint vSv = 3u;

	private const uint vSR = 3u;

	public const int vSQ = 1;

	private readonly nint vSE;

	private bool vSW;

	[CompilerGenerated]
	private readonly uint vSk = ZV.v__dup100968(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZl());

	[SpecialName]
	[CompilerGenerated]
	public uint o__dup102068()
	{
		return vSk;
	}

	public Xq(nint P_0)
	{
		vSE = P_0;
	}

	public Zc o__dup102069(Zc P_0, int P_1)
	{
		if (!vSW)
		{
			o o2 = v();
			o2.RGx = o__dup102068();
			vSW = o__dup102070(0u, ref o2) != 0;
			if (!vSW)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZC());
			}
		}
		o o3 = v();
		o3.RGp = 3u;
		Zc rGg = P_0;
		rGg.vrO = P_0.vrU - P_1;
		o3.RGg = rGg;
		o__dup102070(2u, ref o3);
		o3.RGg.vrO = o3.RGg.vrU - P_1;
		o__dup102070(3u, ref o3);
		return o3.RGg;
	}

	public void Dispose()
	{
		if (vSW)
		{
			o o2 = v();
			o__dup102070(1u, ref o2);
			vSW = false;
		}
	}

	private o v()
	{
		return new o
		{
			RGD = (uint)Marshal.SizeOf<o>(),
			RGF = vSE
		};
	}

	[DllImport("shell32.dll", EntryPoint = "SHAppBarMessage")]
	private static extern nuint o__dup102070(uint P_0, ref o P_1);
}

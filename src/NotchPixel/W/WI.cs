using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using E;
using N;
using NotchPixel;
using NotchPixel.Core.Diagnostics;
using NotchPixel.Core.Taskbar;
using NotchPixel.Core.Widgets;
using NotchPixel.Scene;
using NotchPixel.Services;
using Q;
using R;
using SkiaSharp;
using X;
using Z;
using k;
using o;
using v;

namespace W;

public sealed class WI : IEquatable<WI>
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, bool> RBv;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RBR = new v();

		public static Func<string, bool> RBQ;

		public static Func<string, bool> RBE;

		public static Func<Qt, bool> RBW;

		public static Func<Qt, Qt> RBk;

		public static Func<string, bool> RBB;

		public static Func<vF, bool> RBX;

		public static Func<vF, vF> RBZ;

		public static Func<WS, bool> RBN;

		public static Func<WO, bool> RBl;

		public static Func<WH, bool> RBC;

		public static Func<WH, WH> RBM;

		public static Func<WU, bool> RBD;

		public static Func<WU, WU> RBF;

		public static Func<QE, bool> RBx;

		public static Func<QE, QE> RBp;

		public static Func<P, bool> RBg;

		public static Func<P, P> RBa;

		public static Func<string, string> RBe;

		public static Func<WH, string> RBt;

		public static Func<WH, string> RBw;

		internal bool o(string P_0)
		{
			return P_0.Trim().Length > 0;
		}

		internal bool v__dup100328(string P_0)
		{
			return P_0.Trim().Length > 0;
		}

		internal bool o(Qt P_0)
		{
			return P_0.R() != null;
		}

		internal Qt v__dup100329(Qt P_0)
		{
			if (P_0.v() != null)
			{
				return P_0;
			}
			Qt qt = P_0.Q();
			qt.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return qt;
		}

		internal bool R(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}

		internal bool o(vF P_0)
		{
			return P_0.v() != null;
		}

		internal vF v__dup100330(vF P_0)
		{
			if (P_0.R() != null)
			{
				return P_0;
			}
			vF vF2 = P_0.E();
			vF2.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return vF2;
		}

		internal bool o(WS P_0)
		{
			return P_0.v() != null;
		}

		internal bool o(WO P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0.v());
		}

		internal bool o(WH P_0)
		{
			return P_0.v() != null;
		}

		internal WH v__dup100331(WH P_0)
		{
			if (P_0.R() != null)
			{
				return P_0;
			}
			WH wH = P_0.Q();
			wH.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return wH;
		}

		internal bool o(WU P_0)
		{
			return P_0.R() != null;
		}

		internal WU v__dup100332(WU P_0)
		{
			if (P_0.v() != null && P_0.Q() != null)
			{
				return P_0;
			}
			WU wU = P_0.E();
			wU.o(P_0.v() ?? P_0.R());
			wU.R(P_0.Q() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return wU;
		}

		internal bool o(QE P_0)
		{
			if (P_0.v() != null)
			{
				return P_0.Q() != null;
			}
			return false;
		}

		internal QE v__dup100333(QE P_0)
		{
			if (P_0.R() != null)
			{
				return P_0;
			}
			QE qE = P_0.k();
			qE.v(P_0.v());
			return qE;
		}

		internal bool o(P P_0)
		{
			return P_0.v() != null;
		}

		internal P v__dup100334(P P_0)
		{
			if (P_0.R() != null)
			{
				return P_0;
			}
			P p2 = P_0.W();
			p2.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return p2;
		}

		internal string Q(string P_0)
		{
			return P_0 ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}

		internal string R(WH P_0)
		{
			return P_0.v();
		}

		internal string Q(WH P_0)
		{
			return P_0.v();
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public HashSet<string> RBf;

		internal bool o(WH P_0)
		{
			return !RBf.Contains(P_0.v());
		}
	}

	public const int sL = 70;

	public const int sy = 150;

	public const int sr = 80;

	public const int sT = 130;

	public const int sq = 6;

	public const int si = 0;

	public const int sb = 60;

	[CompilerGenerated]
	private bool sj;

	[CompilerGenerated]
	private bool sn;

	[CompilerGenerated]
	private bool sJ;

	[CompilerGenerated]
	private bool sm;

	[CompilerGenerated]
	private bool sz;

	[CompilerGenerated]
	private bool sG;

	[CompilerGenerated]
	private bool sP;

	[CompilerGenerated]
	private bool Yo;

	[CompilerGenerated]
	private bool Yv;

	[CompilerGenerated]
	private bool YR;

	[CompilerGenerated]
	private int YQ;

	[CompilerGenerated]
	private bool YE;

	[CompilerGenerated]
	private bool YW;

	[CompilerGenerated]
	private string Yk;

	[CompilerGenerated]
	private bool YB;

	[CompilerGenerated]
	private string YX;

	[CompilerGenerated]
	private string YZ;

	[CompilerGenerated]
	private int YN;

	[CompilerGenerated]
	private IslandPosition Yl;

	[CompilerGenerated]
	private IslandShape YC;

	[CompilerGenerated]
	private int YM;

	[CompilerGenerated]
	private int YD;

	[CompilerGenerated]
	private int YF;

	[CompilerGenerated]
	private string Yx;

	[CompilerGenerated]
	private string Yp;

	public const string Yg = "pixels";

	[CompilerGenerated]
	private string Ya;

	[CompilerGenerated]
	private string Ye;

	[CompilerGenerated]
	private string Yt;

	[CompilerGenerated]
	private bool Yw;

	[CompilerGenerated]
	private bool? Yf;

	public const string YA = "bars";

	[CompilerGenerated]
	private bool Yd;

	[CompilerGenerated]
	private bool YO;

	[CompilerGenerated]
	private IReadOnlyList<string> YH;

	[CompilerGenerated]
	private double YU;

	[CompilerGenerated]
	private bool? Yc;

	[CompilerGenerated]
	private bool? Yh;

	[CompilerGenerated]
	private bool YI;

	[CompilerGenerated]
	private int Yu;

	[CompilerGenerated]
	private int YS;

	[CompilerGenerated]
	private int YK;

	[CompilerGenerated]
	private bool YV;

	[CompilerGenerated]
	private bool Ys;

	[CompilerGenerated]
	private bool YY;

	[CompilerGenerated]
	private bool YL;

	[CompilerGenerated]
	private bool Yy;

	[CompilerGenerated]
	private IReadOnlyList<Wc>? Yr;

	[CompilerGenerated]
	private bool YT;

	[CompilerGenerated]
	private IReadOnlyList<string>? Yq;

	[CompilerGenerated]
	private string Yi;

	[CompilerGenerated]
	private int Yb;

	[CompilerGenerated]
	private bool Yj;

	[CompilerGenerated]
	private bool Yn;

	[CompilerGenerated]
	private bool YJ;

	[CompilerGenerated]
	private bool Ym;

	[CompilerGenerated]
	private string Yz;

	[CompilerGenerated]
	private string YG;

	[CompilerGenerated]
	private string YP;

	[CompilerGenerated]
	private IReadOnlyList<string> Lo;

	[CompilerGenerated]
	private string Lv;

	public const string LR = "last";

	public const string LQ = "main";

	[CompilerGenerated]
	private string LE;

	[CompilerGenerated]
	private bool LW;

	[CompilerGenerated]
	private bool Lk;

	[CompilerGenerated]
	private bool LB;

	[CompilerGenerated]
	private int LX;

	[CompilerGenerated]
	private int LZ;

	[CompilerGenerated]
	private bool LN;

	[CompilerGenerated]
	private IReadOnlyList<Qt> Ll;

	[CompilerGenerated]
	private string LC;

	[CompilerGenerated]
	private string LM;

	[CompilerGenerated]
	private double? LD;

	[CompilerGenerated]
	private double? LF;

	[CompilerGenerated]
	private bool Lx;

	[CompilerGenerated]
	private string Lp;

	[CompilerGenerated]
	private string Lg;

	[CompilerGenerated]
	private bool La;

	[CompilerGenerated]
	private bool Le;

	[CompilerGenerated]
	private bool Lt;

	[CompilerGenerated]
	private bool Lw;

	[CompilerGenerated]
	private IReadOnlyList<string>? Lf;

	[CompilerGenerated]
	private bool LA;

	[CompilerGenerated]
	private IReadOnlyList<string> Ld;

	[CompilerGenerated]
	private string LO;

	[CompilerGenerated]
	private string LH;

	[CompilerGenerated]
	private string LU;

	[CompilerGenerated]
	private string Lc;

	[CompilerGenerated]
	private string Lh;

	[CompilerGenerated]
	private string LI;

	[CompilerGenerated]
	private string Lu;

	[CompilerGenerated]
	private string LS;

	[CompilerGenerated]
	private string LK;

	[CompilerGenerated]
	private string LV;

	[CompilerGenerated]
	private string Ls;

	[CompilerGenerated]
	private int LY;

	[CompilerGenerated]
	private string LL;

	[CompilerGenerated]
	private IReadOnlyList<vF> Ly;

	[CompilerGenerated]
	private string Lr;

	[CompilerGenerated]
	private IReadOnlyList<WS> LT;

	[CompilerGenerated]
	private int Lq;

	[CompilerGenerated]
	private int Li;

	[CompilerGenerated]
	private IReadOnlyList<WO> Lb;

	[CompilerGenerated]
	private IReadOnlyList<WH> Lj;

	[CompilerGenerated]
	private bool Ln;

	[CompilerGenerated]
	private bool LJ;

	[CompilerGenerated]
	private bool Lm;

	[CompilerGenerated]
	private bool Lz;

	[CompilerGenerated]
	private bool LG;

	[CompilerGenerated]
	private bool LP;

	[CompilerGenerated]
	private bool yo;

	[CompilerGenerated]
	private bool yv;

	[CompilerGenerated]
	private bool yR;

	[CompilerGenerated]
	private bool yQ;

	[CompilerGenerated]
	private bool yE;

	[CompilerGenerated]
	private string yW;

	[CompilerGenerated]
	private bool yk;

	[CompilerGenerated]
	private bool yB;

	[CompilerGenerated]
	private bool yX;

	[CompilerGenerated]
	private int yZ;

	[CompilerGenerated]
	private bool yN;

	[CompilerGenerated]
	private string yl;

	[CompilerGenerated]
	private bool yC;

	[CompilerGenerated]
	private int yM;

	[CompilerGenerated]
	private bool yD;

	[CompilerGenerated]
	private bool yF;

	[CompilerGenerated]
	private bool yx;

	[CompilerGenerated]
	private string yp;

	[CompilerGenerated]
	private bool yg;

	[CompilerGenerated]
	private IReadOnlyList<WU> ya;

	[CompilerGenerated]
	private IReadOnlyList<QE> ye;

	[CompilerGenerated]
	private string yt;

	[CompilerGenerated]
	private IReadOnlyList<P> yw;

	[CompilerGenerated]
	private bool yf;

	[CompilerGenerated]
	private bool yA;

	[CompilerGenerated]
	private bool yd;

	[CompilerGenerated]
	private IReadOnlyList<string>? yO;

	[CompilerGenerated]
	private bool yH;

	[CompilerGenerated]
	private bool yU;

	[CompilerGenerated]
	private IReadOnlyList<string> yc;

	[CompilerGenerated]
	private string yh;

	[CompilerGenerated]
	private bool yI;

	[CompilerGenerated]
	private bool yu;

	[CompilerGenerated]
	private string yS;

	[CompilerGenerated]
	private bool yK;

	[CompilerGenerated]
	private bool yV;

	[CompilerGenerated]
	private bool ys;

	[CompilerGenerated]
	private bool yY;

	[CompilerGenerated]
	private IReadOnlyList<string> yL;

	[CompilerGenerated]
	private bool yy;

	[CompilerGenerated]
	private string yr;

	[CompilerGenerated]
	private string yT;

	[CompilerGenerated]
	private bool yq;

	[CompilerGenerated]
	private bool yi;

	[CompilerGenerated]
	private string yb;

	[CompilerGenerated]
	private int yj;

	[CompilerGenerated]
	private string yn;

	[CompilerGenerated]
	private int yJ;

	[CompilerGenerated]
	private string ym;

	[CompilerGenerated]
	private Wh yz;

	private const int yG = 3;

	private const int yP = 100;

	private const int ro = 6;

	private const int rv = 50;

	private static bool rR;

	private static readonly object rQ = new object();

	private static readonly UTF8Encoding rE = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static bool rW;

	private static bool rk;

	[CompilerGenerated]
	private Type Qdq
	{
		[CompilerGenerated]
		get
		{
			return typeof(WI);
		}
	}

	public IReadOnlyList<Wc>? Qdi
	{
		[CompilerGenerated]
		get
		{
			return Yr;
		}
		[CompilerGenerated]
		set
		{
			Yr = value;
		}
	}

	public IReadOnlyList<string>? Qdb
	{
		[CompilerGenerated]
		get
		{
			return Yq;
		}
		[CompilerGenerated]
		set
		{
			Yq = value;
		}
	}

	public IReadOnlyList<string>? Qdj
	{
		[CompilerGenerated]
		get
		{
			return Lf;
		}
		[CompilerGenerated]
		set
		{
			Lf = value;
		}
	}

	[JsonIgnore]
	public OverlayItem Qdn => Eg.o__dup263(Rk(), RB(), RX(), RZ(), RN(), RC(), Rl());

	[JsonIgnore]
	public string QdJ
	{
		get
		{
			return NW.v(Rt());
		}
		set
		{
			u(NW.o(value));
		}
	}

	public IReadOnlyList<string>? Qdm
	{
		[CompilerGenerated]
		get
		{
			return yO;
		}
		[CompilerGenerated]
		set
		{
			yO = value;
		}
	}

	[SpecialName]
	private static string v__dup100292()
	{
		return ZP.o();
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R__dup100298()
	{
		return sj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100304(bool P_0)
	{
		sj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return sn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100293(bool P_0)
	{
		sn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return sJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100299(bool P_0)
	{
		sJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return sm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		sm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return sz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(bool P_0)
	{
		sz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return sG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(bool P_0)
	{
		sG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool X()
	{
		return sP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(bool P_0)
	{
		sP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Z()
	{
		return Yo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(bool P_0)
	{
		Yo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool N()
	{
		return Yv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X(bool P_0)
	{
		Yv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool l()
	{
		return YR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Z(bool P_0)
	{
		YR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int C()
	{
		return YQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100305(int P_0)
	{
		YQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool M()
	{
		return YE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void N(bool P_0)
	{
		YE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool D()
	{
		return YW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void l(bool P_0)
	{
		YW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string F()
	{
		return Yk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100306(string P_0)
	{
		Yk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool x()
	{
		return YB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(bool P_0)
	{
		YB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string p()
	{
		return YX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100294(string P_0)
	{
		YX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string g()
	{
		return YZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100300(string P_0)
	{
		YZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int a()
	{
		return YN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100295(int P_0)
	{
		YN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IslandPosition e()
	{
		return Yl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100307(IslandPosition P_0)
	{
		Yl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IslandShape t()
	{
		return YC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100308(IslandShape P_0)
	{
		YC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int w()
	{
		return YM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100301(int P_0)
	{
		YM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int f()
	{
		return YD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(int P_0)
	{
		YD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int A()
	{
		return YF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(int P_0)
	{
		YF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string d()
	{
		return Yx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		Yx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string O()
	{
		return Yp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		Yp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string H()
	{
		return Ya;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(string P_0)
	{
		Ya = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string U()
	{
		return Ye;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(string P_0)
	{
		Ye = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string c()
	{
		return Yt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(string P_0)
	{
		Yt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool h()
	{
		return Yw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void M(bool P_0)
	{
		Yw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? I()
	{
		return Yf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100309(bool? P_0)
	{
		Yf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool u()
	{
		return Yd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void D(bool P_0)
	{
		Yd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool S()
	{
		return YO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void F(bool P_0)
	{
		YO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> K()
	{
		return YH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100310(IReadOnlyList<string> P_0)
	{
		YH = P_0;
	}

	[SpecialName]
	public float V()
	{
		return (float)Math.Clamp(A(), 80, 130) / 100f;
	}

	[SpecialName]
	[CompilerGenerated]
	public double s()
	{
		return YU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100311(double P_0)
	{
		YU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? Y()
	{
		return Yc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100296(bool? P_0)
	{
		Yc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool? L()
	{
		return Yh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100302(bool? P_0)
	{
		Yh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool y()
	{
		return YI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void x(bool P_0)
	{
		YI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int r()
	{
		return Yu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(int P_0)
	{
		Yu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int T()
	{
		return YS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(int P_0)
	{
		YS = P_0;
	}

	[SpecialName]
	public float q()
	{
		return Math.Clamp(T(), 0, 60);
	}

	[SpecialName]
	[CompilerGenerated]
	public int i()
	{
		return YK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(int P_0)
	{
		YK = P_0;
	}

	[SpecialName]
	public int b()
	{
		return Math.Clamp(i(), 0, 100);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool j()
	{
		return YV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void p(bool P_0)
	{
		YV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool n()
	{
		return Ys;
	}

	[SpecialName]
	[CompilerGenerated]
	public void g(bool P_0)
	{
		Ys = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool J()
	{
		return YY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(bool P_0)
	{
		YY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool m()
	{
		return YL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void e(bool P_0)
	{
		YL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool z()
	{
		return Yy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void t(bool P_0)
	{
		Yy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool P()
	{
		return YT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void w(bool P_0)
	{
		YT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vv()
	{
		return Yi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X(string P_0)
	{
		Yi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vR()
	{
		return Yb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X(int P_0)
	{
		Yb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vQ()
	{
		return Yj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void f(bool P_0)
	{
		Yj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vE()
	{
		return Yn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(bool P_0)
	{
		Yn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vW()
	{
		return YJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void d(bool P_0)
	{
		YJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vk()
	{
		return Ym;
	}

	[SpecialName]
	[CompilerGenerated]
	public void O(bool P_0)
	{
		Ym = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vB()
	{
		return Yz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Z(string P_0)
	{
		Yz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vX()
	{
		return YG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void N(string P_0)
	{
		YG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vZ()
	{
		return YP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void l(string P_0)
	{
		YP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> vN()
	{
		return Lo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100303(IReadOnlyList<string> P_0)
	{
		Lo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vl()
	{
		return Lv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(string P_0)
	{
		Lv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vC()
	{
		return LE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void M(string P_0)
	{
		LE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vM()
	{
		return LW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void H(bool P_0)
	{
		LW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vD()
	{
		return Lk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void U(bool P_0)
	{
		Lk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vF()
	{
		return LB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void c(bool P_0)
	{
		LB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vx()
	{
		return LX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Z(int P_0)
	{
		LX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vp()
	{
		return LZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void N(int P_0)
	{
		LZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vg()
	{
		return LN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void h(bool P_0)
	{
		LN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Qt> va()
	{
		return Ll;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100312(IReadOnlyList<Qt> P_0)
	{
		Ll = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string ve()
	{
		return LC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void D(string P_0)
	{
		LC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vt()
	{
		return LM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void F(string P_0)
	{
		LM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? vw()
	{
		return LD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100313(double? P_0)
	{
		LD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double? vf()
	{
		return LF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100297(double? P_0)
	{
		LF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vA()
	{
		return Lx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void I(bool P_0)
	{
		Lx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vd()
	{
		return Lp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void x(string P_0)
	{
		Lp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vO()
	{
		return Lg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void p(string P_0)
	{
		Lg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vH()
	{
		return La;
	}

	[SpecialName]
	[CompilerGenerated]
	public void u(bool P_0)
	{
		La = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vU()
	{
		return Le;
	}

	[SpecialName]
	[CompilerGenerated]
	public void S(bool P_0)
	{
		Le = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vc()
	{
		return Lt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void K(bool P_0)
	{
		Lt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vh()
	{
		return Lw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void V(bool P_0)
	{
		Lw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool vu()
	{
		return LA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void s(bool P_0)
	{
		LA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> vS()
	{
		return Ld;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(IReadOnlyList<string> P_0)
	{
		Ld = P_0;
	}

	public IReadOnlyList<WidgetTiles> vK()
	{
		return global::v.vt.o__dup549(Qdj, (WidgetTiles)((vH() ? 1 : 0) | (vU() ? 2 : 0) | (vc() ? 4 : 0) | (vh() ? 8 : 0)));
	}

	[SpecialName]
	[CompilerGenerated]
	public string vV()
	{
		return LO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void g(string P_0)
	{
		LO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vs()
	{
		return LH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void a(string P_0)
	{
		LH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vY()
	{
		return LU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void e(string P_0)
	{
		LU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vL()
	{
		return Lc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void t(string P_0)
	{
		Lc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vy()
	{
		return Lh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void w(string P_0)
	{
		Lh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vr()
	{
		return LI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void f(string P_0)
	{
		LI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vT()
	{
		return Lu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void A(string P_0)
	{
		Lu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vq()
	{
		return LS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void d(string P_0)
	{
		LS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vi()
	{
		return LK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void O(string P_0)
	{
		LK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vb()
	{
		return LV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void H(string P_0)
	{
		LV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vj()
	{
		return Ls;
	}

	[SpecialName]
	[CompilerGenerated]
	public void U(string P_0)
	{
		Ls = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vn()
	{
		return LY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void l(int P_0)
	{
		LY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vJ()
	{
		return LL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void c(string P_0)
	{
		LL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vF> vm()
	{
		return Ly;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100314(IReadOnlyList<vF> P_0)
	{
		Ly = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string vz()
	{
		return Lr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void h(string P_0)
	{
		Lr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WS> vG()
	{
		return LT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100315(IReadOnlyList<WS> P_0)
	{
		LT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int vP()
	{
		return Lq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void C(int P_0)
	{
		Lq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Ro()
	{
		return Li;
	}

	[SpecialName]
	[CompilerGenerated]
	public void M(int P_0)
	{
		Li = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WO> Rv()
	{
		return Lb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100316(IReadOnlyList<WO> P_0)
	{
		Lb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WH> RR()
	{
		return Lj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100317(IReadOnlyList<WH> P_0)
	{
		Lj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RQ()
	{
		return Ln;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Y(bool P_0)
	{
		Ln = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RE()
	{
		return LJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void L(bool P_0)
	{
		LJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RW()
	{
		return Lm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void y(bool P_0)
	{
		Lm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rk()
	{
		return Lz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void r(bool P_0)
	{
		Lz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RB()
	{
		return LG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void T(bool P_0)
	{
		LG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RX()
	{
		return LP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void q(bool P_0)
	{
		LP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RZ()
	{
		return yo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void i(bool P_0)
	{
		yo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RN()
	{
		return yv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void b(bool P_0)
	{
		yv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rl()
	{
		return yR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void j(bool P_0)
	{
		yR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RC()
	{
		return yQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void n(bool P_0)
	{
		yQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RM()
	{
		return yE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void J(bool P_0)
	{
		yE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string RD()
	{
		return yW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void I(string P_0)
	{
		yW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rx()
	{
		return yk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void m(bool P_0)
	{
		yk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rp()
	{
		return yB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void z(bool P_0)
	{
		yB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rg()
	{
		return yX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void G(bool P_0)
	{
		yX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Ra()
	{
		return yZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void D(int P_0)
	{
		yZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Re()
	{
		return yN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void P(bool P_0)
	{
		yN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Rt()
	{
		return yl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void u(string P_0)
	{
		yl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rf()
	{
		return yC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vo(bool P_0)
	{
		yC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int RA()
	{
		return yM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void F(int P_0)
	{
		yM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rd()
	{
		return yD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vv(bool P_0)
	{
		yD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RO()
	{
		return yF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vR(bool P_0)
	{
		yF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RH()
	{
		return yx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vQ(bool P_0)
	{
		yx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string RU()
	{
		return yp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void K(string P_0)
	{
		yp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rc()
	{
		return yg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vE(bool P_0)
	{
		yg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WU> Rh()
	{
		return ya;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100318(IReadOnlyList<WU> P_0)
	{
		ya = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<QE> RI()
	{
		return ye;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100319(IReadOnlyList<QE> P_0)
	{
		ye = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Ru()
	{
		return yt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void V(string P_0)
	{
		yt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<P> RS()
	{
		return yw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100320(IReadOnlyList<P> P_0)
	{
		yw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RK()
	{
		return yf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vW(bool P_0)
	{
		yf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RV()
	{
		return yA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vk(bool P_0)
	{
		yA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rs()
	{
		return yd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vB(bool P_0)
	{
		yd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RL()
	{
		return yH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vX(bool P_0)
	{
		yH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Ry()
	{
		return yU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vZ(bool P_0)
	{
		yU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> Rr()
	{
		return yc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void k(IReadOnlyList<string> P_0)
	{
		yc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string RT()
	{
		return yh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void s(string P_0)
	{
		yh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rq()
	{
		return yI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vN(bool P_0)
	{
		yI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Ri()
	{
		return yu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vl(bool P_0)
	{
		yu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Rb()
	{
		return yS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Y(string P_0)
	{
		yS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rj()
	{
		return yK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vC(bool P_0)
	{
		yK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rn()
	{
		return yV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vM(bool P_0)
	{
		yV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RJ()
	{
		return ys;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vD(bool P_0)
	{
		ys = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Rm()
	{
		return yY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vF(bool P_0)
	{
		yY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<string> Rz()
	{
		return yL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void B(IReadOnlyList<string> P_0)
	{
		yL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RG()
	{
		return yy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vx(bool P_0)
	{
		yy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string RP()
	{
		return yr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void L(string P_0)
	{
		yr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Qo()
	{
		return yT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void y(string P_0)
	{
		yT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Qv()
	{
		return yq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vp(bool P_0)
	{
		yq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool QR()
	{
		return yi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vg(bool P_0)
	{
		yi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string QQ()
	{
		return yb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void r(string P_0)
	{
		yb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int QE()
	{
		return yj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void x(int P_0)
	{
		yj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string QW()
	{
		return yn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void T(string P_0)
	{
		yn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Qk()
	{
		return yJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void p(int P_0)
	{
		yJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string QB()
	{
		return ym;
	}

	[SpecialName]
	[CompilerGenerated]
	public void q(string P_0)
	{
		ym = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Wh QX()
	{
		return yz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100321(Wh P_0)
	{
		yz = P_0;
	}

	[SpecialName]
	private static string QZ()
	{
		return v__dup100292() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lv();
	}

	public static WI QN()
	{
		ZP.Q();
		if (!File.Exists(v__dup100292()))
		{
			return Ql() ?? new WI();
		}
		WI wI = QC();
		if ((object)wI != null)
		{
			return wI;
		}
		string text = i(v__dup100292());
		if (text == null)
		{
			lock (rQ)
			{
				rR = true;
			}
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lR());
			return QM() ?? new WI();
		}
		WI wI2 = o__dup100322(text, out string text2);
		if ((object)wI2 != null)
		{
			return wI2;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lQ() + text2);
		QD();
		return QM() ?? new WI();
	}

	private static WI? Ql()
	{
		foreach (string item in Ea.o(v__dup100292(), File.Exists))
		{
			string text = i(item);
			if (text == null)
			{
				continue;
			}
			WI wI = o__dup100322(text, out string _);
			if ((object)wI == null)
			{
				continue;
			}
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lE() + Path.GetFileName(item) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			lock (rQ)
			{
				try
				{
					File.Copy(item, v__dup100292(), overwrite: false);
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lk() + ex.Message);
				}
			}
			return wI;
		}
		return null;
	}

	private static WI? QC()
	{
		string text = v__dup100292() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB();
		try
		{
			if (!File.Exists(text) || !Ea.o(File.GetLastWriteTimeUtc(v__dup100292()), File.GetLastWriteTimeUtc(text)))
			{
				return null;
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return null;
		}
		string text2 = i(text);
		if (text2 != null)
		{
			WI wI = o__dup100322(text2, out string _);
			if ((object)wI != null)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lX());
				lock (rQ)
				{
					try
					{
						j(text2);
					}
					catch (Exception ex2) when ((ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lZ() + ex2.Message);
					}
				}
				return wI;
			}
		}
		return null;
	}

	private static string? i(string P_0)
	{
		int num = 1;
		while (true)
		{
			try
			{
				return File.ReadAllText(P_0);
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
			{
				if (num >= 3)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lN() + ex.Message);
					return null;
				}
				Thread.Sleep(100);
			}
			num++;
		}
	}

	private static WI? o__dup100322(string P_0, out string P_1)
	{
		P_1 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		try
		{
			WI wI = JsonSerializer.Deserialize(P_0, Wu.j().QOD);
			if ((object)wI != null)
			{
				WI wI2 = wI.QF().Qx();
				WI wI3 = wI2.Qa();
				wI3.o__dup100310(EP.o__dup593(wI2.K()));
				return wI3;
			}
			P_1 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ll();
		}
		catch (Exception ex) when ((ex is JsonException || ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException) ? true : false)
		{
			P_1 = ex.Message;
		}
		return null;
	}

	private static WI? QM()
	{
		if (File.Exists(QZ()))
		{
			string text = i(QZ());
			if (text != null)
			{
				WI wI = o__dup100322(text, out string text2);
				if ((object)wI != null)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lM());
					return wI;
				}
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lD() + text2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lF());
				return null;
			}
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lC());
		return null;
	}

	private static void QD()
	{
		lock (rQ)
		{
			string text = Ea.o(v__dup100292(), DateTime.Now);
			try
			{
				File.Move(v__dup100292(), text, overwrite: true);
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lx() + Path.GetFileName(text) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
			{
				rR = true;
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lp() + ex.Message);
			}
		}
	}

	internal WI QF()
	{
		WI wI = new WI();
		Wh wh = QX() ?? new Wh();
		WI wI2 = Qa();
		wI2.o__dup100306(o__dup100326(F(), wI.F()));
		wI2.v__dup100294(o__dup100326(p(), wI.p()));
		wI2.R__dup100300(o__dup100326(g(), wI.g()));
		wI2.v__dup100295(QO.o(a()));
		wI2.o__dup100305(Qy.o(C()));
		wI2.Q(o__dup100326(d(), wI.d()));
		wI2.E(o__dup100326(O(), wI.O()));
		wI2.W(o__dup100326(H(), wI.H()));
		wI2.k(o__dup100326(U(), wI.U()));
		wI2.l(global::R.RJ.o__dup134(vZ()));
		wI2.R__dup100303(o__dup100327(vN(), wI.vN(), (string P_0) => P_0.Trim().Length > 0));
		wI2.B(o__dup100327(Rz(), wI.Rz(), (string P_0) => P_0.Trim().Length > 0));
		wI2.B(o__dup100326(c(), wI.c()));
		wI2.o__dup100310(o__dup100327(K(), wI.K()));
		wI2.C(o__dup100326(vl(), wI.vl()));
		wI2.M(o__dup100326(vC(), wI.vC()));
		wI2.o__dup100312(o__dup100327(va(), wI.va(), (Qt P_0) => P_0.R() != null).Select((Qt P_0) =>
		{
			if (P_0.v() == null)
			{
				Qt qt = P_0.Q();
				qt.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				return qt;
			}
			return P_0;
		}).ToArray());
		wI2.D(o__dup100326(ve(), wI.ve()));
		wI2.F(o__dup100326(vt(), wI.vt()));
		wI2.x(o__dup100326(vd(), wI.vd()));
		wI2.p(o__dup100326(vO(), wI.vO()));
		wI2.E(o__dup100327(vS(), Array.Empty<string>(), (string P_0) => !string.IsNullOrWhiteSpace(P_0)));
		wI2.Qdj = ((Qdj == null) ? null : o__dup100327(Qdj, Array.Empty<string>()));
		wI2.g(o__dup100326(vV(), wI.vV()));
		wI2.o__dup100314(o__dup100327(vm(), wI.vm(), (vF P_0) => P_0.v() != null).Select((vF P_0) =>
		{
			if (P_0.R() == null)
			{
				vF vF2 = P_0.E();
				vF2.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				return vF2;
			}
			return P_0;
		}).ToArray());
		wI2.h(o__dup100326(vz(), wI.vz()));
		wI2.o__dup100315(o__dup100327(vG(), wI.vG(), (WS P_0) => P_0.v() != null));
		wI2.o__dup100316(o__dup100327(Rv(), wI.Rv(), (WO P_0) => !string.IsNullOrWhiteSpace(P_0.v())));
		wI2.o__dup100317(o__dup100327(RR(), wI.RR(), (WH P_0) => P_0.v() != null).Select((WH P_0) =>
		{
			if (P_0.R() == null)
			{
				WH wH = P_0.Q();
				wH.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				return wH;
			}
			return P_0;
		}).ToArray());
		int num = Ra();
		wI2.D((num >= 1 && num <= 65535) ? Ra() : wI.Ra());
		wI2.u(o__dup100326(Rt(), wI.Rt()));
		wI2.F(Ea.o(RA(), wI.RA()));
		wI2.K(o__dup100326(RU(), wI.RU()));
		wI2.o__dup100318(o__dup100327(Rh(), wI.Rh(), (WU P_0) => P_0.R() != null).Select((WU P_0) =>
		{
			if (P_0.v() == null || P_0.Q() == null)
			{
				WU wU = P_0.E();
				wU.o(P_0.v() ?? P_0.R());
				wU.R(P_0.Q() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				return wU;
			}
			return P_0;
		}).ToArray());
		wI2.o__dup100319(o__dup100327(RI(), wI.RI(), (QE P_0) => P_0.v() != null && P_0.Q() != null).Select((QE P_0) =>
		{
			if (P_0.R() == null)
			{
				QE qE = P_0.k();
				qE.v(P_0.v());
				return qE;
			}
			return P_0;
		}).ToArray());
		wI2.V(o__dup100326(Ru(), wI.Ru()));
		wI2.o__dup100320(o__dup100327(RS(), wI.RS(), (P P_0) => P_0.v() != null).Select((P P_0) =>
		{
			if (P_0.R() == null)
			{
				P p2 = P_0.W();
				p2.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				return p2;
			}
			return P_0;
		}).ToArray());
		IReadOnlyList<string> readOnlyList2;
		if (Rr() != null)
		{
			IReadOnlyList<string> readOnlyList = (from P_0 in Rr()
				select P_0 ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).ToArray();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = wI.Rr();
		}
		wI2.k(readOnlyList2);
		wI2.s(o__dup100326(RT(), wI.RT()));
		wI2.Y(o__dup100326(Rb(), wI.Rb()));
		wI2.L(o__dup100326(RP(), wI.RP()));
		wI2.y(o__dup100326(Qo(), wI.Qo()));
		wI2.r(o__dup100326(QQ(), wI.QQ()));
		wI2.T(o__dup100326(QW(), wI.QW()));
		wI2.q(o__dup100326(QB(), wI.QB()));
		Wh wh2;
		if (wh.W() != null)
		{
			wh2 = wh;
		}
		else
		{
			wh2 = wh.X();
			wh2.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		wI2.o__dup100321(wh2);
		return wI2;
	}

	private WI Qx()
	{
		HashSet<string> RBf = (from P_0 in RR()
			select P_0.v()).ToHashSet(StringComparer.OrdinalIgnoreCase);
		WH[] array = (from P_0 in new WI().RR()
			where !RBf.Contains(P_0.v())
			select P_0).ToArray();
		if (array.Length == 0)
		{
			return this;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lg() + string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), array.Select((WH P_0) => P_0.v())));
		WI wI = Qa();
		WI wI2 = wI;
		IReadOnlyList<WH> readOnlyList = RR();
		WH[] array2 = array;
		int num = 0;
		WH[] array3 = new WH[readOnlyList.Count + array2.Length];
		foreach (WH item in readOnlyList)
		{
			array3[num] = item;
			num++;
		}
		ReadOnlySpan<WH> readOnlySpan = new ReadOnlySpan<WH>(array2);
		readOnlySpan.CopyTo(new Span<WH>(array3).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		wI2.o__dup100317(new _003C_003Ez__ReadOnlyArray<WH>(array3));
		return wI;
	}

	public void Qp()
	{
		string text = JsonSerializer.Serialize(this, Wu.j().QOD);
		lock (rQ)
		{
			b(text);
		}
	}

	public static void o__dup100323(Func<WI> P_0)
	{
		lock (rQ)
		{
			b(JsonSerializer.Serialize(P_0(), Wu.j().QOD));
		}
	}

	private static void b(string P_0)
	{
		if (rR && !Qg())
		{
			return;
		}
		string text = v__dup100292() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB();
		int num = 1;
		while (true)
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(v__dup100292()));
				if (rW)
				{
					j(P_0);
					break;
				}
				using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					fileStream.Write(rE.GetBytes(P_0));
					fileStream.Flush(flushToDisk: true);
				}
				n(text);
				break;
			}
			catch (IOException ex) when (!rW && o__dup100324(ex))
			{
				rW = true;
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.la() + ex.Message + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.le());
				num = 0;
			}
			catch (IOException ex2) when (num < 6)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lt() + ex2.Message);
				Thread.Sleep(50 << num - 1);
			}
			catch (Exception ex3) when ((ex3 is IOException || ex3 is UnauthorizedAccessException || ex3 is NotSupportedException) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lw() + ex3.Message);
				break;
			}
			num++;
		}
	}

	private static bool o__dup100324(IOException P_0)
	{
		int num = P_0.HResult & 0xFFFF;
		if ((uint)(num - 1175) <= 2u)
		{
			return true;
		}
		return false;
	}

	private static void j(string P_0)
	{
		try
		{
			if (File.Exists(v__dup100292()))
			{
				File.Copy(v__dup100292(), QZ(), overwrite: true);
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			if (!rk)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lf() + ex.Message + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lA());
			}
			rk = true;
		}
		using (FileStream fileStream = new FileStream(v__dup100292(), FileMode.Create, FileAccess.Write, FileShare.Read))
		{
			fileStream.Write(rE.GetBytes(P_0));
			fileStream.Flush(flushToDisk: true);
		}
		try
		{
			File.Delete(v__dup100292() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB());
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false)
		{
		}
	}

	private static void n(string P_0)
	{
		if (!File.Exists(v__dup100292()))
		{
			File.Move(P_0, v__dup100292());
			return;
		}
		try
		{
			File.Replace(P_0, v__dup100292(), QZ(), ignoreMetadataErrors: true);
		}
		catch (PlatformNotSupportedException)
		{
			File.Copy(v__dup100292(), QZ(), overwrite: true);
			File.Move(P_0, v__dup100292(), overwrite: true);
		}
	}

	private static bool Qg()
	{
		if (!File.Exists(v__dup100292()))
		{
			rR = false;
			return true;
		}
		string text = Ea.o(v__dup100292(), DateTime.Now);
		try
		{
			File.Copy(v__dup100292(), text, overwrite: true);
			rR = false;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ld() + Path.GetFileName(text) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lO());
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lH() + ex.Message + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lU());
			return false;
		}
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lc());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
		if (o__dup100325(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup100325(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lh());
		P_0.Append(R__dup100298().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lI());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lu());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lS());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lK());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lV());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ls());
		P_0.Append(X().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lY());
		P_0.Append(Z().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lL());
		P_0.Append(N().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ly());
		P_0.Append(l().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lr());
		P_0.Append(C().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lT());
		P_0.Append(M().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lq());
		P_0.Append(D().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.li());
		P_0.Append((object?)F());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lb());
		P_0.Append(x().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lj());
		P_0.Append((object?)p());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ln());
		P_0.Append((object?)g());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lJ());
		P_0.Append(a().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lm());
		P_0.Append(e().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lz());
		P_0.Append(t().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lG());
		P_0.Append(w().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lP());
		P_0.Append(f().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Co());
		P_0.Append(A().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cv());
		P_0.Append((object?)d());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CR());
		P_0.Append((object?)O());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CQ());
		P_0.Append((object?)H());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CE());
		P_0.Append((object?)U());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CW());
		P_0.Append((object?)c());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ck());
		P_0.Append(h().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CB());
		P_0.Append(I().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CX());
		P_0.Append(u().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CZ());
		P_0.Append(S().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CN());
		P_0.Append(K());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cl());
		P_0.Append(V().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CC());
		P_0.Append(s().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CM());
		P_0.Append(Y().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CD());
		P_0.Append(L().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CF());
		P_0.Append(y().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cx());
		P_0.Append(r().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cp());
		P_0.Append(T().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cg());
		P_0.Append(q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ca());
		P_0.Append(i().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ce());
		P_0.Append(b().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ct());
		P_0.Append(j().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cw());
		P_0.Append(n().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cf());
		P_0.Append(J().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CA());
		P_0.Append(m().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cd());
		P_0.Append(z().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CO());
		P_0.Append(Qdi);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CH());
		P_0.Append(P().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CU());
		P_0.Append(Qdb);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cc());
		P_0.Append((object?)vv());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ch());
		P_0.Append(vR().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CI());
		P_0.Append(vQ().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cu());
		P_0.Append(vE().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CS());
		P_0.Append(vW().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CK());
		P_0.Append(vk().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CV());
		P_0.Append((object?)vB());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cs());
		P_0.Append((object?)vX());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CY());
		P_0.Append((object?)vZ());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CL());
		P_0.Append(vN());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cy());
		P_0.Append((object?)vl());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cr());
		P_0.Append((object?)vC());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CT());
		P_0.Append(vM().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cq());
		P_0.Append(vD().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ci());
		P_0.Append(vF().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cb());
		P_0.Append(vx().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cj());
		P_0.Append(vp().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cn());
		P_0.Append(vg().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CJ());
		P_0.Append(va());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cm());
		P_0.Append((object?)ve());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Cz());
		P_0.Append((object?)vt());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CG());
		P_0.Append(vw().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CP());
		P_0.Append(vf().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mo());
		P_0.Append(vA().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mv());
		P_0.Append((object?)vd());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MR());
		P_0.Append((object?)vO());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MQ());
		P_0.Append(vH().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ME());
		P_0.Append(vU().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MW());
		P_0.Append(vc().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mk());
		P_0.Append(vh().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MB());
		P_0.Append(Qdj);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MX());
		P_0.Append(vu().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MZ());
		P_0.Append(vS());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MN());
		P_0.Append((object?)vV());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ml());
		P_0.Append((object?)vs());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MC());
		P_0.Append((object?)vY());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MM());
		P_0.Append((object?)vL());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MD());
		P_0.Append((object?)vy());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MF());
		P_0.Append((object?)vr());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mx());
		P_0.Append((object?)vT());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mp());
		P_0.Append((object?)vq());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mg());
		P_0.Append((object?)vi());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ma());
		P_0.Append((object?)vb());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Me());
		P_0.Append((object?)vj());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mt());
		P_0.Append(vn().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mw());
		P_0.Append((object?)vJ());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mf());
		P_0.Append(vm());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MA());
		P_0.Append((object?)vz());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Md());
		P_0.Append(vG());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MO());
		P_0.Append(vP().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MH());
		P_0.Append(Ro().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MU());
		P_0.Append(Rv());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mc());
		P_0.Append(RR());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mh());
		P_0.Append(RQ().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MI());
		P_0.Append(RE().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mu());
		P_0.Append(RW().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MS());
		P_0.Append(Rk().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MK());
		P_0.Append(RB().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MV());
		P_0.Append(RX().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ms());
		P_0.Append(RZ().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MY());
		P_0.Append(RN().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ML());
		P_0.Append(Rl().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.My());
		P_0.Append(RC().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mr());
		P_0.Append(RM().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MT());
		P_0.Append((object?)RD());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mq());
		P_0.Append(Qdn.ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mi());
		P_0.Append(Rx().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mb());
		P_0.Append(Rp().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mj());
		P_0.Append(Rg().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mn());
		P_0.Append(Ra().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MJ());
		P_0.Append(Re().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mm());
		P_0.Append((object?)Rt());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mz());
		P_0.Append((object?)QdJ);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MG());
		P_0.Append(Rf().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.MP());
		P_0.Append(RA().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Do());
		P_0.Append(Rd().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dv());
		P_0.Append(RO().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DR());
		P_0.Append(RH().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DQ());
		P_0.Append((object?)RU());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DE());
		P_0.Append(Rc().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DW());
		P_0.Append(Rh());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dk());
		P_0.Append(RI());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DB());
		P_0.Append((object?)Ru());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DX());
		P_0.Append(RS());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DZ());
		P_0.Append(RK().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DN());
		P_0.Append(RV().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dl());
		P_0.Append(Rs().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DC());
		P_0.Append(Qdm);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DM());
		P_0.Append(RL().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DD());
		P_0.Append(Ry().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DF());
		P_0.Append(Rr());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dx());
		P_0.Append((object?)RT());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dp());
		P_0.Append(Rq().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dg());
		P_0.Append(Ri().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Da());
		P_0.Append((object?)Rb());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.De());
		P_0.Append(Rj().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dt());
		P_0.Append(Rn().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dw());
		P_0.Append(RJ().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Df());
		P_0.Append(Rm().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DA());
		P_0.Append(Rz());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dd());
		P_0.Append(RG().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DO());
		P_0.Append((object?)RP());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DH());
		P_0.Append((object?)Qo());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DU());
		P_0.Append(Qv().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dc());
		P_0.Append(QR().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dh());
		P_0.Append((object?)QQ());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DI());
		P_0.Append(QE().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Du());
		P_0.Append((object?)QW());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DS());
		P_0.Append(Qk().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DK());
		P_0.Append((object?)QB());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DV());
		P_0.Append(QX());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WI? P_0, WI? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WI? P_0, WI? P_1)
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
		return ((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((((EqualityComparer<Type>.Default.GetHashCode(Qdq) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sn)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sJ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sm)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sz)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sG)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(sP)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yo)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yv)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YR)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YE)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YW)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Yk)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YB)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(YX)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(YZ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YN)) * -1521134295 + EqualityComparer<IslandPosition>.Default.GetHashCode(Yl)) * -1521134295 + EqualityComparer<IslandShape>.Default.GetHashCode(YC)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YM)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YD)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Yx)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Yp)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Ya)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Ye)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Yt)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yw)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Yf)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yd)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YO)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(YH)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(YU)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Yc)) * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(Yh)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YI)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Yu)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YS)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(YK)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YV)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ys)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YY)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YL)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yy)) * -1521134295 + EqualityComparer<IReadOnlyList<Wc>>.Default.GetHashCode(Yr)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YT)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Yq)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Yi)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Yb)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Yn)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(YJ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ym)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Yz)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(YG)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(YP)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Lo)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lv)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LE)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LW)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lk)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LB)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LX)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LN)) * -1521134295 + EqualityComparer<IReadOnlyList<Qt>>.Default.GetHashCode(Ll)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LC)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LM)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(LD)) * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(LF)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lx)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lp)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lg)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(La)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Le)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lt)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lw)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Lf)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LA)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(Ld)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LO)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LH)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LU)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lh)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lu)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LS)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LV)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Ls)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LY)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(LL)) * -1521134295 + EqualityComparer<IReadOnlyList<global::v.vF>>.Default.GetHashCode(Ly)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Lr)) * -1521134295 + EqualityComparer<IReadOnlyList<WS>>.Default.GetHashCode(LT)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Lq)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Li)) * -1521134295 + EqualityComparer<IReadOnlyList<WO>>.Default.GetHashCode(Lb)) * -1521134295 + EqualityComparer<IReadOnlyList<WH>>.Default.GetHashCode(Lj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Ln)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LJ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lm)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Lz)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LG)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(LP)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yo)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yv)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yR)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yQ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yE)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yW)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yk)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yB)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yX)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(yZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yN)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yC)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(yM)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yD)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yF)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yx)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yp)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yg)) * -1521134295 + EqualityComparer<IReadOnlyList<WU>>.Default.GetHashCode(ya)) * -1521134295 + EqualityComparer<IReadOnlyList<global::Q.QE>>.Default.GetHashCode(ye)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yt)) * -1521134295 + EqualityComparer<IReadOnlyList<global::o.P>>.Default.GetHashCode(yw)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yf)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yA)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yd)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(yO)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yH)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yU)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(yc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yh)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yI)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yu)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yS)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yK)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yV)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ys)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yY)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(yL)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yy)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yr)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yq)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(yi)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yb)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(yj)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(yn)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(yJ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(ym)) * -1521134295 + EqualityComparer<Wh>.Default.GetHashCode(yz);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WI);
	}

	[CompilerGenerated]
	public bool Equals(WI? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdq == P_0.Qdq && EqualityComparer<bool>.Default.Equals(sj, P_0.sj) && EqualityComparer<bool>.Default.Equals(sn, P_0.sn) && EqualityComparer<bool>.Default.Equals(sJ, P_0.sJ) && EqualityComparer<bool>.Default.Equals(sm, P_0.sm) && EqualityComparer<bool>.Default.Equals(sz, P_0.sz) && EqualityComparer<bool>.Default.Equals(sG, P_0.sG) && EqualityComparer<bool>.Default.Equals(sP, P_0.sP) && EqualityComparer<bool>.Default.Equals(Yo, P_0.Yo) && EqualityComparer<bool>.Default.Equals(Yv, P_0.Yv) && EqualityComparer<bool>.Default.Equals(YR, P_0.YR) && EqualityComparer<int>.Default.Equals(YQ, P_0.YQ) && EqualityComparer<bool>.Default.Equals(YE, P_0.YE) && EqualityComparer<bool>.Default.Equals(YW, P_0.YW) && EqualityComparer<string>.Default.Equals(Yk, P_0.Yk) && EqualityComparer<bool>.Default.Equals(YB, P_0.YB) && EqualityComparer<string>.Default.Equals(YX, P_0.YX) && EqualityComparer<string>.Default.Equals(YZ, P_0.YZ) && EqualityComparer<int>.Default.Equals(YN, P_0.YN) && EqualityComparer<IslandPosition>.Default.Equals(Yl, P_0.Yl) && EqualityComparer<IslandShape>.Default.Equals(YC, P_0.YC) && EqualityComparer<int>.Default.Equals(YM, P_0.YM) && EqualityComparer<int>.Default.Equals(YD, P_0.YD) && EqualityComparer<int>.Default.Equals(YF, P_0.YF) && EqualityComparer<string>.Default.Equals(Yx, P_0.Yx) && EqualityComparer<string>.Default.Equals(Yp, P_0.Yp) && EqualityComparer<string>.Default.Equals(Ya, P_0.Ya) && EqualityComparer<string>.Default.Equals(Ye, P_0.Ye) && EqualityComparer<string>.Default.Equals(Yt, P_0.Yt) && EqualityComparer<bool>.Default.Equals(Yw, P_0.Yw) && EqualityComparer<bool?>.Default.Equals(Yf, P_0.Yf) && EqualityComparer<bool>.Default.Equals(Yd, P_0.Yd) && EqualityComparer<bool>.Default.Equals(YO, P_0.YO) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(YH, P_0.YH) && EqualityComparer<double>.Default.Equals(YU, P_0.YU) && EqualityComparer<bool?>.Default.Equals(Yc, P_0.Yc) && EqualityComparer<bool?>.Default.Equals(Yh, P_0.Yh) && EqualityComparer<bool>.Default.Equals(YI, P_0.YI) && EqualityComparer<int>.Default.Equals(Yu, P_0.Yu) && EqualityComparer<int>.Default.Equals(YS, P_0.YS) && EqualityComparer<int>.Default.Equals(YK, P_0.YK) && EqualityComparer<bool>.Default.Equals(YV, P_0.YV) && EqualityComparer<bool>.Default.Equals(Ys, P_0.Ys) && EqualityComparer<bool>.Default.Equals(YY, P_0.YY) && EqualityComparer<bool>.Default.Equals(YL, P_0.YL) && EqualityComparer<bool>.Default.Equals(Yy, P_0.Yy) && EqualityComparer<IReadOnlyList<Wc>>.Default.Equals(Yr, P_0.Yr) && EqualityComparer<bool>.Default.Equals(YT, P_0.YT) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Yq, P_0.Yq) && EqualityComparer<string>.Default.Equals(Yi, P_0.Yi) && EqualityComparer<int>.Default.Equals(Yb, P_0.Yb) && EqualityComparer<bool>.Default.Equals(Yj, P_0.Yj) && EqualityComparer<bool>.Default.Equals(Yn, P_0.Yn) && EqualityComparer<bool>.Default.Equals(YJ, P_0.YJ) && EqualityComparer<bool>.Default.Equals(Ym, P_0.Ym) && EqualityComparer<string>.Default.Equals(Yz, P_0.Yz) && EqualityComparer<string>.Default.Equals(YG, P_0.YG) && EqualityComparer<string>.Default.Equals(YP, P_0.YP) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Lo, P_0.Lo) && EqualityComparer<string>.Default.Equals(Lv, P_0.Lv) && EqualityComparer<string>.Default.Equals(LE, P_0.LE) && EqualityComparer<bool>.Default.Equals(LW, P_0.LW) && EqualityComparer<bool>.Default.Equals(Lk, P_0.Lk) && EqualityComparer<bool>.Default.Equals(LB, P_0.LB) && EqualityComparer<int>.Default.Equals(LX, P_0.LX) && EqualityComparer<int>.Default.Equals(LZ, P_0.LZ) && EqualityComparer<bool>.Default.Equals(LN, P_0.LN) && EqualityComparer<IReadOnlyList<Qt>>.Default.Equals(Ll, P_0.Ll) && EqualityComparer<string>.Default.Equals(LC, P_0.LC) && EqualityComparer<string>.Default.Equals(LM, P_0.LM) && EqualityComparer<double?>.Default.Equals(LD, P_0.LD) && EqualityComparer<double?>.Default.Equals(LF, P_0.LF) && EqualityComparer<bool>.Default.Equals(Lx, P_0.Lx) && EqualityComparer<string>.Default.Equals(Lp, P_0.Lp) && EqualityComparer<string>.Default.Equals(Lg, P_0.Lg) && EqualityComparer<bool>.Default.Equals(La, P_0.La) && EqualityComparer<bool>.Default.Equals(Le, P_0.Le) && EqualityComparer<bool>.Default.Equals(Lt, P_0.Lt) && EqualityComparer<bool>.Default.Equals(Lw, P_0.Lw) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Lf, P_0.Lf) && EqualityComparer<bool>.Default.Equals(LA, P_0.LA) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(Ld, P_0.Ld) && EqualityComparer<string>.Default.Equals(LO, P_0.LO) && EqualityComparer<string>.Default.Equals(LH, P_0.LH) && EqualityComparer<string>.Default.Equals(LU, P_0.LU) && EqualityComparer<string>.Default.Equals(Lc, P_0.Lc) && EqualityComparer<string>.Default.Equals(Lh, P_0.Lh) && EqualityComparer<string>.Default.Equals(LI, P_0.LI) && EqualityComparer<string>.Default.Equals(Lu, P_0.Lu) && EqualityComparer<string>.Default.Equals(LS, P_0.LS) && EqualityComparer<string>.Default.Equals(LK, P_0.LK) && EqualityComparer<string>.Default.Equals(LV, P_0.LV) && EqualityComparer<string>.Default.Equals(Ls, P_0.Ls) && EqualityComparer<int>.Default.Equals(LY, P_0.LY) && EqualityComparer<string>.Default.Equals(LL, P_0.LL) && EqualityComparer<IReadOnlyList<global::v.vF>>.Default.Equals(Ly, P_0.Ly) && EqualityComparer<string>.Default.Equals(Lr, P_0.Lr) && EqualityComparer<IReadOnlyList<WS>>.Default.Equals(LT, P_0.LT) && EqualityComparer<int>.Default.Equals(Lq, P_0.Lq) && EqualityComparer<int>.Default.Equals(Li, P_0.Li) && EqualityComparer<IReadOnlyList<WO>>.Default.Equals(Lb, P_0.Lb) && EqualityComparer<IReadOnlyList<WH>>.Default.Equals(Lj, P_0.Lj) && EqualityComparer<bool>.Default.Equals(Ln, P_0.Ln) && EqualityComparer<bool>.Default.Equals(LJ, P_0.LJ) && EqualityComparer<bool>.Default.Equals(Lm, P_0.Lm) && EqualityComparer<bool>.Default.Equals(Lz, P_0.Lz) && EqualityComparer<bool>.Default.Equals(LG, P_0.LG) && EqualityComparer<bool>.Default.Equals(LP, P_0.LP) && EqualityComparer<bool>.Default.Equals(yo, P_0.yo) && EqualityComparer<bool>.Default.Equals(yv, P_0.yv) && EqualityComparer<bool>.Default.Equals(yR, P_0.yR) && EqualityComparer<bool>.Default.Equals(yQ, P_0.yQ) && EqualityComparer<bool>.Default.Equals(yE, P_0.yE) && EqualityComparer<string>.Default.Equals(yW, P_0.yW) && EqualityComparer<bool>.Default.Equals(yk, P_0.yk) && EqualityComparer<bool>.Default.Equals(yB, P_0.yB) && EqualityComparer<bool>.Default.Equals(yX, P_0.yX) && EqualityComparer<int>.Default.Equals(yZ, P_0.yZ) && EqualityComparer<bool>.Default.Equals(yN, P_0.yN) && EqualityComparer<string>.Default.Equals(yl, P_0.yl) && EqualityComparer<bool>.Default.Equals(yC, P_0.yC) && EqualityComparer<int>.Default.Equals(yM, P_0.yM) && EqualityComparer<bool>.Default.Equals(yD, P_0.yD) && EqualityComparer<bool>.Default.Equals(yF, P_0.yF) && EqualityComparer<bool>.Default.Equals(yx, P_0.yx) && EqualityComparer<string>.Default.Equals(yp, P_0.yp) && EqualityComparer<bool>.Default.Equals(yg, P_0.yg) && EqualityComparer<IReadOnlyList<WU>>.Default.Equals(ya, P_0.ya) && EqualityComparer<IReadOnlyList<global::Q.QE>>.Default.Equals(ye, P_0.ye) && EqualityComparer<string>.Default.Equals(yt, P_0.yt) && EqualityComparer<IReadOnlyList<global::o.P>>.Default.Equals(yw, P_0.yw) && EqualityComparer<bool>.Default.Equals(yf, P_0.yf) && EqualityComparer<bool>.Default.Equals(yA, P_0.yA) && EqualityComparer<bool>.Default.Equals(yd, P_0.yd) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(yO, P_0.yO) && EqualityComparer<bool>.Default.Equals(yH, P_0.yH) && EqualityComparer<bool>.Default.Equals(yU, P_0.yU) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(yc, P_0.yc) && EqualityComparer<string>.Default.Equals(yh, P_0.yh) && EqualityComparer<bool>.Default.Equals(yI, P_0.yI) && EqualityComparer<bool>.Default.Equals(yu, P_0.yu) && EqualityComparer<string>.Default.Equals(yS, P_0.yS) && EqualityComparer<bool>.Default.Equals(yK, P_0.yK) && EqualityComparer<bool>.Default.Equals(yV, P_0.yV) && EqualityComparer<bool>.Default.Equals(ys, P_0.ys) && EqualityComparer<bool>.Default.Equals(yY, P_0.yY) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(yL, P_0.yL) && EqualityComparer<bool>.Default.Equals(yy, P_0.yy) && EqualityComparer<string>.Default.Equals(yr, P_0.yr) && EqualityComparer<string>.Default.Equals(yT, P_0.yT) && EqualityComparer<bool>.Default.Equals(yq, P_0.yq) && EqualityComparer<bool>.Default.Equals(yi, P_0.yi) && EqualityComparer<string>.Default.Equals(yb, P_0.yb) && EqualityComparer<int>.Default.Equals(yj, P_0.yj) && EqualityComparer<string>.Default.Equals(yn, P_0.yn) && EqualityComparer<int>.Default.Equals(yJ, P_0.yJ) && EqualityComparer<string>.Default.Equals(ym, P_0.ym))
			{
				return EqualityComparer<Wh>.Default.Equals(yz, P_0.yz);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WI Qa()
	{
		return new WI(this);
	}

	[CompilerGenerated]
	private WI(WI P_0)
	{
		sj = P_0.sj;
		sn = P_0.sn;
		sJ = P_0.sJ;
		sm = P_0.sm;
		sz = P_0.sz;
		sG = P_0.sG;
		sP = P_0.sP;
		Yo = P_0.Yo;
		Yv = P_0.Yv;
		YR = P_0.YR;
		YQ = P_0.YQ;
		YE = P_0.YE;
		YW = P_0.YW;
		Yk = P_0.Yk;
		YB = P_0.YB;
		YX = P_0.YX;
		YZ = P_0.YZ;
		YN = P_0.YN;
		Yl = P_0.Yl;
		YC = P_0.YC;
		YM = P_0.YM;
		YD = P_0.YD;
		YF = P_0.YF;
		Yx = P_0.Yx;
		Yp = P_0.Yp;
		Ya = P_0.Ya;
		Ye = P_0.Ye;
		Yt = P_0.Yt;
		Yw = P_0.Yw;
		Yf = P_0.Yf;
		Yd = P_0.Yd;
		YO = P_0.YO;
		YH = P_0.YH;
		YU = P_0.YU;
		Yc = P_0.Yc;
		Yh = P_0.Yh;
		YI = P_0.YI;
		Yu = P_0.Yu;
		YS = P_0.YS;
		YK = P_0.YK;
		YV = P_0.YV;
		Ys = P_0.Ys;
		YY = P_0.YY;
		YL = P_0.YL;
		Yy = P_0.Yy;
		Yr = P_0.Yr;
		YT = P_0.YT;
		Yq = P_0.Yq;
		Yi = P_0.Yi;
		Yb = P_0.Yb;
		Yj = P_0.Yj;
		Yn = P_0.Yn;
		YJ = P_0.YJ;
		Ym = P_0.Ym;
		Yz = P_0.Yz;
		YG = P_0.YG;
		YP = P_0.YP;
		Lo = P_0.Lo;
		Lv = P_0.Lv;
		LE = P_0.LE;
		LW = P_0.LW;
		Lk = P_0.Lk;
		LB = P_0.LB;
		LX = P_0.LX;
		LZ = P_0.LZ;
		LN = P_0.LN;
		Ll = P_0.Ll;
		LC = P_0.LC;
		LM = P_0.LM;
		LD = P_0.LD;
		LF = P_0.LF;
		Lx = P_0.Lx;
		Lp = P_0.Lp;
		Lg = P_0.Lg;
		La = P_0.La;
		Le = P_0.Le;
		Lt = P_0.Lt;
		Lw = P_0.Lw;
		Lf = P_0.Lf;
		LA = P_0.LA;
		Ld = P_0.Ld;
		LO = P_0.LO;
		LH = P_0.LH;
		LU = P_0.LU;
		Lc = P_0.Lc;
		Lh = P_0.Lh;
		LI = P_0.LI;
		Lu = P_0.Lu;
		LS = P_0.LS;
		LK = P_0.LK;
		LV = P_0.LV;
		Ls = P_0.Ls;
		LY = P_0.LY;
		LL = P_0.LL;
		Ly = P_0.Ly;
		Lr = P_0.Lr;
		LT = P_0.LT;
		Lq = P_0.Lq;
		Li = P_0.Li;
		Lb = P_0.Lb;
		Lj = P_0.Lj;
		Ln = P_0.Ln;
		LJ = P_0.LJ;
		Lm = P_0.Lm;
		Lz = P_0.Lz;
		LG = P_0.LG;
		LP = P_0.LP;
		yo = P_0.yo;
		yv = P_0.yv;
		yR = P_0.yR;
		yQ = P_0.yQ;
		yE = P_0.yE;
		yW = P_0.yW;
		yk = P_0.yk;
		yB = P_0.yB;
		yX = P_0.yX;
		yZ = P_0.yZ;
		yN = P_0.yN;
		yl = P_0.yl;
		yC = P_0.yC;
		yM = P_0.yM;
		yD = P_0.yD;
		yF = P_0.yF;
		yx = P_0.yx;
		yp = P_0.yp;
		yg = P_0.yg;
		ya = P_0.ya;
		ye = P_0.ye;
		yt = P_0.yt;
		yw = P_0.yw;
		yf = P_0.yf;
		yA = P_0.yA;
		yd = P_0.yd;
		yO = P_0.yO;
		yH = P_0.yH;
		yU = P_0.yU;
		yc = P_0.yc;
		yh = P_0.yh;
		yI = P_0.yI;
		yu = P_0.yu;
		yS = P_0.yS;
		yK = P_0.yK;
		yV = P_0.yV;
		ys = P_0.ys;
		yY = P_0.yY;
		yL = P_0.yL;
		yy = P_0.yy;
		yr = P_0.yr;
		yT = P_0.yT;
		yq = P_0.yq;
		yi = P_0.yi;
		yb = P_0.yb;
		yj = P_0.yj;
		yn = P_0.yn;
		yJ = P_0.yJ;
		ym = P_0.ym;
		yz = P_0.yz;
	}

	public WI()
	{
		sj = true;
		sm = true;
		sz = true;
		sG = true;
		sP = true;
		Yo = true;
		Yv = true;
		YR = true;
		YQ = 5;
		Yk = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		YX = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds();
		YZ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY();
		YN = 50;
		YM = 100;
		YD = 100;
		YF = 100;
		Yx = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DL();
		Yp = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dy();
		Ya = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QQ();
		Ye = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dr();
		Yt = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DT();
		YO = true;
		YH = Array.Empty<string>();
		Yu = 24;
		YS = 6;
		YK = 50;
		Yy = true;
		Yi = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Yb = 150;
		Yz = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dq();
		YG = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Di();
		YP = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Db();
		Lo = Array.Empty<string>();
		Lv = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dj();
		LE = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dn();
		LW = true;
		Lk = true;
		LB = true;
		LX = 12;
		LZ = 10;
		Ll = Array.Empty<Qt>();
		LC = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LM = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Lp = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DJ();
		Lg = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dm();
		La = true;
		Le = true;
		Lt = true;
		Lw = true;
		Ld = Array.Empty<string>();
		LO = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LH = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LU = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Lc = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Lh = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LI = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Lu = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LS = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LK = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dz();
		LV = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		Ls = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DG();
		LY = 100;
		LL = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY();
		Ly = Array.Empty<vF>();
		Lr = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		LT = Array.Empty<WS>();
		Lq = 25;
		Li = 5;
		Lb = Array.Empty<WO>();
		Lj = new _003C_003Ez__ReadOnlyArray<WH>(new WH[11]
		{
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DP()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fo()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fv()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FR()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ru(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FQ()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RA(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FE()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FW()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fk()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FB()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RK(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FX()),
			new WH(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FZ())
		});
		Lz = true;
		LG = true;
		LP = true;
		yo = true;
		yv = true;
		yR = true;
		yQ = true;
		yW = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds();
		yk = true;
		yB = true;
		yZ = 4455;
		yN = true;
		yl = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		yC = true;
		yM = 47823;
		yD = true;
		yF = true;
		yx = true;
		yp = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FN();
		yg = true;
		ya = Array.Empty<WU>();
		ye = Array.Empty<QE>();
		yt = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fl();
		yw = Array.Empty<P>();
		yf = true;
		yA = true;
		yd = true;
		yH = true;
		yU = true;
		yc = new _003C_003Ez__ReadOnlyArray<string>(new string[6]
		{
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()
		});
		yh = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		yI = true;
		yu = true;
		yS = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		yK = true;
		yV = true;
		ys = true;
		yY = true;
		yL = Array.Empty<string>();
		yy = true;
		yr = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		yT = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		yi = true;
		yb = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FC();
		yj = 92;
		yn = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FM();
		yJ = 14;
		ym = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		yz = new Wh();
		
	}

	[CompilerGenerated]
	internal static string o__dup100326(string? value, string P_1)
	{
		return Ea.o(value, P_1);
	}

	[CompilerGenerated]
	internal static IReadOnlyList<o> o__dup100327<o>(IReadOnlyList<o?>? list, IReadOnlyList<o> P_1, Func<o, bool>? keep = null) where o : class
	{
		return Ea.o(list, P_1, keep);
	}
}
public sealed class Wi
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o ReC = new o();

		public static Func<WY, bool> ReM;

		internal bool o__dup100761(WY P_0)
		{
			return !P_0.E();
		}
	}

	public const float nG = 46f;

	public const float nP = 38f;

	public const float Jo = 15f;

	public const float Jv = 11f;

	private float JR = 1f;

	[CompilerGenerated]
	private XH JQ = XH.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY());

	[CompilerGenerated]
	private Xc? JE;

	[CompilerGenerated]
	private SKPointI JW;

	private const float Jk = 42f;

	private const float JB = 24f;

	public const float JX = 24f;

	private const float JZ = 28f;

	private const float JN = 16f;

	private const float Jl = 24f;

	private const float JC = 11f;

	private const float JM = 34f;

	private const float JD = 58f;

	private const float JF = 16f;

	private const float Jx = 12f;

	private const float Jp = 8f;

	private const float Jg = 12f;

	private static readonly SKColor Ja = SKColors.White.WithAlpha(242);

	private static readonly SKColor Je = SKColors.White.WithAlpha(180);

	private static readonly SKColor Jt = new SKColor(byte.MaxValue, 159, 10);

	private readonly SKFont Jw = o__dup100746(SKFontStyleWeight.SemiBold, 12.5f);

	private readonly SKFont Jf = o__dup100746(SKFontStyleWeight.Normal, 11f);

	private readonly SKFont JA = o__dup100746(SKFontStyleWeight.Medium, 12f);

	private readonly SKFont Jd = new SKFont(BG.R(SKFontStyleWeight.Medium) ?? SKTypeface.Default)
	{
		Subpixel = true
	};

	private readonly SKFont JO = o__dup100746(SKFontStyleWeight.SemiBold, 13f);

	private readonly SKFont Jb = o__dup100746(SKFontStyleWeight.SemiBold, 10.5f);

	private readonly Xo JH = new Xo();

	private const float JU = 24f;

	private const float Jc = 3f;

	private static readonly SKColor Jh = new SKColor(byte.MaxValue, 69, 58);

	public Xc? QOq
	{
		[CompilerGenerated]
		get
		{
			return JE;
		}
		[CompilerGenerated]
		set
		{
			JE = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public XH o__dup100732()
	{
		return JQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100733(XH P_0)
	{
		JQ = P_0;
	}

	[SpecialName]
	public bool R()
	{
		if (o__dup100732().R().Alpha != byte.MaxValue)
		{
			if (o__dup100732().Q())
			{
				return (object)QOq != null;
			}
			return false;
		}
		return true;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKPointI Q()
	{
		return JW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100734(SKPointI P_0)
	{
		JW = P_0;
	}

	public vj o__dup100735(WJ P_0)
	{
		return vn.o(v(P_0));
	}

	public static int TaskbarAppSlotCount(vj P_0)
	{
		int num = 0;
		while (num < P_0.v().Count)
		{
			TaskbarSlotKind taskbarSlotKind = P_0.v()[num].o().o();
			if (taskbarSlotKind != TaskbarSlotKind.Start && taskbarSlotKind != TaskbarSlotKind.App)
			{
				break;
			}
			num++;
		}
		return num;
	}

	public static float TaskbarAppPillWidth(vj P_0)
	{
		int num = TaskbarAppSlotCount(P_0);
		if (num <= 0)
		{
			return 20f;
		}
		vb vb2 = P_0.v()[num - 1];
		return vb2.v() + vb2.o().v() + 10f;
	}

	public static float TaskbarSystemPillWidth(vj P_0)
	{
		int num = TaskbarAppSlotCount(P_0);
		if (num >= P_0.v().Count)
		{
			return 0f;
		}
		vb vb2 = P_0.v()[P_0.v().Count - 1];
		return vb2.v() + vb2.o().v() - P_0.v()[num].v() + 20f;
	}

	public static float TaskbarSlotOffset(vj P_0, int P_1)
	{
		int num = TaskbarAppSlotCount(P_0);
		if (P_1 < num)
		{
			return P_0.v()[P_1].v();
		}
		return 10f + P_0.v()[P_1].v() - P_0.v()[num].v();
	}

	public static float TaskbarSystemPillLeft(float P_0, float P_1, float P_2)
	{
		return o__dup100738(MathF.Max(0f, P_0 - 10f - P_1), P_2);
	}

	public static float TaskbarAppPillLeft(float P_0, float P_1, float P_2, float P_3)
	{
		float num = o__dup100738(vn.o(P_0, P_1), P_3);
		float num2 = TaskbarSystemPillLeft(P_0, P_2, P_3);
		float num3 = o__dup100738(MathF.Max(0f, num2 - 8f - P_1), P_3);
		return MathF.Min(num, num3);
	}

	public static SKRect TaskbarAppPillRect(float P_0, float P_1, float P_2, float P_3, float P_4)
	{
		float num = TaskbarAppPillLeft(P_0, P_2, P_3, P_4);
		return new SKRect(num, P_1 - 46f, o__dup100738(num + P_2, P_4), P_1);
	}

	public static SKRect TaskbarSystemPillRect(float P_0, float P_1, float P_2, float P_3)
	{
		float num = TaskbarSystemPillLeft(P_0, P_2, P_3);
		return new SKRect(num, P_1 - 46f, o__dup100738(num + P_2, P_3), P_1);
	}

	public static SKRect o__dup100736(float P_0, float P_1, float P_2, float P_3)
	{
		float num = o__dup100738(vn.o(P_0, P_2), P_3);
		return new SKRect(num, P_1 - 46f, o__dup100738(num + P_2, P_3), P_1);
	}

	public static float o__dup100737(float P_0, vj P_1, float P_2)
	{
		return TaskbarAppPillLeft(P_0, TaskbarAppPillWidth(P_1), TaskbarSystemPillWidth(P_1), P_2);
	}

	private static float o__dup100738(float P_0, float P_1)
	{
		return MathF.Round(P_0 * P_1) / P_1;
	}

	private static SKRect o__dup100739(SKRect P_0, float P_1)
	{
		float num = o__dup100738(P_0.Left, P_1);
		float num2 = o__dup100738(P_0.Top, P_1);
		return new SKRect(num, num2, num + o__dup100738(P_0.Width, P_1), num2 + o__dup100738(P_0.Height, P_1));
	}

	public void o__dup100740(SKCanvas P_0, float P_1, float P_2, float P_3, WJ P_4, vj P_5, float P_6, float P_7, Wb P_8, IslandShape P_9 = IslandShape.Notch)
	{
		P_0.Clear(SKColors.Transparent);
		P_0.Save();
		P_0.Scale(P_1);
		JR = P_1;
		int num = TaskbarAppSlotCount(P_5);
		bool flag = P_9 == IslandShape.Island;
		SKRect sKRect = TaskbarAppPillRect(P_2, P_3, P_6, P_7, P_1);
		SKRect sKRect2 = TaskbarSystemPillRect(P_2, P_3, P_7, P_1);
		TaskbarDrawPill(P_0, P_1, sKRect, P_4, P_5, P_8, 0, num, flag);
		if (num < P_5.v().Count)
		{
			TaskbarDrawPill(P_0, P_1, sKRect2, P_4, P_5, P_8, num, P_5.v().Count, flag);
		}
		string text = P_8.R();
		if (text != null && text.Length > 0)
		{
			o__dup100745(P_0, text, P_8.Q(), sKRect.Top, P_2);
		}
		P_0.Restore();
	}

	private void TaskbarDrawPill(SKCanvas P_0, float P_1, SKRect P_2, WJ P_3, vj P_4, Wb P_5, int P_6, int P_7, bool P_8 = false)
	{
		using SKPath sKPath = (P_8 ? o__dup100741(P_2, 15f) : o__dup100741(P_2, 15f, 11f));
		o__dup100742(P_0, sKPath, P_2, P_8);
		o__dup100743(P_0, sKPath, P_2, P_1, P_8);
		P_0.Save();
		P_0.ClipPath(sKPath, SKClipOperation.Intersect, antialias: true);
		IReadOnlyDictionary<int, float> readOnlyDictionary = P_5.W();
		for (int i = P_6; i < P_7; i++)
		{
			if (i == P_5.E())
			{
				continue;
			}
			vb vb2 = P_4.v()[i];
			float num = ((readOnlyDictionary != null && readOnlyDictionary.TryGetValue(i, out var value)) ? value : TaskbarSlotOffset(P_4, i));
			SKRect sKRect2 = new SKRect(P_2.Left + num, P_2.Top, P_2.Left + num + vb2.o().v(), P_2.Bottom);
			if (i == P_5.o() && P_5.E() < 0)
			{
				o__dup100744(P_0, sKRect2, i == P_5.v());
			}
			o__dup100750(P_0, vb2.o(), sKRect2, P_3);
		}
		int num2 = P_5.E();
		if (num2 >= P_6 && num2 < P_7 && readOnlyDictionary != null && readOnlyDictionary.TryGetValue(num2, out var value2))
		{
			vb vb3 = P_4.v()[num2];
			SKRect sKRect3 = new SKRect(P_2.Left + value2, P_2.Top, P_2.Left + value2 + vb3.o().v(), P_2.Bottom);
			o__dup100744(P_0, sKRect3, false);
			o__dup100750(P_0, vb3.o(), sKRect3, P_3);
		}
		P_0.Restore();
	}

	private static SKPath o__dup100741(SKRect P_0, float P_1, float P_2)
	{
		P_1 = MathF.Min(P_1, MathF.Min(P_0.Width, P_0.Height) / 2f);
		P_2 = MathF.Min(P_2, P_0.Height / 2f);
		SKPath sKPath = new SKPath();
		sKPath.MoveTo(P_0.Left - P_2, P_0.Bottom);
		sKPath.CubicTo(P_0.Left - P_2 + 0.5523f * P_2, P_0.Bottom, P_0.Left, P_0.Bottom - P_2 + 0.5523f * P_2, P_0.Left, P_0.Bottom - P_2);
		sKPath.LineTo(P_0.Left, P_0.Top + P_1);
		sKPath.ArcTo(new SKRect(P_0.Left, P_0.Top, P_0.Left + 2f * P_1, P_0.Top + 2f * P_1), 180f, 90f, forceMoveTo: false);
		sKPath.LineTo(P_0.Right - P_1, P_0.Top);
		sKPath.ArcTo(new SKRect(P_0.Right - 2f * P_1, P_0.Top, P_0.Right, P_0.Top + 2f * P_1), 270f, 90f, forceMoveTo: false);
		sKPath.LineTo(P_0.Right, P_0.Bottom - P_2);
		sKPath.CubicTo(P_0.Right, P_0.Bottom - P_2 + 0.5523f * P_2, P_0.Right + P_2 - 0.5523f * P_2, P_0.Bottom, P_0.Right + P_2, P_0.Bottom);
		sKPath.Close();
		return sKPath;
	}

	private static SKPath o__dup100741(SKRect P_0, float P_1)
	{
		float num = MathF.Min(P_1, MathF.Min(P_0.Width, P_0.Height) / 2f);
		SKPath sKPath = new SKPath();
		sKPath.AddRoundRect(new SKRoundRect(P_0, num));
		return sKPath;
	}

	private void o__dup100742(SKCanvas P_0, SKPath P_1, SKRect P_2, bool P_3 = false)
	{
		if (o__dup100732().Q() && v(P_0, P_1, P_2, P_3))
		{
			return;
		}
		using SKPaint paint = new SKPaint
		{
			Color = o__dup100732().R(),
			IsAntialias = true
		};
		P_0.DrawPath(P_1, paint);
	}

	private bool v(SKCanvas P_0, SKPath P_1, SKRect P_2, bool P_3 = false)
	{
		Xc xc = QOq;
		if ((object)xc == null)
		{
			return false;
		}
		SKMatrix totalMatrix = P_0.TotalMatrix;
		float scaleX = totalMatrix.ScaleX;
		SKRect sKRect = totalMatrix.MapRect(P_2);
		float num = 15f * scaleX;
		float num2 = MathF.Min(11f, P_2.Height / 2f) * scaleX;
		float bottom = sKRect.Bottom;
		if (!P_3)
		{
			sKRect = new SKRect(sKRect.Left, sKRect.Top, sKRect.Right, sKRect.Bottom + num);
		}
		using SKShader sKShader = XC.o(xc, sKRect, num, scaleX, o__dup100732().R(), Q(), P_3 ? 0f : num2, bottom, IslandSide.Bottom);
		if (sKShader == null)
		{
			return false;
		}
		P_0.Save();
		P_0.ClipPath(P_1, SKClipOperation.Intersect, antialias: true);
		P_0.ResetMatrix();
		using SKPaint paint = new SKPaint
		{
			Shader = sKShader,
			IsAntialias = true
		};
		P_0.DrawRect(P_3 ? SKRect.Inflate(sKRect, 2f, 2f) : SKRect.Inflate(sKRect, 2f + num2, 2f), paint);
		P_0.Restore();
		return true;
	}

	private void o__dup100743(SKCanvas P_0, SKPath P_1, SKRect P_2, float P_3, bool P_4 = false)
	{
		SKColor color = o__dup100732().W()?.WithAlpha(102) ?? SKColors.White.WithAlpha((byte)(o__dup100732().Q() ? 48 : 30));
		using SKPaint paint = new SKPaint
		{
			Color = color,
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 1f / P_3
		};
		P_0.Save();
		P_0.ClipRect(P_4 ? SKRect.Inflate(P_2, 4f, 4f) : new SKRect(P_2.Left - 11f - 2f, P_2.Top - 2f, P_2.Right + 11f + 2f, P_2.Bottom - 1.5f));
		P_0.DrawPath(P_1, paint);
		P_0.Restore();
	}

	private static void o__dup100744(SKCanvas P_0, SKRect P_1, bool P_2)
	{
		using SKPaint paint = new SKPaint
		{
			Color = SKColors.White.WithAlpha((byte)(P_2 ? 18 : 30)),
			IsAntialias = true
		};
		P_0.DrawRoundRect(new SKRect(P_1.Left + 1f, P_1.Top + 6f, P_1.Right - 1f, P_1.Bottom - 6f), 10f, 10f, paint);
	}

	private void o__dup100745(SKCanvas P_0, string P_1, float P_2, float P_3, float P_4)
	{
		float num = MathF.Min(JH.o(P_1, JA) + 24f, 420f);
		float num2 = Math.Clamp(P_2 - num / 2f, 8f, MathF.Max(8f, P_4 - num - 8f));
		SKRect rect = new SKRect(num2, P_3 - 8f - 28f, num2 + num, P_3 - 8f);
		using SKPaint paint = new SKPaint
		{
			Color = new SKColor(28, 28, 30),
			IsAntialias = true
		};
		P_0.DrawRoundRect(rect, 14f, 14f, paint);
		using SKPaint sKPaint = new SKPaint
		{
			Color = SKColors.White.WithAlpha(238),
			IsAntialias = true
		};
		P_0.Save();
		P_0.ClipRect(SKRect.Inflate(rect, -10f, 0f));
		JH.o(P_0, P_1, rect.MidX, rect.MidY + JA.Size * 0.36f, SKTextAlign.Center, JA, sKPaint);
		P_0.Restore();
	}

	private static SKFont o__dup100746(SKFontStyleWeight P_0, float P_1)
	{
		return new SKFont(BG.v(P_0) ?? SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eI(), P_0, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright), P_1)
		{
			Subpixel = true,
			Edging = SKFontEdging.SubpixelAntialias
		};
	}

	private List<vi> v(WJ P_0)
	{
		List<vi> list = new List<vi>
		{
			new vi(TaskbarSlotKind.Start, 42f)
		};
		for (int num = 0; num < P_0.v().Count; num++)
		{
			list.Add(new vi(TaskbarSlotKind.App, 42f, num));
		}
		if (P_0.k().v())
		{
			list.Add(new vi(TaskbarSlotKind.Extra, 58f, 0));
		}
		string text = P_0.k().E();
		if (text != null)
		{
			list.Add(new vi(TaskbarSlotKind.Extra, o__dup100747(text), 1));
		}
		for (int num2 = 0; num2 < P_0.Q().Count; num2++)
		{
			if (P_0.E() || P_0.Q()[num2].E())
			{
				list.Add(new vi(TaskbarSlotKind.Tray, 28f, num2));
			}
		}
		if (P_0.Q().Any((WY wY) => !wY.E()))
		{
			list.Add(new vi(TaskbarSlotKind.TrayMore, 24f));
		}
		list.Add(new vi(TaskbarSlotKind.Quick, o__dup100748(P_0.W())));
		list.Add(new vi(TaskbarSlotKind.Clock, o__dup100749(P_0.B())));
		list.Add(new vi(TaskbarSlotKind.Bell, 34f));
		list.Add(new vi(TaskbarSlotKind.Desktop, 12f));
		return list;
	}

	private float o__dup100747(string P_0)
	{
		return MathF.Ceiling(22f + JH.o(P_0, Jd) + 24f);
	}

	private float o__dup100748(Wj P_0)
	{
		float num = 24f + 16f * (float)(P_0.Q() ? 3 : 2) + 8f * (float)((!P_0.Q()) ? 1 : 2);
		if (P_0.Q())
		{
			num += 3f + JH.o(o__dup100765(P_0.E()), Jb);
		}
		return num;
	}

	private static string o__dup100765(int P_0)
	{
		return Math.Clamp(P_0, 0, 100).ToString(CultureInfo.CurrentCulture) + "%";
	}

	private float o__dup100749(DateTime P_0)
	{
		return MathF.Ceiling(MathF.Max(JH.o(v(P_0), Jw), JH.o(R(P_0), Jf)) + 24f);
	}

	private static string v(DateTime P_0)
	{
		return P_0.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eu(), CultureInfo.CurrentCulture);
	}

	private static string R(DateTime P_0)
	{
		return P_0.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.A(), CultureInfo.CurrentCulture);
	}

	private void o__dup100750(SKCanvas P_0, vi P_1, SKRect P_2, WJ P_3)
	{
		switch (P_1.o())
		{
		case TaskbarSlotKind.Start:
			o__dup100751(P_0, P_2);
			break;
		case TaskbarSlotKind.App:
			o__dup100752(P_0, P_2, P_3.v()[P_1.R()], P_3);
			break;
		case TaskbarSlotKind.Divider:
			R(P_0, P_2);
			break;
		case TaskbarSlotKind.Extra:
			if (P_1.R() == 0)
			{
				o__dup100755(P_0, P_2, P_3.k());
			}
			else
			{
				v(P_0, P_2, P_3.k().E() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			break;
		case TaskbarSlotKind.Tray:
			o__dup100757(P_0, P_2, P_3.Q()[P_1.R()]);
			break;
		case TaskbarSlotKind.TrayMore:
			XM.o__dup101902(P_0, P_3.E() ? LucideIcon.ChevronRight : LucideIcon.ChevronLeft, P_2.MidX, P_2.MidY, 14f, Je);
			break;
		case TaskbarSlotKind.Quick:
			o__dup100758(P_0, P_2, P_3.W());
			break;
		case TaskbarSlotKind.Clock:
			o__dup100760(P_0, P_2, P_3.B());
			break;
		case TaskbarSlotKind.Bell:
			XM.o__dup101902(P_0, LucideIcon.Bell, P_2.MidX, P_2.MidY, 16f, Ja);
			break;
		case TaskbarSlotKind.Desktop:
			R(P_0, P_2);
			break;
		}
	}

	private static void o__dup100751(SKCanvas P_0, SKRect P_1)
	{
		float num = P_1.MidX - 8f - 0.8f;
		float num2 = P_1.MidY - 8f - 0.8f;
		using SKPaint paint = new SKPaint
		{
			Color = Ja,
			IsAntialias = true
		};
		for (int num3 = 0; num3 < 2; num3++)
		{
			for (int num4 = 0; num4 < 2; num4++)
			{
				float num5 = num + (float)num4 * 9.6f;
				float num6 = num2 + (float)num3 * 9.6f;
				P_0.DrawRoundRect(new SKRect(num5, num6, num5 + 8f, num6 + 8f), 1.4f, 1.4f, paint);
			}
		}
	}

	private void o__dup100752(SKCanvas P_0, SKRect P_1, vr P_2, WJ P_3)
	{
		SKRect sKRect = o__dup100739(SKRect.Create(P_1.MidX - 12f, P_1.MidY - 12f - 2f, 24f, 24f), JR);
		if (P_3.R().TryGetValue(P_2.v(), out SKImage value))
		{
			o__dup100756(P_0, value, sKRect);
		}
		else if (P_3.X()(P_2.v()))
		{
			v(P_0, sKRect);
		}
		else
		{
			o__dup100754(P_0, sKRect, P_2.R());
		}
		if (!P_2.k())
		{
			return;
		}
		vJ vJ2 = P_2.Z();
		if (vJ2.o() != TaskProgressKind.None)
		{
			o__dup100753(P_0, P_1, vJ2);
			return;
		}
		float num = (P_2.B() ? 16f : 6f);
		SKColor color;
		if (P_2.X())
		{
			color = Jt;
		}
		else
		{
			color = (P_2.B() ? o__dup100732().E() : Je);
		}
		using SKPaint paint = new SKPaint
		{
			Color = color,
			IsAntialias = true
		};
		P_0.DrawRoundRect(SKRect.Create(P_1.MidX - num / 2f, P_1.Bottom - 6.5f, num, 3f), 1.5f, 1.5f, paint);
	}

	private void o__dup100753(SKCanvas P_0, SKRect P_1, vJ P_2)
	{
		SKRect rect = SKRect.Create(P_1.MidX - 12f, P_1.Bottom - 6.5f, 24f, 3f);
		SKColor color = P_2.o() switch
		{
			TaskProgressKind.Failed => Jh, 
			TaskProgressKind.Paused => Jt, 
			_ => o__dup100732().E(), 
		};
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true
		};
		if (P_2.o() == TaskProgressKind.Busy)
		{
			sKPaint.Color = color;
			for (int num = -1; num <= 1; num++)
			{
				P_0.DrawCircle(rect.MidX + (float)num * 7f, rect.MidY, 1.5f, sKPaint);
			}
		}
		else
		{
			sKPaint.Color = SKColors.White.WithAlpha(56);
			P_0.DrawRoundRect(rect, 1.5f, 1.5f, sKPaint);
			float width = MathF.Max(3f, rect.Width * Math.Clamp(P_2.v(), 0f, 1f));
			sKPaint.Color = color;
			P_0.DrawRoundRect(SKRect.Create(rect.Left, rect.Top, width, rect.Height), 1.5f, 1.5f, sKPaint);
		}
	}

	private void o__dup100754(SKCanvas P_0, SKRect P_1, string P_2)
	{
		v(P_0, P_1);
		string text = ((P_2.Length > 0) ? char.ToUpperInvariant(P_2[0]).ToString() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.X());
		using SKPaint sKPaint = new SKPaint
		{
			Color = Ja,
			IsAntialias = true
		};
		JH.o(P_0, text, P_1.MidX, P_1.MidY + JO.Size * 0.36f, SKTextAlign.Center, JO, sKPaint);
	}

	private static void v(SKCanvas P_0, SKRect P_1)
	{
		using SKPaint paint = new SKPaint
		{
			Color = SKColors.White.WithAlpha(38),
			IsAntialias = true
		};
		P_0.DrawRoundRect(P_1, 7f, 7f, paint);
	}

	private static void R(SKCanvas P_0, SKRect P_1)
	{
		using SKPaint paint = new SKPaint
		{
			Color = SKColors.White.WithAlpha(42),
			IsAntialias = true,
			StrokeWidth = 1f
		};
		P_0.DrawLine(P_1.MidX, P_1.MidY - 11f, P_1.MidX, P_1.MidY + 11f, paint);
	}

	private void o__dup100755(SKCanvas P_0, SKRect P_1, Wn P_2)
	{
		SKRect sKRect = o__dup100739(SKRect.Create(P_1.Left + 6f, P_1.MidY - 14f, 28f, 28f), JR);
		SKImage sKImage = P_2.Q();
		if (sKImage != null)
		{
			P_0.Save();
			P_0.ClipRoundRect(new SKRoundRect(sKRect, 7f), SKClipOperation.Intersect, antialias: true);
			P_0.DrawImage(sKImage, sKRect, new SKSamplingOptions(SKCubicResampler.Mitchell));
			P_0.Restore();
		}
		else
		{
			using SKPaint paint = new SKPaint
			{
				Color = SKColors.White.WithAlpha(34),
				IsAntialias = true
			};
			P_0.DrawRoundRect(sKRect, 7f, 7f, paint);
			XM.o__dup101902(P_0, LucideIcon.Music, sKRect.MidX, sKRect.MidY, 14f, Je);
		}
		XM.o__dup101902(P_0, P_2.R() ? LucideIcon.Pause : LucideIcon.Play, sKRect.Right + 11f, P_1.MidY, 14f, Ja, true);
	}

	private void v(SKCanvas P_0, SKRect P_1, string P_2)
	{
		XM.o__dup101902(P_0, LucideIcon.Timer, P_1.Left + 12f + 8f, P_1.MidY, 16f, o__dup100732().E());
		using SKPaint sKPaint = new SKPaint
		{
			Color = Ja,
			IsAntialias = true
		};
		JH.o(P_0, P_2, P_1.Left + 12f + 16f + 6f, P_1.MidY + Jd.Size * 0.36f, SKTextAlign.Left, Jd, sKPaint);
	}

	private void o__dup100756(SKCanvas P_0, SKImage P_1, SKRect P_2)
	{
		SKSamplingOptions sampling = ((Math.Abs((float)P_1.Width - P_2.Width * JR) < 0.5f && Math.Abs((float)P_1.Height - P_2.Height * JR) < 0.5f) ? new SKSamplingOptions(SKFilterMode.Nearest) : new SKSamplingOptions(SKCubicResampler.Mitchell));
		using SKPaint paint = new SKPaint
		{
			IsAntialias = false
		};
		P_0.DrawImage(P_1, P_2, sampling, paint);
	}

	private void o__dup100757(SKCanvas P_0, SKRect P_1, WY P_2)
	{
		SKRect sKRect = o__dup100739(SKRect.Create(P_1.MidX - 8f, P_1.MidY - 8f, 16f, 16f), JR);
		SKImage sKImage = P_2.QOs;
		if (sKImage != null)
		{
			o__dup100756(P_0, sKImage, sKRect);
			return;
		}
		using SKPaint paint = new SKPaint
		{
			Color = Je,
			IsAntialias = true
		};
		P_0.DrawCircle(sKRect.MidX, sKRect.MidY, 3f, paint);
	}

	private void o__dup100758(SKCanvas P_0, SKRect P_1, Wj P_2)
	{
		float num = P_1.Left + 12f + 8f;
		XM.o__dup101902(P_0, o__dup100759(P_2.o()), num, P_1.MidY, 16f, (P_2.o().o() == NetworkKind.None) ? Je : Ja);
		num += 24f;
		LucideIcon lucideIcon;
		if (P_2.R() || P_2.v() <= 0.001f)
		{
			lucideIcon = LucideIcon.VolumeX;
		}
		else
		{
			lucideIcon = ((P_2.v() < 0.5f) ? LucideIcon.Volume1 : LucideIcon.Volume);
		}
		XM.o__dup101902(P_0, lucideIcon, num, P_1.MidY, 16f, Ja);
		if (P_2.Q())
		{
			num += 24f;
			SKColor sKColor = ((P_2.E() <= 15 && !P_2.W()) ? Jt : Ja);
			XM.o__dup101902(P_0, P_2.W() ? LucideIcon.BatteryCharging : LucideIcon.Battery, num, P_1.MidY, 16f, sKColor);
			using SKPaint sKPaint = new SKPaint
			{
				Color = sKColor,
				IsAntialias = true
			};
			JH.o(P_0, o__dup100765(P_2.E()), num + 11f, P_1.MidY + Jb.Size * 0.36f, SKTextAlign.Left, Jb, sKPaint);
		}
	}

	private static LucideIcon o__dup100759(kG P_0)
	{
		switch (P_0.o())
		{
		case NetworkKind.Ethernet:
			return LucideIcon.EthernetPort;
		case NetworkKind.Wifi:
		{
			int num = P_0.v();
			LucideIcon result;
			if (num >= 4)
			{
				result = LucideIcon.Wifi;
			}
			else
			{
				result = ((num < 2) ? LucideIcon.WifiLow : LucideIcon.WifiHigh);
			}
			return result;
		}
		case NetworkKind.Other:
			return LucideIcon.Globe;
		default:
			return LucideIcon.WifiOff;
		}
	}

	private void o__dup100760(SKCanvas P_0, SKRect P_1, DateTime P_2)
	{
		using SKPaint sKPaint = new SKPaint
		{
			Color = Ja,
			IsAntialias = true
		};
		JH.o(P_0, v(P_2), P_1.MidX, P_1.MidY - 2.5f, SKTextAlign.Center, Jw, sKPaint);
		using SKPaint sKPaint2 = new SKPaint
		{
			Color = Je,
			IsAntialias = true
		};
		JH.o(P_0, R(P_2), P_1.MidX, P_1.MidY + 11.5f, SKTextAlign.Center, Jf, sKPaint2);
	}
}

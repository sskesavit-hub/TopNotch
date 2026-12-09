using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NotchPixel.Core.Diagnostics;
using NotchPixel.Core.Integrations;
using NotchPixel.Core.Widgets;
using NotchPixel.Services;
using Q;
using SkiaSharp;
using W;
using k;
using o;
using v;

namespace X;

public  struct XF(IReadOnlyList<BU> P_0, bool P_1, IReadOnlyList<kw> P_2, float P_3, string? ClipboardCurrent, string? ClipboardCopied, IReadOnlyList<Bv> P_6, float P_7, Xe P_8, bool P_9, bool P_10, z P_11, double P_12, IReadOnlyList<y> P_13, string P_14, Bb P_15, Xa P_16, Bs P_17, IReadOnlyList<WidgetTiles> P_18, float? P_19, OverlayItem P_20, XA P_21, Qj P_22, IReadOnlyList<vC> P_23, string P_24, IReadOnlyList<QP> P_25, Xf P_26, Xw P_27, Xt P_28, IReadOnlyList<WW> P_29, IReadOnlyList<WX> P_30, WM P_31, kl? CameraFrame, CameraState P_33, bool P_34, string P_35, string P_36, Xd P_37, Xg P_38, Xp P_39, Func<string, SKImage?>? ShelfThumbnail = null, float P_41 = 0f, ClipFilter P_42 = ClipFilter.All, IReadOnlyList<Qt>? Snippets = null, XX P_44 = default(XX), Bv? NoticeOpen = null, IReadOnlyList<WD>? PrivacyApps = null, Xx P_47 = default(Xx), XB P_48 = default(XB), vW? ShelfSelect = null) : IEquatable<XF>
{
	[CompilerGenerated]
	private  IReadOnlyList<BU> vHl = P_0;

	[CompilerGenerated]
	private  bool vHC = P_1;

	[CompilerGenerated]
	private  IReadOnlyList<kw> vHM = P_2;

	[CompilerGenerated]
	private  float vHD = P_3;

	[CompilerGenerated]
	private readonly string? vHF = ClipboardCurrent;

	[CompilerGenerated]
	private readonly string? vHx = ClipboardCopied;

	[CompilerGenerated]
	private  IReadOnlyList<Bv> vHp = P_6;

	[CompilerGenerated]
	private  float vHg = P_7;

	[CompilerGenerated]
	private  Xe vHa = P_8;

	[CompilerGenerated]
	private  bool vHe = P_9;

	[CompilerGenerated]
	private  bool vHt = P_10;

	[CompilerGenerated]
	private  z vHw = P_11;

	[CompilerGenerated]
	private  double vHf = P_12;

	[CompilerGenerated]
	private  IReadOnlyList<y> vHA = P_13;

	[CompilerGenerated]
	private  string vHd = P_14;

	[CompilerGenerated]
	private  Bb vHO = P_15;

	[CompilerGenerated]
	private  Xa vHH = P_16;

	[CompilerGenerated]
	private  Bs vHU = P_17;

	[CompilerGenerated]
	private  IReadOnlyList<WidgetTiles> vHc = P_18;

	[CompilerGenerated]
	private  float? vHh = P_19;

	[CompilerGenerated]
	private  OverlayItem vHI = P_20;

	[CompilerGenerated]
	private  XA vHu = P_21;

	[CompilerGenerated]
	private  Qj vHS = P_22;

	[CompilerGenerated]
	private  IReadOnlyList<vC> vHK = P_23;

	[CompilerGenerated]
	private  string vHV = P_24;

	[CompilerGenerated]
	private  IReadOnlyList<QP> vHs = P_25;

	[CompilerGenerated]
	private  Xf vHY = P_26;

	[CompilerGenerated]
	private  Xw vHL = P_27;

	[CompilerGenerated]
	private  Xt vHy = P_28;

	[CompilerGenerated]
	private  IReadOnlyList<WW> vHr = P_29;

	[CompilerGenerated]
	private  IReadOnlyList<WX> vHT = P_30;

	[CompilerGenerated]
	private  WM vHq = P_31;

	[CompilerGenerated]
	private readonly kl? vHi = CameraFrame;

	[CompilerGenerated]
	private  CameraState vHb = P_33;

	[CompilerGenerated]
	private  bool vHj = P_34;

	[CompilerGenerated]
	private  string vHn = P_35;

	[CompilerGenerated]
	private  string vHJ = P_36;

	[CompilerGenerated]
	private  Xd vHm = P_37;

	[CompilerGenerated]
	private  Xg vHz = P_38;

	[CompilerGenerated]
	private  Xp vHG = P_39;

	[CompilerGenerated]
	private readonly Func<string, SKImage?>? vHP = ShelfThumbnail;

	[CompilerGenerated]
	private  float vUo = P_41;

	[CompilerGenerated]
	private  ClipFilter vUv = P_42;

	[CompilerGenerated]
	private readonly IReadOnlyList<Qt>? vUR = Snippets;

	[CompilerGenerated]
	private  XX vUQ = P_44;

	[CompilerGenerated]
	private readonly Bv? vUE = NoticeOpen;

	[CompilerGenerated]
	private readonly IReadOnlyList<WD>? vUW = PrivacyApps;

	[CompilerGenerated]
	private  Xx vUk = P_47;

	[CompilerGenerated]
	private  XB vUB = P_48;

	[CompilerGenerated]
	private readonly vW? vUX = ShelfSelect;

	public string? QUB
	{
		[CompilerGenerated]
		get
		{
			return vHF;
		}
		[CompilerGenerated]
		init
		{
			vHF = value;
		}
	}

	public string? QUX
	{
		[CompilerGenerated]
		get
		{
			return vHx;
		}
		[CompilerGenerated]
		init
		{
			vHx = value;
		}
	}

	public kl? QUZ
	{
		[CompilerGenerated]
		get
		{
			return vHi;
		}
		[CompilerGenerated]
		init
		{
			vHi = value;
		}
	}

	public Func<string, SKImage?>? QUN
	{
		[CompilerGenerated]
		get
		{
			return vHP;
		}
		[CompilerGenerated]
		init
		{
			vHP = value;
		}
	}

	public IReadOnlyList<Qt>? QUl
	{
		[CompilerGenerated]
		get
		{
			return vUR;
		}
		[CompilerGenerated]
		init
		{
			vUR = value;
		}
	}

	public Bv? QUC
	{
		[CompilerGenerated]
		get
		{
			return vUE;
		}
		[CompilerGenerated]
		init
		{
			vUE = value;
		}
	}

	public IReadOnlyList<WD>? QUM
	{
		[CompilerGenerated]
		get
		{
			return vUW;
		}
		[CompilerGenerated]
		init
		{
			vUW = value;
		}
	}

	public vW? QUD
	{
		[CompilerGenerated]
		get
		{
			return vUX;
		}
		[CompilerGenerated]
		init
		{
			vUX = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<BU> o()
	{
		return vHl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<BU> P_0)
	{
		vHl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v()
	{
		return vHC;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vHC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<kw> R()
	{
		return vHM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<kw> P_0)
	{
		vHM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return vHD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		vHD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<Bv> k()
	{
		return vHp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<Bv> P_0)
	{
		vHp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float B()
	{
		return vHg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		vHg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xe X()
	{
		return vHa;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xe P_0)
	{
		vHa = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Z()
	{
		return vHe;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vHe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool N()
	{
		return vHt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vHt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public z l()
	{
		return vHw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(z P_0)
	{
		vHw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double C()
	{
		return vHf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vHf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<y> M()
	{
		return vHA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<y> P_0)
	{
		vHA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string D()
	{
		return vHd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vHd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Bb F()
	{
		return vHO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Bb P_0)
	{
		vHO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xa x()
	{
		return vHH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xa P_0)
	{
		vHH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Bs p()
	{
		return vHU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Bs P_0)
	{
		vHU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WidgetTiles> g()
	{
		return vHc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<WidgetTiles> P_0)
	{
		vHc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? a()
	{
		return vHh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float? P_0)
	{
		vHh = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public OverlayItem e()
	{
		return vHI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(OverlayItem P_0)
	{
		vHI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public XA t()
	{
		return vHu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(XA P_0)
	{
		vHu = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Qj w()
	{
		return vHS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Qj P_0)
	{
		vHS = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<vC> f()
	{
		return vHK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<vC> P_0)
	{
		vHK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string A()
	{
		return vHV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		vHV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<QP> d()
	{
		return vHs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<QP> P_0)
	{
		vHs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xf O()
	{
		return vHY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xf P_0)
	{
		vHY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xw H()
	{
		return vHL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xw P_0)
	{
		vHL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xt U()
	{
		return vHy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xt P_0)
	{
		vHy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WW> c()
	{
		return vHr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<WW> P_0)
	{
		vHr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WX> h()
	{
		return vHT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<WX> P_0)
	{
		vHT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public WM I()
	{
		return vHq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(WM P_0)
	{
		vHq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public CameraState S()
	{
		return vHb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(CameraState P_0)
	{
		vHb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool K()
	{
		return vHj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		vHj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string V()
	{
		return vHn;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		vHn = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string s()
	{
		return vHJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void W(string P_0)
	{
		vHJ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xd Y()
	{
		return vHm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xd P_0)
	{
		vHm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xg L()
	{
		return vHz;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xg P_0)
	{
		vHz = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xp y()
	{
		return vHG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xp P_0)
	{
		vHG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float T()
	{
		return vUo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float P_0)
	{
		vUo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ClipFilter q()
	{
		return vUv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(ClipFilter P_0)
	{
		vUv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public XX b()
	{
		return vUQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(XX P_0)
	{
		vUQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Xx J()
	{
		return vUk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Xx P_0)
	{
		vUk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public XB m()
	{
		return vUB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(XB P_0)
	{
		vUB = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEn());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
		if (o(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEJ());
		P_0.Append(o());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEm());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEz());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEG());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEP());
		P_0.Append((object?)QUB);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWo());
		P_0.Append((object?)QUX);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWv());
		P_0.Append(k());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWR());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWQ());
		P_0.Append(X().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWE());
		P_0.Append(Z().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWW());
		P_0.Append(N().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eP());
		P_0.Append(l());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWk());
		P_0.Append(C().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWB());
		P_0.Append(M());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWX());
		P_0.Append((object?)D());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWZ());
		P_0.Append(F());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DX());
		P_0.Append(x().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWN());
		P_0.Append(p().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWl());
		P_0.Append(g());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWC());
		P_0.Append(a().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Mq());
		P_0.Append(e().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWM());
		P_0.Append(t().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWD());
		P_0.Append(w().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWF());
		P_0.Append(f());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWx());
		P_0.Append((object?)A());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWp());
		P_0.Append(d());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWg());
		P_0.Append(O().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWa());
		P_0.Append(H().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWe());
		P_0.Append(U().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWt());
		P_0.Append(c());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWw());
		P_0.Append(h());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWf());
		P_0.Append(I().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWA());
		P_0.Append(QUZ);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWd());
		P_0.Append(S().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWO());
		P_0.Append(K().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWH());
		P_0.Append((object?)V());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWU());
		P_0.Append((object?)s());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWc());
		P_0.Append(Y().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWh());
		P_0.Append(L().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWI());
		P_0.Append(y().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWu());
		P_0.Append(QUN);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWS());
		P_0.Append(T().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWK());
		P_0.Append(q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.CJ());
		P_0.Append(QUl);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tE());
		P_0.Append(b().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWV());
		P_0.Append(QUC);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWs());
		P_0.Append(QUM);
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWY());
		P_0.Append(J().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWL());
		P_0.Append(m().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWy());
		P_0.Append(QUD);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XF P_0, XF P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XF P_0, XF P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((((((((((((((((((((((((((((((((((((((((((EqualityComparer<IReadOnlyList<BU>>.Default.GetHashCode(vHl) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vHC)) * -1521134295 + EqualityComparer<IReadOnlyList<kw>>.Default.GetHashCode(vHM)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vHD)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vHF)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vHx)) * -1521134295 + EqualityComparer<IReadOnlyList<Bv>>.Default.GetHashCode(vHp)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vHg)) * -1521134295 + EqualityComparer<Xe>.Default.GetHashCode(vHa)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vHe)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vHt)) * -1521134295 + EqualityComparer<z>.Default.GetHashCode(vHw)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vHf)) * -1521134295 + EqualityComparer<IReadOnlyList<global::o.y>>.Default.GetHashCode(vHA)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vHd)) * -1521134295 + EqualityComparer<Bb>.Default.GetHashCode(vHO)) * -1521134295 + EqualityComparer<Xa>.Default.GetHashCode(vHH)) * -1521134295 + EqualityComparer<Bs>.Default.GetHashCode(vHU)) * -1521134295 + EqualityComparer<IReadOnlyList<WidgetTiles>>.Default.GetHashCode(vHc)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(vHh)) * -1521134295 + EqualityComparer<OverlayItem>.Default.GetHashCode(vHI)) * -1521134295 + EqualityComparer<XA>.Default.GetHashCode(vHu)) * -1521134295 + EqualityComparer<Qj>.Default.GetHashCode(vHS)) * -1521134295 + EqualityComparer<IReadOnlyList<vC>>.Default.GetHashCode(vHK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vHV)) * -1521134295 + EqualityComparer<IReadOnlyList<QP>>.Default.GetHashCode(vHs)) * -1521134295 + EqualityComparer<Xf>.Default.GetHashCode(vHY)) * -1521134295 + EqualityComparer<Xw>.Default.GetHashCode(vHL)) * -1521134295 + EqualityComparer<Xt>.Default.GetHashCode(vHy)) * -1521134295 + EqualityComparer<IReadOnlyList<WW>>.Default.GetHashCode(vHr)) * -1521134295 + EqualityComparer<IReadOnlyList<WX>>.Default.GetHashCode(vHT)) * -1521134295 + EqualityComparer<WM>.Default.GetHashCode(vHq)) * -1521134295 + EqualityComparer<kl>.Default.GetHashCode(vHi)) * -1521134295 + EqualityComparer<CameraState>.Default.GetHashCode(vHb)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vHj)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vHn)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vHJ)) * -1521134295 + EqualityComparer<Xd>.Default.GetHashCode(vHm)) * -1521134295 + EqualityComparer<Xg>.Default.GetHashCode(vHz)) * -1521134295 + EqualityComparer<Xp>.Default.GetHashCode(vHG)) * -1521134295 + EqualityComparer<Func<string, SKImage>>.Default.GetHashCode(vHP)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vUo)) * -1521134295 + EqualityComparer<ClipFilter>.Default.GetHashCode(vUv)) * -1521134295 + EqualityComparer<IReadOnlyList<Qt>>.Default.GetHashCode(vUR)) * -1521134295 + EqualityComparer<XX>.Default.GetHashCode(vUQ)) * -1521134295 + EqualityComparer<Bv>.Default.GetHashCode(vUE)) * -1521134295 + EqualityComparer<IReadOnlyList<WD>>.Default.GetHashCode(vUW)) * -1521134295 + EqualityComparer<Xx>.Default.GetHashCode(vUk)) * -1521134295 + EqualityComparer<XB>.Default.GetHashCode(vUB)) * -1521134295 + EqualityComparer<vW>.Default.GetHashCode(vUX);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is XF)
		{
			return Equals((XF)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(XF P_0)
	{
		if (EqualityComparer<IReadOnlyList<BU>>.Default.Equals(vHl, P_0.vHl) && EqualityComparer<bool>.Default.Equals(vHC, P_0.vHC) && EqualityComparer<IReadOnlyList<kw>>.Default.Equals(vHM, P_0.vHM) && EqualityComparer<float>.Default.Equals(vHD, P_0.vHD) && EqualityComparer<string>.Default.Equals(vHF, P_0.vHF) && EqualityComparer<string>.Default.Equals(vHx, P_0.vHx) && EqualityComparer<IReadOnlyList<Bv>>.Default.Equals(vHp, P_0.vHp) && EqualityComparer<float>.Default.Equals(vHg, P_0.vHg) && EqualityComparer<Xe>.Default.Equals(vHa, P_0.vHa) && EqualityComparer<bool>.Default.Equals(vHe, P_0.vHe) && EqualityComparer<bool>.Default.Equals(vHt, P_0.vHt) && EqualityComparer<z>.Default.Equals(vHw, P_0.vHw) && EqualityComparer<double>.Default.Equals(vHf, P_0.vHf) && EqualityComparer<IReadOnlyList<global::o.y>>.Default.Equals(vHA, P_0.vHA) && EqualityComparer<string>.Default.Equals(vHd, P_0.vHd) && EqualityComparer<Bb>.Default.Equals(vHO, P_0.vHO) && EqualityComparer<Xa>.Default.Equals(vHH, P_0.vHH) && EqualityComparer<Bs>.Default.Equals(vHU, P_0.vHU) && EqualityComparer<IReadOnlyList<WidgetTiles>>.Default.Equals(vHc, P_0.vHc) && EqualityComparer<float?>.Default.Equals(vHh, P_0.vHh) && EqualityComparer<OverlayItem>.Default.Equals(vHI, P_0.vHI) && EqualityComparer<XA>.Default.Equals(vHu, P_0.vHu) && EqualityComparer<Qj>.Default.Equals(vHS, P_0.vHS) && EqualityComparer<IReadOnlyList<vC>>.Default.Equals(vHK, P_0.vHK) && EqualityComparer<string>.Default.Equals(vHV, P_0.vHV) && EqualityComparer<IReadOnlyList<QP>>.Default.Equals(vHs, P_0.vHs) && EqualityComparer<Xf>.Default.Equals(vHY, P_0.vHY) && EqualityComparer<Xw>.Default.Equals(vHL, P_0.vHL) && EqualityComparer<Xt>.Default.Equals(vHy, P_0.vHy) && EqualityComparer<IReadOnlyList<WW>>.Default.Equals(vHr, P_0.vHr) && EqualityComparer<IReadOnlyList<WX>>.Default.Equals(vHT, P_0.vHT) && EqualityComparer<WM>.Default.Equals(vHq, P_0.vHq) && EqualityComparer<kl>.Default.Equals(vHi, P_0.vHi) && EqualityComparer<CameraState>.Default.Equals(vHb, P_0.vHb) && EqualityComparer<bool>.Default.Equals(vHj, P_0.vHj) && EqualityComparer<string>.Default.Equals(vHn, P_0.vHn) && EqualityComparer<string>.Default.Equals(vHJ, P_0.vHJ) && EqualityComparer<Xd>.Default.Equals(vHm, P_0.vHm) && EqualityComparer<Xg>.Default.Equals(vHz, P_0.vHz) && EqualityComparer<Xp>.Default.Equals(vHG, P_0.vHG) && EqualityComparer<Func<string, SKImage>>.Default.Equals(vHP, P_0.vHP) && EqualityComparer<float>.Default.Equals(vUo, P_0.vUo) && EqualityComparer<ClipFilter>.Default.Equals(vUv, P_0.vUv) && EqualityComparer<IReadOnlyList<Qt>>.Default.Equals(vUR, P_0.vUR) && EqualityComparer<XX>.Default.Equals(vUQ, P_0.vUQ) && EqualityComparer<Bv>.Default.Equals(vUE, P_0.vUE) && EqualityComparer<IReadOnlyList<WD>>.Default.Equals(vUW, P_0.vUW) && EqualityComparer<Xx>.Default.Equals(vUk, P_0.vUk) && EqualityComparer<XB>.Default.Equals(vUB, P_0.vUB))
		{
			return EqualityComparer<vW>.Default.Equals(vUX, P_0.vUX);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out IReadOnlyList<BU> P_0, out bool P_1, out IReadOnlyList<kw> P_2, out float P_3, out string? ClipboardCurrent, out string? ClipboardCopied, out IReadOnlyList<Bv> P_6, out float P_7, out Xe P_8, out bool P_9, out bool P_10, out z P_11, out double P_12, out IReadOnlyList<y> P_13, out string P_14, out Bb P_15, out Xa P_16, out Bs P_17, out IReadOnlyList<WidgetTiles> P_18, out float? P_19, out OverlayItem P_20, out XA P_21, out Qj P_22, out IReadOnlyList<vC> P_23, out string P_24, out IReadOnlyList<QP> P_25, out Xf P_26, out Xw P_27, out Xt P_28, out IReadOnlyList<WW> P_29, out IReadOnlyList<WX> P_30, out WM P_31, out kl? CameraFrame, out CameraState P_33, out bool P_34, out string P_35, out string P_36, out Xd P_37, out Xg P_38, out Xp P_39, out Func<string, SKImage?>? ShelfThumbnail, out float P_41, out ClipFilter P_42, out IReadOnlyList<Qt>? Snippets, out XX P_44, out Bv? NoticeOpen, out IReadOnlyList<WD>? PrivacyApps, out Xx P_47, out XB P_48, out vW? ShelfSelect)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		ClipboardCurrent = QUB;
		ClipboardCopied = QUX;
		P_6 = k();
		P_7 = B();
		P_8 = X();
		P_9 = Z();
		P_10 = N();
		P_11 = l();
		P_12 = C();
		P_13 = M();
		P_14 = D();
		P_15 = F();
		P_16 = x();
		P_17 = p();
		P_18 = g();
		P_19 = a();
		P_20 = e();
		P_21 = t();
		P_22 = w();
		P_23 = f();
		P_24 = A();
		P_25 = d();
		P_26 = O();
		P_27 = H();
		P_28 = U();
		P_29 = c();
		P_30 = h();
		P_31 = I();
		CameraFrame = QUZ;
		P_33 = S();
		P_34 = K();
		P_35 = V();
		P_36 = s();
		P_37 = Y();
		P_38 = L();
		P_39 = y();
		ShelfThumbnail = QUN;
		P_41 = T();
		P_42 = q();
		Snippets = QUl;
		P_44 = b();
		NoticeOpen = QUC;
		PrivacyApps = QUM;
		P_47 = J();
		P_48 = m();
		ShelfSelect = QUD;
	}
}
public  struct Xf(bool P_0, string P_1, bool[][] P_2, int P_3, int P_4, string P_5 = "", bool P_6 = false, bool P_7 = false) : IEquatable<Xf>
{
	[CompilerGenerated]
	private  bool vcQ = P_0;

	[CompilerGenerated]
	private  string vcE = P_1;

	[CompilerGenerated]
	private  bool[][] vcW = P_2;

	[CompilerGenerated]
	private  int vck = P_3;

	[CompilerGenerated]
	private  int vcB = P_4;

	[CompilerGenerated]
	private  string vcX = P_5;

	[CompilerGenerated]
	private  bool vcZ = P_6;

	[CompilerGenerated]
	private  bool vcN = P_7;

	public static readonly Xf vcl = new Xf(false, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Array.Empty<bool[]>(), 0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	[SpecialName]
	[CompilerGenerated]
	public bool o()
	{
		return vcQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vcQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vcE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vcE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool[][] R()
	{
		return vcW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool[][] P_0)
	{
		vcW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return vck;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vck = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E()
	{
		return vcB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		vcB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return vcX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vcX = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool k()
	{
		return vcZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(bool P_0)
	{
		vcZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool B()
	{
		return vcN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vcN = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkK());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
		if (o(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o(StringBuilder P_0)
	{
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkV());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ny());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gx());
		P_0.Append(R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vWt());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vks());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fx());
		P_0.Append((object?)W());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkY());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkL());
		P_0.Append(B().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xf P_0, Xf P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xf P_0, Xf P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((EqualityComparer<bool>.Default.GetHashCode(vcQ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vcE)) * -1521134295 + EqualityComparer<bool[][]>.Default.GetHashCode(vcW)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vck)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vcB)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vcX)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vcZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vcN);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xf)
		{
			return Equals((Xf)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xf P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(vcQ, P_0.vcQ) && EqualityComparer<string>.Default.Equals(vcE, P_0.vcE) && EqualityComparer<bool[][]>.Default.Equals(vcW, P_0.vcW) && EqualityComparer<int>.Default.Equals(vck, P_0.vck) && EqualityComparer<int>.Default.Equals(vcB, P_0.vcB) && EqualityComparer<string>.Default.Equals(vcX, P_0.vcX) && EqualityComparer<bool>.Default.Equals(vcZ, P_0.vcZ))
		{
			return EqualityComparer<bool>.Default.Equals(vcN, P_0.vcN);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out bool P_0, out string P_1, out bool[][] P_2, out int P_3, out int P_4, out string P_5, out bool P_6, out bool P_7)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
		P_6 = k();
		P_7 = B();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel;
using NotchPixel.Taskbar;
using Q;
using R;
using SkiaSharp;
using X;
using Z;
using v;

namespace W;

internal sealed class WT : IDisposable
{
	[CompilerGenerated]
	private sealed class o
	{
		public WT ReR;

		public Func<vi, bool> ReQ;

		internal bool o__dup100408(int P_0)
		{
			return ReQ(ReR.nB.v()[P_0].o());
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public WT ReE;

		public WJ ReW;

		public Wb Rek;

		internal void o(SKCanvas P_0)
		{
			P_0.Save();
			P_0.Translate(0f, ReE.KfSlideAnim.v() * ReE.E());
			ReE.QOT.o__dup100740(P_0, ReE.E(), ReE.N(), ReE.l(), ReW, ReE.nB, ReE.jG.v(), ReE.jH.v(), Rek, ReE.nG);
			P_0.Restore();
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public vj ReB;

		public WT ReX;

		internal string o(int P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
			defaultInterpolatedStringHandler.AppendFormatted(ReB.v()[P_0].o().o());
			defaultInterpolatedStringHandler.AppendFormatted(ReB.v()[P_0].o().R());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vch());
			defaultInterpolatedStringHandler.AppendFormatted(ReX.o__dup100402(P_0));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	private const double jm = 0.45;

	private readonly XS jz;

	private readonly RK jG;

	private readonly RK jH;

	private Xq? jP;

	private XI? no;

	private Zu nv;

	private int nR;

	private int nQ;

	private int nE;

	private int nW;

	private int nk;

	private vj nB;

	private int nX;

	private int nZ;

	private double nN;

	private bool nl;

	private bool nC;

	private bool nM;

	private bool nD;

	private bool nF;

	private long KfCovAt;

	private bool KfCovValue;

	private int KfCovX;

	private int KfCovY;

	private int KfCovW;

	private int KfCovH;

	private double nx;

	private const float KfSlideMax = 48f;

	private readonly RK KfSlideAnim;

	private double KfAnimTime;

	private bool KfWindowShown = true;

	private const float np = 80f;

	private const int ng = 2;

	private int na;

	private IslandShape nG = IslandShape.Notch;

	[CompilerGenerated]
	private readonly ZM ne;

	[CompilerGenerated]
	private readonly Wi nt;

	[CompilerGenerated]
	private float nw;

	[CompilerGenerated]
	private bool nf;

	[CompilerGenerated]
	private Action<Wr>? nA;

	[CompilerGenerated]
	private Func<vi, bool>? nd;

	[CompilerGenerated]
	private Action<int, int>? nO;

	private const float nH = 8f;

	private float nU;

	private bool nc;

	private float nh;

	private int[] nI;

	private int nu;

	[CompilerGenerated]
	private Action? nS;

	private bool nK;

	private const float nV = 40f;

	private const long ns = 1000L;

	private long nY;

	private string? nL;

	private double ny;

	[CompilerGenerated]
	private nint nr;

	[CompilerGenerated]
	private nint nT;

	private nint nq;

	private long ni;

	private const long nb = 2000L;

	private long nj;

	public string QOy => jz.X();

	public ZM QOr
	{
		[CompilerGenerated]
		get
		{
			return ne;
		}
	}

	public Wi QOT
	{
		[CompilerGenerated]
		get
		{
			return nt;
		}
	}

	[SpecialName]
	public bool v__dup100379()
	{
		return jz.h();
	}

	[SpecialName]
	[CompilerGenerated]
	public float E()
	{
		return nw;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100387(float P_0)
	{
		nw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool W()
	{
		return nf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100388(bool P_0)
	{
		nf = P_0;
	}

	[SpecialName]
	public bool k()
	{
		if (!KfSlideAnim.Q())
		{
			return true;
		}
		if (!jG.Q() || !jH.Q())
		{
			return !nM;
		}
		return false;
	}

	[SpecialName]
	public bool B()
	{
		if (nX < 0)
		{
			return nZ >= 0;
		}
		return true;
	}

	[SpecialName]
	public bool X()
	{
		return nM && KfSlideAnim.Q();
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100389(Action<Wr>? P_0)
	{
		Action<Wr> action = nA;
		Action<Wr> action2;
		do
		{
			action2 = action;
			Action<Wr> value = (Action<Wr>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref nA, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100380(Action<Wr>? P_0)
	{
		Action<Wr> action = nA;
		Action<Wr> action2;
		do
		{
			action2 = action;
			Action<Wr> value = (Action<Wr>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref nA, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public Func<vi, bool>? Z()
	{
		return nd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100390(Func<vi, bool>? P_0)
	{
		nd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100391(Action<int, int>? P_0)
	{
		Action<int, int> action = nO;
		Action<int, int> action2;
		do
		{
			action2 = action;
			Action<int, int> value = (Action<int, int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref nO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100381(Action<int, int>? P_0)
	{
		Action<int, int> action = nO;
		Action<int, int> action2;
		do
		{
			action2 = action;
			Action<int, int> value = (Action<int, int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref nO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100392(Action? P_0)
	{
		Action action = nS;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref nS, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100382(Action? P_0)
	{
		Action action = nS;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref nS, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	private float N()
	{
		return (float)nE / E();
	}

	[SpecialName]
	private float l()
	{
		return (float)nW / E();
	}

	public void o__dup100393(Zu P_0, bool P_1 = false, IslandShape P_2 = IslandShape.Notch)
	{
		nG = P_2;
		nv = P_0;
		nD = P_1;
		o__dup100387((float)ZV.o__dup100930(in P_0, 96u) / 96f);
		nk = (int)MathF.Round(46f * E());
		nE = P_0.vrm.o();
		nW = (int)MathF.Round(84f * E());
		nR = P_0.vrm.vrd;
		nQ = P_0.vrm.vrU - nW;
		QOr.o(nR, nQ, nE, nW);
		QOr.F();
		QOr.o((int num, int num2) => o__dup100400((float)num / E(), (float)num2 / E()));
		QOr.o(f);
		QOr.R(t);
		QOr.o((Action<bool>?)Q);
		QOr.o((nint num) =>
		{
			if (!ZJ.E(num))
			{
				num = p();
			}
			nint num2 = num;
			long tickCount = Environment.TickCount64;
			nq = num2;
			ni = tickCount;
			if (ZJ.o())
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eA());
				defaultInterpolatedStringHandler.AppendFormatted(ZJ.R(num));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
				defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		});
		QOr.E(d);
		QOr.N(() =>
		{
			nS?.Invoke();
		});
		jP = new Xq(QOr.o());
		QOr.v(jP.o__dup102068());
		QOr.o((Action<int, nint>?)o__dup100394);
		M();
		jz.o__dup102354(QOr.o(), nE, nW);
	}

	public void o__dup100408(IslandShape P_0)
	{
		if (nG != P_0)
		{
			nG = P_0;
			o__dup100388(true);
		}
	}

	public void C()
	{
		jP?.Dispose();
	}

	public void M()
	{
		if (nD)
		{
			jP?.Dispose();
			nQ = nv.vrm.vrU - nW;
			QOr.v(nR, nQ, nE, nW);
			no?.o__dup101111(nR, nQ, nE, nW);
		}
		else
		{
			nQ = jP.o__dup102069(nv.vrm, nk).vrU - nW;
			QOr.v(nR, nQ, nE, nW);
			no?.o__dup101111(nR, nQ, nE, nW);
		}
	}

	private void o__dup100394(int P_0, nint P_1)
	{
		if (P_0 == 1)
		{
			M();
		}
	}

	public void v__dup100383(bool P_0)
	{
		if (nC != P_0)
		{
			nC = P_0;
			D();
		}
	}

	public void R__dup100405(bool P_0)
	{
		if (nD != P_0)
		{
			nD = P_0;
			nF = false;
			WA.o__dup100001(P_0 ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.el() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eN());
			M();
			D();
		}
	}

	private void D()
	{
		if (nC != nK)
		{
			nK = nC;
			WA.o__dup100001(nC ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eM() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eC());
		}
		bool flag = nC || vI.o(nD, nF, ny - nx);
		if (flag != nM)
		{
			nM = flag;
			if (flag)
			{
				QOr.E(true);
				if (nC)
				{
					KfSlideAnim.Q(KfSlideMax);
					KfHideWindow();
				}
				else
				{
					KfSlideAnim.R(KfSlideMax);
				}
			}
			else
			{
				KfSlideAnim.R(0f);
				if (!KfWindowShown)
				{
					KfWindowShown = true;
					QOr.Q(true);
				}
			}
			if (no != null)
			{
				no.v__dup101119(flag);
			}
			if (flag)
			{
				t();
			}
			o__dup100388(true);
		}
		else if (flag && nC && KfWindowShown)
		{
			KfSlideAnim.Q(KfSlideMax);
			KfHideWindow();
		}
	}

	private void KfHideWindow()
	{
		QOr.E(true);
		if (KfWindowShown)
		{
			KfWindowShown = false;
			QOr.Q(false);
		}
	}

	public void F()
	{
		Xn.o(QOr.o());
	}

	public void o__dup100395(bool P_0, double P_1)
	{
		if (P_0 && no == null)
		{
			XI xI = new XI(nR, nQ, nE, nW);
			xI.o__dup101107(true);
			xI.v__dup101119(nM);
			no = xI;
			no.o__dup101108(() =>
			{
				o__dup100388(true);
				QOr.M();
			});
			Xn.o(QOr.o(), true);
		}
		else if (!P_0 && no != null)
		{
			no.Dispose();
			no = null;
			Xn.o(QOr.o(), false);
			o__dup100388(true);
		}
		if (no != null)
		{
			no.R__dup101123(P_1);
			no.o__dup101112(x());
		}
	}

	private (int X, int Y, int W, int H)? x()
	{
		long tickCount = Environment.TickCount64;
		if (!jG.Q())
		{
			nY = tickCount + 1000;
		}
		if (tickCount < nY)
		{
			return null;
		}
		SKRect sKRect = e();
		int num = (int)MathF.Ceiling(3f * Xu.o().v());
		return Qc.o((Left: nR + (int)(sKRect.Left * E()), Top: nQ + (int)(sKRect.Top * E()), Right: nR + (int)MathF.Ceiling(sKRect.Right * E()), Bottom: nQ + nW), (X: nR, Y: nQ, W: nE, H: nW), (int)MathF.Ceiling(40f * E()) + num, num + 2);
	}

	public void o__dup100396(vj P_0)
	{
		bool flag = nB.v().Count == 0;
		nB = P_0;
		float appWidth = Wi.TaskbarAppPillWidth(P_0);
		float systemWidth = Wi.TaskbarSystemPillWidth(P_0);
		jG.R(appWidth);
		jH.R(systemWidth);
		if (flag)
		{
			jG.Q(appWidth);
			jH.Q(systemWidth);
		}
		if (nX >= P_0.v().Count)
		{
			t();
		}
		o__dup100388(true);
		if (ZJ.o() && P_0.v().Count > 0)
		{
			string text = string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), Enumerable.Range(0, P_0.v().Count).Select((int num) =>
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
				defaultInterpolatedStringHandler.AppendFormatted(P_0.v()[num].o().o());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.v()[num].o().R());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vch());
				defaultInterpolatedStringHandler.AppendFormatted(o__dup100402(num));
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}));
			if (text != nL)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eD() + (nL = text));
			}
		}
	}

	public void v__dup100384(float P_0)
	{
		if (!jG.Q() || !jH.Q())
		{
			jG.E(P_0);
			jH.E(P_0);
			o__dup100388(true);
		}
	}

	public bool o__dup100397(double P_0, bool P_1)
	{
		ny = P_0;
		double kfDt = P_0 - KfAnimTime;
		KfAnimTime = P_0;
		if (kfDt > 0.0)
		{
			KfSlideAnim.E((float)Math.Min(kfDt, 0.25));
		}
		if (nM && KfWindowShown && KfSlideAnim.Q())
		{
			KfHideWindow();
		}
		if (nC)
		{
			return false;
		}
		ZV.o__dup100907(out ZU zU);
		if (nD)
		{
			o__dup100398(zU, P_0);
			if (nM)
			{
				if (zU.vrA >= nv.vrm.vrU - nW * 2 && zU.vrf >= nR)
				{
					return zU.vrf < nR + nE;
				}
				return false;
			}
		}
		if (nM)
		{
			return false;
		}
		if (P_1 && QOr.R(0))
		{
			QOr.C();
		}
		nint num = ZJ.v();
		if (num != 0)
		{
			v__dup100385(num);
		}
		float num2 = (float)(zU.vrf - nR) / E();
		float num3 = (float)(zU.vrA - nQ) / E();
		bool flag = o__dup100400(num2, num3);
		QOr.E(!flag && nZ < 0);
		if (flag && nZ < 0)
		{
			v__dup100386(num2, num3);
		}
		if (!flag && nZ < 0 && nX >= 0 && !QOr.k())
		{
			t();
		}
		if (nX >= 0 && !nl && P_0 - nN >= 0.45)
		{
			nl = true;
			o__dup100388(true);
		}
		if (zU.vrA >= nQ - 40 && zU.vrf >= nR)
		{
			return zU.vrf < nR + nE;
		}
		return false;
	}

	private static bool KfShellClass(string P_0)
	{
		switch (P_0)
		{
		case "Progman":
		case "WorkerW":
		case "Shell_TrayWnd":
		case "Shell_SecondaryTrayWnd":
		case "Button":
		case "ControlCenterWindow":
		case "ApplicationManager_ImmersiveShellWindow":
		case "MultitaskingViewFrame":
		case "ForegroundStaging":
		case "Windows.UI.Composition.DesktopWindowContentBridge":
		case "XamlExplorerHostIslandWindow":
		case "DV2ControlHost":
		case "tooltips_class32":
		case "#32768":
			return true;
		default:
			return false;
		}
	}

	private static long KfUnionArea(List<(int L, int T, int R, int B)> P_0)
	{
		if (P_0.Count < 2)
		{
			return 0L;
		}
		int[] array = new int[P_0.Count * 2];
		for (int i = 0; i < P_0.Count; i++)
		{
			array[i * 2] = P_0[i].L;
			array[i * 2 + 1] = P_0[i].R;
		}
		Array.Sort(array);
		long num = 0L;
		List<(int, int)> list = new List<(int, int)>(P_0.Count);
		for (int j = 0; j < array.Length - 1; j++)
		{
			int num2 = array[j];
			int num3 = array[j + 1];
			if (num3 <= num2)
			{
				continue;
			}
			list.Clear();
			for (int k = 0; k < P_0.Count; k++)
			{
				if (P_0[k].L <= num2 && P_0[k].R >= num3)
				{
					list.Add((P_0[k].T, P_0[k].B));
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			list.Sort();
			int num4 = list[0].Item1;
			int num5 = list[0].Item2;
			long num6 = 0L;
			for (int l = 1; l < list.Count; l++)
			{
				if (list[l].Item1 > num5)
				{
					num6 += num5 - num4;
					num4 = list[l].Item1;
					num5 = list[l].Item2;
				}
				else if (list[l].Item2 > num5)
				{
					num5 = list[l].Item2;
				}
			}
			num6 += num5 - num4;
			num += num6 * (num3 - num2);
		}
		return num;
	}

	private bool KfCovering()
	{
		long tickCount = Environment.TickCount64;
		Zc vrm = nv.vrm;
		if (KfCovAt != 0 && tickCount >= KfCovAt && tickCount - KfCovAt < 110 && KfCovX == vrm.vrd && KfCovY == vrm.vrO && KfCovW == vrm.vrH && KfCovH == vrm.vrU)
		{
			return KfCovValue;
		}
		KfCovAt = tickCount;
		KfCovX = vrm.vrd;
		KfCovY = vrm.vrO;
		KfCovW = vrm.vrH;
		KfCovH = vrm.vrU;
		List<(int L, int T, int R, int B)> list = new List<(int, int, int, int)>(8);
		uint myPid = (uint)Environment.ProcessId;
		ZV.o__dup100940(delegate(nint P_0, nint P_1)
		{
			if (P_0 == 0 || !ZV.F(P_0) || ZV.x(P_0) || ZV.p(P_0))
			{
				return true;
			}
			if (((long)ZV.R__dup100977(P_0, -20) & 0x80L) != 0L)
			{
				return true;
			}
			if (ZV.E__dup100988(P_0, 4u) != 0)
			{
				return true;
			}
			ZV.v__dup100970(P_0, out uint num);
			if (num == myPid)
			{
				return true;
			}
			char[] array = new char[128];
			int num2 = ZV.o__dup100943(P_0, array, array.Length);
			string text = (num2 > 0) ? new string(array, 0, num2) : string.Empty;
			if (KfShellClass(text))
			{
				return true;
			}
			if (ZV.v__dup100972(P_0, 14u, out int num3, 4) == 0 && num3 != 0)
			{
				return true;
			}
			if (!ZV.o__dup100941(P_0, out Zc zc))
			{
				return true;
			}
			int num4 = Math.Max(zc.vrd, vrm.vrd);
			int num5 = Math.Max(zc.vrO, vrm.vrO);
			int num6 = Math.Min(zc.vrH, vrm.vrH);
			int num7 = Math.Min(zc.vrU, vrm.vrU);
			if (num6 <= num4 || num7 <= num5)
			{
				return true;
			}
			list.Add((num4, num5, num6, num7));
			return true;
		}, 0);
		bool flag = false;
		long num8 = (long)vrm.o() * (long)vrm.v();
		if (list.Count >= 2 && num8 > 0L)
		{
			flag = KfUnionArea(list) * 100L >= num8 * 93L;
		}
		KfCovValue = flag;
		return flag;
	}

	private SKRect KfHoverRect()
	{
		SKRect sKRect = Wi.TaskbarAppPillRect(N(), l(), jG.v(), jH.v(), E());
		if (jH.v() > 0f)
		{
			return SKRect.Union(sKRect, Wi.TaskbarSystemPillRect(N(), l(), jH.v(), E()));
		}
		return sKRect;
	}

	private void o__dup100398(ZU P_0, double P_1)
	{
		nint num = ZJ.v();
		nF = (num != 0 && ZV.p(num) && o__dup100399(num)) || KfCovering();
		bool flag = num == 0 && ZV.k__dup100993() != 0;
		SKRect sKRect = KfHoverRect();
		float num2 = 80f * E();
		bool num3 = (float)P_0.vrf >= (float)nR + sKRect.Left * E() - num2 && (float)P_0.vrf <= (float)nR + sKRect.Right * E() + num2;
		int vrU = nv.vrm.vrU;
		int num4 = Math.Max(2, (int)MathF.Round(2f * E()));
		bool flag2 = P_0.vrA >= vrU - num4 && P_0.vrA < vrU && P_0.vrf >= nR && P_0.vrf < nR + nE;
		bool flag3 = num3 && (float)P_0.vrA >= (float)(vrU - nW) && P_0.vrA < vrU;
		if ((vI.o(!nM, flag2, flag3) || B()) | flag)
		{
			nx = P_1;
		}
		D();
	}

	private bool o__dup100399(nint P_0)
	{
		Zu zu = new Zu
		{
			vrJ = (uint)Marshal.SizeOf<Zu>()
		};
		if (ZV.o__dup100915(ZV.W__dup100991(P_0, 2u), ref zu) && zu.vrm.vrd == nv.vrm.vrd)
		{
			return zu.vrm.vrO == nv.vrm.vrO;
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint p()
	{
		return nr;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup100385(nint P_0)
	{
		nr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public nint g()
	{
		return nT;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R__dup100406(nint P_0)
	{
		nT = P_0;
	}

	private void a()
	{
		ZV.o__dup100907(out ZU zU);
		v__dup100386((float)(zU.vrf - nR) / E(), (float)(zU.vrA - nQ) / E());
	}

	private SKRect e()
	{
		SKRect sKRect = Wi.TaskbarAppPillRect(N(), l(), jG.v(), jH.v(), E());
		if (Wi.TaskbarAppSlotCount(nB) < nB.v().Count)
		{
			return SKRect.Union(sKRect, Wi.TaskbarSystemPillRect(N(), l(), jH.v(), E()));
		}
		return sKRect;
	}

	private bool o__dup100400(float P_0, float P_1)
	{
		if (nM)
		{
			return false;
		}
		float num = E();
		SKRect sKRect = Wi.TaskbarAppPillRect(N(), l(), jG.v(), jH.v(), num);
		if (P_1 >= sKRect.Top && P_1 <= sKRect.Bottom && P_0 >= sKRect.Left && P_0 <= sKRect.Right)
		{
			return true;
		}
		if (Wi.TaskbarAppSlotCount(nB) < nB.v().Count)
		{
			SKRect sKRect2 = Wi.TaskbarSystemPillRect(N(), l(), jH.v(), num);
			if (P_1 >= sKRect2.Top && P_1 <= sKRect2.Bottom && P_0 >= sKRect2.Left)
			{
				return P_0 <= sKRect2.Right;
			}
		}
		return false;
	}

	private void v__dup100386(float P_0, float P_1)
	{
		float num = E();
		int num2 = -1;
		SKRect sKRect = Wi.TaskbarAppPillRect(N(), l(), jG.v(), jH.v(), num);
		int num3 = Wi.TaskbarAppSlotCount(nB);
		if (P_1 >= sKRect.Top && P_1 <= sKRect.Bottom && P_0 >= sKRect.Left && P_0 <= sKRect.Right)
		{
			num2 = vn.o(nB, P_0 - sKRect.Left);
			if (num2 >= num3)
			{
				num2 = -1;
			}
		}
		else
		{
			if (num3 < nB.v().Count)
			{
				SKRect sKRect2 = Wi.TaskbarSystemPillRect(N(), l(), jH.v(), num);
				float num4 = P_0 - sKRect2.Left;
				if (P_1 >= sKRect2.Top && P_1 <= sKRect2.Bottom && num4 >= 10f && num4 < sKRect2.Width - 10f)
				{
					num2 = vn.o(nB, num4 + nB.v()[num3].v() - 10f);
					if (num2 < num3)
					{
						num2 = -1;
					}
				}
			}
		}
		if (num2 != nX)
		{
			nX = num2;
			nN = ny;
			nl = false;
			o__dup100388(true);
		}
	}

	private void t()
	{
		if (nX >= 0 || nZ >= 0)
		{
			nX = (nZ = -1);
			nc = false;
			nl = false;
			o__dup100388(true);
		}
	}

	[SpecialName]
	private float w()
	{
		return Wi.TaskbarAppPillLeft(N(), jG.v(), jH.v(), E());
	}

	private void f()
	{
		float num = (float)QOr.W().vrf / E();
		if (nZ < 0 || !R__dup100407(num - w()))
		{
			v__dup100386(num, (float)QOr.W().vrA / E());
		}
	}

	private bool R__dup100407(float P_0)
	{
		if (!nc)
		{
			if (!(MathF.Abs(P_0 - nU) < 8f))
			{
				Func<vi, bool> ReQ = Z();
				if (ReQ != null && nZ < nB.v().Count && ReQ(nB.v()[nZ].o()))
				{
					nI = (from index in Enumerable.Range(0, nB.v().Count)
						where ReQ(nB.v()[index].o())
						select index).ToArray();
					if (nI.Length < 2 || Array.IndexOf(nI, nZ) < 0)
					{
						return false;
					}
					nc = true;
					nl = false;
					nN = double.MaxValue;
					goto IL_016d;
				}
			}
			return false;
		}
		goto IL_016d;
		IL_016d:
		nh = P_0;
		nu = vK.o__dup452(nB, nI, P_0);
		o__dup100388(true);
		return true;
	}

	private IReadOnlyDictionary<int, float>? A()
	{
		if (!nc || nZ < 0)
		{
			return null;
		}
		int num = Array.IndexOf(nI, nZ);
		if (num < 0)
		{
			return null;
		}
		IReadOnlyList<int> readOnlyList = vK.o__dup453(nI, num, nu);
		Dictionary<int, float> dictionary = new Dictionary<int, float>(readOnlyList.Count);
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList[i] != nZ)
			{
				dictionary[readOnlyList[i]] = nB.v()[nI[i]].v();
			}
		}
		float num2 = nB.v()[nZ].o().v();
		dictionary[nZ] = Math.Clamp(nh - num2 / 2f, nB.v()[nI[0]].v(), nB.v()[nI[^1]].v());
		return dictionary;
	}

	private void Q(bool P_0)
	{
		if (P_0)
		{
			a();
			if (nX < 0)
			{
				return;
			}
			bool flag = ni != 0L && Environment.TickCount64 - ni <= 2000;
			R__dup100406((flag && ZJ.E(nq)) ? nq : 0);
			if (ZJ.o())
			{
				nint num = ZV.k__dup100993();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(80, 6);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eF());
				defaultInterpolatedStringHandler.AppendFormatted(nX);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ex());
				string value;
				if (ni != 0L)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(7, 1);
					defaultInterpolatedStringHandler2.AppendFormatted(Environment.TickCount64 - ni);
					defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ep());
					value = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				else
				{
					value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg();
				}
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ea());
				defaultInterpolatedStringHandler.AppendFormatted(ZJ.R(num));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
				defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ee());
				defaultInterpolatedStringHandler.AppendFormatted(ZJ.R(p()));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
				defaultInterpolatedStringHandler.AppendFormatted(p(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			ni = 0L;
			nZ = nX;
			nc = false;
			ZV.o__dup100907(out ZU zU);
			nU = (float)(zU.vrf - nR) / E() - w();
			QOr.x();
			o__dup100401(nZ, TaskbarButton.Left, true);
		}
		else
		{
			int num2 = nZ;
			bool flag2 = nc;
			nZ = -1;
			nc = false;
			ZM.p();
			if (flag2)
			{
				int num3 = Array.IndexOf(nI, num2);
				if (num3 >= 0 && num3 != nu)
				{
					nO?.Invoke(num3, nu);
				}
				a();
			}
			else if (num2 >= 0 && num2 == nX)
			{
				o__dup100401(num2, TaskbarButton.Left, false);
			}
		}
		nl = false;
		nN = double.MaxValue;
		o__dup100388(true);
	}

	private void d()
	{
		a();
		if (nX >= 0)
		{
			o__dup100401(nX, TaskbarButton.Right, true);
			o__dup100401(nX, TaskbarButton.Right, false);
		}
	}

	private void o__dup100401(int P_0, TaskbarButton P_1, bool P_2)
	{
		if (P_0 >= 0 && P_0 < nB.v().Count)
		{
			nA?.Invoke(new Wr(nB.v()[P_0].o(), P_1, P_2, o__dup100402(P_0)));
		}
	}

	[SpecialName]
	public SKRectI O()
	{
		return new SKRectI(nR, nQ + nW - nk, nR + nE, nQ + nW);
	}

	public SKRectI o__dup100402(int P_0)
	{
		vb vb2 = nB.v()[P_0];
		SKRect sKRect = e();
		float num = E();
		float num2 = Wi.TaskbarAppPillLeft(N(), jG.v(), jH.v(), num);
		if (P_0 >= Wi.TaskbarAppSlotCount(nB))
		{
			num2 = Wi.TaskbarSystemPillLeft(N(), jH.v(), num);
		}
		float num3 = num2 + Wi.TaskbarSlotOffset(nB, P_0);
		return SKRectI.Round(new SKRect((float)nR + num3 * num, (float)nQ + sKRect.Top * num, (float)nR + (num3 + vb2.o().v()) * num, (float)nQ + sKRect.Bottom * num));
	}

	[SpecialName]
	public vi? H()
	{
		if (!nl || nX < 0 || nX >= nB.v().Count)
		{
			return null;
		}
		return nB.v()[nX].o();
	}

	public void o__dup100403(WJ P_0, string? label)
	{
		o__dup100388(false);
		if (nM && KfSlideAnim.Q())
		{
			return;
		}
		using Xh xh = no?.k() ?? default(Xh);
		QOT.QOq = xh.o();
		QOT.o__dup100734(new SKPointI(nR, nQ));
		Wb wb = new Wb(nX, nZ, nc ? null : label, U());
		wb.R(nc ? nZ : (-1));
		wb.o(A());
		Wb Rek = wb;
		jz.o__dup102350(QOT.R());
		try
		{
			jz.v((SKCanvas sKCanvas) =>
			{
				sKCanvas.Save();
				sKCanvas.Translate(0f, KfSlideAnim.v() * E());
				QOT.o__dup100740(sKCanvas, E(), N(), l(), P_0, nB, jG.v(), jH.v(), Rek, nG);
				sKCanvas.Restore();
			});
			na = 0;
			if (jz.h())
			{
				o__dup100388(true);
			}
		}
		catch (Exception ex)
		{
			o__dup100388(true);
			if (jz.t())
			{
				c();
			}
			else if (++na == 1)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.et() + ex.Message);
			}
		}
		finally
		{
			QOT.QOq = null;
		}
	}

	private float U()
	{
		if (nX < 0 || nX >= nB.v().Count)
		{
			return 0f;
		}
		vb vb2 = nB.v()[nX];
		float num = E();
		float num2 = Wi.TaskbarAppPillLeft(N(), jG.v(), jH.v(), num);
		if (nX >= Wi.TaskbarAppSlotCount(nB))
		{
			num2 = Wi.TaskbarSystemPillLeft(N(), jH.v(), num);
		}
		return num2 + Wi.TaskbarSlotOffset(nB, nX) + vb2.o().v() / 2f;
	}

	private void c()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount < nj)
		{
			return;
		}
		nj = tickCount + 1000;
		try
		{
			jz.f();
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ew());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ef() + ex.Message);
		}
	}

	public void h()
	{
		jz.w();
	}

	public bool I()
	{
		if (!jz.t())
		{
			return false;
		}
		c();
		o__dup100388(true);
		return true;
	}

	public void Dispose()
	{
		jP?.Dispose();
		no?.Dispose();
		Xn.v(QOr.o());
		jz.Dispose();
		QOr.Dispose();
	}

	public WT()
	{
		XS xS = new XS();
		xS.R(true);
		xS.Q(true);
		jz = xS;
		jG = new RK(Rs.BS);
		jH = new RK(Rs.BS);
		nB = vn.o(Array.Empty<vi>());
		nX = -1;
		nZ = -1;
		nN = double.MaxValue;
		nx = double.MinValue;
		KfSlideAnim = new RK(Rs.o(0.34f, 0.9f), KfSlideMax);
		ZM zM = new ZM();
		zM.R(false);
		ne = zM;
		nt = new Wi();
		nw = 1f;
		nf = true;
		nI = Array.Empty<int>();
		
	}

	[CompilerGenerated]
	private bool o__dup100404(int P_0, int P_1)
	{
		return o__dup100400((float)P_0 / E(), (float)P_1 / E());
	}

	[CompilerGenerated]
	private void Q(nint P_0)
	{
		if (!ZJ.E(P_0))
		{
			P_0 = p();
		}
		nint num = P_0;
		long tickCount = Environment.TickCount64;
		nq = num;
		ni = tickCount;
		if (ZJ.o())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eA());
			defaultInterpolatedStringHandler.AppendFormatted(ZJ.R(P_0));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	[CompilerGenerated]
	private void u()
	{
		nS?.Invoke();
	}

	[CompilerGenerated]
	private void S()
	{
		o__dup100388(true);
		QOr.M();
	}
}

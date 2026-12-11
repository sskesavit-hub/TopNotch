using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using N;
using SkiaSharp;
using W;
using X;
using Z;

namespace B;

internal abstract class BS : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RyB = new o();

		public static Action RyX;

		public static Func<Zu, Zc> RyZ;

		internal void o__dup101042()
		{
		}

		internal Zc o__dup101043(Zu P_0)
		{
			return P_0.vrz;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public BS RyN;

		public bool Ryl;

		public double RyC;

		internal void o()
		{
			RyN.vNb = Ryl;
			RyN.vNj = RyC;
			RyN.l();
			if (RyN.vNm)
			{
				RyN.e();
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public BS RyM;

		public Zc? RyD;

		internal void o()
		{
			Zc? vNn = RyM.vNn;
			if (!vNn.HasValue)
			{
				RyM.vNn = RyD;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public BS RyF;

		public Zc Ryx;

		internal void o()
		{
			if (RyF.vNP)
			{
				return;
			}
			if (RyF.vNm && RyF.C() != null)
			{
				if (!RyF.C().E())
				{
					RyF.C().o(true, false);
				}
				RyF.e();
				return;
			}
			try
			{
				RyF.g();
				RyF.vNJ = Ryx;
				RyF.Q__dup101011(Ryx);
				if (RyF.C().E() || RyF.vNG)
				{
					RyF.C().o(true, false);
				}
				else
				{
					Action Ryp = null;
					Ryp = () =>
					{
						if ((object)RyF.vNz == Ryp)
						{
							RyF.vNz = null;
						}
						if (RyF.vNm && RyF.C() != null)
						{
							RyF.C().o(true, false);
							RyF.e();
						}
					};
					RyF.vNz = Ryp;
					XV.o__dup102407(RyF.N(), RyF.k__dup101038() * (float)RyF.M(), Ryp);
				}
				RyF.vNm = true;
				RyF.B__dup101039();
				RyF.e();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(RyF.QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSL() + ex.Message);
				RyF.a();
				RyF.vNm = false;
			}
			RyF.vlZ?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Action Ryp;

		public Q Ryg;

		internal void o()
		{
			if ((object)Ryg.RyF.vNz == Ryp)
			{
				Ryg.RyF.vNz = null;
			}
			if (Ryg.RyF.vNm && Ryg.RyF.C() != null)
			{
				Ryg.RyF.C().o(true, false);
				Ryg.RyF.e();
			}
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public BS Rya;

		public int Rye;

		public Action Ryt;

		internal void o(object? P_0)
		{
			Nl.o__dup100519(() =>
			{
				if (!Rya.vNm || Rya.C() != null)
				{
					return;
				}
				try
				{
					Rya.g();
					Rya.Q__dup101011(Rya.vNJ);
					Rya.C().o(true, false);
					Rya.e();
				}
				catch (Exception ex)
				{
					if (Rye == 1)
					{
						WA.o__dup100001(Rya.QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSy() + ex.Message);
					}
					Rya.a();
					Rya.o__dup101032(Rye + 1);
				}
			});
		}

		internal void o()
		{
			if (!Rya.vNm || Rya.C() != null)
			{
				return;
			}
			try
			{
				Rya.g();
				Rya.Q__dup101011(Rya.vNJ);
				Rya.C().o(true, false);
				Rya.e();
			}
			catch (Exception ex)
			{
				if (Rye == 1)
				{
					WA.o__dup100001(Rya.QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSy() + ex.Message);
				}
				Rya.a();
				Rya.o__dup101032(Rye + 1);
			}
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public Zc Ryw;

		internal long o(Zu P_0)
		{
			return BS.o__dup101034(P_0.vrz, Ryw);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public Zc Ryf;

		internal bool o(Zu P_0)
		{
			if (Ryf.vrd >= P_0.vrz.vrd - Ryf.o() / 2 && Ryf.vrd < P_0.vrz.vrH - 40 && Ryf.vrO >= P_0.vrz.vrO - 10)
			{
				return Ryf.vrO < P_0.vrz.vrU - 60;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public Zc RyA;

		internal bool o(Zu P_0)
		{
			if (P_0.vrm.vrd <= RyA.vrd)
			{
				return RyA.vrd < P_0.vrm.vrH;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public BS Ryd;

		public int RyO;

		internal void o()
		{
			Ryd.C().R(RyO);
		}
	}

	private const uint vNL = 2000u;

	private const int vNy = 12;

	private const int vNr = 500;

	private const int vNT = 500;

	private XS? vNq;

	private readonly Xr vNi = new Xr();

	private bool vNb;

	private double vNj = 24.0;

	private Zc? vNn;

	private Zc vNJ;

	private volatile bool vNm;

	private Action? vNz;

	private volatile bool vNG;

	private bool vNP;

	private bool vlo;

	private bool vlv;

	private int vlR;

	private int vlQ;

	private bool vlE;

	private Timer? vlW;

	private Timer? vlk;

	[CompilerGenerated]
	private Zo? vlB;

	[CompilerGenerated]
	private bool vlX;

	[CompilerGenerated]
	private Action? vlZ;

	[CompilerGenerated]
	private Action<Zc>? vlN;

	protected abstract string QHc { get; }

	[SpecialName]
	protected abstract int v__dup101000();

	[SpecialName]
	protected abstract int R__dup101006();

	[SpecialName]
	protected abstract int Q__dup101010();

	[SpecialName]
	protected abstract int E__dup101013();

	[SpecialName]
	protected abstract float W__dup101015();

	protected abstract void o__dup101017(SKCanvas P_0);

	protected abstract Zc o__dup101018(Zc P_0, double P_1, Zc P_2);

	[SpecialName]
	protected virtual float k__dup101038()
	{
		return 22f;
	}

	private Zc N()
	{
		if (C() == null || !ZV.o__dup100941(C().o(), out Zc result))
		{
			return default;
		}
		return result;
	}

	protected virtual bool o__dup101019(ZU? P_0)
	{
		return false;
	}

	protected virtual bool o__dup101020(ZU P_0)
	{
		return false;
	}

	protected virtual nint v__dup101001(ZU P_0)
	{
		return 0;
	}

	protected virtual void o__dup101021(ZU P_0, int P_1)
	{
	}

	protected virtual void B__dup101039()
	{
	}

	protected virtual void X__dup101040()
	{
	}

	protected virtual void Z__dup101041()
	{
	}

	public void o__dup101022(bool P_0, double P_1)
	{
		Nl.o__dup100519(() =>
		{
			vNb = P_0;
			vNj = P_1;
			l();
			if (vNm)
			{
				e();
			}
		});
	}

	private void l()
	{
		vNi.o__dup102078(C()?.o() ?? 0, vNb && vNm && C() != null, vNj, () =>
		{
			Nl.o__dup100519(() =>
			{
				if (vNm)
				{
					e();
				}
			});
		});
	}

	protected void o__dup101023(SKCanvas P_0, SKRect P_1, float P_2, SKColor P_3, SKPaint P_4)
	{
		if (!o__dup101024(P_0, P_1, P_2, P_3))
		{
			P_4.Color = P_3;
			P_0.DrawRoundRect(new SKRoundRect(P_1, P_2), P_4);
		}
	}

	private bool o__dup101024(SKCanvas P_0, SKRect P_1, float P_2, SKColor P_3)
	{
		if (!vNb)
		{
			return false;
		}
		using Xh xh = vNi.v__dup102075();
		return XC.v(P_0, P_1, P_2, (float)M(), xh.o(), P_3, vNi.Q());
	}

	[SpecialName]
	[CompilerGenerated]
	protected Zo? C()
	{
		return vlB;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101025(Zo? P_0)
	{
		vlB = P_0;
	}

	[SpecialName]
	protected double M()
	{
		return (double)(C()?.Q() ?? 96) / 96.0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected bool D()
	{
		return vlX;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101026(bool P_0)
	{
		vlX = P_0;
	}

	[SpecialName]
	public bool F()
	{
		return vNm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101027(Action? P_0)
	{
		Action action = vlZ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vlZ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101002(Action? P_0)
	{
		Action action = vlZ;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vlZ, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101028(Action<Zc>? P_0)
	{
		Action<Zc> action = vlN;
		Action<Zc> action2;
		do
		{
			action2 = action;
			Action<Zc> value = (Action<Zc>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vlN, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101003(Action<Zc>? P_0)
	{
		Action<Zc> action = vlN;
		Action<Zc> action2;
		do
		{
			action2 = action;
			Action<Zc> value = (Action<Zc>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vlN, value, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup101029(Zc? P_0)
	{
		Nl.o__dup100519(() =>
		{
			Zc? zc = vNn;
			if (!zc.HasValue)
			{
				vNn = P_0;
			}
		});
	}

	public void o__dup101030(Zc P_0)
	{
		if (vNm)
		{
			x();
		}
		else
		{
			v__dup101004(P_0);
		}
	}

	public void v__dup101004(Zc P_0)
	{
		Nl.o__dup100519(() =>
		{
			if (!vNP)
			{
				if (vNm && C() != null)
				{
					if (!C().E())
					{
						C().o(true, false);
					}
					e();
				}
				else
				{
					try
					{
						g();
						vNJ = P_0;
						Q__dup101011(P_0);
						if (C().E() || vNG)
						{
							C().o(true, false);
						}
						else
						{
							Action Ryp = null;
							Ryp = () =>
							{
								if ((object)vNz == Ryp)
								{
									vNz = null;
								}
								if (vNm && C() != null)
								{
									C().o(true, false);
									e();
								}
							};
							vNz = Ryp;
							XV.o__dup102407(N(), k__dup101038() * (float)M(), Ryp);
						}
						vNm = true;
						B__dup101039();
						e();
					}
					catch (Exception ex)
					{
						WA.o__dup100001(QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSL() + ex.Message);
						a();
						vNm = false;
					}
					vlZ?.Invoke();
				}
			}
		});
	}

	public void x()
	{
		Nl.o__dup100519(() =>
		{
			if (vNm)
			{
				vNm = false;
				if (vNP)
				{
					C()?.o(false);
				}
				else
				{
					Zo zo = C();
					if (zo != null && zo.E() && !vNG)
					{
						XV.o__dup102409(N(), k__dup101038() * (float)M());
					}
					else
					{
						Action action = vNz;
						if (action != null)
						{
							XV.o__dup102408(action);
						}
					}
					vNz = null;
					a();
					vlZ?.Invoke();
				}
			}
		});
	}

	public void p()
	{
		if (!vNm || Interlocked.Exchange(ref vlR, 1) == 1)
		{
			return;
		}
		Nl.o__dup100519(() =>
		{
			Volatile.Write(ref vlR, 0);
			if (vNm)
			{
				e();
			}
		});
	}

	public void v__dup101005(bool P_0)
	{
		if (vNG == P_0)
		{
			return;
		}
		vNG = P_0;
		Nl.o__dup100519(() =>
		{
			if (!vNP)
			{
				C()?.R(vNG);
			}
		});
	}

	private void g()
	{
		if (C() != null)
		{
			return;
		}
		Zo zo = new Zo();
		zo.v(true);
		Zo zo2 = zo;
		zo2.o(0, 0, v__dup101000(), R__dup101006());
		double num = (double)zo2.Q() / 96.0;
		zo2.vKY = new ZU
		{
			vrf = (int)((double)Q__dup101010() * num),
			vrA = (int)((double)E__dup101013() * num)
		};
		zo2.o(e);
		zo2.o((Action<int, int>?)o__dup101031);
		zo2.o((Action<ZU, uint>?)o__dup101035);
		zo2.R(() =>
		{
			if (vNb)
			{
				vNi.o__dup102077(vNP);
				l();
				e();
			}
		});
		zo2.o((Action<ZU, bool>?)o__dup101036);
		zo2.o((Action<ZU, int>?)o__dup101021);
		zo2.o((Action<ZU>?)Q__dup101012);
		zo2.E(f);
		zo2.k(x);
		zo2.vKK = W__dup101016;
		zo2.R(vNG);
		o__dup101025(zo2);
		try
		{
			XS xS = new XS();
			xS.o__dup102364(2000u);
			vNq = xS;
			vNq.o__dup102354(zo2.o(), zo2.v(), zo2.R());
		}
		catch (Exception)
		{
			vNq?.Dispose();
			vNq = null;
			o__dup101025((Zo?)null);
			zo2.Dispose();
			throw;
		}
	}

	private void a()
	{
		vlW?.Dispose();
		vlW = null;
		vNi.o__dup102078(0, false, 0.0, () =>
		{
		});
		vNq?.Dispose();
		vNq = null;
		C()?.Dispose();
		o__dup101025((Zo?)null);
		o__dup101026(false);
		X__dup101040();
	}

	private void o__dup101031(int P_0, int P_1)
	{
		try
		{
			vNq?.o__dup102367(P_0, P_1);
			Z__dup101041();
			e();
			if (!vlv && !vNP)
			{
				w();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KG() + ex.Message);
		}
	}

	protected void e()
	{
		if (vNq == null || C() == null || C().v() <= 0 || C().R() <= 0 || vlE)
		{
			return;
		}
		if (vNb)
		{
			l();
		}
		vlE = true;
		try
		{
			vNq.v(o__dup101017);
			vlQ = 0;
		}
		catch (TimeoutException) when (!vNq.t())
		{
			vlW?.Dispose();
			vlW = new Timer(delegate
			{
				Nl.o__dup100519(() =>
				{
					if (vNm)
					{
						e();
					}
				});
			}, null, 500, -1);
		}
		catch (Exception ex2)
		{
			if (vlQ++ == 0)
			{
				WA.o__dup100001(QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KP() + ex2.Message);
			}
			if (vNq.t() || vlQ >= 4)
			{
				t();
			}
		}
		finally
		{
			vlE = false;
		}
	}

	private void t()
	{
		if (vNP)
		{
			vlo = true;
			if (C() != null)
			{
				ZV.v__dup100961(C().o(), 31u, 0, 0);
			}
			return;
		}
		if (C() != null && ZV.o__dup100941(C().o(), out Zc value) && value.o() > 0)
		{
			vNn = value;
		}
		a();
		vlQ = 0;
		o__dup101032(1);
	}

	private void o__dup101032(int P_0)
	{
		vlk?.Dispose();
		if (P_0 > 12)
		{
			WA.o__dup100001(QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vo());
			vNm = false;
			vlZ?.Invoke();
			return;
		}
		vlk = new Timer(delegate
		{
			Nl.o__dup100519(() =>
			{
				if (!vNm || C() != null)
				{
					return;
				}
				try
				{
					g();
					Q__dup101011(vNJ);
					C().o(true, false);
					e();
				}
				catch (Exception ex)
				{
					if (P_0 == 1)
					{
						WA.o__dup100001(QHc + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSy() + ex.Message);
					}
					a();
					o__dup101032(P_0 + 1);
				}
			});
		}, null, 500, -1);
	}

	private void o__dup101033(int P_0, int P_1, int P_2, int P_3)
	{
		vlv = true;
		try
		{
			uint num = C().Q();
			C().v(P_0, P_1, P_2, P_3);
			if (C().Q() != num)
			{
				C().v(P_0, P_1, P_2, P_3);
			}
			double num2 = M();
			C().vKY = new ZU
			{
				vrf = (int)((double)Q__dup101010() * num2),
				vrA = (int)((double)E__dup101013() * num2)
			};
		}
		finally
		{
			vlv = false;
		}
	}

	private void w()
	{
		if (C() == null)
		{
			return;
		}
		ZV.o__dup100941(C().o(), out Zc Ryw);
		if (Ryw.o() <= 0 || Ryw.v() <= 0)
		{
			return;
		}
		Zc zc = (from P_0 in ZV.E__dup100987()
			orderby o__dup101034(P_0.vrz, Ryw) descending
			select P_0.vrz).FirstOrDefault();
		if (zc.vrH > zc.vrd)
		{
			int num = (int)Math.Round((double)W__dup101015() * M());
			int num2 = Math.Clamp(Ryw.vrd, zc.vrd - Ryw.o() / 2, zc.vrH - Ryw.o() / 2);
			int num3 = Math.Clamp(Ryw.vrO, zc.vrO, zc.vrU - num);
			if (num2 != Ryw.vrd || num3 != Ryw.vrO)
			{
				o__dup101033(num2, num3, Ryw.o(), Ryw.v());
				Ryw = new Zc
				{
					vrd = num2,
					vrO = num3,
					vrH = num2 + Ryw.o(),
					vrU = num3 + Ryw.v()
				};
			}
		}
		vNn = Ryw;
		vlN?.Invoke(Ryw);
	}

	private static long o__dup101034(Zc P_0, Zc P_1)
	{
		int num = Math.Max(0, Math.Min(P_0.vrH, P_1.vrH) - Math.Max(P_0.vrd, P_1.vrd));
		int num2 = Math.Max(0, Math.Min(P_0.vrU, P_1.vrU) - Math.Max(P_0.vrO, P_1.vrO));
		return (long)num * (long)num2;
	}

	private static bool R__dup101007(Zc P_0)
	{
		return ZV.E__dup100987().Any((Zu zu) => P_0.vrd >= zu.vrz.vrd - P_0.o() / 2 && P_0.vrd < zu.vrz.vrH - 40 && P_0.vrO >= zu.vrz.vrO - 10 && P_0.vrO < zu.vrz.vrU - 60);
	}

	private void Q__dup101011(Zc P_0)
	{
		if (C() == null)
		{
			return;
		}
		Zc? zc = vNn;
		if (zc.HasValue)
		{
			Zc valueOrDefault = zc.GetValueOrDefault();
			if (R__dup101007(valueOrDefault))
			{
				o__dup101033(valueOrDefault.vrd, valueOrDefault.vrO, valueOrDefault.o(), valueOrDefault.v());
				return;
			}
		}
		Zc zc2 = ZV.E__dup100987().FirstOrDefault((Zu zu) => zu.vrm.vrd <= P_0.vrd && P_0.vrd < zu.vrm.vrH).vrz;
		if (zc2.vrH <= zc2.vrd)
		{
			zc2 = new Zc
			{
				vrd = 0,
				vrO = 0,
				vrH = P_0.vrH + 2000,
				vrU = P_0.vrU + 2000
			};
		}
		Zc zc3 = o__dup101018(P_0, M(), zc2);
		o__dup101033(zc3.vrd, zc3.vrO, zc3.o(), zc3.v());
	}

	private void o__dup101035(ZU P_0, uint P_1)
	{
		bool flag = !D();
		o__dup101026(true);
		if (flag | o__dup101019((E__dup101014(P_0) == 0) ? new ZU?(P_0) : ((ZU?)null)))
		{
			e();
		}
	}

	private void f()
	{
		o__dup101026(false);
		o__dup101019((ZU?)null);
		e();
	}

	private void o__dup101036(ZU P_0, bool P_1)
	{
		if (C() == null || !P_1)
		{
			return;
		}
		int RyO = E__dup101014(P_0);
		if (RyO != 0)
		{
			if (A())
			{
				R__dup101008(() =>
				{
					C().R(RyO);
				});
			}
		}
		else if (!o__dup101020(P_0) && A())
		{
			R__dup101008(C().X);
		}
	}

	private void R__dup101008(Action P_0)
	{
		vNP = true;
		try
		{
			P_0();
		}
		finally
		{
			vNP = false;
			if (vNi.R())
			{
				vNi.o__dup102077(false);
				l();
			}
		}
		if (vlo)
		{
			vlo = false;
			t();
			return;
		}
		w();
		if (!vNm)
		{
			a();
			vlZ?.Invoke();
		}
		else
		{
			C()?.R(vNG);
			e();
		}
	}

	[SpecialName]
	private static bool A()
	{
		return (ZV.v__dup100967(1) & 0x8000) != 0;
	}

	private bool R__dup101009(ZU P_0)
	{
		return (double)P_0.vrA < (double)W__dup101015() * M();
	}

	private void Q__dup101012(ZU P_0)
	{
		if (E__dup101014(P_0) == 0 && R__dup101009(P_0) && v__dup101001(P_0) == 0)
		{
			vNn = null;
			Q__dup101011(vNJ);
			w();
		}
	}

	private int E__dup101014(ZU P_0)
	{
		if (C() == null)
		{
			return 0;
		}
		double num = 8.0 * M();
		bool flag = (double)P_0.vrf < num;
		bool flag2 = (double)P_0.vrf >= (double)C().v() - num;
		bool flag3 = (double)P_0.vrA < num;
		bool flag4 = (double)P_0.vrA >= (double)C().R() - num;
		if (flag3)
		{
			if (!flag)
			{
				if (flag2)
				{
					return 14;
				}
				return 12;
			}
			return 13;
		}
		if (flag4)
		{
			if (!flag)
			{
				if (flag2)
				{
					return 17;
				}
				return 15;
			}
			return 16;
		}
		if (!flag)
		{
			if (flag2)
			{
				return 11;
			}
			return 0;
		}
		return 10;
	}

	private nint W__dup101016(ZU P_0)
	{
		int num2;
		switch (E__dup101014(P_0))
		{
		case 10:
		case 11:
			num2 = 32644;
			goto IL_0081;
		case 12:
		case 15:
			num2 = 32645;
			goto IL_0081;
		case 13:
		case 17:
			num2 = 32642;
			goto IL_0081;
		default:
			num2 = 32643;
			goto IL_0081;
		case 0:
			{
				nint num = v__dup101001(P_0);
				if (num != 0)
				{
					return num;
				}
				if (!R__dup101009(P_0))
				{
					return 0;
				}
				return ZV.o__dup100911((nint)0, (nint)32646);
			}
			IL_0081:
			return ZV.o__dup100911((nint)0, (nint)num2);
		}
	}

	public void Dispose()
	{
		Nl.o__dup100519(() =>
		{
			vNm = false;
			vlk?.Dispose();
			vlk = null;
			if (vNP)
			{
				C()?.o(false);
			}
			else
			{
				a();
			}
		});
	}

	[CompilerGenerated]
	private void d()
	{
		Nl.o__dup100519(() =>
		{
			if (vNm)
			{
				e();
			}
		});
	}

	[CompilerGenerated]
	private void O()
	{
		if (vNm)
		{
			e();
		}
	}

	[CompilerGenerated]
	private void H()
	{
		if (!vNm)
		{
			return;
		}
		vNm = false;
		if (vNP)
		{
			C()?.o(false);
			return;
		}
		Zo zo = C();
		if (zo != null && zo.E() && !vNG)
		{
			XV.o__dup102409(N(), k__dup101038() * (float)M());
		}
		else
		{
			Action action = vNz;
			if (action != null)
			{
				XV.o__dup102408(action);
			}
		}
		vNz = null;
		a();
		vlZ?.Invoke();
	}

	[CompilerGenerated]
	private void U()
	{
		Volatile.Write(ref vlR, 0);
		if (vNm)
		{
			e();
		}
	}

	[CompilerGenerated]
	private void c()
	{
		if (!vNP)
		{
			C()?.R(vNG);
		}
	}

	[CompilerGenerated]
	private void h()
	{
		if (vNb)
		{
			vNi.o__dup102077(vNP);
			l();
			e();
		}
	}

	[CompilerGenerated]
	private void o__dup101037(object? P_0)
	{
		Nl.o__dup100519(() =>
		{
			if (vNm)
			{
				e();
			}
		});
	}

	[CompilerGenerated]
	private void I()
	{
		if (vNm)
		{
			e();
		}
	}

	[CompilerGenerated]
	private void u()
	{
		vNm = false;
		vlk?.Dispose();
		vlk = null;
		if (vNP)
		{
			C()?.o(false);
		}
		else
		{
			a();
		}
	}
}
public  struct Bs(float P_0, float? P_1, float P_2, double P_3, double P_4, double P_5, double P_6, float? P_7 = null, float? P_8 = null) : IEquatable<Bs>
{
	[CompilerGenerated]
	private  float vlx = P_0;

	[CompilerGenerated]
	private  float? vlp = P_1;

	[CompilerGenerated]
	private  float vlg = P_2;

	[CompilerGenerated]
	private  double vla = P_3;

	[CompilerGenerated]
	private  double vle = P_4;

	[CompilerGenerated]
	private  double vlt = P_5;

	[CompilerGenerated]
	private  double vlw = P_6;

	[CompilerGenerated]
	private  float? vlf = P_7;

	[CompilerGenerated]
	private  float? vlA = P_8;

	public static readonly Bs vld = new Bs(0f, null, 0f, 0.0, 0.0, 0.0, 0.0);

	[SpecialName]
	[CompilerGenerated]
	public float o()
	{
		return vlx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float P_0)
	{
		vlx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? v()
	{
		return vlp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(float? P_0)
	{
		vlp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return vlg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float P_0)
	{
		vlg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return vla;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vla = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return vle;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		vle = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double W()
	{
		return vlt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(double P_0)
	{
		vlt = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double k()
	{
		return vlw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(double P_0)
	{
		vlw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? B()
	{
		return vlf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(float? P_0)
	{
		vlf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float? X()
	{
		return vlA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(float? P_0)
	{
		vlA = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vk());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VB());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VX());
		P_0.Append(v().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VZ());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VN());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vl());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VC());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VM());
		P_0.Append(k().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VD());
		P_0.Append(B().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VF());
		P_0.Append(X().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Bs P_0, Bs P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Bs P_0, Bs P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((EqualityComparer<float>.Default.GetHashCode(vlx) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(vlp)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(vlg)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vla)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vle)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vlt)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vlw)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(vlf)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(vlA);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Bs)
		{
			return Equals((Bs)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Bs P_0)
	{
		if (EqualityComparer<float>.Default.Equals(vlx, P_0.vlx) && EqualityComparer<float?>.Default.Equals(vlp, P_0.vlp) && EqualityComparer<float>.Default.Equals(vlg, P_0.vlg) && EqualityComparer<double>.Default.Equals(vla, P_0.vla) && EqualityComparer<double>.Default.Equals(vle, P_0.vle) && EqualityComparer<double>.Default.Equals(vlt, P_0.vlt) && EqualityComparer<double>.Default.Equals(vlw, P_0.vlw) && EqualityComparer<float?>.Default.Equals(vlf, P_0.vlf))
		{
			return EqualityComparer<float?>.Default.Equals(vlA, P_0.vlA);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out float P_0, out float? P_1, out float P_2, out double P_3, out double P_4, out double P_5, out double P_6, out float? P_7, out float? P_8)
	{
		P_0 = o();
		P_1 = v();
		P_2 = R();
		P_3 = Q();
		P_4 = E();
		P_5 = W();
		P_6 = k();
		P_7 = B();
		P_8 = X();
	}
}

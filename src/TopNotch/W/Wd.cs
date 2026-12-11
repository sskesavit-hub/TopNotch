using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using N;
using X;
using Z;
using k;

namespace W;

internal static class Wd
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Rkz = new o();

		public static EventHandler<UnobservedTaskExceptionEventArgs> RkG;

		internal void o__dup100018(object? _, UnobservedTaskExceptionEventArgs P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcf() + P_1.Exception.GetBaseException().Message);
			P_1.SetObserved();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public Ww RkP;

		internal void o(object P_0, UnhandledExceptionEventArgs P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcA() + (P_1.IsTerminating ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcO() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcd()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z() + P_1.ExceptionObject);
			try
			{
				RkP?.T__dup102761();
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public int RBo;

		internal void o()
		{
			Thread.Sleep(5000);
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcH());
			Environment.Exit(RBo);
		}
	}

	private const string sa = "Local\\TopNotch.SingleInstance";

	private const int se = 5000;

	[STAThread]
	private static int Main(string[] P_0)
	{
		ZV.Q__dup100981(ZV.vqO);
		WK.o__dup100194();
		if (P_0.Length >= 1 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nx(), StringComparison.Ordinal))
		{
			return Xm.o__dup101924(P_0);
		}
		if (P_0.Length >= 1 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Np(), StringComparison.Ordinal))
		{
			return Bo.o__dup100803(P_0);
		}
		if (P_0.Length >= 2 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ng(), StringComparison.Ordinal))
		{
			return Zf.o(P_0);
		}
		if (P_0.Length >= 4 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Na(), StringComparison.OrdinalIgnoreCase))
		{
			return (!BW.o(P_0[1], P_0[2], P_0[3], (P_0.Length > 4) ? P_0[4] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (P_0.Length > 5) ? P_0[5] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())) ? 1 : 0;
		}
		if (P_0.Length == 2 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ne(), StringComparison.OrdinalIgnoreCase))
		{
			return (!BW.R(P_0[1])) ? 1 : 0;
		}
		if (P_0.Length == 2 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nt(), StringComparison.OrdinalIgnoreCase))
		{
			return (!BW.v(P_0[1])) ? 1 : 0;
		}
		if (P_0.Length == 2 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nw(), StringComparison.OrdinalIgnoreCase))
		{
			return (!BW.o(P_0[1])) ? 1 : 0;
		}
		if (P_0.Length >= 2 && string.Equals(P_0[0], A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nf(), StringComparison.OrdinalIgnoreCase))
		{
			return (!BW.o(P_0[1], (P_0.Length >= 3) ? P_0[2] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())) ? 1 : 0;
		}
		bool createdNew;
		using (new Mutex(initiallyOwned: true, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NA(), out createdNew))
		{
			if (!createdNew)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nd());
				return 0;
			}
			Za.v__dup100005();
			kO.v__dup101237();
			kd.v__dup100350();
			kd.R__dup100359();
			Ww RkP = null;
			AppDomain.CurrentDomain.UnhandledException += (object obj, UnhandledExceptionEventArgs e) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcA() + (e.IsTerminating ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcO() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcd()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z() + e.ExceptionObject);
				try
				{
					RkP?.T__dup102761();
				}
				catch (Exception)
				{
				}
			};
			TaskScheduler.UnobservedTaskException += (object? _, UnobservedTaskExceptionEventArgs e) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcf() + e.Exception.GetBaseException().Message);
				e.SetObserved();
			};
			try
			{
				WK.v();
				RkP = new Ww();
				RkP.QdV = ((P_0.Length != 0 && P_0[0].StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NO(), StringComparison.OrdinalIgnoreCase)) ? P_0[0].Substring(7) : null);
				RkP.v__dup102590(P_0.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NH(), StringComparer.OrdinalIgnoreCase));
				int RBo = RkP.d__dup102737();
				NB.R();
				kO.R();
				Thread thread = new Thread(() =>
				{
					Thread.Sleep(5000);
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcH());
					Environment.Exit(RBo);
				});
				thread.IsBackground = true;
				thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NU();
				thread.Start();
				RkP.Dispose();
				Bo.o__dup100802(RBo);
				return RBo;
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nc() + ex);
				try
				{
					RkP?.T__dup102761();
				}
				catch (Exception)
				{
				}
				WA.o__dup100002();
				ZQ.o(ex);
				return 1;
			}
		}
	}
}

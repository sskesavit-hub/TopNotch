using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using W;

namespace N;

internal static class Nl
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o QeV = new o();

		public static DispatcherUnhandledExceptionEventHandler Qes;

		internal void o__dup100520(object P_0, DispatcherUnhandledExceptionEventArgs P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrK() + P_1.Exception);
			P_1.Handled = true;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public ManualResetEventSlim QeY;

		internal void o()
		{
			vGT = Dispatcher.CurrentDispatcher;
			vGT.UnhandledException += (object P_0, DispatcherUnhandledExceptionEventArgs P_1) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrK() + P_1.Exception);
				P_1.Handled = true;
			};
			QeY.Set();
			Dispatcher.Run();
		}
	}

	private static readonly object vGr = new object();

	private static Dispatcher? vGT;

	[SpecialName]
	public static Dispatcher o__dup100518()
	{
		lock (vGr)
		{
			if (vGT != null)
			{
				return vGT;
			}
			ManualResetEventSlim QeY = new ManualResetEventSlim();
			Thread thread = new Thread(() =>
			{
				vGT = Dispatcher.CurrentDispatcher;
				vGT.UnhandledException += (object P_0, DispatcherUnhandledExceptionEventArgs P_1) =>
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrK() + P_1.Exception);
					P_1.Handled = true;
				};
				QeY.Set();
				Dispatcher.Run();
			});
			thread.IsBackground = true;
			thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUM();
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			QeY.Wait();
			return vGT;
		}
	}

	public static void o__dup100519(Action P_0)
	{
		o__dup100518().BeginInvoke(P_0);
	}
}

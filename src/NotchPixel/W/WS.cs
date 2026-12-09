using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using ManagedShell.AppBar;
using ManagedShell.Interop;
using ManagedShell.WindowsTasks;
using ManagedShell.WindowsTray;
using SkiaSharp;
using Z;
using v;

namespace W;

public sealed class WS : IEquatable<WS>
{
	[CompilerGenerated]
	private  string bO;

	[CompilerGenerated]
	private  double bH;

	[CompilerGenerated]
	private  double bU;

	[CompilerGenerated]
	private Type QOK
	{
		[CompilerGenerated]
		get
		{
			return typeof(WS);
		}
	}

	public WS(string P_0, double P_1, double P_2)
	{
		bO = P_0;
		bH = P_1;
		bU = P_2;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return bO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		bO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return bH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		bH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return bU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		bU = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gm());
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
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gz());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gG());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gP());
		P_0.Append(Q().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WS? P_0, WS? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WS? P_0, WS? P_1)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(QOK) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(bO)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(bH)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(bU);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WS);
	}

	[CompilerGenerated]
	public bool Equals(WS? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QOK == P_0.QOK && EqualityComparer<string>.Default.Equals(bO, P_0.bO) && EqualityComparer<double>.Default.Equals(bH, P_0.bH))
			{
				return EqualityComparer<double>.Default.Equals(bU, P_0.bU);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WS E()
	{
		return new WS(this);
	}

	[CompilerGenerated]
	private WS(WS P_0)
	{
		bO = P_0.bO;
		bH = P_0.bH;
		bU = P_0.bU;
	}

	[CompilerGenerated]
	public void o(out string P_0, out double P_1, out double P_2)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
	}
}
internal sealed class Ws : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Rac = new o();

		public static DispatcherUnhandledExceptionEventHandler Rah;

		public static Func<NotifyIcon, nint> RaI;

		internal void o__dup100516(object P_0, DispatcherUnhandledExceptionEventArgs P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcc() + P_1.Exception);
			P_1.Handled = true;
		}

		internal nint o__dup100517(NotifyIcon P_0)
		{
			return P_0.HWnd;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public DispatcherTimer Rau;

		public Ws RaS;

		public NotifyIcon RaK;

		public MouseButton RaV;

		public SKRectI Ras;

		internal void o(object? _, EventArgs P_1)
		{
			Rau.Stop();
			if (!RaS.bT)
			{
				NotifyIcon notifyIcon = RaS.v__dup100496(RaK);
				if (notifyIcon != null && notifyIcon.CallbackMessage != 0)
				{
					v__dup100497(notifyIcon, RaV, Ras);
				}
				else
				{
					Ws.o__dup100477(RaK);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public NotifyIcon RaY;

		internal bool o(NotifyIcon P_0)
		{
			return P_0 == RaY;
		}

		internal bool v(NotifyIcon P_0)
		{
			if (!(RaY.GUID != Guid.Empty))
			{
				if (P_0.UID == RaY.UID && string.Equals(P_0.Path, RaY.Path, StringComparison.OrdinalIgnoreCase))
				{
					return Q__dup100508(P_0.HWnd);
				}
				return false;
			}
			return P_0.GUID == RaY.GUID;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public ManualResetEventSlim RaL;

		internal void o()
		{
			bV = Dispatcher.CurrentDispatcher;
			bV.UnhandledException += (object P_0, DispatcherUnhandledExceptionEventArgs P_1) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcc() + P_1.Exception);
				P_1.Handled = true;
			};
			RaL.Set();
			Dispatcher.Run();
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Ws Ray;

		public nint Rar;

		internal void o()
		{
			Ray.v__dup100494(Rar)?.Close();
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public Ws RaT;

		public string Raq;

		public bool Rai;

		public MouseButton Rab;

		public SKRectI Raj;

		internal void o()
		{
			NotifyIcon notifyIcon = RaT.R__dup100500(Raq);
			if (notifyIcon == null)
			{
				return;
			}
			if (notifyIcon.CallbackMessage == 0)
			{
				if (!Rai)
				{
					RaT.o__dup100488(notifyIcon, Rab, Raj);
				}
				return;
			}
			Ws.o__dup100478(notifyIcon, Raj);
			uint mouse = Ws.o__dup100479(Raj.MidX, Raj.MidY);
			if (Rai)
			{
				notifyIcon.IconMouseDown(Rab, mouse, (int)p());
			}
			else
			{
				notifyIcon.IconMouseUp(Rab, mouse, (int)p());
			}
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public Ws Ran;

		public SKRectI RaJ;

		internal void o()
		{
			Ran.bP = RaJ;
			Ran.v__dup100493(RaJ);
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public nint Ram;

		internal bool o(ApplicationWindow P_0)
		{
			return P_0.Handle == Ram;
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public string Raz;

		internal bool o(NotifyIcon P_0)
		{
			return R__dup100504(P_0) == Raz;
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public Ws RaG;

		public long RaP;

		internal void o(string P_0, string P_1)
		{
			SKImage sKImage = Bh.o__dup100416(P_1, RaG.bL);
			RaG.jD++;
			RaG.jZ.Add(P_1);
			if (sKImage != null)
			{
				WV.o(P_1, RaG.bL, sKImage);
			}
			RaG.o__dup100481(P_0, sKImage);
		}

		internal double o()
		{
			return Stopwatch.GetElapsedTime(RaP).TotalMilliseconds;
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public Ws Reo;

		public long Rev;

		internal void o(string P_0, string P_1)
		{
			Reo.jZ.Add(P_1);
			SKImage sKImage = Bh.o__dup100416(P_1, Reo.bL);
			if (sKImage != null && WV.o(P_1, Reo.bL, sKImage))
			{
				Reo.o__dup100481(P_0, sKImage);
			}
		}

		internal double o()
		{
			return Stopwatch.GetElapsedTime(Rev).TotalMilliseconds;
		}
	}

	private static readonly object bK = new object();

	private static Dispatcher? bV;

	private static Tasks? bs;

	private readonly Dispatcher bY;

	private readonly int bL;

	private NotificationArea? by;

	private AppBarManager? br;

	private bool bT;

	private volatile Wy bq = Wy.ji;

	private volatile IReadOnlyList<vy> bi = Array.Empty<vy>();

	private volatile bool bb;

	[CompilerGenerated]
	private Action? bj;

	private static readonly object bn = new object();

	private static double? bJ;

	private static bool bm;

	private TrayService? bz;

	private DispatcherTimer? bG;

	private SKRectI? bP;

	private bool jo;

	private static readonly Dictionary<string, string> jv = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { [A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aV()] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.@as() };

	private bool jR;

	private static readonly TimeSpan jQ = TimeSpan.FromSeconds(3L);

	private static readonly HashSet<Guid> jE = new HashSet<Guid>
	{
		new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aY()),
		new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aL()),
		new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ay())
	};

	private const double jW = 0.25;

	private readonly Dictionary<string, SKImage?> jk = new Dictionary<string, SKImage>();

	private readonly vS jB = new vS();

	private readonly vS jX = new vS();

	private readonly HashSet<string> jZ = new HashSet<string>();

	private int jN;

	private int jl = -1;

	private readonly long jC = Stopwatch.GetTimestamp();

	private int jM;

	private int jD;

	private bool jF;

	private bool jx;

	private readonly ConditionalWeakTable<ImageSource, SKImage> jp = new ConditionalWeakTable<ImageSource, SKImage>();

	private DispatcherTimer? jg;

	private IReadOnlyList<vy>? ja;

	private HashSet<string> je = Wz.o();

	private DateTime jt = DateTime.UtcNow;

	private const double jw = 12.0;

	private const string jf = "Microsoft.Windows.Explorer";

	private readonly Dictionary<uint, string?> jA = new Dictionary<uint, string>();

	private const uint jd = 4096u;

	private static readonly TimeSpan jO = TimeSpan.FromSeconds(2L);

	private static readonly TimeSpan jH = TimeSpan.FromMilliseconds(600L);

	private readonly Dictionary<nint, DateTime> jU = new Dictionary<nint, DateTime>();

	private bool jc;

	[SpecialName]
	public Wy o__dup100469()
	{
		return bq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100470(Action? P_0)
	{
		Action action = bj;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref bj, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100490(Action? P_0)
	{
		Action action = bj;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref bj, value, action2);
		}
		while ((object)action != action2);
	}

	public Ws(int P_0)
	{
		bL = P_0;
		bY = v__dup100491();
		bY.BeginInvoke(new Action(R__dup100499));
	}

	private static Dispatcher v__dup100491()
	{
		lock (bK)
		{
			if (bV != null)
			{
				return bV;
			}
			ManualResetEventSlim RaL = new ManualResetEventSlim();
			Thread thread = new Thread(() =>
			{
				bV = Dispatcher.CurrentDispatcher;
				bV.UnhandledException += (object P_0, DispatcherUnhandledExceptionEventArgs P_1) =>
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcc() + P_1.Exception);
					P_1.Handled = true;
				};
				RaL.Set();
				Dispatcher.Run();
			});
			thread.IsBackground = true;
			thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aE();
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			RaL.Wait();
			return bV;
		}
	}

	private void R__dup100499()
	{
		if (bT)
		{
			return;
		}
		a();
		try
		{
			bY.BeginInvoke(DispatcherPriority.Normal, new Action(Q__dup100505));
		}
		catch (InvalidOperationException)
		{
		}
	}

	private void Q__dup100505()
	{
		if (bT)
		{
			return;
		}
		try
		{
			if (bs == null)
			{
				bs = D();
			}
			bs.GroupedWindows.CollectionChanged += o__dup100472;
			g();
			a();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aW() + ex);
			return;
		}
		Z__dup100514();
	}

	[SpecialName]
	public int E__dup100509()
	{
		return bL;
	}

	[SpecialName]
	private static string W__dup100510()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ak());
	}

	[SpecialName]
	private static double k__dup100511()
	{
		return (double)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000.0;
	}

	[SpecialName]
	public static double B__dup100512()
	{
		lock (bn)
		{
			if (!bm)
			{
				bm = true;
				try
				{
					if (File.Exists(W__dup100510()) && double.TryParse(File.ReadAllText(W__dup100510()), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						bJ = result;
					}
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aB() + ex.Message);
				}
			}
			return vm.o(k__dup100511(), bJ);
		}
	}

	private static void X__dup100513()
	{
		double value = k__dup100511();
		lock (bn)
		{
			bJ = value;
			bm = true;
		}
		try
		{
			File.WriteAllText(W__dup100510(), value.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aX(), CultureInfo.InvariantCulture));
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aB() + ex.Message);
		}
	}

	private void Z__dup100514()
	{
		if (bT || by != null || bG != null)
		{
			return;
		}
		double num = B__dup100512();
		if (num <= 0.0)
		{
			N__dup100515();
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(106, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aZ());
		defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aN());
		WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		bG = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromSeconds(num)
		};
		bG.Tick += delegate
		{
			bG?.Stop();
			bG = null;
			if (!bT && !jo)
			{
				N__dup100515();
			}
		};
		bG.Start();
	}

	private void N__dup100515()
	{
		try
		{
			bz = new TrayService();
			by = new NotificationArea(Array.Empty<string>(), bz, new ExplorerTrayService())
			{
				TrayIcons = new ObservableCollection<NotifyIcon>()
			};
			br = new AppBarManager(new ExplorerHelper(by));
			by.Initialize();
			X__dup100513();
			if (by.IsFailed)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.al());
			}
			by.TrayIcons.CollectionChanged += o__dup100472;
			SKRectI? sKRectI = bP;
			if (sKRectI.HasValue)
			{
				SKRectI valueOrDefault = sKRectI.GetValueOrDefault();
				v__dup100493(valueOrDefault);
			}
			a();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aC() + ex);
		}
	}

	public void l()
	{
		R__dup100501(() =>
		{
			jo = true;
			jg?.Stop();
			o__dup100471(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ae());
			if (by != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ar());
				defaultInterpolatedStringHandler.AppendFormatted(Wm.o__dup100207(M()));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aA());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		});
	}

	public void C()
	{
		R__dup100501(() =>
		{
			if (!bT)
			{
				jo = false;
				jg?.Start();
				if (by == null)
				{
					Z__dup100514();
				}
				else
				{
					o__dup100471(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aT());
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aq());
					defaultInterpolatedStringHandler.AppendFormatted(Wm.o__dup100209());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ai());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}
				a();
			}
		});
	}

	private IEnumerable<nint> M()
	{
		return by?.TrayIcons.Select((NotifyIcon P_0) => P_0.HWnd).ToArray() ?? Array.Empty<nint>();
	}

	private void o__dup100471(string P_0)
	{
		if (bz == null)
		{
			return;
		}
		try
		{
			typeof(TrayService).GetMethod(P_0, BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(bz, null);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aM() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
	}

	private static Tasks D()
	{
		Tasks tasks = new Tasks(new TasksService());
		tasks.Initialize();
		return tasks;
	}

	private void o__dup100472(object? sender, NotifyCollectionChangedEventArgs P_1)
	{
		a();
	}

	public void o__dup100473(IReadOnlyList<vy> P_0)
	{
		if (P_0 != bi)
		{
			bi = P_0;
			bb = true;
			R__dup100501(a);
		}
	}

	public void o__dup100474(nint P_0)
	{
		R__dup100501(() =>
		{
			v__dup100494(P_0)?.Close();
		});
	}

	public static void v__dup100492(string P_0)
	{
		try
		{
			Process.Start(P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aD(), StringComparison.OrdinalIgnoreCase) ? new ProcessStartInfo(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.n(), P_0) : new ProcessStartInfo(P_0)
			{
				UseShellExecute = true
			})?.Dispose();
		}
		catch (Exception ex) when ((ex is Win32Exception || ex is InvalidOperationException || ex is FileNotFoundException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aF() + Path.GetFileName(P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
	}

	public void o__dup100475(string P_0, MouseButton P_1, bool P_2, SKRectI P_3)
	{
		R__dup100501(() =>
		{
			NotifyIcon notifyIcon = R__dup100500(P_0);
			if (notifyIcon != null)
			{
				if (notifyIcon.CallbackMessage == 0)
				{
					if (!P_2)
					{
						o__dup100488(notifyIcon, P_1, P_3);
					}
				}
				else
				{
					o__dup100478(notifyIcon, P_3);
					uint mouse = o__dup100479(P_3.MidX, P_3.MidY);
					if (P_2)
					{
						notifyIcon.IconMouseDown(P_1, mouse, (int)p());
					}
					else
					{
						notifyIcon.IconMouseUp(P_1, mouse, (int)p());
					}
				}
			}
		});
	}

	public void o__dup100476(SKRectI P_0)
	{
		R__dup100501(() =>
		{
			bP = P_0;
			v__dup100493(P_0);
		});
	}

	private void v__dup100493(SKRectI P_0)
	{
		by?.SetTrayHostSizeData(new TrayHostSizeData
		{
			edge = NativeMethods.ABEdge.ABE_BOTTOM,
			rc = new NativeMethods.Rect
			{
				Left = P_0.Left,
				Top = P_0.Top,
				Right = P_0.Right,
				Bottom = P_0.Bottom
			}
		});
	}

	private static void o__dup100477(NotifyIcon P_0)
	{
		if (jv.TryGetValue(Path.GetFileName(P_0.Path ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), out string value))
		{
			v__dup100492(value);
		}
		else
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ax() + P_0.Title + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ap());
		}
	}

	private static void o__dup100478(NotifyIcon P_0, SKRectI P_1)
	{
		P_0.Placement = new NativeMethods.Rect
		{
			Left = P_1.Left,
			Top = P_1.Top,
			Right = P_1.Right,
			Bottom = P_1.Bottom
		};
	}

	private static uint o__dup100479(int P_0, int P_1)
	{
		return (uint)(((P_1 & 0xFFFF) << 16) | (P_0 & 0xFFFF));
	}

	private ApplicationWindow? v__dup100494(nint P_0)
	{
		if (!bT)
		{
			Tasks? tasks = bs;
			if (tasks == null)
			{
				return null;
			}
			return tasks.GroupedWindows.Cast<ApplicationWindow>().FirstOrDefault((ApplicationWindow applicationWindow) => applicationWindow.Handle == P_0);
		}
		return null;
	}

	private NotifyIcon? R__dup100500(string P_0)
	{
		return by?.TrayIcons.FirstOrDefault((NotifyIcon notifyIcon) => R__dup100504(notifyIcon) == P_0);
	}

	private void R__dup100501(Action P_0)
	{
		try
		{
			bY.BeginInvoke(P_0);
		}
		catch (InvalidOperationException)
		{
		}
	}

	public void Dispose()
	{
		if (jR)
		{
			return;
		}
		jR = true;
		try
		{
			if (bY.InvokeAsync(F).Wait(jQ) != DispatcherOperationStatus.Completed)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ag());
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aa() + ex.Message);
		}
	}

	private void F()
	{
		bT = true;
		jg?.Stop();
		bG?.Stop();
		bG = null;
		if (bs != null)
		{
			bs.GroupedWindows.CollectionChanged -= o__dup100472;
		}
		if (by != null)
		{
			by.TrayIcons.CollectionChanged -= o__dup100472;
		}
		br?.Dispose();
		if (by != null)
		{
			x();
		}
		br = null;
		by = null;
		bz = null;
	}

	private void x()
	{
		o__dup100471(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ae());
		int value = Wm.o__dup100207(M());
		try
		{
			FieldInfo field = typeof(NotificationArea).GetField(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.at(), BindingFlags.Instance | BindingFlags.NonPublic);
			MethodInfo method = typeof(TrayService).GetMethod(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aw(), BindingFlags.Instance | BindingFlags.NonPublic);
			if ((object)field != null && (object)method != null && bz != null)
			{
				(field.GetValue(by) as IDisposable)?.Dispose();
				method.Invoke(bz, null);
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.af());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aA());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ad() + ex.Message);
		}
		by.Dispose();
		X__dup100513();
	}

	[DllImport("user32.dll", EntryPoint = "GetDoubleClickTime")]
	private static extern uint p();

	private void g()
	{
		jg = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromSeconds(0.25)
		};
		jg.Tick += delegate
		{
			a();
		};
		jg.Start();
	}

	private void a()
	{
		if (bT)
		{
			return;
		}
		if (DateTime.UtcNow - jt > TimeSpan.FromSeconds(5L))
		{
			je = Wz.o();
			jt = DateTime.UtcNow;
		}
		List<vL> list = ((bs == null) ? new List<vL>() : w());
		c();
		List<WY> list2 = ((by == null) ? new List<WY>() : f());
		A();
		Wy wy = bq;
		if (!wy.v().SequenceEqual(list) || !wy.R().SequenceEqual(list2) || jl != jN || ja != bi || wy.k() != !bb || wy.W().Count != jB.o())
		{
			ja = bi;
			jl = jN;
			Dictionary<string, SKImage> dictionary = d();
			Dictionary<string, WL> obj = ((bs == null) ? new Dictionary<string, WL>() : t());
			IReadOnlySet<string> readOnlySet2;
			if (jB.o() != 0)
			{
				IReadOnlySet<string> readOnlySet = jB.v().ToHashSet();
				readOnlySet2 = readOnlySet;
			}
			else
			{
				readOnlySet2 = Wy.jq;
			}
			bq = new Wy(list, list2, dictionary, obj, readOnlySet2, !bb);
			bj?.Invoke();
		}
		if (jB.o() > 0)
		{
			O();
			return;
		}
		e();
		if (jX.o() > 0 && !jo)
		{
			U();
		}
	}

	private void e()
	{
		if (!jF && bs != null && bb)
		{
			jF = true;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aO());
			defaultInterpolatedStringHandler.AppendFormatted(Stopwatch.GetElapsedTime(jC).TotalMilliseconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aH());
			defaultInterpolatedStringHandler.AppendFormatted(jM);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aU());
			defaultInterpolatedStringHandler.AppendFormatted(jD);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ac());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private Dictionary<string, WL> t()
	{
		Dictionary<string, WL> dictionary = new Dictionary<string, WL>();
		foreach (ApplicationWindow groupedWindow in bs.GroupedWindows)
		{
			string key = o__dup100482(groupedWindow);
			if (!dictionary.ContainsKey(key))
			{
				string text = R__dup100502(groupedWindow);
				if (text != null && text.Length > 0)
				{
					dictionary[key] = new WL(text, Q__dup100507(groupedWindow));
				}
			}
		}
		return dictionary;
	}

	private List<vL> w()
	{
		List<vL> list = new List<vL>();
		foreach (ApplicationWindow groupedWindow in bs.GroupedWindows)
		{
			list.Add(new vL(groupedWindow.Handle, o__dup100482(groupedWindow), groupedWindow.Title ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), groupedWindow.State == ApplicationWindow.WindowState.Active, groupedWindow.IsMinimized, groupedWindow.State == ApplicationWindow.WindowState.Flashing, vJ.o((int)groupedWindow.ProgressState, groupedWindow.ProgressValue)));
		}
		return list;
	}

	private List<WY> f()
	{
		List<WY> list = new List<WY>();
		foreach (NotifyIcon trayIcon in by.TrayIcons)
		{
			if (!trayIcon.IsHidden && !jE.Contains(trayIcon.GUID))
			{
				bool flag = je.Contains(Path.GetFileName(trayIcon.Path ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).ToLowerInvariant());
				list.Add(new WY(R__dup100504(trayIcon), trayIcon.Title ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), o__dup100484(trayIcon.Icon), flag));
			}
		}
		return list;
	}

	private void A()
	{
		foreach (vy item in bi)
		{
			o__dup100480(item.v(), item.R());
		}
		if (bs == null)
		{
			return;
		}
		foreach (ApplicationWindow groupedWindow in bs.GroupedWindows)
		{
			string text = vq.o__dup535(o__dup100482(groupedWindow), null);
			if (!jk.ContainsKey(text) && !jB.o(text))
			{
				o__dup100480(text, R__dup100502(groupedWindow));
			}
		}
	}

	private void o__dup100480(string P_0, string? source)
	{
		P_0 = vq.o__dup535(P_0, null);
		if (jk.ContainsKey(P_0) || jB.o(P_0))
		{
			return;
		}
		if (string.IsNullOrEmpty(source))
		{
			o__dup100481(P_0, (SKImage?)null);
			return;
		}
		SKImage sKImage = WV.o(source, bL);
		if (sKImage != null)
		{
			jM++;
			o__dup100481(P_0, sKImage);
			if (!jZ.Contains(source))
			{
				jX.o(P_0, source);
			}
		}
		else
		{
			jB.o(P_0, source);
		}
	}

	private void o__dup100481(string P_0, SKImage? image)
	{
		jk[P_0] = image;
		jN++;
	}

	private Dictionary<string, SKImage> d()
	{
		Dictionary<string, SKImage> dictionary = new Dictionary<string, SKImage>();
		foreach (var (key, sKImage2) in jk)
		{
			if (sKImage2 != null)
			{
				dictionary[key] = sKImage2;
			}
		}
		return dictionary;
	}

	private void O()
	{
		if (jx)
		{
			return;
		}
		jx = true;
		try
		{
			bY.BeginInvoke(DispatcherPriority.Normal, new Action(H));
		}
		catch (InvalidOperationException)
		{
			jx = false;
		}
	}

	private void H()
	{
		jx = false;
		if (bT)
		{
			return;
		}
		long RaP = Stopwatch.GetTimestamp();
		jB.o((string P_0, string P_1) =>
		{
			SKImage sKImage = Bh.o__dup100416(P_1, bL);
			jD++;
			jZ.Add(P_1);
			if (sKImage != null)
			{
				WV.o(P_1, bL, sKImage);
			}
			o__dup100481(P_0, sKImage);
		}, () => Stopwatch.GetElapsedTime(RaP).TotalMilliseconds, 12.0);
		a();
	}

	private void U()
	{
		long Rev = Stopwatch.GetTimestamp();
		WV.o();
		jX.o((string P_0, string P_1) =>
		{
			jZ.Add(P_1);
			SKImage sKImage = Bh.o__dup100416(P_1, bL);
			if (sKImage != null && WV.o(P_1, bL, sKImage))
			{
				o__dup100481(P_0, sKImage);
			}
		}, () => Stopwatch.GetElapsedTime(Rev).TotalMilliseconds, 12.0);
	}

	private string o__dup100482(ApplicationWindow P_0)
	{
		return vq.o__dup535(v__dup100495(P_0), P_0.WinFileName);
	}

	private string? v__dup100495(ApplicationWindow P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0.AppUserModelID))
		{
			if (!Q__dup100506(P_0.WinFileName))
			{
				return o__dup100483(P_0.ProcId);
			}
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ah();
		}
		return P_0.AppUserModelID;
	}

	private static bool Q__dup100506(string? P_0)
	{
		return string.Equals(P_0, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.n()), StringComparison.OrdinalIgnoreCase);
	}

	private string? R__dup100502(ApplicationWindow P_0)
	{
		return vq.o__dup536(o__dup100483(P_0.ProcId), P_0.AppUserModelID, P_0.WinFileName);
	}

	private static string Q__dup100507(ApplicationWindow P_0)
	{
		if (vq.o__dup537(P_0.WinFileName) && !string.IsNullOrWhiteSpace(P_0.Title))
		{
			return P_0.Title;
		}
		if (string.IsNullOrWhiteSpace(P_0.WinFileDescription))
		{
			return Path.GetFileNameWithoutExtension(P_0.WinFileName ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		return P_0.WinFileDescription;
	}

	private string? o__dup100483(uint? P_0)
	{
		if (P_0.HasValue)
		{
			uint valueOrDefault = P_0.GetValueOrDefault();
			if (jA.TryGetValue(valueOrDefault, out string value))
			{
				return value;
			}
			nint num = o__dup100485(4096u, false, valueOrDefault);
			if (num == 0)
			{
				return null;
			}
			try
			{
				uint num2 = 256u;
				char[] array = new char[num2];
				string text = ((o__dup100486(num, ref num2, array) == 0) ? new string(array, 0, (int)(num2 - 1)) : null);
				jA[valueOrDefault] = text;
				return text;
			}
			finally
			{
				R__dup100503(num);
			}
		}
		return null;
	}

	private SKImage? o__dup100484(ImageSource? P_0)
	{
		if (!(P_0 is BitmapSource source))
		{
			return null;
		}
		if (jp.TryGetValue(P_0, out SKImage value))
		{
			return value;
		}
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(source, PixelFormats.Pbgra32, null, 0.0);
		int pixelWidth = formatConvertedBitmap.PixelWidth;
		int pixelHeight = formatConvertedBitmap.PixelHeight;
		int num = pixelWidth;
		if (num <= 0 || pixelHeight <= 0)
		{
			return null;
		}
		byte[] array = new byte[num * pixelHeight * 4];
		formatConvertedBitmap.CopyPixels(array, num * 4, 0);
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		try
		{
			SKImage sKImage = SKImage.FromPixelCopy(new SKImageInfo(num, pixelHeight, SKColorType.Bgra8888, SKAlphaType.Premul), gCHandle.AddrOfPinnedObject(), num * 4);
			if (sKImage != null)
			{
				jp.AddOrUpdate(P_0, sKImage);
			}
			return sKImage;
		}
		finally
		{
			gCHandle.Free();
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "OpenProcess")]
	private static extern nint o__dup100485(uint P_0, bool P_1, uint P_2);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	private static extern bool R__dup100503(nint P_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetApplicationUserModelId")]
	private static extern int o__dup100486(nint P_0, ref uint P_1, [Out] char[] P_2);

	private void c()
	{
		if (by == null || jc || jo)
		{
			return;
		}
		jc = true;
		try
		{
			NotifyIcon[] array = by.TrayIcons.ToArray();
			foreach (NotifyIcon notifyIcon in array)
			{
				if (!Q__dup100508(notifyIcon.HWnd))
				{
					by.TrayIcons.Remove(notifyIcon);
					jU.Remove(notifyIcon.HWnd);
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ax() + notifyIcon.Title + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aI());
				}
				else if (notifyIcon.CallbackMessage == 0 && !notifyIcon.IsHidden && !jE.Contains(notifyIcon.GUID))
				{
					o__dup100487(notifyIcon, false);
				}
			}
		}
		finally
		{
			jc = false;
		}
	}

	private void o__dup100487(NotifyIcon P_0, bool P_1)
	{
		nint hWnd = P_0.HWnd;
		if (!jU.TryGetValue(hWnd, out var value) || (P_1 && !(DateTime.UtcNow - value < jO)))
		{
			jU[hWnd] = DateTime.UtcNow;
			if (Wm.o__dup100208(hWnd))
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ax() + P_0.Title + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.au());
			}
		}
	}

	private void o__dup100488(NotifyIcon P_0, MouseButton P_1, SKRectI P_2)
	{
		if (jv.ContainsKey(Path.GetFileName(P_0.Path ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())))
		{
			o__dup100477(P_0);
			return;
		}
		o__dup100487(P_0, true);
		DispatcherTimer Rau = new DispatcherTimer(DispatcherPriority.Normal, bY)
		{
			Interval = jH
		};
		Rau.Tick += delegate
		{
			Rau.Stop();
			if (!bT)
			{
				NotifyIcon notifyIcon = v__dup100496(P_0);
				if (notifyIcon != null && notifyIcon.CallbackMessage != 0)
				{
					v__dup100497(notifyIcon, P_1, P_2);
				}
				else
				{
					o__dup100477(P_0);
				}
			}
		};
		Rau.Start();
	}

	private NotifyIcon? v__dup100496(NotifyIcon P_0)
	{
		NotifyIcon? notifyIcon = by?.TrayIcons.FirstOrDefault((NotifyIcon notifyIcon2) => notifyIcon2 == P_0);
		if (notifyIcon == null)
		{
			NotificationArea? notificationArea = by;
			if (notificationArea == null)
			{
				return null;
			}
			notifyIcon = notificationArea.TrayIcons.FirstOrDefault((NotifyIcon notifyIcon2) => (!(P_0.GUID != Guid.Empty)) ? (notifyIcon2.UID == P_0.UID && string.Equals(notifyIcon2.Path, P_0.Path, StringComparison.OrdinalIgnoreCase) && Q__dup100508(notifyIcon2.HWnd)) : (notifyIcon2.GUID == P_0.GUID));
		}
		return notifyIcon;
	}

	private static void v__dup100497(NotifyIcon P_0, MouseButton P_1, SKRectI P_2)
	{
		o__dup100478(P_0, P_2);
		uint mouse = o__dup100479(P_2.MidX, P_2.MidY);
		P_0.IconMouseDown(P_1, mouse, (int)p());
		P_0.IconMouseUp(P_1, mouse, (int)p());
	}

	private static string R__dup100504(NotifyIcon P_0)
	{
		if (!(P_0.GUID != Guid.Empty))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted((long)P_0.HWnd, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.UID);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return P_0.GUID.ToString();
	}

	[DllImport("user32.dll", EntryPoint = "IsWindow")]
	private static extern bool Q__dup100508(nint P_0);

	[CompilerGenerated]
	private void o__dup100489(object? _, EventArgs P_1)
	{
		bG?.Stop();
		bG = null;
		if (!bT && !jo)
		{
			N__dup100515();
		}
	}

	[CompilerGenerated]
	private void h()
	{
		jo = true;
		jg?.Stop();
		o__dup100471(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ae());
		if (by != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ar());
			defaultInterpolatedStringHandler.AppendFormatted(Wm.o__dup100207(M()));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aA());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	[CompilerGenerated]
	private void I()
	{
		if (!bT)
		{
			jo = false;
			jg?.Start();
			if (by == null)
			{
				Z__dup100514();
			}
			else
			{
				o__dup100471(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aT());
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(33, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aq());
				defaultInterpolatedStringHandler.AppendFormatted(Wm.o__dup100209());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ai());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			a();
		}
	}

	[CompilerGenerated]
	private void v__dup100498(object? _, EventArgs P_1)
	{
		a();
	}
}

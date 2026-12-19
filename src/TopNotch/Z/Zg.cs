using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Shell;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using E;
using Microsoft.Win32;
using N;
using NotchPixel;
using NotchPixel.Core.Agents;
using NotchPixel.Core.Widgets;
using NotchPixel.Scene;
using Q;
using R;
using SkiaSharp;
using W;
using X;
using k;
using o;
using v;

namespace Z;

internal static class Zg
{
	[ComImport]
	[Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface o
	{
		void o(nint P_0, ref Guid P_1, ref Guid P_2, out nint P_3);

		void o(out o P_0);

		void o(uint P_0, out nint P_1);

		void o(uint P_0, out uint P_1);

		void o(o P_0, uint P_1, out int P_2);
	}

	private const uint vyR = 0u;

	public static string? o__dup100257(string P_0)
	{
		nint num = 0;
		try
		{
			o__dup100258(P_0, 0, typeof(o).GUID, out o o2);
			try
			{
				o2.o(0u, out num);
				string text = Marshal.PtrToStringUni(num);
				return string.IsNullOrWhiteSpace(text) ? null : text;
			}
			finally
			{
				Marshal.ReleaseComObject(o2);
			}
		}
		catch (Exception ex) when ((ex is COMException || ex is FileNotFoundException || ex is ArgumentException || ex is InvalidCastException) ? true : false)
		{
			return null;
		}
		finally
		{
			if (num != 0)
			{
				Marshal.FreeCoTaskMem(num);
			}
		}
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHCreateItemFromParsingName", PreserveSig = false)]
	private static extern void o__dup100258(string P_0, nint P_1, [MarshalAs(UnmanagedType.LPStruct)] Guid P_2, out o P_3);
}
internal static class ZG
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string QEX;

		[CompilerGenerated]
		private  string QEZ;

		[CompilerGenerated]
		private readonly string? QEN;

		[CompilerGenerated]
		private Type QcO
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public string? QcH
		{
			[CompilerGenerated]
			get
			{
				return QEN;
			}
			[CompilerGenerated]
			init
			{
				QEN = value;
			}
		}

		public o(string P_0, string P_1, string? Path)
		{
			QEX = P_0;
			QEZ = P_1;
			QEN = Path;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return QEX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102336(string P_0)
		{
			QEX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R()
		{
			return QEZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string P_0)
		{
			QEZ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.am());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup102337(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup102337(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nu());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
			P_0.Append((object?)R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUe());
			P_0.Append((object?)QcH);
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
			return ((EqualityComparer<Type>.Default.GetHashCode(QcO) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QEX)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QEZ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QEN);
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
				if ((object)P_0 != null && QcO == P_0.QcO && EqualityComparer<string>.Default.Equals(QEX, P_0.QEX) && EqualityComparer<string>.Default.Equals(QEZ, P_0.QEZ))
				{
					return EqualityComparer<string>.Default.Equals(QEN, P_0.QEN);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o E()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			QEX = P_0.QEX;
			QEZ = P_0.QEZ;
			QEN = P_0.QEN;
		}

		[CompilerGenerated]
		public void o__dup102338(out string P_0, out string P_1, out string? Path)
		{
			P_0 = v();
			P_1 = R();
			Path = QcH;
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<IReadOnlyList<ZX>> QEl;

		public static Func<nint, nint, bool> QEC;

		public static Func<BB> QEM;

		public static Func<IReadOnlyList<o>> QED;

		public static Action QEF;

		public static Func<string, string> QEx;

		public static Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> QEp;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R QEg = new R();

		public static Func<(string Key, string Label), string> QEa;

		public static Action QEe;

		public static EventHandler QEt;

		public static Action QEw;

		public static Action QEf;

		public static Func<int, (string, string)> QEA;

		public static Func<int, (string, string)> QEd;

		public static Action QEO;

		public static Func<DateTimeOffset> QEH;

		public static Func<DateTimeOffset> QEU;

		public static Func<DateTimeOffset> QEc;

		public static Func<DateTimeOffset> QEh;

		public static Func<DateTimeOffset> QEI;

		public static EventHandler QEu;

		public static Func<o, string> QES;

		public static RoutedEventHandler QEK;

		public static Action QEV;

		public static Action QEs;

		public static Action QEY;

		public static Action QEL;

		public static Func<global::W.WI, global::W.WI> QEy;

		public static Func<FrameworkElement, (FrameworkElement Part, double Width)> QEr;

		public static Func<ToggleButton, bool> QET;

		public static Action QEq;

		public static DispatcherUnhandledExceptionEventHandler QEi;

		public static Action QEb;

		public static EventHandler QEj;

		public static Action<string> QEn;

		public static MouseButtonEventHandler QEJ;

		public static Func<Zm.o, (string Code, string Name)> QEm;

		public static Action QEz;

		public static Action QEG;

		public static Func<global::v.vH, (string, string)> QEP;

		public static Func<global::v.vH, (string, string)> QWo;

		public static Func<global::v.vH, (string, string)> QWv;

		public static Func<Uri, string> QWR;

		public static MouseButtonEventHandler QWQ;

		public static RoutedEventHandler QWE;

		public static Func<ToggleButton, bool> QWW;

		public static Action QWk;

		public static Predicate<WeakReference<NZ>> QWB;

		public static Func<global::W.WO, bool> QWX;

		public static Action QWZ;

		public static Func<string, (string Id, string Name)> QWN;

		public static Func<(string Id, string Name), string> QWl;

		public static Action QWC;

		public static Func<global::W.WS, bool> QWM;

		public static Func<global::W.WS, bool> QWD;

		public static Func<global::W.WS, bool> QWF;

		public static Action QWx;

		public static EventHandler QWp;

		public static Func<global::v.vF, bool> QWg;

		public static EventHandler QWa;

		public static Action QWe;

		public static Action QWt;

		public static Func<Zm.o, (string Code, string Name)> QWw;

		public static Action QWf;

		public static Action<bool> QWA;

		public static Action QWd;

		internal string o((string Key, string Label) o)
		{
			return o.Key;
		}

		internal void o()
		{
		}

		internal void o(object? _, EventArgs P_1)
		{
			vjK = null;
			Volatile.Write(ref vjs, value: false);
		}

		internal void v()
		{
			Interlocked.Exchange(ref vji, 0);
			string[] array = vjq.Keys.ToArray();
			foreach (string key in array)
			{
				if (vjq.TryRemove(key, out XZ value))
				{
					if (vjr.TryGetValue(key, out Window value2))
					{
						ZG.o__dup102118(value2, value);
						Dictionary<string, XZ> vjT = ZG.vjT;
						XZ xZ = value.B();
						xZ.o(Array.Empty<byte>());
						vjT[key] = xZ;
					}
					ArrayPool<byte>.Shared.Return(value.v());
				}
			}
		}

		internal void R__dup102343()
		{
		}

		internal (string, string) o(int P_0)
		{
			return (P_0.ToString(), P_0.ToString());
		}

		internal (string, string) v(int P_0)
		{
			return ((P_0 * 5).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd()), (P_0 * 5).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd()));
		}

		internal void Q()
		{
		}

		internal DateTimeOffset E()
		{
			return DateTimeOffset.Now.AddMinutes(10.0);
		}

		internal DateTimeOffset W()
		{
			return DateTimeOffset.Now.AddMinutes(30.0);
		}

		internal DateTimeOffset k()
		{
			return DateTimeOffset.Now.AddHours(1.0);
		}

		internal DateTimeOffset B()
		{
			return ZG.o__dup102128(DateTimeOffset.Now);
		}

		internal DateTimeOffset X()
		{
			return new DateTimeOffset(DateTime.Today.AddDays(1.0).AddHours(9.0), DateTimeOffset.Now.Offset);
		}

		internal void v(object? _, EventArgs P_1)
		{
			vnE = null;
		}

		internal string o(o P_0)
		{
			return P_0.R();
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLW());
		}

		internal void Z()
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLk());
		}

		internal void N()
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLB());
		}

		internal void l()
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLX());
		}

		internal void C()
		{
		}

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.D(true);
			return wI;
		}

		internal (FrameworkElement Part, double Width) o(FrameworkElement P_0)
		{
			return (Part: P_0, Width: P_0.Width);
		}

		internal bool o(ToggleButton P_0)
		{
			return P_0.IsChecked != true;
		}

		internal void M()
		{
		}

		internal void o(object P_0, DispatcherUnhandledExceptionEventArgs P_1)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLZ() + P_1.Exception);
			P_1.Handled = true;
		}

		internal void D()
		{
			if (vny == null)
			{
				return;
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? vnY = ZG.vnY;
			if (!vnY.HasValue || !vny.IsVisible)
			{
				return;
			}
			d__dup102311();
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) value = ZG.vnY.Value;
			global::W.WI item = value.Item1;
			Nk item2 = value.Item2;
			Action<Func<global::W.WI, global::W.WI>> item3 = value.Item3;
			item = vnV ?? item;
			string vnn = ZG.vnn;
			vni = ((vnn != null) ? new (string, double)?((vnn, vnJ?.VerticalOffset ?? 0.0)) : (((string, double)?)null));
			vnb = true;
			try
			{
				ZG.v__dup102238(item, item2, item3);
			}
			finally
			{
				vnb = false;
				vni = null;
			}
		}

		internal void R__dup102344(object? _, EventArgs P_1)
		{
			vJE?.Stop();
			vJE = null;
			Window vny = ZG.vny;
			if (vny != null && !vny.IsVisible && !vnP)
			{
				vnq = true;
				try
				{
					vny.Close();
				}
				finally
				{
					vnq = false;
				}
				ZG.vny = null;
				vnr = null;
				vnT = default;
				vnJ = null;
				vnn = null;
				vni = null;
				vnw = null;
				vJO = null;
				vJU = null;
				vJe.Clear();
				vJt.Clear();
				vJA.Clear();
				vJF.Clear();
				vju.Clear();
				lock (vnk)
				{
					vnk.Clear();
				}
				vjI = null;
				vnB = null;
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLN());
				vJR?.Invoke();
			}
		}

		internal void o(string P_0)
		{
			Grid vnw = ZG.vnw;
			if (vnw != null)
			{
				ZG.o__dup102147((DependencyObject)vnw, P_0);
			}
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			Keyboard.ClearFocus();
		}

		internal (string Code, string Name) o(Zm.o P_0)
		{
			return (Code: P_0.v(), Name: P_0.R());
		}

		internal void F()
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLl());
		}

		internal void x()
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLC());
		}

		internal (string, string) o(global::v.vH P_0)
		{
			return (P_0.v(), P_0.v());
		}

		internal (string, string) v(global::v.vH P_0)
		{
			return (P_0.v(), P_0.v());
		}

		internal (string, string) R__dup102345(global::v.vH P_0)
		{
			return (P_0.v(), P_0.v());
		}

		internal string o(Uri P_0)
		{
			if (!P_0.IsDefaultPort || !(P_0.AbsolutePath == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew()) || !(P_0.Scheme == Uri.UriSchemeHttps))
			{
				return P_0.ToString();
			}
			return P_0.Host;
		}

		internal void v(object P_0, MouseButtonEventArgs P_1)
		{
			Window.GetWindow((DependencyObject)P_0)?.DragMove();
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			Window.GetWindow((DependencyObject)P_0)?.Close();
		}

		internal bool v(ToggleButton P_0)
		{
			return P_0.IsChecked != true;
		}

		internal void p()
		{
		}

		internal bool o(WeakReference<NZ> P_0)
		{
			NZ target;
			return !P_0.TryGetTarget(out target);
		}

		internal bool o(global::W.WO P_0)
		{
			return P_0.v().Length > 0;
		}

		internal void g()
		{
		}

		internal (string Id, string Name) v(string P_0)
		{
			return (Id: P_0, Name: BO.o(P_0));
		}

		internal string v((string Id, string Name) a)
		{
			return a.Name;
		}

		internal void a()
		{
		}

		internal bool o(global::W.WS P_0)
		{
			return P_0.v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF();
		}

		internal bool v(global::W.WS P_0)
		{
			return P_0.v() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF();
		}

		internal bool R__dup102346(global::W.WS P_0)
		{
			return P_0.v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF();
		}

		internal void e()
		{
		}

		internal void Q(object? _, EventArgs P_1)
		{
			vJS = null;
		}

		internal bool o(global::v.vF P_0)
		{
			return !P_0.Q();
		}

		internal void E(object? _, EventArgs P_1)
		{
			vJK = null;
		}

		internal void t()
		{
		}

		internal void w()
		{
		}

		internal (string Code, string Name) v(Zm.o P_0)
		{
			return (Code: P_0.v(), Name: P_0.R());
		}

		internal void f()
		{
			ZG.e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLM());
		}

		internal void o(bool P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLD());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
			global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		internal void A()
		{
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public global::W.WI QWO;

		public Action<Func<global::W.WI, global::W.WI>> QWH;

		public Action QWU;

		internal double o(string P_0)
		{
			return Math.Abs(double.Parse(P_0, CultureInfo.InvariantCulture) - QWO.s());
		}

		internal void v(string P_0)
		{
			QWH((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100311(double.Parse(P_0, CultureInfo.InvariantCulture));
				return wI;
			});
			QWU();
		}

		internal void R(string P_0)
		{
			QWH((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100296(t__dup102304(P_0));
				return wI;
			});
			QWU();
		}

		internal void Q__dup102348(string P_0)
		{
			QWH((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100302(t__dup102304(P_0));
				return wI;
			});
		}

		internal bool o(bool P_0)
		{
			QWH((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.x(P_0);
				return wI;
			});
			return P_0;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string QWc;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100311(double.Parse(QWc, CultureInfo.InvariantCulture));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public string QWh;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.v__dup100296(t__dup102304(QWh));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public string QWI;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.R__dup100302(t__dup102304(QWI));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public bool QWu;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.x(QWu);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public (FrameworkElement Part, double Width)[] QWS;

		public FrameworkElement QWK;

		public UIElement QWV;

		public Grid QWs;

		public Thickness QWY;

		public bool QWL;

		public FrameworkElement QWy;

		public HorizontalAlignment QWr;

		internal double o()
		{
			if (QWS.Length != 0 && QWS[0].Part == QWK)
			{
				return QWS[0].Width;
			}
			(FrameworkElement, double)[] array = QWS;
			for (int num = 0; num < array.Length; num++)
			{
				(FrameworkElement, double) tuple = array[num];
				FrameworkElement item = tuple.Item1;
				double item2 = tuple.Item2;
				item.Width = item2;
			}
			QWV.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
			return QWV.DesiredSize.Width;
		}

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			if (!P_1.WidthChanged || QWs.ActualWidth <= 0.0)
			{
				return;
			}
			bool flag = QWs.ActualWidth < o() + 24.0 + 220.0;
			(FrameworkElement, double)[] array = QWS;
			for (int num = 0; num < array.Length; num++)
			{
				(FrameworkElement, double) tuple = array[num];
				FrameworkElement item = tuple.Item1;
				double item2 = tuple.Item2;
				item.Width = (flag ? Math.Min(item2, QWs.ActualWidth - QWY.Left - QWY.Right) : item2);
			}
			if (flag != QWL)
			{
				QWL = flag;
				Grid.SetRow(QWV, flag ? 1 : 0);
				Grid.SetColumn(QWV, (!flag) ? 1 : 0);
				Grid.SetColumnSpan(QWy, (!flag) ? 1 : 2);
				QWy.Margin = new Thickness(0.0, 0.0, (!flag) ? 24 : 0, 0.0);
				if (QWK != null)
				{
					QWK.HorizontalAlignment = ((!flag) ? QWr : HorizontalAlignment.Left);
					QWK.Margin = (flag ? new Thickness(QWY.Left, QWY.Top + 10.0, QWY.Right, QWY.Bottom) : QWY);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public bool? QWT;

		public TextBlock QWq;

		public FrameworkElement QWi;

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			bool flag = P_1.NewSize.Width < 440.0;
			if (flag != QWT)
			{
				QWT = flag;
				Grid.SetColumnSpan(QWq, (!flag) ? 1 : 2);
				QWq.Margin = new Thickness(0.0, 0.0, (!flag) ? 12 : 0, 0.0);
				Grid.SetRow(QWi, flag ? 1 : 0);
				Grid.SetColumn(QWi, (!flag) ? 1 : 0);
				QWi.HorizontalAlignment = ((!flag) ? HorizontalAlignment.Stretch : HorizontalAlignment.Left);
				QWi.Margin = new Thickness(0.0, flag ? 10 : 0, 0.0, 0.0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public Func<bool, bool> QWb;

		public NZ QWj;

		internal void o(bool P_0)
		{
			bool flag = QWb(P_0);
			if (flag != P_0)
			{
				QWj.o(flag, true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public List<ToggleButton> QWn;

		public Action<string> QWJ;

		public Border QWm;

		public WrapPanel QWz;

		public RoutedEventHandler QWG;

		public RoutedEventHandler QWP;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			ToggleButton toggleButton = (ToggleButton)P_0;
			foreach (ToggleButton item in QWn)
			{
				if (item != toggleButton)
				{
					item.IsChecked = false;
				}
			}
			QWJ((string)toggleButton.Tag);
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			if (QWn.All((ToggleButton toggleButton) => toggleButton.IsChecked != true))
			{
				((ToggleButton)P_0).IsChecked = true;
			}
		}

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			double num = ((QWn.Count > 0) ? (QWn[0].ActualHeight + 2.0) : 0.0);
			QWm.CornerRadius = new CornerRadius((num > 0.0 && QWz.ActualHeight > num * 1.5) ? 14 : 17);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public string Qko;

		public ComboBox Qkv;

		public Action<string> QkR;

		internal bool o((string Key, string Label) o)
		{
			return o.Key == Qko;
		}

		internal void o(object P_0, SelectionChangedEventArgs P_1)
		{
			if (Qkv.SelectedItem is ComboBoxItem { Tag: string tag } && tag != Qko)
			{
				Qko = tag;
				QkR(tag);
			}
		}
	}

	[CompilerGenerated]
	private sealed class M
	{
		public TextBox QkQ;

		public string QkE;

		public Action<string> QkW;

		public bool Qkk;

		public Button QkB;

		internal void o()
		{
			string text = QkQ.Text.Trim();
			if (!(text == QkE))
			{
				QkW(text);
				if (Qkk)
				{
					QkQ.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					QkE = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					ZG.o__dup102159(QkB, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sd());
				}
				else
				{
					QkE = text;
					ZG.o__dup102159(QkB, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
				}
			}
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			ZG.o__dup102158(QkB, QkQ.Text.Trim() != QkE);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o();
			Keyboard.ClearFocus();
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				o();
				Keyboard.ClearFocus();
			}
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public DispatcherTimer QkX;

		public Button QkZ;

		internal void o(object? _, EventArgs P_1)
		{
			QkX.Stop();
			ZG.o__dup102158(QkZ, false);
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public DispatcherTimer QkN;

		public Action<int> Qkl;

		public int QkC;

		public TextBlock QkM;

		public string QkD;

		internal void o(object? _, EventArgs P_1)
		{
			QkN.Stop();
			Qkl(QkC);
		}

		internal void o(int P_0)
		{
			QkC = P_0;
			QkM.Text = P_0 + QkD;
			QkN.Stop();
			QkN.Start();
		}
	}

	[CompilerGenerated]
	private sealed class x
	{
		public Window QkF;

		public bool Qkx;

		public Button Qkp;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				QkF.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void o()
		{
			Qkx = true;
			QkF.Close();
		}

		internal void v()
		{
			QkF.Close();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QkF.Close();
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QkF);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			Qkp.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public TextBox Qkg;

		public int Qka;

		public int Qke;

		public int Qkt;

		public Button Qkw;

		public Action<int> Qkf;

		internal void o()
		{
			if (!int.TryParse(Qkg.Text.Trim(), out var result))
			{
				Qkg.Text = Qka.ToString();
				return;
			}
			result = Math.Clamp(result, Qke, Qkt);
			Qkg.Text = result.ToString();
			if (result == Qka)
			{
				ZG.o__dup102158(Qkw, false);
				return;
			}
			Qka = result;
			Qkf(result);
			ZG.o__dup102159(Qkw, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			ZG.o__dup102158(Qkw, Qkg.Text.Trim() != Qka.ToString());
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o();
			Keyboard.ClearFocus();
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				o();
				Keyboard.ClearFocus();
			}
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public TextBox QkA;

		public string Qkd;

		public bool QkO;

		public Button QkH;

		public string QkU;

		public Action<string> Qkc;

		public bool Qkh;

		public string QkI;

		internal void o()
		{
			QkA.Text = ((Qkd.Length > 0) ? Qkd : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLF()));
			QkA.Foreground = ((Qkd.Length > 0) ? vnO : vJl);
		}

		internal void o(string P_0)
		{
			Qkd = P_0;
			QkO = true;
			o();
			QkA.Foreground = vnO;
			ZG.o__dup102158(QkH, Qkd != QkU);
		}

		internal void v()
		{
			if (!(Qkd == QkU))
			{
				QkU = Qkd;
				Qkc(Qkd);
				ZG.o__dup102159(QkH, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			Qkh = true;
			QkO = Qkd != QkU;
			if (!QkO)
			{
				QkA.Text = QkI;
				QkA.Foreground = vnO;
			}
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			Qkh = false;
			v();
			o();
		}

		internal void R(object P_0, RoutedEventArgs P_1)
		{
			v();
			Keyboard.ClearFocus();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (Qkh && !QkO)
			{
				string text = S__dup102321();
				QkA.Text = ((text.Length > 0) ? (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR()) : QkI);
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			P_1.Handled = true;
			Key key = ((P_1.Key == Key.System) ? P_1.SystemKey : P_1.Key);
			if ((key == Key.Back || key == Key.Delete) ? true : false)
			{
				o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				return;
			}
			if (key == Key.Escape)
			{
				Qkd = QkU;
				ZG.o__dup102158(QkH, false);
				Keyboard.ClearFocus();
				return;
			}
			string text = S__dup102321();
			if (key == Key.Return && text.Length == 0)
			{
				v();
				Keyboard.ClearFocus();
				return;
			}
			QkO = false;
			if (((uint)(key - 70) <= 1u || (uint)(key - 116) <= 5u) ? true : false)
			{
				QkA.Text = ((text.Length > 0) ? (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR()) : QkI);
				return;
			}
			if (text.Length == 0)
			{
				QkA.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLx());
				return;
			}
			string text2 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR() + global::R.RC.R((uint)KeyInterop.VirtualKeyFromKey(key));
			if (!global::R.RC.o(text2, out var _))
			{
				QkA.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLp());
			}
			else
			{
				o(text2);
			}
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public Action Qku;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			Qku();
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public global::W.WI QkS;

		public string QkK;

		public string QkV;

		public EventHandler Qks;

		internal void o()
		{
			Window vjS = ZG.vjS;
			if (vjS != null)
			{
				vjS.Closed += delegate
				{
					ZG.o__dup102099(QkS, QkK, QkV);
				};
			}
			else
			{
				ZG.o__dup102162(QkS);
				ZG.o__dup102098(QkK, QkV, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			ZG.o__dup102099(QkS, QkK, QkV);
		}
	}

	[CompilerGenerated]
	private sealed class t
	{
		public ManualResetEventSlim QkY;

		internal void o()
		{
			vnL = Dispatcher.CurrentDispatcher;
			vnL.UnhandledException += (object P_0, DispatcherUnhandledExceptionEventArgs P_1) =>
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLZ() + P_1.Exception);
				P_1.Handled = true;
			};
			QkY.Set();
			Dispatcher.Run();
		}
	}

	[CompilerGenerated]
	private sealed class w<o> where o : notnull
	{
		public TaskCompletionSource<o> QkL;

		public Func<o> Qky;

		internal void o__dup102369()
		{
			try
			{
				QkL.SetResult(Qky());
			}
			catch (Exception exception)
			{
				QkL.SetException(exception);
			}
		}
	}

	[CompilerGenerated]
	private sealed class f<o> where o : notnull
	{
		public Dispatcher Qkr;

		public Action<o> QkT;

		public string Qkq;

		public Action Qki;

		internal void o__dup102370(Task<o> t)
		{
			if (t.IsCompletedSuccessfully)
			{
				Qkr.BeginInvoke((Action)(() =>
				{
					QkT(t.Result);
				}));
				return;
			}
			global::W.WA.o__dup100001(Qkq + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + (t.Exception?.GetBaseException().Message ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLa()));
			if (Qki != null)
			{
				Qkr.BeginInvoke(Qki);
			}
		}
	}

	[CompilerGenerated]
	private sealed class A<o> where o : notnull
	{
		public Task<o> Qkb;

		public f<o> Qkj;

		internal void o__dup102371()
		{
			Qkj.QkT(Qkb.Result);
		}
	}

	[CompilerGenerated]
	private sealed class d
	{
		public string Qkn;

		internal void o()
		{
			Window vny = ZG.vny;
			if (vny != null && vny.IsVisible)
			{
				Grid vnw = ZG.vnw;
				if (vnw != null && ZG.o__dup102147((DependencyObject)vnw, Qkn))
				{
					return;
				}
			}
			if ((object)vnV != null)
			{
				global::W.WI wI = vnV.Qa();
				wI.W(Qkn);
				vnV = wI;
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? vnY = ZG.vnY;
			if (vnY.HasValue)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = vnY.GetValueOrDefault();
				global::W.WI wI2 = valueOrDefault.Item1.Qa();
				wI2.W(Qkn);
				ZG.vnY = (wI2, valueOrDefault.Item2, valueOrDefault.Item3);
			}
		}
	}

	[CompilerGenerated]
	private sealed class O
	{
		public IReadOnlyList<global::Q.Qt> QkJ;

		internal void o()
		{
			if ((object)vnV != null)
			{
				global::W.WI wI = vnV.Qa();
				wI.o__dup100312(QkJ);
				vnV = wI;
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? vnY = ZG.vnY;
			if (vnY.HasValue)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = vnY.GetValueOrDefault();
				global::W.WI wI2 = valueOrDefault.Item1.Qa();
				wI2.o__dup100312(QkJ);
				ZG.vnY = (wI2, valueOrDefault.Item2, valueOrDefault.Item3);
			}
			vJO?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class H
	{
		public Func<global::W.WI, global::W.WI> Qkm;

		internal void o()
		{
			if ((object)vnV != null)
			{
				vnV = Qkm(vnV);
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? vnY = ZG.vnY;
			if (vnY.HasValue)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = vnY.GetValueOrDefault();
				ZG.vnY = (Qkm(valueOrDefault.Item1), valueOrDefault.Item2, valueOrDefault.Item3);
			}
			vJU?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class U
	{
		public int Qkz;

		public global::W.WI QkG;

		internal void o()
		{
			ZG.o__dup102195(Qkz);
			if (Qkz >= vnm)
			{
				if ((object)vnV != null)
				{
					vnV = QkG;
				}
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? vnY = ZG.vnY;
				if (vnY.HasValue)
				{
					(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = vnY.GetValueOrDefault();
					ZG.vnY = (QkG, valueOrDefault.Item2, valueOrDefault.Item3);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class c
	{
		public Func<global::W.WI, global::W.WI> QkP;

		public int QBo;

		internal global::W.WI o(global::W.WI P_0)
		{
			try
			{
				return QkP(P_0);
			}
			finally
			{
				Volatile.Write(ref vnz, QBo);
			}
		}
	}

	[CompilerGenerated]
	private sealed class h
	{
		public global::W.WI QBv;

		public Nk QBR;

		public Action<Func<global::W.WI, global::W.WI>> QBQ;

		internal void o()
		{
			vnY = (QBv, QBR, QBQ);
			Window vny = ZG.vny;
			if (vny != null && vny.IsVisible && !QUK.HasValue)
			{
				E__dup102271(ZG.vny);
			}
			else
			{
				v__dup102238(QBv, QBR, QBQ);
			}
		}
	}

	[CompilerGenerated]
	private sealed class I
	{
		public Window QBE;

		public long QBW;

		public Stopwatch QBk;

		public bool QBB;

		public bool QBX;

		public DispatcherTimer QBZ;

		public Window QBN;

		internal void o(object? sender, EventArgs P_1)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			QBE.LayoutUpdated -= o;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLe());
			defaultInterpolatedStringHandler.AppendFormatted(QBW);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLt());
			defaultInterpolatedStringHandler.AppendFormatted(QBk.ElapsedMilliseconds);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLw());
			defaultInterpolatedStringHandler.AppendFormatted(QBB);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}

		internal void o()
		{
			if (QBX)
			{
				return;
			}
			QBX = true;
			QBZ.Stop();
			QBE.ContentRendered -= delegate
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				QBE.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(o));
			};
			try
			{
				if (vny == QBE)
				{
					E__dup102271(QBE);
				}
			}
			catch (InvalidOperationException ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLf() + ex.Message);
			}
			finally
			{
				vnq = true;
				try
				{
					if (vny != QBN)
					{
						QBN.Close();
					}
				}
				catch (InvalidOperationException ex2)
				{
					global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLA() + ex2.Message);
				}
				finally
				{
					vnq = false;
				}
			}
		}

		internal void v(object? sender, EventArgs P_1)
		{
			QBE.Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (QBX)
				{
					return;
				}
				QBX = true;
				QBZ.Stop();
				QBE.ContentRendered -= v;
				try
				{
					if (vny == QBE)
					{
						E__dup102271(QBE);
					}
				}
				catch (InvalidOperationException ex)
				{
					global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLf() + ex.Message);
				}
				finally
				{
					vnq = true;
					try
					{
						if (vny != QBN)
						{
							QBN.Close();
						}
					}
					catch (InvalidOperationException ex2)
					{
						global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLA() + ex2.Message);
					}
					finally
					{
						vnq = false;
					}
				}
			}));
		}

		internal void R(object? _, EventArgs P_1)
		{
			o();
		}
	}

	[CompilerGenerated]
	private sealed class u
	{
		public DispatcherTimer QBl;

		public int QBC;

		public Dispatcher QBM;

		internal void o()
		{
			QBl.Stop();
			if (vnP && QBC == vJo)
			{
				vnP = false;
				Window vny = ZG.vny;
				if (vny != null)
				{
					E__dup102271(vny);
				}
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			o();
		}

		internal void v()
		{
			QBM.BeginInvoke((Action)(() =>
			{
				QBl.Stop();
				if (vnP && QBC == vJo)
				{
					vnP = false;
					Window vny = ZG.vny;
					if (vny != null)
					{
						E__dup102271(vny);
					}
				}
			}));
		}
	}

	[CompilerGenerated]
	private sealed class S
	{
		public string QBD;

		internal bool o((string Key, string Label) c)
		{
			return c.Key == QBD;
		}
	}

	[CompilerGenerated]
	private sealed class K
	{
		public Window QBF;

		public ContentControl QBx;

		internal void o(object? _, EventArgs P_1)
		{
			v__dup102234(QBF);
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape && !(Keyboard.FocusedElement is TextBox))
			{
				QBF.Close();
			}
		}

		internal void o(object? _, CancelEventArgs P_1)
		{
			if (vnq)
			{
				return;
			}
			P_1.Cancel = true;
			(Zc, float)? tuple = R__dup102256(QBF);
			QBF.Hide();
			if (tuple.HasValue)
			{
				(Zc, float) valueOrDefault = tuple.GetValueOrDefault();
				if (QBF.WindowState == WindowState.Normal)
				{
					XV.o__dup102409(valueOrDefault.Item1, valueOrDefault.Item2);
				}
			}
			d__dup102311();
			QBx.Content = null;
			a__dup102299();
		}
	}

	[CompilerGenerated]
	private sealed class V
	{
		public global::W.WI QBp;

		public Nk QBg;

		public Action<Func<global::W.WI, global::W.WI>> QBa;

		internal void o()
		{
			if (vny != null || QUK.HasValue)
			{
				return;
			}
			try
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				FrameworkElement frameworkElement = Q__dup102266(QBp, QBg, QBa);
				ZG.o__dup102168((Scale: vJm, RightToLeft: Zm.o__dup100563().E(), Surface: F__dup102293(), Glass: vna));
				new WindowInteropHelper(vny).EnsureHandle();
				frameworkElement.Measure(new System.Windows.Size(800.0, 740.0));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLd());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZB());
				global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				a__dup102299();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLO() + ex.Message);
			}
		}
	}

	[CompilerGenerated]
	private sealed class s
	{
		public global::W.WI QBe;

		public string QBt;

		public Func<string, string, double?> QBw;

		public Action<string, string> QBf;

		internal void o()
		{
			ZG.o__dup102162(QBe);
			Window vjK = ZG.vjK;
			if (vjK != null && vjK.IsVisible)
			{
				E__dup102271(ZG.vjK);
				return;
			}
			ZG.vjK = ZG.o__dup102102(QBt, QBw, QBf);
			Volatile.Write(ref vjs, value: true);
			E__dup102271(ZG.vjK);
		}
	}

	[CompilerGenerated]
	private sealed class Y
	{
		public global::W.WI QBA;

		public Action<Func<global::W.WI, global::W.WI>> QBd;

		public Nk QBO;

		public NE QBH;

		public List<(string Name, StackPanel Panel)> QBU;

		public NZ QBc;

		public Border QBh;

		public Grid QBI;

		public Grid QBu;

		public Grid QBS;

		public Grid QBK;

		public Grid QBV;

		public Grid QBs;

		public Border QBY;

		public Grid QBL;

		public Grid QBy;

		public FrameworkElement QBr;

		public FrameworkElement QBT;

		public bool QBq;

		public FrameworkElement QBi;

		public FrameworkElement QBb;

		public bool QBj;

		public FrameworkElement QBn;

		public string[] QBJ;

		public Border QBm;

		public TextBox QBz;

		public List<(string Name, Button Button, UIElement Pixel)> QBG;

		public ScrollViewer QBP;

		public StackPanel QXo;

		public (string Page, double Offset) QXv;

		public Action<string, FrameworkElement> QXR;

		public Action QXQ;

		internal void o(Func<global::W.WI, global::W.WI> P_0)
		{
			global::W.WI wI = vnV ?? QBA;
			QBA = P_0(wI);
			vnV = QBA;
			QBd(ZG.v__dup102237(P_0));
			vnY = (QBA, QBO, QBd);
			QBH?.o(QBA, wI);
		}

		internal StackPanel o(string P_0)
		{
			vJd = P_0;
			foreach (var (text, result) in QBU)
			{
				if (text == P_0)
				{
					return result;
				}
			}
			StackPanel stackPanel = new StackPanel
			{
				Margin = new Thickness(36.0, 4.0, 36.0, 28.0),
				Background = System.Windows.Media.Brushes.Transparent
			};
			stackPanel.Children.Add(ZG.C__dup102288(P_0));
			stackPanel.MouseDown += delegate
			{
				Keyboard.ClearFocus();
			};
			QBU.Add((P_0, stackPanel));
			return stackPanel;
		}

		internal void v(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.K(P_0);
				return wI;
			});
			Zm.o__dup100566(P_0);
			ZG.g__dup102297();
		}

		internal bool o(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100304(P_0);
				return wI;
			});
			return P_0;
		}

		internal void R(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.C(P_0);
				return wI;
			});
		}

		internal bool v(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Y(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool R(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100293(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool Q(bool P_0)
		{
			if (P_0 && !QBc.o())
			{
				QBc.o(true, true);
			}
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.L(P_0);
				wI.Y(wI2.RQ() | P_0);
				return wI;
			});
			return P_0;
		}

		internal bool E(bool P_0)
		{
			if (P_0 && !QBc.o())
			{
				QBc.o(true, true);
			}
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.y(P_0);
				wI.Y(wI2.RQ() | P_0);
				return wI;
			});
			return P_0;
		}

		internal bool W(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.r(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool k(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.T(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool B(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.q(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool X(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.i(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool Z(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.b(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool N(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.j(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool l(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.n(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool C(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.J(P_0);
				return wI;
			});
			return P_0;
		}

		internal void Q(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.I(P_0);
				return wI;
			});
		}

		internal void M(bool P_0)
		{
			ZG.o__dup102144((FrameworkElement?)QBh, P_0);
		}

		internal void o(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100295(P_0);
				return wI;
			});
		}

		internal void v(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(P_0);
				return wI;
			});
		}

		internal void E(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.N(P_0);
				return wI;
			});
		}

		internal void W(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100308(Enum.Parse<IslandShape>(P_0));
				return wI;
			});
			ZG.o__dup102144((FrameworkElement?)QBI, P_0 != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgK());
		}

		internal void k(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(P_0);
				return wI;
			});
			ZG.o__dup102144((FrameworkElement?)QBu, global::o.T.o__dup201(P_0) == IdleFaceKind.Pet);
		}

		internal void R(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(P_0);
				return wI;
			});
		}

		internal void Q(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.E(P_0);
				return wI;
			});
		}

		internal void B(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(P_0);
				return wI;
			});
		}

		internal void X(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.E(P_0);
				return wI;
			});
		}

		internal void E(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100301(P_0);
				return wI;
			});
		}

		internal void Z(string P_0)
		{
			if (global::E.Ew.o__dup596(P_0) && !global::E.Ew.o__dup596((vnV ?? QBA).p()) && !ZG.o__dup102098(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFV()))
			{
				ZG.g__dup102297();
				return;
			}
			NB.o(P_0);
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100294(P_0);
				wI.R__dup100300(XH.v(P_0) ?? wI2.g());
				return wI;
			});
			ZG.g__dup102297();
		}

		internal System.Windows.Media.Color N(string P_0)
		{
			return ZG.v__dup102243(QBA.p(), P_0);
		}

		internal void l(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100300(P_0);
				return wI;
			});
			ZG.g__dup102297();
		}

		internal void C(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.W(P_0);
				return wI;
			});
		}

		internal void M(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(P_0);
				return wI;
			});
		}

		internal void W(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.W(P_0);
				return wI;
			});
		}

		internal void k(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(P_0);
				return wI;
			});
		}

		internal void D(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.X(P_0);
				return wI;
			});
		}

		internal void F(string P_0)
		{
			IslandPosition QZW = Enum.Parse<IslandPosition>(P_0);
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100307(QZW);
				return wI;
			});
			FrameworkElement frameworkElement = QBS;
			IslandPosition islandPosition = QZW;
			bool flag = (uint)(islandPosition - 1) <= 1u;
			ZG.o__dup102144(frameworkElement, flag);
			ZG.o__dup102144((FrameworkElement?)QBK, ZG.o__dup102227(QZW));
		}

		internal bool D(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.f(P_0);
				return wI;
			});
			return P_0;
		}

		internal void B(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.X(P_0);
				return wI;
			});
		}

		internal bool F(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.A(P_0);
				return wI;
			});
			return P_0;
		}

		internal void x(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(P_0);
				return wI;
			});
		}

		internal bool x(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.p(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool p(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.a(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool g(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.g(P_0);
				return wI;
			});
			ZG.o__dup102144((FrameworkElement?)QBV, !P_0);
			return P_0;
		}

		internal bool a(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.w(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool e(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.t(P_0);
				return wI;
			});
			return P_0;
		}

		internal void t(bool P_0)
		{
			ZG.o__dup102144((FrameworkElement?)QBs, !P_0);
			ZG.o__dup102144((FrameworkElement?)QBV, !P_0 && !QBA.n());
			ZG.o__dup102144((FrameworkElement?)QBY, P_0);
			ZG.o__dup102144((FrameworkElement?)QBL, P_0);
		}

		internal bool w(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.e(P_0);
				return wI;
			});
			t(P_0);
			return P_0;
		}

		internal bool f(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.E(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool A(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool d(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.W(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool O(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool H(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool U(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.X(P_0);
				return wI;
			});
			return P_0;
		}

		internal void X(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100305(P_0);
				return wI;
			});
		}

		internal bool c(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(P_0);
				return wI;
			});
			ZG.o__dup102144((FrameworkElement?)QBy, P_0);
			return P_0;
		}

		internal bool h(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vW(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool I(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.H(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool u(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.U(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool S(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vv(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool K(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vR(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool V(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.c(P_0);
				return wI;
			});
			return P_0;
		}

		internal void p(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.h(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtF());
				return wI;
			});
		}

		internal void Z(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(P_0);
				return wI;
			});
		}

		internal void N(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.N(P_0);
				return wI;
			});
		}

		internal IReadOnlyList<global::Q.Qt> o()
		{
			return (vnV ?? QBA).va();
		}

		internal void o(IReadOnlyList<global::Q.Qt> P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100312(P_0);
				return wI;
			});
		}

		internal bool s(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vF(P_0);
				return wI;
			});
			return P_0;
		}

		internal void Y__dup102394(bool P_0)
		{
			ZG.o__dup102144(QBr, P_0);
		}

		internal bool L(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vD(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool y(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.d(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool r(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.O(P_0);
				return wI;
			});
			return P_0;
		}

		internal global::W.WI v()
		{
			return vnV ?? QBA;
		}

		internal void g(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.D(P_0);
				return wI;
			});
		}

		internal void l(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.C(P_0);
				return wI;
			});
		}

		internal void C(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.M(P_0);
				return wI;
			});
		}

		internal void o(Bi? P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.F(P_0?.k() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				wI.o__dup100313(P_0?.E());
				wI.v__dup100297(P_0?.W());
				return wI;
			});
		}

		internal bool T(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.I(P_0);
				return wI;
			});
			return P_0;
		}

		internal void a(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.x(P_0);
				return wI;
			});
		}

		internal void e(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.p(P_0);
				return wI;
			});
		}

		internal void t(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.g(P_0);
				return wI;
			});
		}

		internal void w(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.a(P_0);
				return wI;
			});
		}

		internal void f(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.e(P_0);
				return wI;
			});
		}

		internal void A(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.h(P_0.Trim().Trim('"'));
				return wI;
			});
		}

		internal void d(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.f(P_0.Trim());
				return wI;
			});
		}

		internal void O(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.w(P_0.Trim());
				return wI;
			});
		}

		internal void H(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.O(global::v.vp.o__dup521(global::v.vp.o__dup520(P_0).Base, global::v.vp.o__dup520(P_0).Targets));
				return wI;
			});
		}

		internal void U(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.H(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), from uri in global::v.vp.R__dup525(P_0)
					select (!uri.IsDefaultPort || !(uri.AbsolutePath == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew()) || !(uri.Scheme == Uri.UriSchemeHttps)) ? uri.ToString() : uri.Host));
				return wI;
			});
		}

		internal void c(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.U((P_0.Trim().Length > 0) ? P_0.Trim() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DG());
				return wI;
			});
		}

		internal void h(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.M(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwt());
				return wI;
			});
		}

		internal void I(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100309((bool?)(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwH()));
				return wI;
			});
		}

		internal bool q(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.m(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool i(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vM(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool b(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vx(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool j(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.z(P_0);
				return wI;
			});
			return P_0;
		}

		internal void R()
		{
			ZG.o__dup102144(QBT, QBq);
			ZG.o__dup102144(QBi, QBq);
			ZG.o__dup102144(QBb, QBq && !QBj);
			ZG.o__dup102144(QBn, QBq && !QBj);
		}

		internal bool n(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.G(P_0);
				return wI;
			});
			QBq = P_0;
			R();
			return P_0;
		}

		internal bool J(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.P(P_0);
				return wI;
			});
			QBj = P_0;
			R();
			return P_0;
		}

		internal void M(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.D(P_0);
				return wI;
			});
		}

		internal void u(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.QdJ = P_0;
				return wI;
			});
		}

		internal bool m(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vQ(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool z(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vE(P_0);
				return wI;
			});
			return P_0;
		}

		internal IReadOnlyList<global::Q.QE> Q()
		{
			return (vnV ?? QBA).RI();
		}

		internal void o(IReadOnlyList<global::Q.QE> P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100319(P_0);
				return wI;
			});
		}

		internal bool G(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vB(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool P(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vk(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool vo(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vX(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool vv(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vZ(P_0);
				return wI;
			});
			return P_0;
		}

		internal Grid D(int P_0)
		{
			return ZG.o__dup102095(P_0, (P_0 < QBA.Rr().Count) ? QBA.Rr()[P_0] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), QBA, (Action<string>)((string text) =>
			{
				o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.k(ZG.o__dup102173(wI2.Rr(), P_0, text));
					return wI;
				});
			}));
		}

		internal void S(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.s(P_0.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw()));
				return wI;
			});
		}

		internal bool vR(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vN(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool vQ(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vl(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool vE(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vo(P_0);
				return wI;
			});
			return P_0;
		}

		internal void F(int P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.F(P_0);
				return wI;
			});
		}

		internal void K(string P_0)
		{
			global::o.P QXF = global::v.vo.o__dup440(P_0, DateTimeOffset.Now, Zm.o__dup100563().v());
			if ((object)QXF == null)
			{
				return;
			}
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				global::W.WI wI3 = wI;
				IReadOnlyList<global::o.P> readOnlyList = wI2.RS();
				int num = 0;
				global::o.P[] array = new global::o.P[1 + readOnlyList.Count];
				foreach (global::o.P item in readOnlyList)
				{
					array[num] = item;
					num++;
				}
				array[num] = QXF;
				wI3.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(array));
				return wI;
			});
		}

		internal void V(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.V(P_0);
				return wI;
			});
		}

		internal void s(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Y(P_0);
				return wI;
			});
		}

		internal bool vW(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vC(P_0);
				return wI;
			});
			return P_0;
		}

		internal IReadOnlyList<global::W.WO> E()
		{
			return QBA.Rv();
		}

		internal void o(IReadOnlyList<global::W.WO> P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100316(P_0);
				return wI;
			});
		}

		internal Grid o((string Key, string Label) action)
		{
			return ZG.v__dup102232(action.Label, QBA.RR().FirstOrDefault((global::W.WH P_0) => P_0.v() == action.Key)?.R() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (Action<string>)((string P_0) =>
			{
				o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.o__dup100317(ZG.o__dup102171(wI2.RR(), action.Key, P_0));
					return wI;
				});
			}));
		}

		internal int Y__dup102395(string P_0)
		{
			int num = Array.IndexOf(QBJ, P_0);
			if (num < 0)
			{
				return QBJ.Length;
			}
			return num;
		}

		internal int o((string Name, StackPanel Panel) x, (string Name, StackPanel Panel) y)
		{
			return Y__dup102395(x.Name).CompareTo(Y__dup102395(y.Name));
		}

		internal void L(string P_0)
		{
			ZG.d__dup102311();
			vnn = P_0;
			Border border = QBm;
			bool flag = ((P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS() || P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ() || P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgk()) ? true : false);
			border.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			if (QBz.Text.Length > 0)
			{
				QBz.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			foreach (var item4 in QBG)
			{
				string item = item4.Name;
				Button item2 = item4.Button;
				UIElement item3 = item4.Pixel;
				bool flag2 = item == P_0;
				item2.Background = (flag2 ? vne : System.Windows.Media.Brushes.Transparent);
				item2.Foreground = (flag2 ? vnO : vnH);
				item2.FontWeight = (flag2 ? FontWeights.SemiBold : FontWeights.Normal);
				item3.Visibility = ((!flag2) ? Visibility.Hidden : Visibility.Visible);
			}
			foreach (var (text, content) in QBU)
			{
				if (text == P_0)
				{
					QBP.Content = content;
					QBP.ScrollToTop();
				}
			}
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			string text = QBz.Text.Trim();
			if (text.Length == 0)
			{
				if (QXo != null)
				{
					QBP.Content = QXo;
					QXo = null;
				}
				Border border = QBm;
				string vnn = ZG.vnn;
				bool flag = ((vnn == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS() || vnn == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ() || vnn == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgk()) ? true : false);
				border.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
				return;
			}
			if (QXo == null)
			{
				QXo = QBP.Content as StackPanel;
			}
			QBm.Visibility = Visibility.Collapsed;
			foreach (var item3 in QBG)
			{
				Button item = item3.Button;
				UIElement item2 = item3.Pixel;
				item.Background = System.Windows.Media.Brushes.Transparent;
				item.Foreground = vnH;
				item.FontWeight = FontWeights.Normal;
				item2.Visibility = Visibility.Hidden;
			}
			QBP.Content = ZG.o__dup102198(text, (Action<string, FrameworkElement>)((string text2, FrameworkElement frameworkElement) =>
			{
				QXo = null;
				L(text2);
				ZG.o__dup102199(QBP, frameworkElement);
			}));
			QBP.ScrollToTop();
		}

		internal void o(string P_0, FrameworkElement P_1)
		{
			QXo = null;
			L(P_0);
			ZG.o__dup102199(QBP, P_1);
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape && QBz.Text.Length > 0)
			{
				QBz.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				P_1.Handled = true;
			}
		}

		internal bool o((string Name, StackPanel Panel) p)
		{
			return p.Name == QXv.Page;
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QBP.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
			{
				QBP.ScrollToVerticalOffset(QXv.Offset);
			}));
		}

		internal void W()
		{
			QBP.ScrollToVerticalOffset(QXv.Offset);
		}
	}

	[CompilerGenerated]
	private sealed class L
	{
		public string QXE;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.K(QXE);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class y
	{
		public bool QXW;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.q(QXW);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class r
	{
		public int QXk;

		public Y QXB;

		internal void o(string P_0)
		{
			QXB.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(ZG.o__dup102173(wI2.Rr(), QXk, P_0));
				return wI;
			});
		}
	}

	[CompilerGenerated]
	private sealed class T
	{
		public string QXX;

		public r QXZ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.k(ZG.o__dup102173(P_0.Rr(), QXZ.QXk, QXX));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class q
	{
		public string QXN;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.s(QXN.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw()));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class i
	{
		public bool QXl;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vN(QXl);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class b
	{
		public bool QXC;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vl(QXC);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class j
	{
		public bool QXM;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vo(QXM);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class n
	{
		public int QXD;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.F(QXD);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class J
	{
		public global::o.P QXF;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			global::W.WI wI2 = wI;
			IReadOnlyList<global::o.P> readOnlyList = P_0.RS();
			int num = 0;
			global::o.P[] array = new global::o.P[1 + readOnlyList.Count];
			foreach (global::o.P item in readOnlyList)
			{
				array[num] = item;
				num++;
			}
			array[num] = QXF;
			wI2.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(array));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class m
	{
		public string QXx;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.V(QXx);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class z
	{
		public string QXp;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Y(QXp);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class G
	{
		public bool QXg;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.i(QXg);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class P
	{
		public bool QXa;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vC(QXa);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vo
	{
		public IReadOnlyList<global::W.WO> QXe;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100316(QXe);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vv
	{
		public (string Key, string Label) QXt;

		public Y QXw;

		internal bool o(global::W.WH P_0)
		{
			return P_0.v() == QXt.Key;
		}

		internal void o(string P_0)
		{
			QXw.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100317(ZG.o__dup102171(wI2.RR(), QXt.Key, P_0));
				return wI;
			});
		}
	}

	[CompilerGenerated]
	private sealed class vR
	{
		public string QXf;

		public vv QXA;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100317(ZG.o__dup102171(P_0.RR(), QXA.QXt.Key, QXf));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vQ
	{
		public string QXd;

		public Y QXO;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QXO.L(QXd);
		}
	}

	[CompilerGenerated]
	private sealed class vE
	{
		public (string Page, string Section) QXH;

		public Y QXU;

		internal bool o((string Name, StackPanel Panel) p)
		{
			return p.Name == QXH.Page;
		}
	}

	[CompilerGenerated]
	private sealed class vW
	{
		public string QXc;

		public vE QXh;

		public Func<TextBlock, bool> QXI;

		public Action QXu;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QXh.QXU.QBP.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
			{
				if (QXh.QXU.QBP.Content is Panel panel)
				{
					TextBlock textBlock = panel.Children.OfType<TextBlock>().FirstOrDefault((TextBlock textBlock2) => textBlock2.Text == QXc);
					if (textBlock != null)
					{
						double num = textBlock.TransformToAncestor(panel).Transform(new System.Windows.Point(0.0, 0.0)).Y;
						QXh.QXU.QBP.ScrollToVerticalOffset(Math.Max(0.0, num - 8.0));
					}
				}
			}));
		}

		internal void o()
		{
			if (QXh.QXU.QBP.Content is Panel panel)
			{
				TextBlock textBlock = panel.Children.OfType<TextBlock>().FirstOrDefault((TextBlock P_0) => P_0.Text == QXc);
				if (textBlock != null)
				{
					double num = textBlock.TransformToAncestor(panel).Transform(new System.Windows.Point(0.0, 0.0)).Y;
					QXh.QXU.QBP.ScrollToVerticalOffset(Math.Max(0.0, num - 8.0));
				}
			}
		}

		internal bool o(TextBlock P_0)
		{
			return P_0.Text == QXc;
		}
	}

	[CompilerGenerated]
	private sealed class vk
	{
		public bool QXS;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.b(QXS);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vB
	{
		public bool QXK;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.j(QXK);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vX
	{
		public bool QXV;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.n(QXV);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vZ
	{
		public bool QXs;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.J(QXs);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vN
	{
		public string QXY;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.I(QXY);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vl
	{
		public int QXL;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.v__dup100295(QXL);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vC
	{
		public int QXy;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.k(QXy);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vM
	{
		public string QXr;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.N(QXr);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vD
	{
		public bool QXT;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100304(QXT);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vF
	{
		public string QXq;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100308(Enum.Parse<IslandShape>(QXq));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vx
	{
		public string QXi;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Z(QXi);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vp
	{
		public int QXb;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Q(QXb);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vg
	{
		public int QXj;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.E(QXj);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class va
	{
		public string QXn;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Q(QXn);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class ve
	{
		public string QXJ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.E(QXJ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vt
	{
		public int QXm;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.R__dup100301(QXm);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vw
	{
		public string QXz;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.v__dup100294(QXz);
			wI.R__dup100300(XH.v(QXz) ?? P_0.g());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vf
	{
		public string QXG;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.R__dup100300(QXG);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vA
	{
		public string QXP;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.W(QXP);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vd
	{
		public string QZo;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.C(QZo);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vO
	{
		public string QZv;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.k(QZv);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vH
	{
		public int QZR;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.W(QZR);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vU
	{
		public int QZQ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.B(QZQ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vc
	{
		public string QZE;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.X(QZE);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vh
	{
		public IslandPosition QZW;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100307(QZW);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vI
	{
		public bool QZk;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.f(QZk);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vu
	{
		public int QZB;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.X(QZB);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vS
	{
		public bool QZX;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.A(QZX);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vK
	{
		public string QZZ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.B(QZZ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vV
	{
		public bool QZN;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.p(QZN);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vs
	{
		public bool QZl;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Y(QZl);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vY
	{
		public bool QZC;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.a(QZC);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vL
	{
		public bool QZM;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.g(QZM);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vy
	{
		public bool QZD;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.w(QZD);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vr
	{
		public bool QZF;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.t(QZF);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vT
	{
		public bool QZx;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.e(QZx);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vq
	{
		public bool QZp;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.E(QZp);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vi
	{
		public bool QZg;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Q(QZg);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vb
	{
		public bool QZa;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.W(QZa);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vj
	{
		public bool QZe;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.k(QZe);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vn
	{
		public bool QZt;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.B(QZt);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vJ
	{
		public bool QZw;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.v__dup100293(QZw);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vm
	{
		public bool QZf;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.X(QZf);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vz
	{
		public int QZA;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100305(QZA);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vG
	{
		public bool QZd;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Z(QZd);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class vP
	{
		public bool QZO;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vW(QZO);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ro
	{
		public bool QZH;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.H(QZH);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rv
	{
		public bool QZU;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.U(QZU);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RR
	{
		public bool QZc;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vv(QZc);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RQ
	{
		public bool QZh;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vR(QZh);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RE
	{
		public bool QZI;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.c(QZI);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RW
	{
		public string QZu;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.h(QZu == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtF());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rk
	{
		public bool QZS;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.L(QZS);
			wI.Y(P_0.RQ() | QZS);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RB
	{
		public int QZK;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Z(QZK);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RX
	{
		public int QZV;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.N(QZV);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RZ
	{
		public IReadOnlyList<global::Q.Qt> QZs;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100312(QZs);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RN
	{
		public bool QZY;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vF(QZY);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rl
	{
		public bool QZL;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vD(QZL);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RC
	{
		public bool QZy;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.d(QZy);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RM
	{
		public bool QZr;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.O(QZr);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RD
	{
		public string QZT;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.D(QZT);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RF
	{
		public int QZq;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.C(QZq);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rx
	{
		public int QZi;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.M(QZi);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rp
	{
		public bool QZb;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.y(QZb);
			wI.Y(P_0.RQ() | QZb);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rg
	{
		public Bi QZj;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.F(QZj?.k() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			wI.o__dup100313(QZj?.E());
			wI.v__dup100297(QZj?.W());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ra
	{
		public bool QZn;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.I(QZn);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Re
	{
		public string QZJ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.x(QZJ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rt
	{
		public string QZm;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.p(QZm);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rw
	{
		public string QZz;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.g(QZz);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rf
	{
		public string QZG;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.a(QZG);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RA
	{
		public string QZP;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.e(QZP);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rd
	{
		public string QNo;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.h(QNo.Trim().Trim('"'));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RO
	{
		public string QNv;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.f(QNv.Trim());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RH
	{
		public string QNR;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.w(QNR.Trim());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RU
	{
		public bool QNQ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.r(QNQ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rc
	{
		public string QNE;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.O(global::v.vp.o__dup521(global::v.vp.o__dup520(QNE).Base, global::v.vp.o__dup520(QNE).Targets));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rh
	{
		public string QNW;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.H(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), from uri in global::v.vp.R__dup525(QNW)
				select (!uri.IsDefaultPort || !(uri.AbsolutePath == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew()) || !(uri.Scheme == Uri.UriSchemeHttps)) ? uri.ToString() : uri.Host));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RI
	{
		public string QNk;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.U((QNk.Trim().Length > 0) ? QNk.Trim() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DG());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ru
	{
		public string QNB;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.M(QNB == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwt());
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RS
	{
		public string QNX;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100309((bool?)(QNX == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwH()));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RK
	{
		public bool QNZ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.m(QNZ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RV
	{
		public bool QNN;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vM(QNN);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rs
	{
		public bool QNl;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vx(QNl);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RY
	{
		public bool QNC;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.z(QNC);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RL
	{
		public bool QNM;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.G(QNM);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ry
	{
		public bool QND;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.T(QND);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rr
	{
		public bool QNF;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.P(QNF);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RT
	{
		public int QNx;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.D(QNx);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rq
	{
		public string QNp;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.QdJ = QNp;
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ri
	{
		public bool QNg;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vQ(QNg);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rb
	{
		public bool QNa;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vE(QNa);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rj
	{
		public IReadOnlyList<global::Q.QE> QNe;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100319(QNe);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rn
	{
		public bool QNt;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vB(QNt);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RJ
	{
		public bool QNw;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vk(QNw);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rm
	{
		public bool QNf;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vX(QNf);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Rz
	{
		public bool QNA;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vZ(QNA);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class RG
	{
		public int QNd;

		public Nk QNO;

		public NZ QNH;

		internal bool o(bool P_0)
		{
			int QNc = ++QNd;
			Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
			ZG.o__dup102164((Task<bool>)(vJW = vJW.ContinueWith(delegate
			{
				return QNO.E()(P_0);
			}, TaskScheduler.Default)), currentDispatcher, (Action<bool>)((bool flag) =>
			{
				if (QNc == QNd && QNH != null)
				{
					NZ nZ = QNH;
					if (nZ.o() != flag)
					{
						nZ.o(flag, true);
					}
				}
			}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wi(), (Action?)null);
			return P_0;
		}
	}

	[CompilerGenerated]
	private sealed class RP
	{
		public bool QNU;

		public int QNc;

		public RG QNh;

		internal bool o(Task P_0)
		{
			return QNh.QNO.E()(QNU);
		}

		internal void o(bool P_0)
		{
			if (QNc == QNh.QNd && QNh.QNH != null)
			{
				NZ nZ = QNh.QNH;
				if (nZ.o() != P_0)
				{
					nZ.o(P_0, true);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class Qo
	{
		public Button QNI;

		public TextBlock QNu;

		public Nk QNS;

		public Action<bool> QNK;

		public Action QNV;

		internal void o()
		{
			QNI.IsEnabled = false;
			QNu.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLh());
			ZG.o__dup102163(QNu.Dispatcher, QNS.X(), (Action<bool>)((bool P_0) =>
			{
				QNu.Text = (P_0 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLS()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLu()));
				QNI.IsEnabled = !P_0;
			}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLI(), (Action?)(() =>
			{
				QNu.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLu());
				QNI.IsEnabled = true;
			}));
		}

		internal void o(bool P_0)
		{
			QNu.Text = (P_0 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLS()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLu()));
			QNI.IsEnabled = !P_0;
		}

		internal void v()
		{
			QNu.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLu());
			QNI.IsEnabled = true;
		}
	}

	[CompilerGenerated]
	private sealed class Qv
	{
		public string QNs;

		internal bool o(global::W.WH P_0)
		{
			return P_0.v() != QNs;
		}
	}

	[CompilerGenerated]
	private sealed class QR
	{
		public TextBox QNY;

		public Func<string, string, double?> QNL;

		public TextBlock QNy;

		public TextBlock QNr;

		public Action<string, string> QNT;

		public StackPanel QNq;

		public Window QNi;

		internal global::o.I o()
		{
			return global::o.u.o__dup330(f__dup102308(QNY.Text), QNL);
		}

		internal void v()
		{
			global::o.I i2 = o();
			QNy.Text = (i2.o() ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLK() + i2.R()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			TextBlock textBlock = QNr;
			string text;
			if (QNY.Text.Trim().Length != 0)
			{
				text = (i2.o() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLV()) : Zm.v__dup100570(i2.R()));
			}
			else
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFq());
			}
			textBlock.Text = text;
		}

		internal void R()
		{
			global::o.I i2 = o();
			if (!i2.o())
			{
				return;
			}
			string text = QNY.Text.Trim();
			QNT(text, i2.R());
			try
			{
				Clipboard.SetText(i2.R().Split(' ')[0].Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			}
			catch (ExternalException)
			{
			}
			TextBlock textBlock = new TextBlock
			{
				Text = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLs() + i2.R(),
				Foreground = vnH,
				FontFamily = vJM,
				FontSize = 13.0,
				Margin = new Thickness(2.0, 3.0, 0.0, 3.0),
				Cursor = Cursors.Hand,
				TextTrimming = TextTrimming.CharacterEllipsis,
				ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mJ())
			};
			string QNb = i2.R().Split(' ')[0].Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			textBlock.MouseLeftButtonUp += delegate
			{
				try
				{
					Clipboard.SetText(QNb);
				}
				catch (ExternalException)
				{
				}
			};
			QNq.Children.Insert(0, textBlock);
			while (QNq.Children.Count > 5)
			{
				QNq.Children.RemoveAt(QNq.Children.Count - 1);
			}
			QNr.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLY());
			QNY.SelectAll();
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			v();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				R();
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QNi.Close();
			}
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				QNi.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QNi);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QNY.Focus();
			QNY.SelectAll();
			v();
		}
	}

	[CompilerGenerated]
	private sealed class QQ
	{
		public string QNb;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				Clipboard.SetText(QNb);
			}
			catch (ExternalException)
			{
			}
		}
	}

	[CompilerGenerated]
	private sealed class QE
	{
		public StackPanel QNj;

		public IReadOnlyList<string> QNn;

		public int QNJ;

		public Action<Func<global::W.WI, global::W.WI>> QNm;

		public Action QNz;

		public TextBox QNG;

		public TextBlock QNP;

		public Button Qlo;

		public Func<global::W.WI, global::W.WI> Qlv;

		internal void o(string? P_0 = null)
		{
			QNj.Children.Clear();
			foreach (string QlR in QNn)
			{
				QNj.Children.Add(ZG.o__dup102176(QlR, QNJ, QlR == P_0, (Action)(() =>
				{
					QE qE = this;
					List<string> list = new List<string>();
					list.AddRange(QNn.Where((string text) => text != QlR));
					qE.QNn = new _003C_003Ez__ReadOnlyList<string>(list);
					QNm((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.o__dup100310(QNn);
						return wI;
					});
					o((string?)null);
				}), QNz));
			}
			if (QNn.Count == 0)
			{
				QNj.Children.Add(new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLL()),
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 12.0,
					Margin = new Thickness(0.0, 12.0, 0.0, 12.0)
				});
			}
		}

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100310(QNn);
			return wI;
		}

		internal void o()
		{
			string text = QNG.Text.Trim();
			if (text.Length == 0)
			{
				return;
			}
			TextBlock textBlock = QNP;
			string text2;
			if (global::E.EP.o__dup591(text))
			{
				if (global::E.EP.o__dup592(QNn, text) != null)
				{
					text2 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLr());
				}
				else
				{
					text2 = ((QNn.Count >= 8) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLy(), 8) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
			}
			else
			{
				text2 = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLT(), 24);
			}
			textBlock.Text = text2;
			if (QNP.Text.Length > 0)
			{
				return;
			}
			IReadOnlyList<string> readOnlyList = QNn;
			int num = 0;
			string[] array = new string[1 + readOnlyList.Count];
			foreach (string item in readOnlyList)
			{
				array[num] = item;
				num++;
			}
			array[num] = text;
			QNn = new _003C_003Ez__ReadOnlyArray<string>(array);
			QNm((global::W.WI P_0) =>
			{
				global::W.WI wI = P_0.Qa();
				wI.o__dup100310(QNn);
				return wI;
			});
			QNz();
			QNG.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			ZG.o__dup102159(Qlo, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sd());
			o(text);
		}

		internal global::W.WI v(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100310(QNn);
			return wI;
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			ZG.o__dup102158(Qlo, QNG.Text.Trim().Length > 0);
			QNP.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				o();
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o();
		}
	}

	[CompilerGenerated]
	private sealed class QW
	{
		public string QlR;

		public QE QlQ;

		public Func<string, bool> QlE;

		internal void o()
		{
			QE qE = QlQ;
			List<string> list = new List<string>();
			list.AddRange(QlQ.QNn.Where((string P_0) => P_0 != QlR));
			qE.QNn = new _003C_003Ez__ReadOnlyList<string>(list);
			QlQ.QNm((global::W.WI P_0) =>
			{
				global::W.WI wI = P_0.Qa();
				wI.o__dup100310(QlQ.QNn);
				return wI;
			});
			QlQ.o((string?)null);
		}

		internal bool o(string P_0)
		{
			return P_0 != QlR;
		}
	}

	[CompilerGenerated]
	private sealed class Qk
	{
		public StackPanel QlW;

		public Button Qlk;

		public Action QlB;

		public TextBlock QlX;

		public string QlZ;

		public int QlN;

		internal void o()
		{
			bool flag = QlW.Visibility != Visibility.Visible;
			QlW.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			Qlk.Content = Zm.v__dup100570(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAW() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAE());
		}

		internal void v()
		{
			QlB();
			QlX.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLq());
			ZG.o__dup102178(QlZ, QlN, QlX);
		}
	}

	[CompilerGenerated]
	private sealed class QB
	{
		public string Qll;

		public TextBlock QlC;

		internal void o()
		{
			try
			{
				Clipboard.SetText(Qll);
				QlC.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLi());
			}
			catch (Exception ex) when ((ex is ExternalException || ex is InvalidOperationException) ? true : false)
			{
				QlC.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLb());
			}
		}
	}

	[CompilerGenerated]
	private sealed class QX
	{
		public TextBlock QlM;

		internal string o()
		{
			return QlM.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLj());
		}

		internal string v()
		{
			return QlM.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLn());
		}

		internal string R()
		{
			return QlM.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLJ());
		}
	}

	[CompilerGenerated]
	private sealed class QZ
	{
		public StackPanel QlD;

		public Func<IReadOnlyList<global::Q.QE>> QlF;

		public Action<IReadOnlyList<global::Q.QE>> Qlx;

		public TextBlock Qlp;

		public bool Qlg;

		public Action Qla;

		internal void o()
		{
			QN CS_0024_003C_003E8__locals18 = new QN();
			CS_0024_003C_003E8__locals18.Qlf = this;
			QlD.Children.Clear();
			List<UIElement> list = new List<UIElement>();
			foreach (global::Q.QE item in QlF())
			{
				QN Qld = CS_0024_003C_003E8__locals18;
				global::Q.QE QlA = item;
				NZ nZ = new NZ(QlA.E())
				{
					VerticalAlignment = VerticalAlignment.Center
				};
				nZ.o((bool P_0) =>
				{
					Action<IReadOnlyList<global::Q.QE>> action = Qld.Qlf.Qlx;
					List<global::Q.QE> list2 = new List<global::Q.QE>();
					list2.AddRange(Qld.Qlf.QlF().Select((global::Q.QE qE) =>
					{
						if (qE.Q() == QlA.Q())
						{
							global::Q.QE qE2 = qE.k();
							qE2.o(P_0);
							return qE2;
						}
						return qE;
					}));
					action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list2));
				});
				Button button = ZG.v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAk(), (Action)(() =>
				{
					Action<IReadOnlyList<global::Q.QE>> action = Qld.Qlf.Qlx;
					List<global::Q.QE> list2 = new List<global::Q.QE>();
					list2.AddRange(from P_0 in Qld.Qlf.QlF()
						where P_0.Q() != QlA.Q()
						select P_0);
					action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list2));
					Task.Delay(TimeSpan.FromSeconds(3L)).ContinueWith(delegate
					{
						kI.o__dup101054(QlA);
					});
					Qld.Qlf.Qlp.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyE(), QlA.R());
					Qld.Qlf.o();
				}));
				button.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
				StackPanel stackPanel = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					VerticalAlignment = VerticalAlignment.Center
				};
				stackPanel.Children.Add(nZ);
				stackPanel.Children.Add(button);
				string text = (QlA.v().StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OW(), StringComparison.Ordinal) ? QlA.Q() : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLm()));
				list.Add(ZG.o__dup102139(QlA.R(), text, (UIElement)stackPanel, true));
			}
			CS_0024_003C_003E8__locals18.Qle = ZG.o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 230.0);
			CS_0024_003C_003E8__locals18.Qlw = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jy());
			CS_0024_003C_003E8__locals18.Qlt = false;
			CS_0024_003C_003E8__locals18.Qle.TextChanged += delegate
			{
				if (!CS_0024_003C_003E8__locals18.Qlt)
				{
					ZG.o__dup102158(CS_0024_003C_003E8__locals18.Qlw, CS_0024_003C_003E8__locals18.Qle.Text.Trim().Length > 0);
				}
			};
			CS_0024_003C_003E8__locals18.Qle.KeyDown += (object P_0, KeyEventArgs P_1) =>
			{
				if (P_1.Key == Key.Return)
				{
					CS_0024_003C_003E8__locals18.o();
				}
			};
			CS_0024_003C_003E8__locals18.Qlw.Click += delegate
			{
				CS_0024_003C_003E8__locals18.o();
			};
			if (Qlg)
			{
				Qlg = false;
				ZG.o__dup102159(CS_0024_003C_003E8__locals18.Qlw, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sd());
			}
			Qla = () =>
			{
				if (global::Q.QW.o(CS_0024_003C_003E8__locals18.Qle.Text.Trim()) != null)
				{
					CS_0024_003C_003E8__locals18.o();
				}
			};
			Grid grid = ZG.o__dup102157((FrameworkElement)CS_0024_003C_003E8__locals18.Qle, CS_0024_003C_003E8__locals18.Qlw);
			list.Add(ZG.o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLz(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLG(), (UIElement)grid, true));
			list.Add(ZG.o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyo(), (UIElement)ZG.v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyv(), (Action)(() =>
			{
				OpenFolderDialog openFolderDialog = new OpenFolderDialog
				{
					Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyR())
				};
				if (openFolderDialog.ShowDialog() == true)
				{
					var (QlS, text2) = kI.v(openFolderDialog.FolderName);
					if ((object)QlS == null)
					{
						Qlp.Text = Zm.v__dup100570(text2);
					}
					else
					{
						Action<IReadOnlyList<global::Q.QE>> action = Qlx;
						List<global::Q.QE> list2 = new List<global::Q.QE>();
						list2.AddRange(from P_0 in QlF()
							where P_0.Q() != QlS.Q()
							select P_0);
						list2.Add(QlS);
						action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list2));
						Qlp.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyQ(), QlS.R());
						o();
					}
				}
			})), true));
			QlD.Children.Add(ZG.o__dup102138(list.ToArray()));
			QlD.Children.Add(Qlp);
		}

		internal void v()
		{
			OpenFolderDialog openFolderDialog = new OpenFolderDialog
			{
				Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyR())
			};
			if (openFolderDialog.ShowDialog() != true)
			{
				return;
			}
			var (QlS, text) = kI.v(openFolderDialog.FolderName);
			if ((object)QlS == null)
			{
				Qlp.Text = Zm.v__dup100570(text);
				return;
			}
			Action<IReadOnlyList<global::Q.QE>> action = Qlx;
			List<global::Q.QE> list = new List<global::Q.QE>();
			list.AddRange(from P_0 in QlF()
				where P_0.Q() != QlS.Q()
				select P_0);
			list.Add(QlS);
			action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list));
			Qlp.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyQ(), QlS.R());
			o();
		}
	}

	[CompilerGenerated]
	private sealed class QN
	{
		public TextBox Qle;

		public bool Qlt;

		public Button Qlw;

		public QZ Qlf;

		internal async void o()
		{
			string QlI = Qle.Text.Trim();
			if ((QlI.Length == 0) | Qlt)
			{
				return;
			}
			string Qlh = global::Q.QW.o(QlI);
			if (Qlh != null && Qlf.QlF().Any((global::Q.QE P_0) => P_0.v() == Qlh))
			{
				Qlf.Qlp.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTe());
				return;
			}
			Qlt = true;
			Qlw.IsEnabled = false;
			Qlf.Qlp.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTt());
			(global::Q.QE, string) tuple = await Task.Run(() => kI.o__dup101052(QlI));
			global::Q.QE Qlu = tuple.Item1;
			string item = tuple.Item2;
			Qlt = false;
			if ((object)Qlu == null)
			{
				Qlf.Qlp.Text = Zm.v__dup100570(item);
				ZG.o__dup102158(Qlw, Qle.Text.Trim().Length > 0);
				return;
			}
			Action<IReadOnlyList<global::Q.QE>> action = Qlf.Qlx;
			List<global::Q.QE> list = new List<global::Q.QE>();
			list.AddRange(from P_0 in Qlf.QlF()
				where P_0.v() != Qlu.v()
				select P_0);
			list.Add(Qlu);
			action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list));
			Qlf.Qlp.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTw(), Qlu.R());
			Qlf.Qlg = true;
			Qlf.o();
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			if (!Qlt)
			{
				ZG.o__dup102158(Qlw, Qle.Text.Trim().Length > 0);
			}
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				o();
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o();
		}

		internal void v()
		{
			if (global::Q.QW.o(Qle.Text.Trim()) != null)
			{
				o();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Ql
	{
		public global::Q.QE QlA;

		public QN Qld;

		public Func<global::Q.QE, bool> QlO;

		public Action<Task> QlH;

		internal void o(bool P_0)
		{
			Action<IReadOnlyList<global::Q.QE>> action = Qld.Qlf.Qlx;
			List<global::Q.QE> list = new List<global::Q.QE>();
			list.AddRange(Qld.Qlf.QlF().Select((global::Q.QE qE) =>
			{
				if (qE.Q() == QlA.Q())
				{
					global::Q.QE qE2 = qE.k();
					qE2.o(P_0);
					return qE2;
				}
				return qE;
			}));
			action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list));
		}

		internal void o()
		{
			Action<IReadOnlyList<global::Q.QE>> action = Qld.Qlf.Qlx;
			List<global::Q.QE> list = new List<global::Q.QE>();
			list.AddRange(from P_0 in Qld.Qlf.QlF()
				where P_0.Q() != QlA.Q()
				select P_0);
			action(new _003C_003Ez__ReadOnlyList<global::Q.QE>(list));
			Task.Delay(TimeSpan.FromSeconds(3L)).ContinueWith(delegate
			{
				kI.o__dup101054(QlA);
			});
			Qld.Qlf.Qlp.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyE(), QlA.R());
			Qld.Qlf.o();
		}

		internal bool o(global::Q.QE P_0)
		{
			return P_0.Q() != QlA.Q();
		}

		internal void o(Task P_0)
		{
			kI.o__dup101054(QlA);
		}
	}

	[CompilerGenerated]
	private sealed class QC
	{
		public bool QlU;

		public Ql Qlc;

		internal global::Q.QE o(global::Q.QE P_0)
		{
			if (!(P_0.Q() == Qlc.QlA.Q()))
			{
				return P_0;
			}
			global::Q.QE qE = P_0.k();
			qE.o(QlU);
			return qE;
		}
	}

	[CompilerGenerated]
	private sealed class QM
	{
		public string Qlh;

		public string QlI;

		public global::Q.QE Qlu;

		internal bool o(global::Q.QE P_0)
		{
			return P_0.v() == Qlh;
		}

		internal Task<(global::Q.QE Extension, string Message)>? o()
		{
			return kI.o__dup101052(QlI);
		}

		internal bool v(global::Q.QE P_0)
		{
			return P_0.v() != Qlu.v();
		}
	}

	[CompilerGenerated]
	private sealed class QD
	{
		public global::Q.QE QlS;

		internal bool o(global::Q.QE P_0)
		{
			return P_0.Q() != QlS.Q();
		}
	}

	[CompilerGenerated]
	private sealed class QF
	{
		public List<ToggleButton> QlK;

		public string QlV;

		public Action<string> Qls;

		public RoutedEventHandler QlY;

		public RoutedEventHandler QlL;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			ToggleButton toggleButton = (ToggleButton)P_0;
			foreach (ToggleButton item in QlK)
			{
				if (item != toggleButton)
				{
					item.IsChecked = false;
				}
			}
			if (!((string)toggleButton.Tag == QlV))
			{
				QlV = (string)toggleButton.Tag;
				Qls(QlV);
			}
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			if (QlK.All((ToggleButton toggleButton) => toggleButton.IsChecked != true))
			{
				((ToggleButton)P_0).IsChecked = true;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Qx
	{
		public Action<Func<global::W.WI, global::W.WI>> Qly;

		internal bool o(bool P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vg(P_0);
				return wI;
			});
			return P_0;
		}

		internal void o(string P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.L(P_0);
				return wI;
			});
		}

		internal void v(string P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.y(P_0);
				return wI;
			});
		}

		internal bool v(bool P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vp(P_0);
				return wI;
			});
			return P_0;
		}

		internal void R(string P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.r(P_0);
				return wI;
			});
		}

		internal void o(int P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.x(P_0);
				return wI;
			});
		}

		internal void Q(string P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.T(P_0);
				return wI;
			});
		}

		internal void v(int P_0)
		{
			Qly((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.p(P_0);
				return wI;
			});
		}
	}

	[CompilerGenerated]
	private sealed class Qp
	{
		public bool Qlr;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vg(Qlr);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qg
	{
		public string QlT;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.L(QlT);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qa
	{
		public string Qlq;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.y(Qlq);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qe
	{
		public bool Qli;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.vp(Qli);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qt
	{
		public string Qlb;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.r(Qlb);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qw
	{
		public int Qlj;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.x(Qlj);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qf
	{
		public string Qln;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.T(Qln);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class QA
	{
		public int QlJ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.p(QlJ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qd
	{
		public string Qlm;

		public string Qlz;

		public IReadOnlyList<string> QlG;

		public IReadOnlyList<string> QlP;

		public Button QCo;

		public TextBlock QCv;

		public WrapPanel QCR;

		public Button QCQ;

		public TextBlock QCE;

		public Nk QCW;

		public Action<Func<global::W.WI, global::W.WI>> QCk;

		public Func<string, bool> QCB;

		internal bool o()
		{
			if (!(Qlm != Qlz))
			{
				return !QlG.SequenceEqual(QlP, StringComparer.OrdinalIgnoreCase);
			}
			return true;
		}

		internal void v()
		{
			ZG.o__dup102158(QCo, o());
			QCv.Visibility = ((!o()) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void o(string P_0, IReadOnlyList<string> P_1)
		{
			Qlm = P_0;
			QlG = P_1;
			R();
			v();
		}

		internal void R()
		{
			QCR.Children.Clear();
			QCR.Visibility = ((Qlm == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Db()) ? Visibility.Collapsed : Visibility.Visible);
			foreach (string QCX in QlG)
			{
				Border border = ZG.o__dup102204(global::R.RJ.R(QCX), (Action)(() =>
				{
					o(Qlm, QlG.Where((string P_0) => !ZG.R__dup102259(P_0, QCX)).ToArray());
				}), !QlP.Any((string P_0) => ZG.R__dup102259(P_0, QCX)));
				Border border2 = border;
				if (border2.ToolTip == null)
				{
					object obj = (border2.ToolTip = QCX);
				}
				QCR.Children.Add(border);
			}
			QCR.Children.Add(QCQ);
			TextBlock textBlock = QCE;
			string text2 = Qlm;
			string text3;
			if (text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOr())
			{
				text3 = ((QlG.Count != 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyk()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyW()));
			}
			else if (text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOq())
			{
				text3 = ((QlG.Count != 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyX()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyB()));
			}
			else
			{
				text3 = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyZ());
			}
			textBlock.Text = text3;
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			ContextMenu contextMenu = new ContextMenu
			{
				PlacementTarget = QCQ,
				Placement = PlacementMode.Bottom
			};
			string[] array = (QCW.QUL?.Invoke() ?? Array.Empty<string>()).Where((string text2) => !QlG.Any((string text3) => ZG.R__dup102259(text3, text2))).OrderBy(global::R.RJ.R, StringComparer.CurrentCultureIgnoreCase).ToArray();
			if (array.Length == 0)
			{
				contextMenu.Items.Add(new MenuItem
				{
					Header = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyN()),
					IsEnabled = false
				});
			}
			string[] array2 = array;
			foreach (string QCC in array2)
			{
				string text = global::R.RJ.R(QCC);
				MenuItem menuItem = new MenuItem
				{
					Header = (string.Equals(text, QCC, StringComparison.OrdinalIgnoreCase) ? text : (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyl() + QCC + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq()))
				};
				menuItem.Click += delegate
				{
					string text2 = Qlm;
					IReadOnlyList<string> readOnlyList = QlG;
					int num2 = 0;
					string[] array3 = new string[1 + readOnlyList.Count];
					foreach (string item in readOnlyList)
					{
						array3[num2] = item;
						num2++;
					}
					array3[num2] = QCC;
					o(text2, new _003C_003Ez__ReadOnlyArray<string>(array3));
				};
				contextMenu.Items.Add(menuItem);
			}
			contextMenu.IsOpen = true;
		}

		internal bool o(string P_0)
		{
			return !QlG.Any((string text) => ZG.R__dup102259(text, P_0));
		}

		internal void Q()
		{
			if (!o())
			{
				return;
			}
			string text = Qlm;
			IReadOnlyList<string> readOnlyList = QlG;
			IReadOnlyList<string> QCF = readOnlyList;
			string QCD = text;
			ZG.o__dup102196(QCo, (Action)(() =>
			{
				QCk((global::W.WI P_0) =>
				{
					global::W.WI wI = P_0.Qa();
					wI.l(QCD);
					wI.R__dup100303(QCF);
					return wI;
				});
			}), (Action)(() =>
			{
				Qlz = QCD;
				QlP = QCF;
				R();
				QCv.Visibility = ((!o()) ? Visibility.Collapsed : Visibility.Visible);
			}), (Func<bool>)(() => Qlm != Qlz || !QlG.SequenceEqual(QlP, StringComparer.OrdinalIgnoreCase)));
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			Q();
		}

		internal void v(string P_0)
		{
			o(P_0, QlG);
		}
	}

	[CompilerGenerated]
	private sealed class QO
	{
		public string QCX;

		public Qd QCZ;

		public Func<string, bool> QCN;

		internal void o()
		{
			QCZ.o(QCZ.Qlm, QCZ.QlG.Where((string P_0) => !R__dup102259(P_0, QCX)).ToArray());
		}

		internal bool o(string P_0)
		{
			return !R__dup102259(P_0, QCX);
		}

		internal bool v(string P_0)
		{
			return R__dup102259(P_0, QCX);
		}
	}

	[CompilerGenerated]
	private sealed class QH
	{
		public string QCl;

		internal bool o(string P_0)
		{
			return R__dup102259(P_0, QCl);
		}
	}

	[CompilerGenerated]
	private sealed class QU
	{
		public string QCC;

		public Qd QCM;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			string text = QCM.Qlm;
			IReadOnlyList<string> readOnlyList = QCM.QlG;
			int num = 0;
			string[] array = new string[1 + readOnlyList.Count];
			foreach (string item in readOnlyList)
			{
				array[num] = item;
				num++;
			}
			array[num] = QCC;
			QCM.o(text, new _003C_003Ez__ReadOnlyArray<string>(array));
		}
	}

	[CompilerGenerated]
	private sealed class Qc
	{
		public string QCD;

		public IReadOnlyList<string> QCF;

		public Qd QCx;

		public Func<global::W.WI, global::W.WI> QCp;

		internal void o()
		{
			QCx.QCk((global::W.WI P_0) =>
			{
				global::W.WI wI = P_0.Qa();
				wI.l(QCD);
				wI.R__dup100303(QCF);
				return wI;
			});
		}

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.l(QCD);
			wI.R__dup100303(QCF);
			return wI;
		}

		internal void v()
		{
			QCx.Qlz = QCD;
			QCx.QlP = QCF;
			QCx.R();
			QCx.QCv.Visibility = ((!QCx.o()) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	[CompilerGenerated]
	private sealed class Qh
	{
		public Action<Func<global::W.WI, global::W.WI>> QCg;

		public NZ QCa;

		internal void o(bool P_0)
		{
			QCg((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100299(P_0);
				return wI;
			});
			foreach (WeakReference<NZ> item in vJp)
			{
				if (item.TryGetTarget(out var target) && target != QCa)
				{
					target.o(P_0, false);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class QI
	{
		public bool QCe;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.R__dup100299(QCe);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Qu
	{
		public IReadOnlyList<global::W.WO> QCt;

		public IReadOnlyList<global::W.WO> QCw;

		public TextBlock QCf;

		public Button QCA;

		public Action<IReadOnlyList<global::W.WO>> QCd;

		public StackPanel QCO;

		public bool QCH;

		public Func<global::W.WO, bool> QCU;

		public Action<string> QCc;

		internal bool o()
		{
			if (QCt.Count == QCw.Count)
			{
				return QCt.Any((global::W.WO P_0) => !QCw.Contains(P_0));
			}
			return true;
		}

		internal bool o(global::W.WO P_0)
		{
			return !QCw.Contains(P_0);
		}

		internal void o(string P_0)
		{
			QCf.Text = P_0;
			QCf.Visibility = ((P_0.Length <= 0) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void v()
		{
			ZG.o__dup102158(QCA, o());
		}

		internal void o(IReadOnlyList<global::W.WO> P_0, bool P_1 = true)
		{
			QCt = P_0;
			o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			if (P_1)
			{
				Q();
			}
			v();
		}

		internal void R()
		{
			if (!o())
			{
				return;
			}
			IReadOnlyList<global::W.WO> QCh = QCt;
			IReadOnlyList<global::W.WO> QCI = QCw;
			ZG.o__dup102196(QCA, (Action)(() =>
			{
				QCd(QCh);
			}), (Action)(() =>
			{
				QCw = QCh;
				o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + ZG.o__dup102192(QCI, QCh, (Func<string, string>)((string P_0) => ZG.o__dup102131(P_0, vnB ?? Array.Empty<o>()).Name)));
				Q();
			}), (Func<bool>)(() => QCt.Count != QCw.Count || QCt.Any((global::W.WO P_0) => !QCw.Contains(P_0))));
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			R();
		}

		internal void Q()
		{
			QCO.Children.Clear();
			IReadOnlyList<o> readOnlyList = vnB ?? Array.Empty<o>();
			if ((QCt.Count > 0 || QCw.Count > 0) && !QCH)
			{
				QCH = true;
				ZG.o__dup102163(QCO.Dispatcher, (Func<IReadOnlyList<o>>)W__dup102272, (Action<IReadOnlyList<o>>)((IReadOnlyList<o> P_0) =>
				{
					bool num2 = vnB == null || !P_0.SequenceEqual(vnB);
					vnB = P_0;
					if (num2)
					{
						Q();
					}
				}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyC(), (Action?)null);
			}
			for (int num = 0; num < QCt.Count; num++)
			{
				QCO.Children.Add(o(QCt[num], num, readOnlyList));
			}
			foreach (global::W.WO item in QCw.Where((global::W.WO P_0) => !QCt.Any((global::W.WO wO) => ZG.o__dup102191(wO, P_0))))
			{
				QCO.Children.Add(o(item, readOnlyList));
			}
		}

		internal void o(IReadOnlyList<o> P_0)
		{
			bool num = vnB == null || !P_0.SequenceEqual(vnB);
			vnB = P_0;
			if (num)
			{
				Q();
			}
		}

		internal bool v(global::W.WO P_0)
		{
			return !QCt.Any((global::W.WO wO) => ZG.o__dup102191(wO, P_0));
		}

		internal StackPanel o(global::W.WO P_0, int P_1, IReadOnlyList<o> P_2)
		{
			Grid grid = A__dup102309();
			(string Name, ImageSource? Icon) tuple = ZG.o__dup102131(P_0.v(), P_2);
			string item = tuple.Name;
			ImageSource item2 = tuple.Icon;
			Border QCs = D__dup102292(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyM());
			QCs.Visibility = (QCw.Contains(P_0) ? Visibility.Collapsed : Visibility.Visible);
			grid.Children.Add(ZG.o__dup102190(item, P_0.v(), item2, (UIElement)QCs, false));
			TextBlock QCV = ZG.o__dup102174(ZG.v__dup102245(P_0.R()), vnH, 11.5, (FontWeight?)null);
			QCV.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
			global::W.WO QCK = P_0;
			Border border = ZG.o__dup102149((IReadOnlyList<(string Key, string Label)>)vJg, P_0.R().ToString(), (Action<string>)((string value) =>
			{
				global::W.WO wO = QCK.Q();
				wO.o(Enum.Parse<AppBehaviour>(value));
				QCK = wO;
				QCV.Text = Zm.v__dup100570(ZG.v__dup102245(QCK.R()));
				QCs.Visibility = (QCw.Contains(QCK) ? Visibility.Collapsed : Visibility.Visible);
				o(ZG.o__dup102194(QCt, P_1, QCK), false);
			}), 460.0);
			border.HorizontalAlignment = HorizontalAlignment.Left;
			StackPanel element = new StackPanel
			{
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
				Children = 
				{
					(UIElement)border,
					(UIElement)QCV
				}
			};
			Grid.SetRow(element, 1);
			Grid.SetColumnSpan(element, 2);
			grid.Children.Add(element);
			Button button = ZG.v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAm(), (Action)(() =>
			{
				o(QCt.Where((global::W.WO wO, int num) => num != P_1).ToArray());
			}));
			button.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyD());
			grid.Children.Add(ZG.o__dup102189(button));
			return ZG.v__dup102244(grid);
		}

		internal StackPanel o(global::W.WO P_0, IReadOnlyList<o> P_1)
		{
			Grid grid = A__dup102309();
			(string Name, ImageSource? Icon) tuple = ZG.o__dup102131(P_0.v(), P_1);
			string item = tuple.Name;
			ImageSource item2 = tuple.Icon;
			StackPanel stackPanel = ZG.o__dup102190(item, P_0.v(), item2, (UIElement)D__dup102292(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyF()), true);
			stackPanel.Opacity = 0.6;
			grid.Children.Add(stackPanel);
			Button button = ZG.v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyx(), (Action)(() =>
			{
				int count = Math.Min(QCw.ToList().IndexOf(P_0), QCt.Count);
				Qu qu = this;
				List<global::W.WO> list = new List<global::W.WO>();
				list.AddRange(QCt.Take(count));
				list.Add(P_0);
				list.AddRange(QCt.Skip(count));
				qu.o(new _003C_003Ez__ReadOnlyList<global::W.WO>(list));
			}));
			button.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyp());
			grid.Children.Add(ZG.o__dup102189(button));
			return ZG.v__dup102244(grid);
		}

		internal void E()
		{
			ZG.v__dup102230((Action<string>)((string P_0) =>
			{
				if (QCt.Any((global::W.WO wO2) => string.Equals(wO2.v(), P_0, StringComparison.OrdinalIgnoreCase)))
				{
					o(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyg(), d__dup102312(P_0)));
				}
				else
				{
					global::W.WO wO = QCw.FirstOrDefault((global::W.WO wO2) => string.Equals(wO2.v(), P_0, StringComparison.OrdinalIgnoreCase));
					IReadOnlyList<global::W.WO> readOnlyList = QCt;
					int num = 0;
					global::W.WO[] array = new global::W.WO[1 + readOnlyList.Count];
					foreach (global::W.WO item in readOnlyList)
					{
						array[num] = item;
						num++;
					}
					array[num] = wO ?? new global::W.WO(P_0, AppBehaviour.Hide);
					o(new _003C_003Ez__ReadOnlyArray<global::W.WO>(array));
				}
			}));
		}

		internal void v(string P_0)
		{
			if (QCt.Any((global::W.WO wO2) => string.Equals(wO2.v(), P_0, StringComparison.OrdinalIgnoreCase)))
			{
				o(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyg(), d__dup102312(P_0)));
				return;
			}
			global::W.WO wO = QCw.FirstOrDefault((global::W.WO wO2) => string.Equals(wO2.v(), P_0, StringComparison.OrdinalIgnoreCase));
			IReadOnlyList<global::W.WO> readOnlyList = QCt;
			int num = 0;
			global::W.WO[] array = new global::W.WO[1 + readOnlyList.Count];
			foreach (global::W.WO item in readOnlyList)
			{
				array[num] = item;
				num++;
			}
			array[num] = wO ?? new global::W.WO(P_0, AppBehaviour.Hide);
			o(new _003C_003Ez__ReadOnlyArray<global::W.WO>(array));
		}
	}

	[CompilerGenerated]
	private sealed class QS
	{
		public IReadOnlyList<global::W.WO> QCh;

		public IReadOnlyList<global::W.WO> QCI;

		public Qu QCu;

		internal void o()
		{
			QCu.QCd(QCh);
		}

		internal void v()
		{
			QCu.QCw = QCh;
			QCu.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + ZG.o__dup102192(QCI, QCh, (Func<string, string>)((string P_0) => ZG.o__dup102131(P_0, vnB ?? Array.Empty<o>()).Name)));
			QCu.Q();
		}
	}

	[CompilerGenerated]
	private sealed class QK
	{
		public global::W.WO QCS;

		internal bool o(global::W.WO P_0)
		{
			return ZG.o__dup102191(P_0, QCS);
		}
	}

	[CompilerGenerated]
	private sealed class QV
	{
		public global::W.WO QCK;

		public TextBlock QCV;

		public Border QCs;

		public int QCY;

		public Qu QCL;

		public Func<global::W.WO, int, bool> QCy;

		internal void o(string P_0)
		{
			global::W.WO wO = QCK.Q();
			wO.o(Enum.Parse<AppBehaviour>(P_0));
			QCK = wO;
			QCV.Text = Zm.v__dup100570(v__dup102245(QCK.R()));
			QCs.Visibility = (QCL.QCw.Contains(QCK) ? Visibility.Collapsed : Visibility.Visible);
			QCL.o(ZG.o__dup102194(QCL.QCt, QCY, QCK), false);
		}

		internal void o()
		{
			QCL.o(QCL.QCt.Where((global::W.WO P_0, int P_1) => P_1 != QCY).ToArray());
		}

		internal bool o(global::W.WO P_0, int P_1)
		{
			return P_1 != QCY;
		}
	}

	[CompilerGenerated]
	private sealed class Qs
	{
		public global::W.WO QCr;

		public Qu QCT;

		internal void o()
		{
			int count = Math.Min(QCT.QCw.ToList().IndexOf(QCr), QCT.QCt.Count);
			Qu qu = QCT;
			List<global::W.WO> list = new List<global::W.WO>();
			list.AddRange(QCT.QCt.Take(count));
			list.Add(QCr);
			list.AddRange(QCT.QCt.Skip(count));
			qu.o(new _003C_003Ez__ReadOnlyList<global::W.WO>(list));
		}
	}

	[CompilerGenerated]
	private sealed class QY
	{
		public string QCq;

		internal bool o(global::W.WO P_0)
		{
			return string.Equals(P_0.v(), QCq, StringComparison.OrdinalIgnoreCase);
		}

		internal bool v(global::W.WO P_0)
		{
			return string.Equals(P_0.v(), QCq, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class QL
	{
		public IReadOnlyList<global::W.WO> QCi;

		public IReadOnlyList<global::W.WO> QCb;

		internal bool o(global::W.WO P_0)
		{
			return !QCi.Contains(P_0);
		}

		internal bool v(global::W.WO P_0)
		{
			return !QCb.Any((global::W.WO wO) => ZG.o__dup102191(wO, P_0));
		}
	}

	[CompilerGenerated]
	private sealed class Qy
	{
		public global::W.WO QCj;

		internal bool o(global::W.WO P_0)
		{
			return ZG.o__dup102191(P_0, QCj);
		}
	}

	[CompilerGenerated]
	private sealed class Qr
	{
		public int QCn;

		public global::W.WO QCJ;

		internal global::W.WO o(global::W.WO P_0, int P_1)
		{
			if (P_1 != QCn)
			{
				return P_0;
			}
			return QCJ;
		}
	}

	[CompilerGenerated]
	private sealed class QT
	{
		public List<(Ellipse Ring, string Hex)> QCm;

		public string QCz;

		public TextBox QCG;

		public Button QCP;

		public Action<string> QMo;

		internal void o(string P_0, bool P_1)
		{
			P_0 = P_0.ToUpperInvariant();
			foreach (var item3 in QCm)
			{
				Ellipse item = item3.Ring;
				string item2 = item3.Hex;
				item.Stroke = (string.Equals(item2, P_0, StringComparison.OrdinalIgnoreCase) ? vnU : System.Windows.Media.Brushes.Transparent);
			}
			bool flag = !string.Equals(P_0, QCz, StringComparison.OrdinalIgnoreCase);
			QCz = P_0;
			if (!P_1)
			{
				QCG.Text = P_0;
			}
			if (!flag)
			{
				ZG.o__dup102158(QCP, false);
				return;
			}
			QMo(P_0);
			if (P_1)
			{
				ZG.o__dup102159(QCP, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
			}
		}

		internal void o()
		{
			string text = QCG.Text.Trim();
			if (!text.StartsWith('#'))
			{
				text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BL() + text;
			}
			if (Regex.IsMatch(text, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vya()))
			{
				o(text, true);
				return;
			}
			QCG.Text = QCz;
			ZG.o__dup102158(QCP, false);
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			ZG.o__dup102158(QCP, A__dup102310(QCG.Text) != QCz.ToUpperInvariant());
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				o();
				Keyboard.ClearFocus();
			}
		}

		internal void o(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o();
			Keyboard.ClearFocus();
		}
	}

	[CompilerGenerated]
	private sealed class Qq
	{
		public string QMv;

		public QT QMR;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			QMR.o(QMv, false);
		}
	}

	[CompilerGenerated]
	private sealed class Qi
	{
		public int QMQ;

		internal bool o((int Number, Action Done) w)
		{
			return w.Number <= QMQ;
		}

		internal bool v((int Number, Action Done) w)
		{
			return w.Number <= QMQ;
		}
	}

	[CompilerGenerated]
	private sealed class Qb
	{
		public DispatcherTimer QME;

		public bool QMW;

		public Button QMk;

		public Action QMB;

		public Func<bool> QMX;

		internal void o(object? _, EventArgs P_1)
		{
			QME.Stop();
			if (!QMW)
			{
				ZG.o__dup102158(QMk, true);
			}
		}

		internal void o()
		{
			QMW = true;
			QME.Stop();
			QMB();
			if (QMX())
			{
				ZG.o__dup102158(QMk, true);
			}
			else
			{
				ZG.o__dup102159(QMk, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
			}
		}
	}

	[CompilerGenerated]
	private sealed class Qj
	{
		public string[] QMZ;

		internal bool o((string Page, string Title, string Description, FrameworkElement Row) e)
		{
			return QMZ.All((string P_0) => Q__dup102268(e.Title, P_0) || Q__dup102268(e.Description, P_0) || Q__dup102268(Zm.v__dup100570(e.Page), P_0));
		}

		internal int v((string Page, string Title, string Description, FrameworkElement Row) e)
		{
			return QMZ.Count((string P_0) => Q__dup102268(e.Title, P_0));
		}
	}

	[CompilerGenerated]
	private sealed class Qn
	{
		public (string Page, string Title, string Description, FrameworkElement Row) QMN;

		internal bool o(string P_0)
		{
			if (!Q__dup102268(QMN.Title, P_0) && !Q__dup102268(QMN.Description, P_0))
			{
				return Q__dup102268(Zm.v__dup100570(QMN.Page), P_0);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class QJ
	{
		public (string Page, string Title, string Description, FrameworkElement Row) QMl;

		internal bool o(string P_0)
		{
			return Q__dup102268(QMl.Title, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class Qm
	{
		public TextBlock QMC;

		public TextBox QMM;

		public Border QMD;

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			QMC.Visibility = ((QMM.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			QMM.Focus();
		}

		internal void o(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			QMD.BorderBrush = vnd;
		}

		internal void v(object P_0, KeyboardFocusChangedEventArgs P_1)
		{
			QMD.BorderBrush = vnt;
		}
	}

	[CompilerGenerated]
	private sealed class Qz
	{
		public Action<string, FrameworkElement> QMF;
	}

	[CompilerGenerated]
	private sealed class QG
	{
		public Button QMx;

		public (string Page, string Title, string Description, FrameworkElement Row) QMp;

		public Qz QMg;

		internal void o(object P_0, MouseEventArgs P_1)
		{
			QMx.Background = vne;
		}

		internal void v(object P_0, MouseEventArgs P_1)
		{
			QMx.Background = System.Windows.Media.Brushes.Transparent;
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QMg.QMF(QMp.Page, QMp.Row);
		}
	}

	[CompilerGenerated]
	private sealed class QP
	{
		public ScrollViewer QMa;

		public FrameworkElement QMe;

		internal void o()
		{
			if (!(QMa.Content is Visual ancestor) || !QMe.IsDescendantOf(ancestor))
			{
				return;
			}
			double num = QMe.TransformToAncestor(ancestor).Transform(new System.Windows.Point(0.0, 0.0)).Y;
			QMa.ScrollToVerticalOffset(Math.Max(0.0, num - 80.0));
			Panel QMw = QMe as Panel;
			if (QMw != null)
			{
				System.Windows.Media.Brush QMf = QMw.Background;
				QMw.Background = vne;
				DispatcherTimer QMt = new DispatcherTimer
				{
					Interval = TimeSpan.FromMilliseconds(1400L)
				};
				QMt.Tick += delegate
				{
					QMt.Stop();
					QMw.Background = QMf;
				};
				QMt.Start();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Eo
	{
		public DispatcherTimer QMt;

		public Panel QMw;

		public System.Windows.Media.Brush QMf;

		internal void o(object? _, EventArgs P_1)
		{
			QMt.Stop();
			QMw.Background = QMf;
		}
	}

	[CompilerGenerated]
	private sealed class Ev
	{
		public IReadOnlyList<string> QMA;

		public Action<Func<global::W.WI, global::W.WI>> QMd;

		public WrapPanel QMO;

		public Button QMH;

		public TextBlock QMU;

		public Nk QMc;

		public Func<string, bool> QMh;

		internal void o(IReadOnlyList<string> P_0)
		{
			QMA = P_0;
			QMd((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(P_0);
				return wI;
			});
			o();
		}

		internal void o()
		{
			QMO.Children.Clear();
			foreach (string QMu in QMA)
			{
				Border border = ZG.o__dup102204(BO.o(QMu), (Action)(() =>
				{
					o(QMA.Where((string P_0) => global::W.WF.v__dup154(P_0) != global::W.WF.v__dup154(QMu)).ToArray());
				}), false);
				Border border2 = border;
				if (border2.ToolTip == null)
				{
					object obj = (border2.ToolTip = QMu);
				}
				QMO.Children.Add(border);
			}
			QMO.Children.Add(QMH);
			QMU.Text = ((QMA.Count == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyt()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vye()));
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			ContextMenu contextMenu = new ContextMenu
			{
				PlacementTarget = QMH,
				Placement = PlacementMode.Bottom
			};
			IReadOnlyList<string> source;
			try
			{
				source = QMc.QUy?.Invoke() ?? Array.Empty<string>();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyw() + ex.Message);
				source = Array.Empty<string>();
			}
			(string Id, string Name)[] array = (from text2 in source
				where !global::W.WF.o__dup147(QMA, text2)
				select (Id: text2, Name: BO.o(text2))).OrderBy(((string Id, string Name) tuple2) => tuple2.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
			if (array.Length == 0)
			{
				contextMenu.Items.Add(new MenuItem
				{
					Header = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyf()),
					IsEnabled = false
				});
			}
			(string, string)[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				(string, string) tuple = array2[num];
				string QMV = tuple.Item1;
				string item = tuple.Item2;
				string text = global::W.WF.R__dup155(QMV);
				MenuItem menuItem = new MenuItem
				{
					Header = (string.Equals(item, text, StringComparison.CurrentCultureIgnoreCase) ? item : (item + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyl() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq()))
				};
				menuItem.Click += delegate
				{
					IReadOnlyList<string> readOnlyList = QMA;
					int num2 = 0;
					string[] array3 = new string[1 + readOnlyList.Count];
					foreach (string item2 in readOnlyList)
					{
						array3[num2] = item2;
						num2++;
					}
					array3[num2] = QMV;
					o(new _003C_003Ez__ReadOnlyArray<string>(array3));
				};
				contextMenu.Items.Add(menuItem);
			}
			contextMenu.IsOpen = true;
		}

		internal bool o(string P_0)
		{
			return !global::W.WF.o__dup147(QMA, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class ER
	{
		public IReadOnlyList<string> QMI;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.B(QMI);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class EQ
	{
		public string QMu;

		public Ev QMS;

		public Func<string, bool> QMK;

		internal void o()
		{
			QMS.o(QMS.QMA.Where((string P_0) => global::W.WF.v__dup154(P_0) != global::W.WF.v__dup154(QMu)).ToArray());
		}

		internal bool o(string P_0)
		{
			return global::W.WF.v__dup154(P_0) != global::W.WF.v__dup154(QMu);
		}
	}

	[CompilerGenerated]
	private sealed class EE
	{
		public string QMV;

		public Ev QMs;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			IReadOnlyList<string> readOnlyList = QMs.QMA;
			int num = 0;
			string[] array = new string[1 + readOnlyList.Count];
			foreach (string item in readOnlyList)
			{
				array[num] = item;
				num++;
			}
			array[num] = QMV;
			QMs.o(new _003C_003Ez__ReadOnlyArray<string>(array));
		}
	}

	[CompilerGenerated]
	private sealed class EW
	{
		public List<Action> QMY;

		public StackPanel QML;

		public Func<IReadOnlyList<global::Q.Qt>> QMy;

		public Action<IReadOnlyList<global::Q.Qt>> QMr;

		internal void o()
		{
			Action[] array = QMY.ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				array[num]();
			}
		}

		internal void v()
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			QML.Children.Clear();
			QMY.Clear();
			IReadOnlyList<global::Q.Qt> readOnlyList = QMy();
			for (int num = 0; num < readOnlyList.Count; num++)
			{
				QML.Children.Add(ZG.o__dup102201(readOnlyList[num], QMy, QMr, (Action)v, QMY));
				QML.Children.Add(new Border
				{
					Height = 1.0,
					Background = vnf,
					Margin = new Thickness(16.0, 0.0, 16.0, 0.0)
				});
			}
			TextBlock textBlock = ZG.o__dup102174((readOnlyList.Count == 0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyd() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyA(), vnH, 11.5, (FontWeight?)null);
			Button button = ZG.v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyO(), (Action)(() =>
			{
				o();
				Action<IReadOnlyList<global::Q.Qt>> action = QMr;
				IReadOnlyList<global::Q.Qt> readOnlyList2 = QMy();
				int num2 = 0;
				global::Q.Qt[] array = new global::Q.Qt[1 + readOnlyList2.Count];
				foreach (global::Q.Qt item in readOnlyList2)
				{
					array[num2] = item;
					num2++;
				}
				array[num2] = new global::Q.Qt(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				action(new _003C_003Ez__ReadOnlyArray<global::Q.Qt>(array));
				v();
			}));
			QML.Children.Add(ZG.o__dup102141(textBlock, (FrameworkElement)button));
		}

		internal void R()
		{
			o();
			Action<IReadOnlyList<global::Q.Qt>> action = QMr;
			IReadOnlyList<global::Q.Qt> readOnlyList = QMy();
			int num = 0;
			global::Q.Qt[] array = new global::Q.Qt[1 + readOnlyList.Count];
			foreach (global::Q.Qt item in readOnlyList)
			{
				array[num] = item;
				num++;
			}
			array[num] = new global::Q.Qt(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			action(new _003C_003Ez__ReadOnlyArray<global::Q.Qt>(array));
			v();
		}

		internal void Q()
		{
			o();
			v();
		}
	}

	[CompilerGenerated]
	private sealed class Ek
	{
		public TextBox QMT;

		public global::Q.Qt QMq;

		public TextBox QMi;

		public Func<IReadOnlyList<global::Q.Qt>> QMb;

		public Action<IReadOnlyList<global::Q.Qt>> QMj;

		public Button QMn;

		public Grid QMJ;

		public List<Action> QMm;

		public Action QMz;

		internal bool o()
		{
			if (!(QMT.Text.Trim() != QMq.v()))
			{
				return QMi.Text != QMq.R();
			}
			return true;
		}

		internal void v()
		{
			if (!o())
			{
				return;
			}
			IReadOnlyList<global::Q.Qt> readOnlyList = QMb();
			int QMG = ZG.o__dup102202(readOnlyList, QMq);
			if (QMG >= 0)
			{
				string text = QMT.Text.Trim();
				string text2;
				if (text.Length > 0)
				{
					text2 = text;
				}
				else
				{
					text2 = ((QMi.Text.Length > 0) ? global::Q.Qw.R__dup530(QMi.Text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
				global::Q.Qt QMP = new global::Q.Qt(text2, QMi.Text);
				QMj(readOnlyList.Select((global::Q.Qt P_0, int P_1) => (P_1 != QMG) ? P_0 : QMP).ToArray());
				QMq = QMP;
				if (QMP.v() != QMT.Text)
				{
					QMT.Text = QMP.v();
				}
				ZG.o__dup102159(QMn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
			}
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			ZG.o__dup102158(QMn, o());
		}

		internal void v(object P_0, TextChangedEventArgs P_1)
		{
			ZG.o__dup102158(QMn, o());
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				v();
				Keyboard.ClearFocus();
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
			{
				P_1.Handled = true;
				v();
				Keyboard.ClearFocus();
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QMJ.Dispatcher.InvokeAsync(() =>
			{
				if (!QMT.IsKeyboardFocusWithin && !QMi.IsKeyboardFocusWithin)
				{
					v();
				}
			});
		}

		internal void R()
		{
			if (!QMT.IsKeyboardFocusWithin && !QMi.IsKeyboardFocusWithin)
			{
				v();
			}
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			v();
			Keyboard.ClearFocus();
		}

		internal void Q()
		{
			IReadOnlyList<global::Q.Qt> readOnlyList = QMb();
			int QDo = ZG.o__dup102202(readOnlyList, QMq);
			if (QDo >= 0)
			{
				QMj(readOnlyList.Where((global::Q.Qt P_0, int P_1) => P_1 != QDo).ToArray());
			}
			QMm.Remove(() =>
			{
				if (o())
				{
					IReadOnlyList<global::Q.Qt> readOnlyList2 = QMb();
					int QMG = ZG.o__dup102202(readOnlyList2, QMq);
					if (QMG >= 0)
					{
						string text = QMT.Text.Trim();
						string text2 = ((text.Length > 0) ? text : ((QMi.Text.Length > 0) ? global::Q.Qw.R__dup530(QMi.Text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
						global::Q.Qt QMP = new global::Q.Qt(text2, QMi.Text);
						QMj(readOnlyList2.Select((global::Q.Qt P_0, int P_1) => (P_1 != QMG) ? P_0 : QMP).ToArray());
						QMq = QMP;
						if (QMP.v() != QMT.Text)
						{
							QMT.Text = QMP.v();
						}
						ZG.o__dup102159(QMn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
					}
				}
			});
			QMz();
		}
	}

	[CompilerGenerated]
	private sealed class EB
	{
		public int QMG;

		public global::Q.Qt QMP;

		internal global::Q.Qt o(global::Q.Qt P_0, int P_1)
		{
			if (P_1 != QMG)
			{
				return P_0;
			}
			return QMP;
		}
	}

	[CompilerGenerated]
	private sealed class EX
	{
		public int QDo;

		internal bool o(global::Q.Qt P_0, int P_1)
		{
			return P_1 != QDo;
		}
	}

	[CompilerGenerated]
	private sealed class EZ
	{
		public string QDv;

		public string QDR;

		public Button QDQ;

		public TextBlock QDE;

		public TextBox QDW;

		public Action<string> QDk;

		public WrapPanel QDB;

		public Button QDX;

		public WrapPanel QDZ;

		public TextBlock QDN;

		internal bool o()
		{
			return QDv != QDR;
		}

		internal void v()
		{
			ZG.o__dup102158(QDQ, o());
			QDE.Visibility = ((!o()) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void o(string P_0)
		{
			if (!(P_0 == QDv))
			{
				QDv = P_0;
				E();
				v();
			}
		}

		internal void R()
		{
			string text = QDW.Text.Trim();
			if (text.Length != 0)
			{
				string text2 = global::v.vD.o__dup288(QDv, text);
				QDW.Text = ((text2 == QDv && !global::v.vD.o__dup287(QDv).Contains(text.ToUpperInvariant())) ? text : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				o(text2);
			}
		}

		internal void Q()
		{
			R();
			if (o())
			{
				string QDl = QDv;
				ZG.o__dup102196(QDQ, (Action)(() =>
				{
					QDk(QDl);
				}), (Action)(() =>
				{
					QDR = QDl;
					E();
					QDE.Visibility = ((!o()) ? Visibility.Collapsed : Visibility.Visible);
				}), (Func<bool>)(() => QDv != QDR));
			}
		}

		internal void E()
		{
			QDB.Children.Clear();
			IReadOnlyList<string> source = global::v.vD.o__dup287(QDR);
			foreach (string QDM in global::v.vD.o__dup287(QDv))
			{
				QDB.Children.Add(ZG.o__dup102204(QDM, (Action)(() =>
				{
					o(global::v.vD.v__dup290(QDv, QDM));
				}), !source.Contains(QDM)));
			}
			bool flag = global::v.vD.o__dup287(QDv).Count >= 20;
			TextBox textBox = QDW;
			bool isEnabled = (QDX.IsEnabled = !flag);
			textBox.IsEnabled = isEnabled;
			QDB.Children.Add(QDW);
			QDB.Children.Add(QDX);
			QDZ.Children.Clear();
			string[] array = vJH.Where((string P_0) => !global::v.vD.o__dup287(QDv).Any((string text) => text.StartsWith(P_0, StringComparison.OrdinalIgnoreCase))).ToArray();
			QDZ.Visibility = (((array.Length == 0) | flag) ? Visibility.Collapsed : Visibility.Visible);
			if (array.Length == 0)
			{
				return;
			}
			string[] array2 = array;
			foreach (string QDx in array2)
			{
				QDZ.Children.Add(ZG.R__dup102261(QDx, (Action)(() =>
				{
					o(global::v.vD.o__dup288(QDv, QDx));
				})));
			}
		}

		internal bool v(string P_0)
		{
			return !global::v.vD.o__dup287(QDv).Any((string text) => text.StartsWith(P_0, StringComparison.OrdinalIgnoreCase));
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			bool flag;
			switch (P_1.Key)
			{
			case Key.Tab:
			case Key.Return:
			case Key.Space:
			case Key.OemComma:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag && QDW.Text.Trim().Length > 0)
			{
				R();
				P_1.Handled = P_1.Key != Key.Tab || QDW.Text.Length == 0;
			}
			else if (P_1.Key == Key.Back && QDW.Text.Length == 0)
			{
				IReadOnlyList<string> readOnlyList = global::v.vD.o__dup287(QDv);
				if (readOnlyList != null && readOnlyList.Count > 0)
				{
					o(global::v.vD.v__dup290(QDv, readOnlyList[readOnlyList.Count - 1]));
				}
			}
		}

		internal void o(object P_0, TextCompositionEventArgs P_1)
		{
			string text = P_1.Text;
			if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXj()) ? true : false)
			{
				R();
				P_1.Handled = true;
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			R();
			QDW.Focus();
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			Q();
		}

		internal void o(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			QDN.Visibility = QDZ.Visibility;
		}
	}

	[CompilerGenerated]
	private sealed class EN
	{
		public string QDl;

		public EZ QDC;

		internal void o()
		{
			QDC.QDk(QDl);
		}

		internal void v()
		{
			QDC.QDR = QDl;
			QDC.E();
			QDC.QDE.Visibility = ((!QDC.o()) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	[CompilerGenerated]
	private sealed class El
	{
		public string QDM;

		public EZ QDD;

		internal void o()
		{
			QDD.o(global::v.vD.v__dup290(QDD.QDv, QDM));
		}
	}

	[CompilerGenerated]
	private sealed class EC
	{
		public string QDF;

		internal bool o(string P_0)
		{
			return P_0.StartsWith(QDF, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class EM
	{
		public string QDx;

		public EZ QDp;

		internal void o()
		{
			QDp.o(global::v.vD.o__dup288(QDp.QDv, QDx));
		}
	}

	[CompilerGenerated]
	private sealed class ED
	{
		public Action QDg;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QDg();
		}
	}

	[CompilerGenerated]
	private sealed class EF
	{
		public Action<Func<global::W.WI, global::W.WI>> QDa;

		internal bool o(bool P_0)
		{
			QDa((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100315(ZG.o__dup102206(wI2.vG(), P_0));
				return wI;
			});
			return P_0;
		}

		internal void o(int P_0)
		{
			QDa((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.l(global::o.Y.o__dup240(P_0));
				return wI;
			});
		}

		internal void o(string P_0)
		{
			QDa((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.c(global::o.Y.o__dup242(P_0));
				return wI;
			});
		}
	}

	[CompilerGenerated]
	private sealed class Ex
	{
		public bool QDe;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.o__dup100315(ZG.o__dup102206(P_0.vG(), QDe));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ep
	{
		public int QDt;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.l(global::o.Y.o__dup240(QDt));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Eg
	{
		public string QDw;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.c(global::o.Y.o__dup242(QDw));
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ea
	{
		public global::W.WI QDf;

		public string QDA;

		public string QDd;

		public Action<string> QDO;

		internal void o()
		{
			ZG.o__dup102162(QDf);
			vjc?.Close();
			vjc = ZG.o__dup102092(QDA, QDd, QDO);
			E__dup102271(vjc);
		}
	}

	[CompilerGenerated]
	private sealed class Ee
	{
		public WrapPanel QDH;

		public Func<global::W.WI> QDU;

		public TextBlock QDc;

		public Dictionary<WidgetTiles, (Border Badge, TextBlock Number, Border Card)> QDh;

		public Action<Func<global::W.WI, global::W.WI>> QDI;

		public Nk QDu;

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			if (!P_1.WidthChanged || QDH.ActualWidth <= 0.0)
			{
				return;
			}
			int num = Math.Max(1, (int)(QDH.ActualWidth / 216.0));
			double width = Math.Floor(QDH.ActualWidth / (double)num - 10.0);
			foreach (FrameworkElement item in QDH.Children.OfType<FrameworkElement>())
			{
				item.Width = width;
			}
		}

		internal void o(string? P_0 = null)
		{
			IReadOnlyList<WidgetTiles> readOnlyList = QDU().vK();
			QDc.Text = P_0 ?? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyH(), readOnlyList.Count, 4);
			QDc.Foreground = ((P_0 == null) ? vnH : vnU);
			bool flag = readOnlyList.Count >= 4;
			foreach (KeyValuePair<WidgetTiles, (Border, TextBlock, Border)> item5 in QDh)
			{
				item5.Deconstruct(out var key, out var value);
				(Border, TextBlock, Border) tuple = value;
				WidgetTiles item = key;
				Border item2 = tuple.Item1;
				TextBlock item3 = tuple.Item2;
				Border item4 = tuple.Item3;
				int num = readOnlyList.ToList().IndexOf(item);
				item2.Opacity = (((num < 0) & flag) ? 0.35 : 1.0);
				item4.ToolTip = (((num < 0) & flag) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyU()) : null);
				item2.Background = ((num >= 0) ? vnU : System.Windows.Media.Brushes.Transparent);
				item2.BorderBrush = ((num >= 0) ? vnU : vnH);
				item3.Text = ((num >= 0) ? (num + 1).ToString() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR());
				item3.Foreground = ((num >= 0) ? vnc : vnO);
				item4.BorderBrush = ((num >= 0) ? vnU : vnt);
			}
		}

		internal void o()
		{
			o(null);
		}
	}

	[CompilerGenerated]
	private sealed class Et
	{
		public WidgetTiles QDS;

		public Ee QDK;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			IReadOnlyList<WidgetTiles> readOnlyList = QDK.QDU().vK();
			IReadOnlyList<WidgetTiles> QDr = global::v.vt.o__dup551(readOnlyList, QDS);
			if (QDr == readOnlyList)
			{
				QDK.o(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyc()));
				return;
			}
			QDK.QDI((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Qdj = global::v.vt.o__dup550(QDr);
				return wI;
			});
			QDK.o(null);
		}
	}

	[CompilerGenerated]
	private sealed class Ew
	{
		public FrameworkElement QDV;

		public System.Windows.Controls.Image QDs;

		public Et QDY;

		public Action QDL;

		public Action QDy;

		internal void o()
		{
			QDV.Visibility = Visibility.Collapsed;
		}

		internal DispatcherOperation o(Task _)
		{
			return QDs.Dispatcher.BeginInvoke((Action)(() =>
			{
				ZG.o__dup102208(QDY.QDK.QDu, QDY.QDS, QDs, (Action)(() =>
				{
					QDV.Visibility = Visibility.Collapsed;
				}));
			}));
		}

		internal void v()
		{
			ZG.o__dup102208(QDY.QDK.QDu, QDY.QDS, QDs, (Action)(() =>
			{
				QDV.Visibility = Visibility.Collapsed;
			}));
		}

		internal void R()
		{
			QDV.Visibility = Visibility.Collapsed;
		}
	}

	[CompilerGenerated]
	private sealed class Ef
	{
		public IReadOnlyList<WidgetTiles> QDr;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Qdj = global::v.vt.o__dup550(QDr);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class EA
	{
		public Dispatcher QDT;

		public System.Windows.Controls.Image QDq;

		public Action QDi;

		internal void o(Task<XZ?> task)
		{
			if (task.Status != TaskStatus.RanToCompletion)
			{
				return;
			}
			XZ QDb = task.Result;
			if ((object)QDb != null)
			{
				QDT.BeginInvoke((Action)(() =>
				{
					WriteableBitmap writeableBitmap = new WriteableBitmap(QDb.R(), QDb.Q(), 96.0, 96.0, PixelFormats.Pbgra32, null);
					writeableBitmap.WritePixels(new Int32Rect(0, 0, QDb.R(), QDb.Q()), QDb.v(), QDb.R() * 4, 0);
					writeableBitmap.Freeze();
					QDq.Source = writeableBitmap;
					QDi();
				}));
			}
		}
	}

	[CompilerGenerated]
	private sealed class Ed
	{
		public XZ QDb;

		public EA QDj;

		internal void o()
		{
			WriteableBitmap writeableBitmap = new WriteableBitmap(QDb.R(), QDb.Q(), 96.0, 96.0, PixelFormats.Pbgra32, null);
			writeableBitmap.WritePixels(new Int32Rect(0, 0, QDb.R(), QDb.Q()), QDb.v(), QDb.R() * 4, 0);
			writeableBitmap.Freeze();
			QDj.QDq.Source = writeableBitmap;
			QDj.QDi();
		}
	}

	[CompilerGenerated]
	private sealed class EO
	{
		public global::W.WI QDn;

		internal void o()
		{
			ZG.o__dup102162(QDn);
			Window vJS = ZG.vJS;
			if (vJS != null && vJS.IsVisible)
			{
				E__dup102271(ZG.vJS);
				return;
			}
			ZG.vJS = H__dup102314();
			E__dup102271(ZG.vJS);
		}
	}

	[CompilerGenerated]
	private sealed class EH
	{
		public Window QDJ;

		public Button QDm;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				QDJ.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			ZG.o__dup102135(QDm, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdr(), p__dup102315(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdy()) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il())) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyh()));
		}

		internal void o()
		{
			QDJ.Close();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QDJ.Close();
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QDJ);
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			QDm.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class EU
	{
		public global::W.WI QDz;

		public Func<IReadOnlyList<global::v.vF>> QDG;

		public Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>> QDP;

		internal void o()
		{
			ZG.o__dup102162(QDz);
			Window vJK = ZG.vJK;
			if (vJK != null && vJK.IsVisible)
			{
				E__dup102271(ZG.vJK);
				return;
			}
			ZG.vJK = ZG.o__dup102210(QDG, QDP);
			E__dup102271(ZG.vJK);
		}
	}

	[CompilerGenerated]
	private sealed class Ec
	{
		public IReadOnlyList<global::v.vF> QFo;

		public Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>> QFv;

		public StackPanel QFR;

		public TextBlock QFQ;

		public ScrollViewer QFE;

		public TextBox QFW;

		public Window QFk;

		public TextBlock QFB;

		public TextBlock QFX;

		public Func<IReadOnlyList<global::v.vF>> QFZ;

		internal void o(Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> P_0)
		{
			QFo = P_0(QFo);
			QFv(P_0);
			o();
		}

		internal void o()
		{
			QFR.Children.Clear();
			foreach (global::v.vF item in global::v.vx.v__dup688(QFo))
			{
				QFR.Children.Add(ZG.o__dup102211(item, (Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>>)((Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> P_0) =>
				{
					QFo = P_0(QFo);
					QFv(P_0);
					o();
				})));
			}
			int num = Enumerable.Count(QFo, (global::v.vF P_0) => !P_0.Q());
			QFQ.Text = ((num > 0) ? num.ToString() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			QFE.Visibility = ((QFo.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void v()
		{
			string QFN = QFW.Text.Trim();
			if (QFN.Length == 0)
			{
				QFk.Close();
				return;
			}
			string QFl = global::v.vx.o__dup684();
			int count = QFo.Count;
			o((IReadOnlyList<global::v.vF> P_0) => global::v.vx.o__dup685(P_0, QFN, QFl));
			QFW.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			QFB.Text = ((QFo.Count > count) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyu()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyI()));
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			QFX.Visibility = ((QFW.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				v();
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QFk.Close();
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			QFo = QFZ();
			o();
		}

		internal void R()
		{
			QFk.Close();
		}

		internal void Q()
		{
			o(global::v.vx.o__dup686);
			QFB.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyS());
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				QFk.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QFk);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QFW.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class Eh
	{
		public string QFN;

		public string QFl;

		internal IReadOnlyList<global::v.vF> o(IReadOnlyList<global::v.vF> P_0)
		{
			return global::v.vx.o__dup685(P_0, QFN, QFl);
		}
	}

	[CompilerGenerated]
	private sealed class EI
	{
		public Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>> QFC;

		public global::v.vF QFM;

		public Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> QFD;

		public Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>> QFF;

		internal void o()
		{
			QFC((IReadOnlyList<global::v.vF> P_0) => global::v.vx.v__dup687(P_0, QFM.v()));
		}

		internal IReadOnlyList<global::v.vF> o(IReadOnlyList<global::v.vF> P_0)
		{
			return global::v.vx.v__dup687(P_0, QFM.v());
		}

		internal void v()
		{
			QFC((IReadOnlyList<global::v.vF> P_0) => global::v.vx.R__dup689(P_0, QFM.v()));
		}

		internal IReadOnlyList<global::v.vF> v(IReadOnlyList<global::v.vF> P_0)
		{
			return global::v.vx.R__dup689(P_0, QFM.v());
		}
	}

	[CompilerGenerated]
	private sealed class Eu
	{
		public Action QFx;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QFx();
		}
	}

	[CompilerGenerated]
	private sealed class ES
	{
		public global::W.WI QFp;

		public IReadOnlyList<NN> QFg;

		public Action QFa;

		internal void o()
		{
			ZG.o__dup102162(QFp);
			vJY?.Close();
			vJY = ZG.o__dup102214(QFg, QFa);
			vJY.Show();
			vJY.Activate();
		}
	}

	[CompilerGenerated]
	private sealed class EK
	{
		public bool QFe;

		public Window QFt;

		public Action QFw;

		public int QFf;

		public IReadOnlyList<NN> QFA;

		public TextBlock QFd;

		public TextBlock QFO;

		public TextBlock QFH;

		public Button QFU;

		public Rect QFc;

		public System.Windows.Shapes.Path QFh;

		public Ellipse QFI;

		public Ellipse QFu;

		public Grid QFS;

		internal void o()
		{
			if (!QFe)
			{
				QFe = true;
				QFt.Close();
				QFw();
			}
		}

		internal void o(int P_0)
		{
			QFf = P_0;
			NN QFV = QFA[P_0];
			QFV.QUm?.Invoke();
			DispatcherTimer QFK = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds((QFV.QUm != null) ? 450 : 0)
			};
			QFK.Tick += delegate
			{
				QFK.Stop();
				o(QFV);
			};
			QFK.Start();
			QFd.Text = Zm.v__dup100570(QFV.R());
			QFO.Text = Zm.v__dup100570(QFV.Q());
			TextBlock textBlock = QFH;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0 + 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qu());
			defaultInterpolatedStringHandler.AppendFormatted(QFA.Count);
			textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			QFU.Content = Zm.v__dup100570((P_0 == QFA.Count - 1) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdP());
		}

		internal void o(NN P_0)
		{
			Matrix matrix = PresentationSource.FromVisual(QFt)?.CompositionTarget?.TransformFromDevice ?? Matrix.Identity;
			Rect rect = P_0.v()();
			System.Windows.Point point = matrix.Transform(new System.Windows.Point(rect.Left, rect.Top));
			System.Windows.Point point2 = matrix.Transform(new System.Windows.Point(rect.Right, rect.Bottom));
			Rect rect2 = new Rect(point, point2);
			rect2.Offset(0.0 - QFc.Left, 0.0 - QFc.Top);
			rect2.Inflate(18.0, 14.0);
			EllipseGeometry geometry = new EllipseGeometry(rect2);
			QFh.Data = new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(new Rect(0.0, 0.0, QFc.Width, QFc.Height)), geometry);
			Ellipse[] array = new Ellipse[2] { QFI, QFu };
			foreach (Ellipse obj in array)
			{
				obj.Width = rect2.Width;
				obj.Height = rect2.Height;
				Canvas.SetLeft(obj, rect2.Left);
				Canvas.SetTop(obj, rect2.Top);
			}
			QFS.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
			double length = Math.Clamp(rect2.Left + rect2.Width / 2.0 - QFS.Width / 2.0, 16.0, QFc.Width - QFS.Width - 16.0);
			double num2 = rect2.Bottom + 18.0;
			double length2 = ((num2 + QFS.DesiredSize.Height < QFc.Height - 16.0) ? num2 : (rect2.Top - QFS.DesiredSize.Height - 18.0));
			Canvas.SetLeft(QFS, length);
			Canvas.SetTop(QFS, length2);
			DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.35, TimeSpan.FromMilliseconds(900L))
			{
				AutoReverse = true,
				RepeatBehavior = new RepeatBehavior(3.0),
				FillBehavior = FillBehavior.Stop
			};
			Timeline.SetDesiredFrameRate(doubleAnimation, 20);
			QFu.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			if (QFf + 1 < QFA.Count)
			{
				o(QFf + 1);
			}
			else
			{
				o();
			}
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				o();
				return;
			}
			Key key = P_1.Key;
			if ((key == Key.Return || key == Key.Space || key == Key.Right) ? true : false)
			{
				if (QFf + 1 < QFA.Count)
				{
					o(QFf + 1);
				}
				else
				{
					o();
				}
			}
		}

		internal void R(object P_0, RoutedEventArgs P_1)
		{
			o(0);
		}

		internal void o(object? _, EventArgs P_1)
		{
			if (vJY == QFt)
			{
				vJY = null;
			}
			if (!QFe)
			{
				QFe = true;
				QFw();
			}
		}
	}

	[CompilerGenerated]
	private sealed class EV
	{
		public DispatcherTimer QFK;

		public NN QFV;

		public EK QFs;

		internal void o(object? _, EventArgs P_1)
		{
			QFK.Stop();
			QFs.o(QFV);
		}
	}

	[CompilerGenerated]
	private sealed class Es
	{
		public global::W.WI QFY;

		public Nk QFL;

		public Action<global::W.WI> QFy;

		public Func<bool> QFr;

		public Action QFT;

		internal void o()
		{
			Window vJr = ZG.vJr;
			if (vJr != null && vJr.IsVisible)
			{
				E__dup102271(ZG.vJr);
				return;
			}
			ZG.vJr = v__dup102249(QFY, QFL, QFy, QFr, QFT);
			E__dup102271(ZG.vJr);
		}
	}

	[CompilerGenerated]
	private sealed class EY
	{
		public global::W.WI QFq;

		public Action<global::W.WI> QFi;

		public Window QFb;

		public Nk QFj;

		public Func<bool> QFn;

		public Action QFJ;

		public int QFm;

		public ContentControl QFz;

		public UIElement[] QFG;

		public StackPanel QFP;

		public Button Qxo;

		public Button Qxv;

		public bool QxR;

		public NZ QxQ;

		public Window QxE;

		public DispatcherTimer QxW;

		public TextBlock Qxk;

		internal void o(Func<global::W.WI, global::W.WI> P_0)
		{
			QFq = P_0(vnV ?? QFq);
			vnV = QFq;
			QFq.Qp();
			QFi(QFq);
		}

		internal void o(string P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.K(P_0);
				return wI;
			});
			Zm.o__dup100566(P_0);
			Window window = QFb;
			Window window2 = ZG.v__dup102249(QFq, QFj, QFi, QFn, QFJ);
			window2.WindowStartupLocation = WindowStartupLocation.Manual;
			window2.Left = window?.Left ?? window2.Left;
			window2.Top = window?.Top ?? window2.Top;
			vJT = true;
			window?.Close();
			vJT = false;
			vJr = window2;
			ZG.E__dup102271(window2);
		}

		internal bool o(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool v(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Y(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool R(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(P_0);
				return wI;
			});
			return P_0;
		}

		internal bool Q(bool P_0)
		{
			o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.c(P_0);
				return wI;
			});
			return P_0;
		}

		internal void o(int P_0)
		{
			QFm = P_0;
			QFz.Content = QFG[P_0];
			QFP.Children.Clear();
			for (int num = 0; num < QFG.Length; num++)
			{
				QFP.Children.Add(new Border
				{
					Width = ((num == P_0) ? 18 : 6),
					Height = 6.0,
					CornerRadius = new CornerRadius(3.0),
					Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
					Background = ((num == P_0) ? vnU : vnd)
				});
			}
			Qxo.Visibility = ((P_0 == 0) ? Visibility.Hidden : Visibility.Visible);
			Qxv.Content = Zm.v__dup100570((P_0 == QFG.Length - 1) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdP());
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o(Math.Max(0, QFm - 1));
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			if (QFm == 1 && !QxR)
			{
				QxR = true;
				bool QxC = QxQ.o();
				ZG.o__dup102164((Task<bool>)(vJW = vJW.ContinueWith(delegate
				{
					return QFj.E()(QxC);
				}, TaskScheduler.Default)), QxE.Dispatcher, (Action<bool>)((bool value) =>
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLD());
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
					global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyK(), (Action?)null);
			}
			if (QFm == QFG.Length - 1)
			{
				QxE.Close();
			}
			else
			{
				o(QFm + 1);
			}
		}

		internal void E(bool P_0)
		{
			QxR = false;
		}

		internal void o(object? _, EventArgs P_1)
		{
			if (QFn())
			{
				QxW.Stop();
				Qxk.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyV());
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QxE);
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QxE.Close();
			}
		}

		internal void R(object? _, EventArgs P_1)
		{
			QxW.Stop();
			if (!vJT)
			{
				vJr = null;
				QFJ();
			}
		}
	}

	[CompilerGenerated]
	private sealed class EL
	{
		public string QxB;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.K(QxB);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ey
	{
		public bool QxX;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Z(QxX);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Er
	{
		public bool QxZ;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Y(QxZ);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class ET
	{
		public bool QxN;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.Q(QxN);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Eq
	{
		public bool Qxl;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.c(Qxl);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Ei
	{
		public bool QxC;

		public EY QxM;

		internal bool o(Task P_0)
		{
			return QxM.QFj.E()(QxC);
		}
	}

	[CompilerGenerated]
	private sealed class Eb
	{
		public Window QxD;

		internal void o(object? _, EventArgs P_1)
		{
			nint handle = new WindowInteropHelper(QxD).Handle;
			int num = 1;
			ZG.o__dup102216(handle, 20, ref num, 4);
			int num2 = 2;
			ZG.o__dup102216(handle, 33, ref num2, 4);
			int num3 = 4209210;
			ZG.o__dup102216(handle, 34, ref num3, 4);
		}
	}

	[CompilerGenerated]
	private sealed class Ej
	{
		public Window QxF;

		internal void o(object? _, EventArgs P_1)
		{
			v__dup102253((DependencyObject)QxF);
		}
	}

	[CompilerGenerated]
	private sealed class En
	{
		public Window Qxx;

		internal void o(object? _, EventArgs P_1)
		{
			v__dup102253((DependencyObject)Qxx);
		}
	}

	[CompilerGenerated]
	private sealed class EJ
	{
		public Window Qxp;

		public ZU Qxg;

		public Zc Qxa;

		public System.Windows.Shapes.Rectangle Qxe;

		public int Qxt;

		public int Qxw;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			nint handle = new WindowInteropHelper(Qxp).Handle;
			if (handle != 0 && Qxp.WindowState == WindowState.Normal && ZV.o__dup100907(out Qxg) && ZV.o__dup100941(handle, out Qxa))
			{
				Qxe.CaptureMouse();
				P_1.Handled = true;
			}
		}

		internal void o(object P_0, MouseEventArgs P_1)
		{
			if (Qxe.IsMouseCaptured && ZV.o__dup100907(out ZU zU))
			{
				nint handle = new WindowInteropHelper(Qxp).Handle;
				double num = (double)ZV.E__dup100986(handle) / 96.0;
				int num2 = (int)Math.Ceiling(Qxp.MinWidth * num);
				int num3 = (int)Math.Ceiling(Qxp.MinHeight * num);
				int num4 = zU.vrf - Qxg.vrf;
				int num5 = zU.vrA - Qxg.vrA;
				int num6 = Qxa.vrd;
				int num7 = Qxa.vrO;
				int num8 = Qxa.vrH;
				int num9 = Qxa.vrU;
				if (Qxt < 0)
				{
					num6 = Math.Min(Qxa.vrd + num4, num8 - num2);
				}
				if (Qxt > 0)
				{
					num8 = Math.Max(Qxa.vrH + num4, num6 + num2);
				}
				if (Qxw < 0)
				{
					num7 = Math.Min(Qxa.vrO + num5, num9 - num3);
				}
				if (Qxw > 0)
				{
					num9 = Math.Max(Qxa.vrU + num5, num7 + num3);
				}
				ZV.o__dup100901(handle, 0, num6, num7, num8 - num6, num9 - num7, 20u);
			}
		}

		internal void v(object P_0, MouseButtonEventArgs P_1)
		{
			Qxe.ReleaseMouseCapture();
		}
	}

	[CompilerGenerated]
	private sealed class Em
	{
		public FrameworkElement Qxf;

		public double QxA;

		internal void o()
		{
			Qxf.Clip = new RectangleGeometry(new Rect(0.0, 0.0, Qxf.ActualWidth, Qxf.ActualHeight), QxA, QxA);
		}

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			o();
		}
	}

	[CompilerGenerated]
	private sealed class Ez
	{
		public System.Windows.Media.Color Qxd;

		public double QxO;

		public ScrollViewer QxH;

		public System.Windows.Shapes.Rectangle QxU;

		public System.Windows.Shapes.Rectangle Qxc;

		internal System.Windows.Shapes.Rectangle o(bool P_0)
		{
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush
			{
				StartPoint = new System.Windows.Point(0.0, (!P_0) ? 1 : 0),
				EndPoint = new System.Windows.Point(0.0, P_0 ? 1 : 0)
			};
			linearGradientBrush.GradientStops.Add(new GradientStop(Qxd, 0.0));
			linearGradientBrush.GradientStops.Add(new GradientStop(System.Windows.Media.Color.FromArgb(0, Qxd.R, Qxd.G, Qxd.B), 1.0));
			linearGradientBrush.Freeze();
			return new System.Windows.Shapes.Rectangle
			{
				Height = QxO,
				Fill = linearGradientBrush,
				IsHitTestVisible = false,
				VerticalAlignment = ((!P_0) ? VerticalAlignment.Bottom : VerticalAlignment.Top),
				Visibility = Visibility.Collapsed
			};
		}

		internal void o()
		{
			bool flag = QxH.ActualHeight > QxO * 2.0;
			QxU.Visibility = ((!flag || !(QxH.VerticalOffset > 0.5)) ? Visibility.Collapsed : Visibility.Visible);
			Qxc.Visibility = ((!flag || !(QxH.VerticalOffset < QxH.ScrollableHeight - 0.5)) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void o(object P_0, SizeChangedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, ScrollChangedEventArgs P_1)
		{
			o();
		}
	}

	[CompilerGenerated]
	private sealed class EG
	{
		public TextBox Qxh;

		public Action<string> QxI;

		public Window Qxu;

		internal void o(string P_0)
		{
			if (P_0.Trim().Length == 0)
			{
				Qxh.Focus();
				return;
			}
			QxI(P_0);
			Qxu.Close();
		}

		internal void o()
		{
			o(Qxh.Text);
		}

		internal void v()
		{
			Qxu.Close();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
			{
				P_1.Handled = true;
				o(Qxh.Text);
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				Qxu.Close();
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			if (vjc == Qxu)
			{
				vjc = null;
			}
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				Qxu.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(Qxu);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			Qxh.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class EP
	{
		public string QxS;

		public EG QxK;

		internal void o()
		{
			QxK.o(QxS);
		}
	}

	[CompilerGenerated]
	private sealed class Wo
	{
		public IReadOnlyList<global::W.WS> QxV;

		public Action<global::W.WS> Qxs;

		public Action<string> QxY;

		public Action<string, XW> QxL;

		public Action<string, int> Qxy;

		public Action<string> Qxr;

		public Func<string, bool> QxT;

		internal void o()
		{
			string[] array = vjr.Keys.Where((string P_0) => QxV.All((global::W.WS wS) => wS.v() != P_0)).ToArray();
			foreach (string key in array)
			{
				vjr[key].Close();
				vjr.Remove(key);
				vjT.Remove(key);
				vjJ.TryRemove(key, out (int, int) _);
				vjm.TryRemove(key, out var _);
			}
			foreach (global::W.WS item in QxV)
			{
				WidgetTiles result;
				if (vjr.TryGetValue(item.v(), out Window value3))
				{
					ZG.o__dup102111(value3, item);
				}
				else if (Enum.TryParse<WidgetTiles>(item.v(), out result) && global::v.vt.Qf.Contains(result))
				{
					Window Qxb = ZG.o__dup102114(item.v(), Qxs, QxY, QxL, Qxy, Qxr);
					(Qxb.Left, Qxb.Top) = ZG.o__dup102110(item);
					vjr[item.v()] = Qxb;
					string Qxi = item.v();
					Qxb.LocationChanged += delegate
					{
						ZG.o__dup102106(Qxi, Qxb);
					};
					Qxb.Show();
					ZG.o__dup102120(Qxb);
					ZG.o__dup102106(Qxi, Qxb);
				}
			}
		}

		internal bool o(string P_0)
		{
			return QxV.All((global::W.WS wS) => wS.v() != P_0);
		}
	}

	[CompilerGenerated]
	private sealed class Wv
	{
		public string Qxq;

		internal bool o(global::W.WS P_0)
		{
			return P_0.v() != Qxq;
		}
	}

	[CompilerGenerated]
	private sealed class WR
	{
		public string Qxi;

		public Window Qxb;

		internal void o(object? _, EventArgs P_1)
		{
			ZG.o__dup102106(Qxi, Qxb);
		}
	}

	[CompilerGenerated]
	private sealed class WQ
	{
		public XZ Qxj;

		public Zc Qxn;

		public Action<double, double> QxJ;

		internal void o()
		{
			WE CS_0024_003C_003E8__locals12 = new WE();
			CS_0024_003C_003E8__locals12.QxP = this;
			CS_0024_003C_003E8__locals12.Qxm = new Window
			{
				WindowStyle = WindowStyle.None,
				AllowsTransparency = true,
				Background = System.Windows.Media.Brushes.Transparent,
				ShowInTaskbar = false,
				ShowActivated = false,
				Topmost = true,
				Opacity = 0.85,
				SizeToContent = SizeToContent.WidthAndHeight,
				IsHitTestVisible = false
			};
			ZG.o__dup102118(CS_0024_003C_003E8__locals12.Qxm, Qxj);
			CS_0024_003C_003E8__locals12.Qxm.SourceInitialized += delegate
			{
				ZG.o__dup102119(CS_0024_003C_003E8__locals12.Qxm, true);
			};
			CS_0024_003C_003E8__locals12.Qxm.Show();
			CS_0024_003C_003E8__locals12.Qxz = new DispatcherTimer(DispatcherPriority.Render)
			{
				Interval = TimeSpan.FromMilliseconds(15L)
			};
			CS_0024_003C_003E8__locals12.QxG = R__dup102254();
			CS_0024_003C_003E8__locals12.Qxz.Tick += delegate
			{
				CS_0024_003C_003E8__locals12.o();
			};
			CS_0024_003C_003E8__locals12.Qxz.Start();
			CS_0024_003C_003E8__locals12.o();
		}
	}

	[CompilerGenerated]
	private sealed class WE
	{
		public Window Qxm;

		public DispatcherTimer Qxz;

		public int QxG;

		public WQ QxP;

		internal void o(object? _, EventArgs P_1)
		{
			ZG.o__dup102119(Qxm, true);
		}

		internal void o()
		{
			try
			{
				v();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vys() + ex);
				Qxz.Stop();
				Qxm.Close();
			}
		}

		internal void v()
		{
			if (!ZV.o__dup100907(out ZU zU))
			{
				return;
			}
			nint handle = new WindowInteropHelper(Qxm).Handle;
			double num = PresentationSource.FromVisual(Qxm)?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
			int num2 = (int)(QxP.Qxj.E() * num / 2.0);
			int num3 = (int)(QxP.Qxj.W() * num / 2.0);
			ZV.o__dup100901(handle, 0, zU.vrf - num2, zU.vrA - num3, 0, 0, 17u);
			if ((ZV.v__dup100967(QxG) & 0x8000) == 0)
			{
				Qxz.Stop();
				bool num4 = zU.vrf >= QxP.Qxn.vrd - 24 && zU.vrf <= QxP.Qxn.vrH + 24 && zU.vrA >= QxP.Qxn.vrO - 24 && zU.vrA <= QxP.Qxn.vrU + 24;
				double left = Qxm.Left;
				double top = Qxm.Top;
				Qxm.Close();
				if (!num4)
				{
					QxP.QxJ(left, top);
				}
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			o();
		}
	}

	[CompilerGenerated]
	private sealed class WW
	{
		public int Qpo;

		public Action<string, int> Qpv;

		public string QpR;

		public Window QpQ;

		public Action<string, XW> QpE;

		public Action<global::W.WS> QpW;

		public Action<string> Qpk;

		internal void o(object P_0, MouseWheelEventArgs P_1)
		{
			Qpo += P_1.Delta;
			int num = Qpo / 120;
			if (num != 0)
			{
				Qpo -= num * 120;
				Qpv(QpR, num);
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			ZG.o__dup102119(QpQ, false);
		}

		internal void v(object? _, EventArgs P_1)
		{
			ZG.o__dup102120(QpQ);
		}

		internal void R(object? _, EventArgs P_1)
		{
			if (QpQ.WindowState == WindowState.Minimized)
			{
				QpQ.WindowState = WindowState.Normal;
				ZG.o__dup102120(QpQ);
			}
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			double left = QpQ.Left;
			double top = QpQ.Top;
			double num = left;
			XW arg = ZG.o__dup102117(QpR, P_1.GetPosition(QpQ));
			vno = QpQ;
			try
			{
				QpQ.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
			finally
			{
				vno = null;
			}
			ZG.o__dup102120(QpQ);
			bool flag = Math.Abs(QpQ.Left - num) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(QpQ.Top - top) > SystemParameters.MinimumVerticalDragDistance;
			if (arg.o() != IslandHit.None && !flag)
			{
				Window window = QpQ;
				Window window2 = QpQ;
				double left2 = num;
				double top2 = top;
				window.Left = left2;
				window2.Top = top2;
				QpE(QpR, arg);
			}
			else if (QpQ.Left != num || QpQ.Top != top)
			{
				QpW(new global::W.WS(QpR, QpQ.Left, QpQ.Top));
			}
		}

		internal void o(object P_0, MouseEventArgs P_1)
		{
			QpQ.Cursor = ((ZG.o__dup102117(QpR, P_1.GetPosition(QpQ)).o() != IslandHit.None) ? Cursors.Hand : Cursors.SizeAll);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QpE(QpR, new XW(IslandHit.WidgetSettings));
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			Qpk(QpR);
		}

		internal void o(int P_0)
		{
			Qpv(QpR, P_0);
		}
	}

	[CompilerGenerated]
	private sealed class Wk
	{
		public Action<int> QpB;

		public Action<string> QpX;

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QpB(1);
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			QpB(-1);
		}

		internal void R(object P_0, RoutedEventArgs P_1)
		{
			ZG.o__dup102116(QpX);
		}
	}

	[CompilerGenerated]
	private sealed class WB
	{
		public Window QpZ;

		internal void o(object? _, EventArgs P_1)
		{
			QpZ.Close();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QpZ.Close();
			}
		}
	}

	[CompilerGenerated]
	private sealed class WX
	{
		public global::W.WI QpN;

		public Func<string> Qpl;

		public Action<string> QpC;

		internal void o()
		{
			ZG.o__dup102162(QpN);
			Window vnR = ZG.vnR;
			if (vnR != null && vnR.IsVisible)
			{
				E__dup102271(ZG.vnR);
				return;
			}
			ZG.vnR = ZG.o__dup102122(Qpl, QpC);
			E__dup102271(ZG.vnR);
		}
	}

	[CompilerGenerated]
	private sealed class WZ
	{
		public TextBox QpM;

		public string QpD;

		public Action<string> QpF;

		public DispatcherTimer Qpx;

		public Window Qpp;

		internal void o()
		{
			if (!(QpM.Text == QpD))
			{
				QpD = QpM.Text;
				QpF(QpM.Text);
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			Qpx.Stop();
			o();
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			Qpx.Stop();
			Qpx.Start();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				Qpp.Close();
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			Qpx.Stop();
			o();
			vnR = null;
		}

		internal void v()
		{
			QpM.Clear();
			QpM.Focus();
		}

		internal void R()
		{
			Qpp.Close();
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				Qpp.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void R(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(Qpp);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			QpM.Focus();
			QpM.CaretIndex = QpM.Text.Length;
		}
	}

	[CompilerGenerated]
	private sealed class WN
	{
		public TextBlock Qpg;

		public ContentControl Qpa;

		internal void o(BB P_0)
		{
			bool flag = P_0.v() && P_0.R();
			if (Qpg != null)
			{
				Qpg.Text = Zm.v__dup100570(P_0.Z());
			}
			Qpa.Content = ZG.o__dup102145(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIq() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyY(), flag);
		}

		internal void o()
		{
			Qpa.Content = ZG.o__dup102145(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyY(), false);
		}
	}

	[CompilerGenerated]
	private sealed class Wl
	{
		public CancellationTokenSource Qpe;

		public DispatcherTimer Qpt;

		public Popup Qpw;

		public bool Qpf;

		public TextBox QpA;

		public string Qpd;

		public Action<Bi?> QpO;

		public TextBlock QpH;

		public Button QpU;

		public List<Bi> Qpc;

		public string Qph;

		public ListBox QpI;

		public Button Qpu;

		internal void o(Bi? P_0)
		{
			Qpe?.Cancel();
			Qpt.Stop();
			Qpw.IsOpen = false;
			Qpf = true;
			QpA.Text = P_0?.k() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			Qpf = false;
			Qpd = QpA.Text;
			QpO(P_0);
			QpH.Text = (((object)P_0 == null) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyL()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			ZG.o__dup102159(QpU, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
		}

		internal async void o(object? _, EventArgs P_1)
		{
			Qpt.Stop();
			Qpe?.Cancel();
			string text = QpA.Text.Trim();
			if (text.Length < 2)
			{
				Qpw.IsOpen = false;
				return;
			}
			CancellationTokenSource cancellationTokenSource = (Qpe = new CancellationTokenSource());
			QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTf());
			IReadOnlyList<Bi> source;
			try
			{
				source = await Bj.o__dup100445(text, cancellationTokenSource.Token);
			}
			catch (OperationCanceledException)
			{
				return;
			}
			if (cancellationTokenSource.IsCancellationRequested)
			{
				return;
			}
			Qpc = source.ToList();
			Qph = text;
			QpI.Items.Clear();
			foreach (Bi item in Qpc)
			{
				QpI.Items.Add(new ListBoxItem
				{
					Content = item.k(),
					Foreground = vnO,
					Padding = new Thickness(8.0, 6.0, 8.0, 6.0),
					Cursor = Cursors.Hand
				});
			}
			Qpw.IsOpen = Qpc.Count > 0 && QpA.IsKeyboardFocusWithin;
			QpH.Text = ((Qpc.Count > 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTd()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTA()));
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			if (!Qpf)
			{
				ZG.o__dup102158(QpU, QpA.Text.Trim() != Qpd);
				Qpt.Stop();
				Qpt.Start();
			}
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Down && Qpw.IsOpen && QpI.Items.Count > 0)
			{
				QpI.SelectedIndex = 0;
				((ListBoxItem)QpI.Items[0]).Focus();
				P_1.Handled = true;
			}
			else if (P_1.Key == Key.Return)
			{
				o();
				P_1.Handled = true;
			}
			else if (P_1.Key == Key.Escape)
			{
				Qpw.IsOpen = false;
			}
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			if (QpI.SelectedIndex >= 0)
			{
				o(Qpc[QpI.SelectedIndex]);
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return && QpI.SelectedIndex >= 0)
			{
				o(Qpc[QpI.SelectedIndex]);
				P_1.Handled = true;
			}
		}

		internal async void o()
		{
			string text = QpA.Text.Trim();
			if (text == Qpd)
			{
				return;
			}
			if (text.Length == 0)
			{
				o(null);
				return;
			}
			if (Qph != text)
			{
				Qpt.Stop();
				Qpe?.Cancel();
				QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTf());
				Qpc = (await Bj.o__dup100445(text)).ToList();
				Qph = text;
				if (QpA.Text.Trim() != text)
				{
					return;
				}
			}
			if (Qpc.Count > 0)
			{
				o(Qpc[0]);
			}
			else
			{
				QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTA());
			}
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o();
		}

		internal async void v(object P_0, RoutedEventArgs P_1)
		{
			Qpu.IsEnabled = false;
			QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTO());
			var (bi, text) = await Bj.W();
			Qpu.IsEnabled = true;
			if ((object)bi != null)
			{
				o(bi);
			}
			else
			{
				QpH.Text = Zm.v__dup100570(text) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTH());
			}
		}
	}

	[CompilerGenerated]
	private sealed class WC
	{
		public global::W.WI QpS;

		public Action<global::o.P> QpK;

		public string QpV;

		public Action Qps;

		public EventHandler QpY;

		internal void o()
		{
			ZG.o__dup102162(QpS);
			Window vnE = ZG.vnE;
			if (vnE != null && vnE.IsVisible)
			{
				E__dup102271(ZG.vnE);
				return;
			}
			ZG.vnE = ZG.o__dup102125(QpK, QpV);
			if (Qps != null)
			{
				ZG.vnE.Closed += delegate
				{
					Qps();
				};
			}
			E__dup102271(ZG.vnE);
		}

		internal void o(object? _, EventArgs P_1)
		{
			Qps();
		}
	}

	[CompilerGenerated]
	private sealed class WM
	{
		public DateTimeOffset QpL;

		public ComboBox Qpy;

		public ComboBox Qpr;

		public ComboBox QpT;

		public ComboBox Qpq;

		public TextBlock Qpi;

		public TextBox Qpb;

		public Grid Qpj;

		public DateTimeOffset Qpn;

		public TextBlock QpJ;

		public TextBlock Qpm;

		public Button Qpz;

		public ReminderRepeat QpG;

		public List<Border> QpP;

		public List<Border> Qgo;

		public Action<global::o.P> Qgv;

		public Window QgR;

		public SelectionChangedEventHandler QgQ;

		internal DateTime o(int P_0)
		{
			return QpL.Date.AddDays(P_0);
		}

		internal (string, string) o(DateTime P_0)
		{
			return (P_0.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc()), ZG.o__dup102129(P_0, QpL.Date));
		}

		internal DateTimeOffset o()
		{
			DateTime dateTime = (DateTime.TryParse(ZG.o__dup102151(Qpy), out var result) ? result.Date : DateTimeOffset.Now.Date);
			int num = (int.TryParse(ZG.o__dup102151(Qpr), out var result2) ? (result2 % 12) : 9);
			int num2 = (int.TryParse(ZG.o__dup102151(QpT), out var result3) ? result3 : 0);
			if (ZG.o__dup102151(Qpq) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxH())
			{
				num += 12;
			}
			return new DateTimeOffset(dateTime.AddHours(num).AddMinutes(num2), DateTimeOffset.Now.Offset);
		}

		internal void o(DateTimeOffset P_0)
		{
			DateTimeOffset dateTimeOffset = P_0.AddMinutes(4.0).AddSeconds(-P_0.Second);
			ZG.o__dup102152(Qpy, dateTimeOffset.Date.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc()));
			ZG.o__dup102152(Qpr, ((dateTimeOffset.Hour % 12 == 0) ? 12 : (dateTimeOffset.Hour % 12)).ToString());
			ZG.o__dup102152(QpT, (dateTimeOffset.Minute / 5 * 5).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd()));
			ZG.o__dup102152(Qpq, (dateTimeOffset.Hour < 12) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxO() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxH());
		}

		internal void v()
		{
			Qpi.Visibility = ((Qpb.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
			if (Qpj.Visibility == Visibility.Visible)
			{
				Qpn = o();
			}
			TimeSpan timeSpan = Qpn - DateTimeOffset.Now;
			if (timeSpan <= TimeSpan.Zero)
			{
				QpJ.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyy());
				Qpm.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyr());
				Qpz.IsEnabled = false;
				return;
			}
			string text;
			if (Qpn.Date == DateTimeOffset.Now.Date)
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mI());
			}
			else
			{
				text = ((Qpn.Date == DateTimeOffset.Now.Date.AddDays(1.0)) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nO()) : Qpn.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxi()));
			}
			QpJ.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyT(), text, global::o.K.o__dup110(Qpn));
			string text2 = QpG switch
			{
				ReminderRepeat.Daily => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyq()), 
				ReminderRepeat.Weekdays => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyi()), 
				ReminderRepeat.Weekly => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyb(), Qpn.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyj())), 
				_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 
			};
			Qpm.Text = ((text2.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyn(), ZG.o__dup102130(timeSpan), text2) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qC(), ZG.o__dup102130(timeSpan)));
			Qpz.IsEnabled = true;
		}

		internal void o(object P_0, SelectionChangedEventArgs P_1)
		{
			v();
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			v();
		}

		internal void R()
		{
			if (Qpj.Visibility == Visibility.Visible)
			{
				Qpn = o();
			}
			if (Qpn <= DateTimeOffset.Now)
			{
				v();
				return;
			}
			string text = Qpb.Text.Trim();
			Qgv(new global::o.P(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (text.Length > 0) ? text : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ry()), Qpn, QpG));
			QgR.Close();
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			R();
		}

		internal void Q()
		{
			QgR.Close();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				R();
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QgR.Close();
			}
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				QgR.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QgR);
		}

		internal void v(object P_0, RoutedEventArgs P_1)
		{
			Qpb.Focus();
			Qpb.CaretIndex = Qpb.Text.Length;
			v();
		}
	}

	[CompilerGenerated]
	private sealed class WD
	{
		public Func<DateTimeOffset> QgE;

		public Border QgW;

		public WM Qgk;

		internal void o()
		{
			foreach (Border item in Qgk.QpP)
			{
				ZG.o__dup102127(item, item == QgW);
			}
			if (QgE == null)
			{
				Qgk.o(Qgk.Qpn);
				Qgk.Qpj.Visibility = Visibility.Visible;
			}
			else
			{
				Qgk.Qpj.Visibility = Visibility.Collapsed;
				Qgk.Qpn = QgE();
			}
			Qgk.v();
			Qgk.Qpb.Focus();
		}
	}

	[CompilerGenerated]
	private sealed class WF
	{
		public ReminderRepeat QgB;

		public Border QgX;

		public WM QgZ;

		internal void o()
		{
			foreach (Border item in QgZ.Qgo)
			{
				ZG.o__dup102127(item, item == QgX);
			}
			QgZ.QpG = QgB;
			QgZ.v();
		}
	}

	[CompilerGenerated]
	private sealed class Wx
	{
		public Action QgN;

		public Border Qgl;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			QgN();
		}

		internal void o(object P_0, MouseEventArgs P_1)
		{
			object tag = Qgl.Tag;
			if (!(tag is bool) || !(bool)tag)
			{
				Qgl.Background = vnt;
			}
		}

		internal void v(object P_0, MouseEventArgs P_1)
		{
			object tag = Qgl.Tag;
			if (!(tag is bool) || !(bool)tag)
			{
				Qgl.Background = vne;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Wp
	{
		public global::W.WI QgC;

		public string QgM;

		public Action<string> QgD;

		internal void o()
		{
			ZG.o__dup102162(QgC);
			vjh?.Close();
			vjh = ZG.o__dup102094(QgM, QgD);
			E__dup102271(vjh);
		}
	}

	[CompilerGenerated]
	private sealed class Wg
	{
		public string QgF;

		internal bool o(o P_0)
		{
			return string.Equals(P_0.v(), QgF, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Wa
	{
		public Window Qgx;

		public Action<string> Qgp;

		public TextBox Qgg;

		public ListBox Qga;

		public IReadOnlyList<o> Qge;

		public TextBlock Qgt;

		public Action<IReadOnlyList<o>> Qgw;

		internal void o(string P_0)
		{
			Qgx.Close();
			if (P_0.Length > 0)
			{
				Qgp(P_0);
			}
		}

		internal void o()
		{
			string Qgf = Qgg.Text.Trim();
			Qga.Items.Clear();
			foreach (o item in Qge.Where((o P_0) => Qgf.Length == 0 || P_0.R().Contains(Qgf, StringComparison.CurrentCultureIgnoreCase) || P_0.v().Contains(Qgf, StringComparison.OrdinalIgnoreCase)))
			{
				Qga.Items.Add(o(item));
			}
			TextBlock textBlock = Qgt;
			string text;
			if (Qga.Items.Count > 0)
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyz());
			}
			else
			{
				text = ((Qgf.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vym(), global::R.RW.o(Qgf)) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyJ()));
			}
			textBlock.Text = text;
		}

		internal ListBoxItem o(o P_0)
		{
			System.Windows.Controls.Image element = new System.Windows.Controls.Image
			{
				Width = 24.0,
				Height = 24.0,
				Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
				Source = E__dup102270(P_0.QcH)
			};
			StackPanel stackPanel = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = P_0.R(),
				Foreground = vnO,
				TextTrimming = TextTrimming.CharacterEllipsis
			});
			stackPanel.Children.Add(new TextBlock
			{
				Text = P_0.v(),
				Foreground = vnH,
				FontSize = 11.0
			});
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			stackPanel2.Children.Add(element);
			stackPanel2.Children.Add(stackPanel);
			ListBoxItem listBoxItem = new ListBoxItem
			{
				Content = stackPanel2,
				Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
				Cursor = Cursors.Hand,
				Tag = P_0.v()
			};
			AutomationProperties.SetName(listBoxItem, P_0.R() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo() + P_0.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			listBoxItem.MouseLeftButtonUp += delegate
			{
				o(P_0.v());
			};
			listBoxItem.KeyDown += (object obj, KeyEventArgs e2) =>
			{
				if (e2.Key == Key.Return)
				{
					o(P_0.v());
				}
			};
			return listBoxItem;
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				o((Qga.Items.Count > 0) ? ((string)((ListBoxItem)Qga.Items[0]).Tag) : global::R.RW.o(Qgg.Text));
			}
			else if (P_1.Key == Key.Down && Qga.Items.Count > 0)
			{
				Qga.SelectedIndex = 0;
				((ListBoxItem)Qga.Items[0]).Focus();
			}
		}

		internal void v()
		{
			Qgx.Close();
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				Qgx.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				Qgx.Close();
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			if (vjh == Qgx)
			{
				vjh = null;
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(Qgx);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			Qgg.Focus();
			ZG.o__dup102163(Qgx.Dispatcher, (Func<IReadOnlyList<o>>)W__dup102272, (Action<IReadOnlyList<o>>)((IReadOnlyList<o> readOnlyList) =>
			{
				Qge = readOnlyList;
				vnB = readOnlyList;
				o();
			}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyC(), (Action?)(() =>
			{
				string Qgf = Qgg.Text.Trim();
				Qga.Items.Clear();
				foreach (o item in Qge.Where((o o2) => Qgf.Length == 0 || o2.R().Contains(Qgf, StringComparison.CurrentCultureIgnoreCase) || o2.v().Contains(Qgf, StringComparison.OrdinalIgnoreCase)))
				{
					Qga.Items.Add(o(item));
				}
				TextBlock textBlock = Qgt;
				string text = ((Qga.Items.Count > 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyz()) : ((Qgf.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vym(), global::R.RW.o(Qgf)) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyJ())));
				textBlock.Text = text;
			}));
		}

		internal void o(IReadOnlyList<o> P_0)
		{
			Qge = P_0;
			vnB = P_0;
			o();
		}
	}

	[CompilerGenerated]
	private sealed class We
	{
		public string Qgf;

		public Func<o, bool> QgA;

		internal bool o(o P_0)
		{
			if (Qgf.Length != 0 && !P_0.R().Contains(Qgf, StringComparison.CurrentCultureIgnoreCase))
			{
				return P_0.v().Contains(Qgf, StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Wt
	{
		public o Qgd;

		public Wa QgO;

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			QgO.o(Qgd.v());
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				QgO.o(Qgd.v());
			}
		}
	}

	[CompilerGenerated]
	private sealed class Ww
	{
		public Window QgH;

		public Action<string> QgU;

		public TextBox Qgc;

		public ListBox Qgh;

		public List<ZX> QgI;

		public TextBlock Qgu;

		public Action<IReadOnlyList<ZX>> QgS;

		internal void o(string P_0)
		{
			QgH.Close();
			QgU(P_0);
		}

		internal void o()
		{
			string QgK = Qgc.Text.Trim();
			Qgh.Items.Clear();
			foreach (ZX item in QgI.Where((ZX P_0) => QgK.Length == 0 || P_0.v().Contains(QgK, StringComparison.CurrentCultureIgnoreCase)))
			{
				Qgh.Items.Add(o(item));
			}
			Qgu.Text = ((Qgh.Items.Count == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyP()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyG()));
		}

		internal ListBoxItem o(ZX P_0)
		{
			System.Windows.Controls.Image Qgs = new System.Windows.Controls.Image
			{
				Width = 24.0,
				Height = 24.0,
				Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
			};
			if (vju.TryGetValue(P_0.R(), out ImageSource value))
			{
				Qgs.Source = value;
			}
			else
			{
				QgH.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Func<ImageSource>)(() => Qgs.Source = ZG.o__dup102096(P_0.R())));
			}
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal
			};
			stackPanel.Children.Add(Qgs);
			stackPanel.Children.Add(new TextBlock
			{
				Text = P_0.v(),
				VerticalAlignment = VerticalAlignment.Center,
				Foreground = vnO
			});
			ListBoxItem listBoxItem = new ListBoxItem();
			listBoxItem.Content = stackPanel;
			listBoxItem.Padding = new Thickness(8.0, 6.0, 8.0, 6.0);
			listBoxItem.Cursor = Cursors.Hand;
			listBoxItem.Tag = P_0.R();
			listBoxItem.MouseLeftButtonUp += delegate
			{
				o(P_0.R());
			};
			listBoxItem.KeyDown += (object obj, KeyEventArgs e2) =>
			{
				if (e2.Key == Key.Return)
				{
					o(P_0.R());
				}
			};
			return listBoxItem;
		}

		internal void o(object P_0, TextChangedEventArgs P_1)
		{
			o();
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return && Qgh.Items.Count > 0)
			{
				o((string)((ListBoxItem)Qgh.Items[0]).Tag);
			}
			else if (P_1.Key == Key.Down && Qgh.Items.Count > 0)
			{
				Qgh.SelectedIndex = 0;
				((ListBoxItem)Qgh.Items[0]).Focus();
			}
		}

		internal void v()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vro()),
				Filter = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrv()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrR() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrQ()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrE(),
				CheckFileExists = true
			};
			if (openFileDialog.ShowDialog(QgH) == true)
			{
				o(openFileDialog.FileName);
			}
		}

		internal void R()
		{
			QgH.Close();
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			try
			{
				QgH.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		}

		internal void v(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Escape)
			{
				QgH.Close();
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			if (vjh == QgH)
			{
				vjh = null;
			}
		}

		internal void v(object? _, EventArgs P_1)
		{
			ZG.v__dup102234(QgH);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			Qgc.Focus();
			IReadOnlyList<ZX> vjI = ZG.vjI;
			if (vjI != null && vjI.Count > 0)
			{
				QgI = vjI.ToList();
				o();
			}
			ZG.v__dup102235(QgH.Dispatcher, (Func<IReadOnlyList<ZX>>)ZZ.o__dup101045, (Action<IReadOnlyList<ZX>>)((IReadOnlyList<ZX> readOnlyList) =>
			{
				if (readOnlyList.Count > 0)
				{
					ZG.vjI = readOnlyList;
				}
				QgI = (ZG.vjI ?? Array.Empty<ZX>()).ToList();
				o();
			}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrW(), (Action?)(() =>
			{
				string QgK = Qgc.Text.Trim();
				Qgh.Items.Clear();
				foreach (ZX item in QgI.Where((ZX zX) => QgK.Length == 0 || zX.v().Contains(QgK, StringComparison.CurrentCultureIgnoreCase)))
				{
					Qgh.Items.Add(o(item));
				}
				Qgu.Text = ((Qgh.Items.Count == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyP()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyG()));
			}));
		}

		internal void o(IReadOnlyList<ZX> P_0)
		{
			if (P_0.Count > 0)
			{
				vjI = P_0;
			}
			QgI = (vjI ?? Array.Empty<ZX>()).ToList();
			o();
		}
	}

	[CompilerGenerated]
	private sealed class Wf
	{
		public string QgK;

		public Func<ZX, bool> QgV;

		internal bool o(ZX P_0)
		{
			if (QgK.Length != 0)
			{
				return P_0.v().Contains(QgK, StringComparison.CurrentCultureIgnoreCase);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class WA
	{
		public System.Windows.Controls.Image Qgs;

		public ZX QgY;

		public Ww QgL;

		internal ImageSource o()
		{
			return Qgs.Source = ZG.o__dup102096(QgY.R());
		}

		internal void o(object P_0, MouseButtonEventArgs P_1)
		{
			QgL.o(QgY.R());
		}

		internal void o(object P_0, KeyEventArgs P_1)
		{
			if (P_1.Key == Key.Return)
			{
				QgL.o(QgY.R());
			}
		}
	}

	[CompilerGenerated]
	private sealed class Wd
	{
		public Button Qgy;

		internal void o()
		{
			string text = kO.Q();
			if (text == null)
			{
				ZG.o__dup102135(Qgy, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpv(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrk()));
				return;
			}
			ZG.o__dup102135(Qgy, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrB()));
			try
			{
				Process.Start(new ProcessStartInfo(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.n(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.J() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m())
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrX() + ex.Message);
			}
			e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrZ() + Uri.EscapeDataString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrN() + B__dup102277()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IE() + Uri.EscapeDataString(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrl()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrC() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrM()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + System.IO.Path.GetFileName(text)));
		}
	}

	[CompilerGenerated]
	private sealed class WO
	{
		public Nk Qgr;

		public global::R.Ro? QgT;

		public string Qgq;

		public Border Qgi;

		public kS? Qgb;

		public string Qgj;

		public Button Qgn;

		public StackPanel QgJ;

		public kK Qgm;

		public TextBlock Qgz;

		public DispatcherTimer QgG;

		internal void o()
		{
			global::R.Ro ro = Qgr.Z()();
			string text = Qgr.N()();
			global::R.Ro? ro2 = QgT;
			global::R.Ro ro3 = ro;
			if (!ro2.HasValue || !(ro2.GetValueOrDefault() == ro3) || !(Qgq == text))
			{
				QgT = ro;
				Qgq = text;
				Border border = Qgi;
				UIElement child;
				if (ro.Q())
				{
					child = ZG.o__dup102137(ZG.o__dup102138(new UIElement[1] { ZG.o__dup102139(ZG.o__dup102133(ro.v(), text), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (UIElement)ZG.o__dup102134(Qgr), true) }));
				}
				else if (ro.E())
				{
					child = ZG.o__dup102137(ZG.o__dup102138(new UIElement[1] { ZG.o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jq(), (UIElement)ZG.o__dup102134(Qgr), true) }));
				}
				else
				{
					child = (ro.W() ? ZG.o__dup102137(ZG.o__dup102138(new UIElement[1] { ZG.o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.JT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrD(), (UIElement)ZG.o__dup102134(Qgr), true) })) : null);
				}
				border.Child = child;
			}
		}

		internal void v()
		{
			e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrF());
			Qgr.C()();
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			if (Qgb.HasValue)
			{
				kS valueOrDefault = Qgb.GetValueOrDefault();
				bool flag = kV.o(kV.o(Qgj, valueOrDefault));
				ZG.o__dup102135(Qgn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpt(), flag ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il())) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyh()));
			}
		}

		internal void o(object? _, EventArgs P_1)
		{
			o();
			Window window = Window.GetWindow(QgJ);
			if (window == null || window.WindowState != WindowState.Minimized)
			{
				kS value = Qgm.v();
				Qgb = value;
				Qgz.Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrx(), kV.o(value.o()), kV.o(value.v()));
				Qgn.IsEnabled = true;
			}
		}

		internal void o(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			object newValue = P_1.NewValue;
			if (newValue is bool && (bool)newValue)
			{
				Qgm.o();
				o();
				QgG.Start();
			}
			else
			{
				QgG.Stop();
			}
		}
	}

	[CompilerGenerated]
	private sealed class WH
	{
		public Nk QgP;

		internal void o()
		{
			e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BG());
			QgP.l()();
		}
	}

	[CompilerGenerated]
	private sealed class WU
	{
		public DispatcherTimer Qao;

		public Button Qav;

		public string QaR;

		internal void o(object? _, EventArgs P_1)
		{
			Qao.Stop();
			Qav.Content = Zm.v__dup100570(QaR);
		}
	}

	[CompilerGenerated]
	private sealed class Wc
	{
		public List<FrameworkElement> QaQ;

		public Action<Func<global::W.WI, global::W.WI>> QaE;

		public NZ QaW;

		internal void o(bool P_0)
		{
			foreach (FrameworkElement item in QaQ)
			{
				item.IsEnabled = P_0;
				item.Opacity = (P_0 ? 1.0 : 0.45);
			}
		}

		internal bool v(bool P_0)
		{
			QaE((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.D(P_0);
				return wI;
			});
			o(P_0);
			return P_0;
		}

		internal bool R(bool P_0)
		{
			QaE((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.F(P_0);
				return wI;
			});
			return P_0;
		}

		internal void o()
		{
			if (!QaW.o())
			{
				QaW.o(true, true);
				QaE((global::W.WI P_0) =>
				{
					global::W.WI wI = P_0.Qa();
					wI.D(true);
					return wI;
				});
				o(true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Wh
	{
		public bool Qak;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.D(Qak);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class WI
	{
		public bool QaB;

		internal global::W.WI o(global::W.WI P_0)
		{
			global::W.WI wI = P_0.Qa();
			wI.F(QaB);
			return wI;
		}
	}

	[CompilerGenerated]
	private sealed class Wu
	{
		public Button QaX;

		public TextBlock QaZ;

		public AgentKind QaN;

		public int Qal;

		public Action QaC;

		public Func<(bool Connected, bool Ok, string Message, bool Now, bool Present)> QaM;

		public Action<(bool Connected, bool Ok, string Message, bool Now, bool Present)> QaD;

		public Action QaF;

		internal void o(bool P_0, bool P_1)
		{
			QaX.Content = (P_0 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrp()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpT()));
			QaX.IsEnabled = true;
			TextBlock textBlock = QaZ;
			string text;
			if (P_0)
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XY());
			}
			else
			{
				text = (P_1 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vra()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrg()));
			}
			textBlock.Text = text;
		}

		internal void o()
		{
			ZG.o__dup102163(QaZ.Dispatcher, (Func<(bool, bool)>)(() => (WG.R__dup100048(QaN), WG.v__dup100046(QaN))), (Action<(bool, bool)>)(((bool, bool) P_0) =>
			{
				o(P_0.Item1, P_0.Item2);
			}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vre(), (Action?)(() =>
			{
				QaX.IsEnabled = true;
			}));
		}

		internal (bool, bool) v()
		{
			return (WG.R__dup100048(QaN), WG.v__dup100046(QaN));
		}

		internal void o((bool, bool) P_0)
		{
			o(P_0.Item1, P_0.Item2);
		}

		internal void R()
		{
			QaX.IsEnabled = true;
		}

		internal void Q()
		{
			QaX.IsEnabled = false;
			ZG.o__dup102163(QaZ.Dispatcher, (Func<(bool, bool, string, bool, bool)>)(() =>
			{
				bool flag = WG.R__dup100048(QaN);
				bool item;
				string item2;
				if (flag)
				{
					(item, item2) = WG.Q__dup100050(QaN);
				}
				else
				{
					(item, item2) = WG.o__dup100043(QaN, Qal);
				}
				return (Connected: flag, Ok: item, Message: item2, Now: WG.R__dup100048(QaN), Present: WG.v__dup100046(QaN));
			}), (Action<(bool, bool, string, bool, bool)>)(((bool Connected, bool Ok, string Message, bool Now, bool Present) done) =>
			{
				o(done.Now, done.Present);
				if (!done.Ok)
				{
					QaZ.Text = Zm.v__dup100570(done.Message);
				}
				else if (!done.Connected)
				{
					QaC();
					if (QaN == AgentKind.Codex)
					{
						ZG.o__dup102098(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					}
				}
			}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vre(), (Action?)(() =>
			{
				QaX.IsEnabled = true;
			}));
		}

		internal (bool Connected, bool Ok, string Message, bool Now, bool Present) E()
		{
			bool flag = WG.R__dup100048(QaN);
			bool item;
			string item2;
			if (flag)
			{
				(item, item2) = WG.Q__dup100050(QaN);
			}
			else
			{
				(item, item2) = WG.o__dup100043(QaN, Qal);
			}
			return (Connected: flag, Ok: item, Message: item2, Now: WG.R__dup100048(QaN), Present: WG.v__dup100046(QaN));
		}

		internal void o((bool Connected, bool Ok, string Message, bool Now, bool Present) done)
		{
			o(done.Now, done.Present);
			if (!done.Ok)
			{
				QaZ.Text = Zm.v__dup100570(done.Message);
			}
			else if (!done.Connected)
			{
				QaC();
				if (QaN == AgentKind.Codex)
				{
					ZG.o__dup102098(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				}
			}
		}

		internal void W()
		{
			QaX.IsEnabled = true;
		}
	}

	[CompilerGenerated]
	private sealed class WS
	{
		public Action<string> Qax;

		public TextBlock Qap;

		public Button Qag;

		public global::W.WI Qaa;

		public int Qae;

		internal void o(string P_0)
		{
			Qax(P_0);
			Qap.Text = w__dup102306(P_0);
			Qap.Foreground = ((P_0.Length == 0) ? vnH : vnO);
			Qap.ToolTip = P_0;
			Qag.Visibility = ((P_0.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
		}

		internal void o(object P_0, RoutedEventArgs P_1)
		{
			o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}

		internal void o()
		{
			global::W.WI wI = Qaa;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrA());
			defaultInterpolatedStringHandler.AppendFormatted(Qae + 1);
			ZG.o__dup102093(wI, defaultInterpolatedStringHandler.ToStringAndClear(), (Action<string>)((string P_0) =>
			{
				Qax(P_0);
				Qap.Text = w__dup102306(P_0);
				Qap.Foreground = ((P_0.Length == 0) ? vnH : vnO);
				Qap.ToolTip = P_0;
				Qag.Visibility = ((P_0.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
			}));
		}
	}

	private static Window? vjc;

	private static Window? vjh;

	private static IReadOnlyList<ZX>? vjI;

	private static readonly Dictionary<string, ImageSource?> vju = new Dictionary<string, ImageSource>(StringComparer.OrdinalIgnoreCase);

	private static Window? vjS;

	private static Window? vjK;

	private const int vjV = 5;

	private static bool vjs;

	private static readonly IReadOnlyList<string> vjY = new _003C_003Ez__ReadOnlyArray<string>(new string[6]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FC(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOd(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOO(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOH(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOU(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxp()
	});

	private static readonly IReadOnlyList<string> vjL = new _003C_003Ez__ReadOnlyArray<string>(new string[5]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FM(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOc(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOh(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOI(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOu()
	});

	private static readonly System.Windows.Media.Brush vjy = o__dup102172(239, 237, 232, 102);

	private static readonly Dictionary<string, Window> vjr = new Dictionary<string, Window>(StringComparer.Ordinal);

	private static readonly Dictionary<string, XZ> vjT = new Dictionary<string, XZ>(StringComparer.Ordinal);

	private static readonly ConcurrentDictionary<string, XZ> vjq = new ConcurrentDictionary<string, XZ>(StringComparer.Ordinal);

	private static int vji;

	private const int vjb = 23;

	private const int vjj = 2;

	private static readonly nint vjn = 1;

	private static readonly ConcurrentDictionary<string, (int X, int Y)> vjJ = new ConcurrentDictionary<string, (int, int)>(StringComparer.Ordinal);

	private static readonly ConcurrentDictionary<string, nint> vjm = new ConcurrentDictionary<string, nint>(StringComparer.Ordinal);

	private static readonly (double X, double Y)[] vjz = new (double, double)[9]
	{
		(0.5, 0.5),
		(0.14, 0.2),
		(0.86, 0.2),
		(0.14, 0.8),
		(0.86, 0.8),
		(0.5, 0.2),
		(0.5, 0.8),
		(0.14, 0.5),
		(0.86, 0.5)
	};

	private const int vjG = 64;

	[CompilerGenerated]
	private static bool vjP;

	private static bool vjQ;

	private static Window? vno;

	[CompilerGenerated]
	private static string vnv = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY();

	private static Window? vnR;

	private static readonly TimeSpan vnQ = TimeSpan.FromMilliseconds(600L);

	private static Window? vnE;

	private const double vnW = 440.0;

	private static readonly Dictionary<string, ImageSource?> vnk = new Dictionary<string, ImageSource>(StringComparer.OrdinalIgnoreCase);

	private static IReadOnlyList<o>? vnB;

	private static readonly HashSet<string> vnX = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOS(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNP(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNn(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOK(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOV()
	};

	private static readonly TimeSpan vnZ = TimeSpan.FromSeconds(2L);

	private static readonly TimeSpan vnN = TimeSpan.FromSeconds(2L);

	private const double vnl = 220.0;

	private const string vnC = "shrink-when-stacked";

	private static System.Windows.Media.Brush vnM = o__dup102175(28, 28, 30);

	private static System.Windows.Media.Brush vnD = o__dup102172(20, 20, 24, 153);

	private const string vnF = "NetworkBytes";

	private const string vnx = "NetworkBits";

	private const string vnp = "TempCelsius";

	private const string vng = "TempFahrenheit";

	private static bool vna;

	private static readonly System.Windows.Media.Brush vne = o__dup102172(239, 237, 232, 18);

	private static readonly System.Windows.Media.Brush vnt = o__dup102172(239, 237, 232, 38);

	private static Grid? vnw;

	private static readonly System.Windows.Media.Brush vnf = o__dup102172(239, 237, 232, 26);

	private static readonly System.Windows.Media.Brush vnA = o__dup102172(239, 237, 232, 8);

	private static readonly System.Windows.Media.Brush vnd = o__dup102172(239, 237, 232, 38);

	private static readonly System.Windows.Media.Brush vnO = o__dup102175(239, 237, 232);

	private static System.Windows.Media.Brush vnH = o__dup102175(185, 182, 174);

	private static System.Windows.Media.Brush vnU = o__dup102175(10, 132, byte.MaxValue);

	private static System.Windows.Media.Brush vnc = System.Windows.Media.Brushes.White;

	private static System.Windows.Media.Brush vnh = o__dup102175(59, 157, byte.MaxValue);

	private static System.Windows.Media.Brush vnI = System.Windows.Media.Brushes.Black;

	private static System.Windows.Media.Brush vnu = o__dup102175(10, 132, byte.MaxValue);

	private static ImageSource? vnS;

	private const uint vnK = 2820151320u;

	private static global::W.WI? vnV;

	private static readonly object vns = new object();

	private static (global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? vnY;

	private static Dispatcher? vnL;

	private static Window? vny;

	private static ContentControl? vnr;

	private static (double Scale, bool RightToLeft, System.Windows.Media.Color Surface, bool Glass) vnT;

	private static bool vnq;

	private static (string Page, double Offset)? vni;

	private static bool vnb;

	private static Window? vnj;

	private static string? vnn;

	private static ScrollViewer? vnJ;

	private static int vnm;

	private static int vnz;

	[CompilerGenerated]
	private static (string Page, string Section)? vnG;

	private static bool vnP;

	private static int vJo;

	private static readonly TimeSpan vJv = TimeSpan.FromSeconds(2L);

	[CompilerGenerated]
	private static Action? vJR;

	private static readonly TimeSpan vJQ = TimeSpan.FromSeconds(60L);

	private static DispatcherTimer? vJE;

	private static Task vJW = Task.CompletedTask;

	private static readonly HttpClient vJk = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(3L)
	};

	private static readonly System.Windows.Media.Color vJB = System.Windows.Media.Color.FromRgb(239, 237, 232);

	private static readonly System.Windows.Media.Color vJX = System.Windows.Media.Color.FromRgb(12, 12, 14);

	private static readonly System.Windows.Media.Brush vJZ = o__dup102175(239, 237, 232);

	private static readonly System.Windows.Media.Brush vJN = o__dup102175(12, 12, 14);

	private static readonly System.Windows.Media.Brush vJl = o__dup102175(125, 123, 118);

	private static System.Windows.Media.Brush vJC = o__dup102175(10, 132, byte.MaxValue);

	private static readonly System.Windows.Media.FontFamily vJM = o__dup102180(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOs());

	private static readonly System.Windows.Media.FontFamily vJD = o__dup102180(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOL());

	private static readonly Dictionary<(LucideIcon, int), ImageSource> vJF = new Dictionary<(LucideIcon, int), ImageSource>();

	private static readonly (string Key, string Label)[] vJx = new (string, string)[3]
	{
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Db(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOy()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOT()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOi())
	};

	private static readonly List<WeakReference<NZ>> vJp = new List<WeakReference<NZ>>();

	private static readonly (string Key, string Label)[] vJg = new (string, string)[4]
	{
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vel(), o__dup102193(AppBehaviour.Normal)),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOb(), o__dup102193(AppBehaviour.Slim)),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOj(), o__dup102193(AppBehaviour.Game)),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mR(), o__dup102193(AppBehaviour.Hide))
	};

	private static int vJa;

	private static readonly List<(int Number, Action Done)> vJe = new List<(int, Action)>();

	private static readonly List<Action> vJt = new List<Action>();

	private static readonly TimeSpan vJw = TimeSpan.FromSeconds(4L);

	private const int vJf = 40;

	private static readonly List<(string Page, string Title, string Description, FrameworkElement Row)> vJA = new List<(string, string, string, FrameworkElement)>();

	private static string? vJd;

	private static Action? vJO;

	private static readonly string[] vJH = new string[12]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOn(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOm(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOz(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOG(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOP(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHo(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHv(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHE(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHW()
	};

	private static Action? vJU;

	private const double vJc = 206.0;

	private const double vJh = 10.0;

	private const int vJI = 4;

	private const double vJu = 196.0;

	private static Window? vJS;

	private static Window? vJK;

	private const double vJV = 320.0;

	private const string vJs = "Segoe Fluent Icons, Segoe MDL2 Assets";

	private static Window? vJY;

	private const int vJL = 3;

	private const int vJy = 20;

	private static Window? vJr;

	private static bool vJT;

	private static BitmapImage? vJq;

	private const double vJi = 10.0;

	private const int vJb = 20;

	private const int vJj = 33;

	private const int vJn = 34;

	private const int vJJ = 2;

	private static double vJm = 1.0;

	private static bool vJz;

	public static (string Page, string Section)? QUK
	{
		[CompilerGenerated]
		get
		{
			return vnG;
		}
		[CompilerGenerated]
		set
		{
			vnG = value;
		}
	}

	private static void o__dup102090(StackPanel P_0, global::W.WI P_1, Action<Func<global::W.WI, global::W.WI>> P_2, Action P_3)
	{
		List<(string, string)> options = new List<(string, string)>
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FN(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFZ())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFN(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.iO())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tY(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GZ()))
		};
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TF()));
		List<(string, string)> list = new List<(string, string)>
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFZ())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFl())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFC(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFM())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFD(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFF())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFx(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFp())),
			(1.75.ToString(CultureInfo.InvariantCulture), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFg()))
		};
		string text = ((P_1.s() <= 0.0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx() : (from text2 in list.Skip(1).Select(((string Key, string Label) tuple) => tuple.Key)
			orderby Math.Abs(double.Parse(text2, CultureInfo.InvariantCulture) - P_1.s())
			select text2).First());
		P_0.Children.Add(o__dup102138(o__dup102153(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFe(), list, text, (string text2) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100311(double.Parse(text2, CultureInfo.InvariantCulture));
				return wI;
			});
			P_3();
		}), o__dup102153(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFw(), options, o__dup102226(P_1.Y()), (string text2) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100296(t__dup102304(text2));
				return wI;
			});
			P_3();
		})));
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFf()));
		P_0.Children.Add(o__dup102138(o__dup102153(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFA(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFd(), options, o__dup102226(P_1.L()), (string text2) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100302(t__dup102304(text2));
				return wI;
			});
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFO(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFH(), P_1.y(), (bool flag) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.x(flag);
				return wI;
			});
			return flag;
		})));
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFU(), vnH, 11.5);
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		P_0.Children.Add(textBlock);
		TextBlock textBlock2 = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFc(), vnH, 11.5);
		textBlock2.TextWrapping = TextWrapping.Wrap;
		textBlock2.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		P_0.Children.Add(textBlock2);
	}

	public static void o__dup102091(global::W.WI P_0, string P_1, string P_2, Action<string> P_3)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			vjc?.Close();
			vjc = o__dup102092(P_1, P_2, P_3);
			E__dup102271(vjc);
		}));
	}

	private static Window o__dup102092(string P_0, string P_1, Action<string> P_2)
	{
		EG CS_0024_003C_003E8__locals30 = new EG();
		CS_0024_003C_003E8__locals30.QxI = P_2;
		CS_0024_003C_003E8__locals30.Qxh = o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 396.0);
		CS_0024_003C_003E8__locals30.Qxh.FontSize = 14.0;
		CS_0024_003C_003E8__locals30.Qxh.Padding = new Thickness(10.0, 8.0, 10.0, 8.0);
		CS_0024_003C_003E8__locals30.Qxh.TextWrapping = TextWrapping.Wrap;
		CS_0024_003C_003E8__locals30.Qxh.MinHeight = 64.0;
		CS_0024_003C_003E8__locals30.Qxh.MaxHeight = 160.0;
		CS_0024_003C_003E8__locals30.Qxh.VerticalContentAlignment = VerticalAlignment.Top;
		CS_0024_003C_003E8__locals30.Qxh.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		CS_0024_003C_003E8__locals30.Qxu = new Window
		{
			Title = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFh(), P_0),
			Width = 436.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		WrapPanel wrapPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		string[] array = new string[3]
		{
			Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFI()),
			Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFu()),
			Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFS())
		};
		for (int num = 0; num < array.Length; num++)
		{
			EG QxK = CS_0024_003C_003E8__locals30;
			string QxS = array[num];
			Button button = v__dup102233(QxS, () =>
			{
				QxK.o(QxS);
			});
			button.Margin = new Thickness(0.0, 0.0, 6.0, 6.0);
			wrapPanel.Children.Add(button);
		}
		Button button2 = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFK(), () =>
		{
			CS_0024_003C_003E8__locals30.o(CS_0024_003C_003E8__locals30.Qxh.Text);
		});
		button2.Background = vnU;
		button2.Foreground = vnc;
		button2.FontWeight = FontWeights.SemiBold;
		button2.Template = U__dup102316();
		button2.Padding = new Thickness(16.0, 6.0, 16.0, 6.0);
		Button button3 = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFV(), () =>
		{
			CS_0024_003C_003E8__locals30.Qxu.Close();
		});
		button3.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals30.Qxh.PreviewKeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return && !Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))
			{
				e2.Handled = true;
				CS_0024_003C_003E8__locals30.o(CS_0024_003C_003E8__locals30.Qxh.Text);
			}
		};
		CS_0024_003C_003E8__locals30.Qxh.AcceptsReturn = true;
		CS_0024_003C_003E8__locals30.Qxu.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals30.Qxu.Close();
			}
		};
		CS_0024_003C_003E8__locals30.Qxu.Closed += delegate
		{
			if (vjc == CS_0024_003C_003E8__locals30.Qxu)
			{
				vjc = null;
			}
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Background = System.Windows.Media.Brushes.Transparent;
		stackPanel.Children.Add(new TextBlock
		{
			Text = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFh(), P_0),
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 16.0,
			FontWeight = FontWeights.SemiBold,
			Padding = new Thickness(2.0, 0.0, 0.0, 0.0)
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = ((P_1.Length > 0) ? P_1 : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFs())),
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.5,
			Margin = new Thickness(0.0, 2.0, 0.0, 12.0),
			TextWrapping = TextWrapping.Wrap,
			MaxHeight = 48.0,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		StackPanel stackPanel2 = stackPanel;
		stackPanel2.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals30.Qxu.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		StackPanel stackPanel3 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		stackPanel3.Children.Add(button2);
		stackPanel3.Children.Add(button3);
		o__dup102217(CS_0024_003C_003E8__locals30.Qxu, new StackPanel
		{
			Margin = new Thickness(20.0),
			Children = 
			{
				(UIElement)stackPanel2,
				(UIElement)CS_0024_003C_003E8__locals30.Qxh,
				(UIElement)wrapPanel,
				(UIElement)stackPanel3
			}
		}, 18.0, false, false);
		CS_0024_003C_003E8__locals30.Qxu.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals30.Qxu);
		};
		CS_0024_003C_003E8__locals30.Qxu.Loaded += delegate
		{
			CS_0024_003C_003E8__locals30.Qxh.Focus();
		};
		return CS_0024_003C_003E8__locals30.Qxu;
	}

	public static void o__dup102093(global::W.WI P_0, string P_1, Action<string> P_2)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			vjh?.Close();
			vjh = o__dup102094(P_1, P_2);
			E__dup102271(vjh);
		}));
	}

	private static Window o__dup102094(string P_0, Action<string> P_1)
	{
		Ww CS_0024_003C_003E8__locals49 = new Ww();
		CS_0024_003C_003E8__locals49.QgU = P_1;
		CS_0024_003C_003E8__locals49.QgH = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFY()),
			Width = 396.0,
			Height = 536.0,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		CS_0024_003C_003E8__locals49.Qgc = o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 356.0);
		CS_0024_003C_003E8__locals49.Qgc.FontSize = 14.0;
		CS_0024_003C_003E8__locals49.Qgc.Padding = new Thickness(10.0, 8.0, 10.0, 8.0);
		CS_0024_003C_003E8__locals49.Qgu = o__dup102174(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFL()), vnH, 11.5);
		CS_0024_003C_003E8__locals49.Qgu.Margin = new Thickness(2.0, 8.0, 0.0, 6.0);
		CS_0024_003C_003E8__locals49.Qgh = new ListBox
		{
			Background = System.Windows.Media.Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 13.0,
			Height = 340.0
		};
		ScrollViewer.SetHorizontalScrollBarVisibility(CS_0024_003C_003E8__locals49.Qgh, ScrollBarVisibility.Disabled);
		VirtualizingPanel.SetIsVirtualizing(CS_0024_003C_003E8__locals49.Qgh, value: true);
		CS_0024_003C_003E8__locals49.QgI = new List<ZX>();
		CS_0024_003C_003E8__locals49.Qgc.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals49.o();
		};
		CS_0024_003C_003E8__locals49.Qgc.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return && CS_0024_003C_003E8__locals49.Qgh.Items.Count > 0)
			{
				CS_0024_003C_003E8__locals49.o((string)((ListBoxItem)CS_0024_003C_003E8__locals49.Qgh.Items[0]).Tag);
			}
			else if (e2.Key == Key.Down && CS_0024_003C_003E8__locals49.Qgh.Items.Count > 0)
			{
				CS_0024_003C_003E8__locals49.Qgh.SelectedIndex = 0;
				((ListBoxItem)CS_0024_003C_003E8__locals49.Qgh.Items[0]).Focus();
			}
		};
		Button element = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFy(), () =>
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vro()),
				Filter = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrv()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrR() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrQ()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrE(),
				CheckFileExists = true
			};
			if (openFileDialog.ShowDialog(CS_0024_003C_003E8__locals49.QgH) == true)
			{
				CS_0024_003C_003E8__locals49.o(openFileDialog.FileName);
			}
		});
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFV(), () =>
		{
			CS_0024_003C_003E8__locals49.QgH.Close();
		});
		button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		stackPanel.Children.Add(element);
		stackPanel.Children.Add(button);
		StackPanel stackPanel2 = new StackPanel
		{
			Background = System.Windows.Media.Brushes.Transparent,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(P_0),
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 16.0,
					FontWeight = FontWeights.SemiBold,
					Padding = new Thickness(2.0, 0.0, 0.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFr()),
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 11.5,
					Margin = new Thickness(0.0, 2.0, 0.0, 12.0)
				}
			}
		};
		stackPanel2.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals49.QgH.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		o__dup102217(CS_0024_003C_003E8__locals49.QgH, new StackPanel
		{
			Margin = new Thickness(20.0),
			Children = 
			{
				(UIElement)stackPanel2,
				(UIElement)CS_0024_003C_003E8__locals49.Qgc,
				(UIElement)CS_0024_003C_003E8__locals49.Qgu,
				(UIElement)CS_0024_003C_003E8__locals49.Qgh,
				(UIElement)stackPanel
			}
		}, 18.0, false, false);
		CS_0024_003C_003E8__locals49.QgH.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals49.QgH.Close();
			}
		};
		CS_0024_003C_003E8__locals49.QgH.Closed += delegate
		{
			if (vjh == CS_0024_003C_003E8__locals49.QgH)
			{
				vjh = null;
			}
		};
		CS_0024_003C_003E8__locals49.QgH.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals49.QgH);
		};
		CS_0024_003C_003E8__locals49.QgH.Loaded += delegate
		{
			CS_0024_003C_003E8__locals49.Qgc.Focus();
			IReadOnlyList<ZX> readOnlyList = vjI;
			if (readOnlyList != null && readOnlyList.Count > 0)
			{
				CS_0024_003C_003E8__locals49.QgI = readOnlyList.ToList();
				CS_0024_003C_003E8__locals49.o();
			}
			v__dup102235(CS_0024_003C_003E8__locals49.QgH.Dispatcher, ZZ.o__dup101045, (IReadOnlyList<ZX> readOnlyList2) =>
			{
				if (readOnlyList2.Count > 0)
				{
					vjI = readOnlyList2;
				}
				CS_0024_003C_003E8__locals49.QgI = (vjI ?? Array.Empty<ZX>()).ToList();
				CS_0024_003C_003E8__locals49.o();
			}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrW(), () =>
			{
				string QgK = CS_0024_003C_003E8__locals49.Qgc.Text.Trim();
				CS_0024_003C_003E8__locals49.Qgh.Items.Clear();
				foreach (ZX item in CS_0024_003C_003E8__locals49.QgI.Where((ZX zX) => QgK.Length == 0 || zX.v().Contains(QgK, StringComparison.CurrentCultureIgnoreCase)))
				{
					CS_0024_003C_003E8__locals49.Qgh.Items.Add(CS_0024_003C_003E8__locals49.o(item));
				}
				CS_0024_003C_003E8__locals49.Qgu.Text = ((CS_0024_003C_003E8__locals49.Qgh.Items.Count == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyP()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyG()));
			});
		};
		return CS_0024_003C_003E8__locals49.QgH;
	}

	private static Grid o__dup102095(int P_0, string P_1, global::W.WI P_2, Action<string> P_3)
	{
		WS CS_0024_003C_003E8__locals24 = new WS();
		CS_0024_003C_003E8__locals24.Qax = P_3;
		CS_0024_003C_003E8__locals24.Qaa = P_2;
		CS_0024_003C_003E8__locals24.Qae = P_0;
		CS_0024_003C_003E8__locals24.Qap = o__dup102174(w__dup102306(P_1), (P_1.Length == 0) ? vnH : vnO, 12.5);
		CS_0024_003C_003E8__locals24.Qap.VerticalAlignment = VerticalAlignment.Center;
		CS_0024_003C_003E8__locals24.Qap.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		CS_0024_003C_003E8__locals24.Qap.MaxWidth = 170.0;
		CS_0024_003C_003E8__locals24.Qap.TextTrimming = TextTrimming.CharacterEllipsis;
		CS_0024_003C_003E8__locals24.Qap.ToolTip = P_1;
		CS_0024_003C_003E8__locals24.Qag = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TQ(), () =>
		{
		});
		CS_0024_003C_003E8__locals24.Qag.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals24.Qag.Visibility = ((P_1.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
		CS_0024_003C_003E8__locals24.Qag.Click += delegate
		{
			CS_0024_003C_003E8__locals24.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		};
		Button element = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFT(), () =>
		{
			global::W.WI wI = CS_0024_003C_003E8__locals24.Qaa;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrA());
			defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals24.Qae + 1);
			o__dup102093(wI, defaultInterpolatedStringHandler.ToStringAndClear(), (string text) =>
			{
				CS_0024_003C_003E8__locals24.Qax(text);
				CS_0024_003C_003E8__locals24.Qap.Text = w__dup102306(text);
				CS_0024_003C_003E8__locals24.Qap.Foreground = ((text.Length == 0) ? vnH : vnO);
				CS_0024_003C_003E8__locals24.Qap.ToolTip = text;
				CS_0024_003C_003E8__locals24.Qag.Visibility = ((text.Length == 0) ? Visibility.Collapsed : Visibility.Visible);
			});
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(CS_0024_003C_003E8__locals24.Qap);
		stackPanel.Children.Add(element);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals24.Qag);
		return o__dup102139(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wh(), CS_0024_003C_003E8__locals24.Qae + 1), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), stackPanel, true);
	}

	private static ImageSource? o__dup102096(string P_0)
	{
		if (vju.TryGetValue(P_0, out ImageSource value))
		{
			return value;
		}
		ImageSource imageSource = null;
		nint num = ZZ.R__dup101049(P_0);
		if (num != 0)
		{
			try
			{
				imageSource = Imaging.CreateBitmapSourceFromHIcon(num, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				imageSource.Freeze();
			}
			catch (Exception)
			{
				imageSource = null;
			}
			finally
			{
				o__dup102097(num);
			}
		}
		vju[P_0] = imageSource;
		return imageSource;
	}

	[DllImport("user32.dll", EntryPoint = "DestroyIcon")]
	private static extern bool o__dup102097(nint P_0);

	private static bool o__dup102098(string P_0, string P_1, string P_2, string P_3)
	{
		Window window = vjS;
		if (window != null)
		{
			window.Activate();
			return false;
		}
		bool Qkx = false;
		Window QkF = new Window
		{
			Title = Zm.v__dup100570(P_0),
			Width = 340.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			FlowDirection = (Zm.o__dup100563().E() ? FlowDirection.RightToLeft : FlowDirection.LeftToRight),
			FontFamily = vJM,
			Icon = D__dup102291()
		};
		Window window2 = vny;
		if (window2 != null && window2.IsVisible)
		{
			QkF.Owner = vny;
			QkF.WindowStartupLocation = WindowStartupLocation.CenterOwner;
		}
		StackPanel stackPanel = new StackPanel
		{
			Background = System.Windows.Media.Brushes.Transparent,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(P_0),
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 16.0,
					FontWeight = FontWeights.SemiBold,
					Padding = new Thickness(2.0, 0.0, 0.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(P_1),
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 12.5,
					Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
					TextWrapping = TextWrapping.Wrap
				}
			}
		};
		stackPanel.MouseLeftButtonDown += delegate
		{
			try
			{
				QkF.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		Button button = v__dup102233(P_2, () =>
		{
			Qkx = true;
			QkF.Close();
		});
		button.Background = vnU;
		button.Foreground = vnc;
		button.FontWeight = FontWeights.SemiBold;
		button.Template = U__dup102316();
		button.Padding = new Thickness(16.0, 6.0, 16.0, 6.0);
		Button Qkp = v__dup102233((P_3.Length > 0) ? P_3 : P_2, () =>
		{
			QkF.Close();
		});
		Qkp.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 18.0, 0.0, 0.0)
		};
		if (P_3.Length > 0)
		{
			stackPanel2.Children.Add(button);
			stackPanel2.Children.Add(Qkp);
		}
		else
		{
			stackPanel2.Children.Add(button);
			Qkp = button;
		}
		QkF.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				QkF.Close();
			}
		};
		o__dup102217(QkF, new StackPanel
		{
			Margin = new Thickness(20.0),
			Children = 
			{
				(UIElement)stackPanel,
				(UIElement)stackPanel2
			}
		}, 18.0, false, false);
		QkF.SourceInitialized += delegate
		{
			v__dup102234(QkF);
		};
		QkF.Loaded += delegate
		{
			Qkp.Focus();
		};
		vjS = QkF;
		try
		{
			QkF.ShowDialog();
		}
		finally
		{
			vjS = null;
		}
		return Qkx;
	}

	public static void o__dup102099(global::W.WI P_0, string P_1, string P_2)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			Window window = vjS;
			if (window != null)
			{
				window.Closed += delegate
				{
					o__dup102099(P_0, P_1, P_2);
				};
			}
			else
			{
				o__dup102162(P_0);
				o__dup102098(P_1, P_2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}));
	}

	[SpecialName]
	public static bool o__dup102100()
	{
		return Volatile.Read(in vjs);
	}

	public static void o__dup102101(global::W.WI P_0, string P_1, Func<string, string, double?> P_2, Action<string, string> P_3)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			Window window = vjK;
			if (window != null && window.IsVisible)
			{
				E__dup102271(vjK);
			}
			else
			{
				vjK = o__dup102102(P_1, P_2, P_3);
				Volatile.Write(ref vjs, value: true);
				E__dup102271(vjK);
			}
		}));
	}

	private static Window o__dup102102(string P_0, Func<string, string, double?> P_1, Action<string, string> P_2)
	{
		QR CS_0024_003C_003E8__locals31 = new QR();
		CS_0024_003C_003E8__locals31.QNL = P_1;
		CS_0024_003C_003E8__locals31.QNT = P_2;
		CS_0024_003C_003E8__locals31.QNY = o__dup102155(P_0, 0.0);
		CS_0024_003C_003E8__locals31.QNY.Width = double.NaN;
		CS_0024_003C_003E8__locals31.QNY.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals31.QNY.FontSize = 17.0;
		CS_0024_003C_003E8__locals31.QNY.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		CS_0024_003C_003E8__locals31.QNy = new TextBlock
		{
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 26.0,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(2.0, 12.0, 0.0, 0.0),
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		CS_0024_003C_003E8__locals31.QNr = new TextBlock
		{
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.5,
			Margin = new Thickness(2.0, 2.0, 0.0, 0.0),
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFq())
		};
		CS_0024_003C_003E8__locals31.QNq = new StackPanel
		{
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals31.QNi = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFi()),
			Width = 420.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		CS_0024_003C_003E8__locals31.QNY.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals31.v();
		};
		CS_0024_003C_003E8__locals31.QNY.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals31.R();
			}
		};
		CS_0024_003C_003E8__locals31.QNi.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals31.QNi.Close();
			}
		};
		CS_0024_003C_003E8__locals31.QNi.Closed += delegate
		{
			vjK = null;
			Volatile.Write(ref vjs, value: false);
		};
		TextBlock textBlock = new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFi()),
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(1.0, 0.0, 0.0, 14.0)
		};
		textBlock.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals31.QNi.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(24.0, 22.0, 24.0, 20.0),
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)CS_0024_003C_003E8__locals31.QNY,
				(UIElement)CS_0024_003C_003E8__locals31.QNy,
				(UIElement)CS_0024_003C_003E8__locals31.QNr,
				(UIElement)CS_0024_003C_003E8__locals31.QNq
			}
		};
		o__dup102217(CS_0024_003C_003E8__locals31.QNi, stackPanel, 20.0, false, true);
		CS_0024_003C_003E8__locals31.QNi.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals31.QNi);
		};
		CS_0024_003C_003E8__locals31.QNi.Loaded += delegate
		{
			CS_0024_003C_003E8__locals31.QNY.Focus();
			CS_0024_003C_003E8__locals31.QNY.SelectAll();
			CS_0024_003C_003E8__locals31.v();
		};
		return CS_0024_003C_003E8__locals31.QNi;
	}

	private static void o__dup102103(StackPanel P_0, global::W.WI P_1, Action<Func<global::W.WI, global::W.WI>> P_2)
	{
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kp()));
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFb(), vnH, 11.0);
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		P_0.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFn(), P_1.QR(), (bool flag) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vg(flag);
				return wI;
			});
			return flag;
		}), o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFJ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFm(), P_1.RP(), (string text) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.L(text);
				return wI;
			});
		}, 220.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()), o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFG(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFP(), P_1.Qo(), (string text) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.y(text);
				return wI;
			});
		}, 220.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxo(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxv(), P_1.Qv(), (bool flag) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vp(flag);
				return wI;
			});
			return flag;
		}), o__dup102104(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxQ(), vjY, P_1.QQ(), (string text) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.r(text);
				return wI;
			});
		}), o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxW(), P_1.QE(), 0, 100, (int num) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.x(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od()), o__dup102104(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxk(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxB(), vjL, P_1.QW(), (string text) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.T(text);
				return wI;
			});
		}), o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_1.Qk(), 10, 28, (int num) =>
		{
			P_2((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.p(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxX())));
		P_0.Children.Add(textBlock);
	}

	private static Grid o__dup102104(string P_0, string P_1, IReadOnlyList<string> P_2, string P_3, Action<string> P_4)
	{
		QT CS_0024_003C_003E8__locals25 = new QT();
		CS_0024_003C_003E8__locals25.QMo = P_4;
		WrapPanel wrapPanel = new WrapPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		CS_0024_003C_003E8__locals25.QCm = new List<(Ellipse, string)>();
		CS_0024_003C_003E8__locals25.QCG = o__dup102155(P_3, 78.0);
		CS_0024_003C_003E8__locals25.QCG.Margin = new Thickness(6.0, 0.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals25.QCG.MaxLength = 7;
		CS_0024_003C_003E8__locals25.QCP = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals25.QCz = P_3;
		using (IEnumerator<string> enumerator = P_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				QT QMR = CS_0024_003C_003E8__locals25;
				string QMv = enumerator.Current;
				System.Windows.Media.Color color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(QMv);
				Ellipse ellipse = new Ellipse
				{
					Width = 24.0,
					Height = 24.0,
					StrokeThickness = 2.0,
					Stroke = (string.Equals(QMv, P_3, StringComparison.OrdinalIgnoreCase) ? vnU : System.Windows.Media.Brushes.Transparent)
				};
				Ellipse element = new Ellipse
				{
					Width = 16.0,
					Height = 16.0,
					Fill = new SolidColorBrush(color),
					Stroke = vjy,
					StrokeThickness = 1.0
				};
				Grid grid = new Grid
				{
					Width = 24.0,
					Height = 24.0,
					Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
					Cursor = Cursors.Hand,
					Background = System.Windows.Media.Brushes.Transparent,
					ToolTip = QMv
				};
				grid.Children.Add(ellipse);
				grid.Children.Add(element);
				grid.MouseLeftButtonUp += delegate
				{
					QMR.o(QMv, false);
				};
				QMR.QCm.Add((ellipse, QMv));
				wrapPanel.Children.Add(grid);
			}
		}
		CS_0024_003C_003E8__locals25.QCG.TextChanged += delegate
		{
			o__dup102158(CS_0024_003C_003E8__locals25.QCP, A__dup102310(CS_0024_003C_003E8__locals25.QCG.Text) != CS_0024_003C_003E8__locals25.QCz.ToUpperInvariant());
		};
		CS_0024_003C_003E8__locals25.QCG.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals25.o();
				Keyboard.ClearFocus();
			}
		};
		CS_0024_003C_003E8__locals25.QCG.LostKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals25.o();
		};
		CS_0024_003C_003E8__locals25.QCP.Click += delegate
		{
			CS_0024_003C_003E8__locals25.o();
			Keyboard.ClearFocus();
		};
		Q__dup102267(() =>
		{
			string text = CS_0024_003C_003E8__locals25.QCG.Text.Trim();
			if (!text.StartsWith('#'))
			{
				text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BL() + text;
			}
			if (Regex.IsMatch(text, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vya()))
			{
				CS_0024_003C_003E8__locals25.o(text, true);
			}
			else
			{
				CS_0024_003C_003E8__locals25.QCG.Text = CS_0024_003C_003E8__locals25.QCz;
				o__dup102158(CS_0024_003C_003E8__locals25.QCP, false);
			}
		});
		wrapPanel.Children.Add(new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 2.0, 0.0, 2.0),
			Children = 
			{
				(UIElement)CS_0024_003C_003E8__locals25.QCG,
				(UIElement)CS_0024_003C_003E8__locals25.QCP
			}
		});
		return o__dup102139(P_0, P_1, wrapPanel, true);
	}

	public static bool o__dup102105(string tile, out (int X, int Y) origin)
	{
		return vjJ.TryGetValue(tile, out origin);
	}

	private static void o__dup102106(string P_0, Window P_1)
	{
		nint handle = new WindowInteropHelper(P_1).Handle;
		if (handle != 0)
		{
			vjm[P_0] = handle;
			if (ZV.o__dup100941(handle, out Zc zc))
			{
				vjJ[P_0] = (zc.vrd, zc.vrO);
			}
		}
	}

	public static bool v__dup102228(string P_0)
	{
		if (!vjm.TryGetValue(P_0, out var value) || !ZV.o__dup100941(value, out Zc zc))
		{
			return false;
		}
		Span<nint> span = stackalloc nint[vjz.Length];
		for (int num = 0; num < vjz.Length; num++)
		{
			(double X, double Y) tuple = vjz[num];
			double item = tuple.X;
			double item2 = tuple.Y;
			ZU zU = new ZU
			{
				vrf = zc.vrd + (int)((double)(zc.vrH - zc.vrd) * item),
				vrA = zc.vrO + (int)((double)(zc.vrU - zc.vrO) * item2)
			};
			span[num] = ZV.R__dup100976(ZV.o__dup100917(zU), 2u);
		}
		return global::v.vw.o(value, span, o__dup102107);
	}

	private static bool o__dup102107(nint P_0, nint P_1)
	{
		nint num = ZV.E__dup100988(P_0, 2u);
		int num2 = 0;
		while (num != 0 && num2 < 64)
		{
			if (num == P_1)
			{
				return true;
			}
			num = ZV.E__dup100988(num, 2u);
			num2++;
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool v__dup102229()
	{
		return vjP;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void o__dup102108(bool P_0)
	{
		vjP = P_0;
	}

	public static void o__dup102109(IReadOnlyList<global::W.WS> P_0, Action<global::W.WS> P_1, Action<string> P_2, Action<string, XW> P_3, Action<string, int> P_4, Action<string> P_5)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			string[] array = vjr.Keys.Where((string text) => P_0.All((global::W.WS wS) => wS.v() != text)).ToArray();
			foreach (string key in array)
			{
				vjr[key].Close();
				vjr.Remove(key);
				vjT.Remove(key);
				vjJ.TryRemove(key, out (int, int) _);
				vjm.TryRemove(key, out var _);
			}
			foreach (global::W.WS item in P_0)
			{
				WidgetTiles result;
				if (vjr.TryGetValue(item.v(), out Window value3))
				{
					o__dup102111(value3, item);
				}
				else if (Enum.TryParse<WidgetTiles>(item.v(), out result) && global::v.vt.Qf.Contains(result))
				{
					Window Qxb = o__dup102114(item.v(), P_1, P_2, P_3, P_4, P_5);
					(Qxb.Left, Qxb.Top) = o__dup102110(item);
					vjr[item.v()] = Qxb;
					string Qxi = item.v();
					Qxb.LocationChanged += delegate
					{
						o__dup102106(Qxi, Qxb);
					};
					Qxb.Show();
					o__dup102120(Qxb);
					o__dup102106(Qxi, Qxb);
				}
			}
		}));
	}

	private static (double Left, double Top) o__dup102110(global::W.WS widget)
	{
		return (Left: Math.Clamp(widget.R(), SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 120.0), Top: Math.Clamp(widget.Q(), SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 60.0));
	}

	private static void o__dup102111(Window P_0, global::W.WS P_1)
	{
		if (P_0 == vno)
		{
			return;
		}
		(double Left, double Top) tuple = o__dup102110(P_1);
		double item = tuple.Left;
		double item2 = tuple.Top;
		bool flag = Math.Abs(P_0.Left - item) > 0.5 || Math.Abs(P_0.Top - item2) > 0.5;
		nint handle = new WindowInteropHelper(P_0).Handle;
		bool flag2 = handle != 0 && (!ZV.F(handle) || ZV.x(handle));
		if (flag || flag2)
		{
			if (flag)
			{
				double left = item;
				double top = item2;
				P_0.Left = left;
				P_0.Top = top;
			}
			if (flag2)
			{
				ZV.o__dup100900(handle, 4);
			}
			o__dup102120(P_0);
			o__dup102106(P_1.v(), P_0);
		}
	}

	public static void o__dup102112(string P_0, XZ P_1)
	{
		vjq[P_0] = P_1;
		if (Interlocked.Exchange(ref vji, 1) == 1)
		{
			return;
		}
		x__dup102295().BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			Interlocked.Exchange(ref vji, 0);
			string[] array = vjq.Keys.ToArray();
			foreach (string key in array)
			{
				if (vjq.TryRemove(key, out XZ value))
				{
					if (vjr.TryGetValue(key, out Window value2))
					{
						o__dup102118(value2, value);
						Dictionary<string, XZ> dictionary = vjT;
						XZ xZ = value.B();
						xZ.o(Array.Empty<byte>());
						dictionary[key] = xZ;
					}
					ArrayPool<byte>.Shared.Return(value.v());
				}
			}
		}));
	}

	private static int R__dup102254()
	{
		if (ZV.Q__dup100984(23) == 0)
		{
			return 1;
		}
		return 2;
	}

	public static void o__dup102113(string P_0, XZ P_1, Zc P_2, Action<double, double> P_3)
	{
		WQ CS_0024_003C_003E8__locals2 = new WQ
		{
			Qxj = P_1,
			Qxn = P_2,
			QxJ = P_3
		};
		x__dup102295().BeginInvoke((Action)(() =>
		{
			WE CS_0024_003C_003E8__locals13 = new WE();
			CS_0024_003C_003E8__locals13.QxP = CS_0024_003C_003E8__locals2;
			CS_0024_003C_003E8__locals13.Qxm = new Window
			{
				WindowStyle = WindowStyle.None,
				AllowsTransparency = true,
				Background = System.Windows.Media.Brushes.Transparent,
				ShowInTaskbar = false,
				ShowActivated = false,
				Topmost = true,
				Opacity = 0.85,
				SizeToContent = SizeToContent.WidthAndHeight,
				IsHitTestVisible = false
			};
			o__dup102118(CS_0024_003C_003E8__locals13.Qxm, P_1);
			CS_0024_003C_003E8__locals13.Qxm.SourceInitialized += delegate
			{
				o__dup102119(CS_0024_003C_003E8__locals13.Qxm, true);
			};
			CS_0024_003C_003E8__locals13.Qxm.Show();
			CS_0024_003C_003E8__locals13.Qxz = new DispatcherTimer(DispatcherPriority.Render)
			{
				Interval = TimeSpan.FromMilliseconds(15L)
			};
			CS_0024_003C_003E8__locals13.QxG = R__dup102254();
			CS_0024_003C_003E8__locals13.Qxz.Tick += delegate
			{
				CS_0024_003C_003E8__locals13.o();
			};
			CS_0024_003C_003E8__locals13.Qxz.Start();
			CS_0024_003C_003E8__locals13.o();
		}));
	}

	[SpecialName]
	[CompilerGenerated]
	public static string Q__dup102263()
	{
		return vnv;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void R__dup102255(string P_0)
	{
		vnv = P_0;
	}

	private static Window o__dup102114(string P_0, Action<global::W.WS> P_1, Action<string> P_2, Action<string, XW> P_3, Action<string, int> P_4, Action<string> P_5)
	{
		bool flag = P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF();
		Window QpQ = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxZ()),
			WindowStyle = WindowStyle.None,
			AllowsTransparency = true,
			Background = System.Windows.Media.Brushes.Transparent,
			ShowInTaskbar = false,
			ShowActivated = false,
			ResizeMode = ResizeMode.NoResize,
			SizeToContent = SizeToContent.WidthAndHeight,
			WindowStartupLocation = WindowStartupLocation.Manual,
			Cursor = Cursors.SizeAll,
			Content = new Border
			{
				Width = 230.0,
				Height = 92.0,
				CornerRadius = new CornerRadius(20.0),
				Background = new SolidColorBrush(flag ? System.Windows.Media.Color.FromArgb(1, 0, 0, 0) : System.Windows.Media.Color.FromArgb(230, 22, 22, 24))
			}
		};
		int Qpo = 0;
		QpQ.MouseWheel += (object obj, MouseWheelEventArgs e2) =>
		{
			Qpo += e2.Delta;
			int num = Qpo / 120;
			if (num != 0)
			{
				Qpo -= num * 120;
				P_4(P_0, num);
			}
		};
		QpQ.SourceInitialized += delegate
		{
			o__dup102119(QpQ, false);
		};
		QpQ.Activated += delegate
		{
			o__dup102120(QpQ);
		};
		QpQ.StateChanged += delegate
		{
			if (QpQ.WindowState == WindowState.Minimized)
			{
				QpQ.WindowState = WindowState.Normal;
				o__dup102120(QpQ);
			}
		};
		QpQ.MouseLeftButtonDown += (object obj, MouseButtonEventArgs e2) =>
		{
			double left = QpQ.Left;
			double top = QpQ.Top;
			double num = left;
			XW arg = o__dup102117(P_0, e2.GetPosition(QpQ));
			vno = QpQ;
			try
			{
				QpQ.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
			finally
			{
				vno = null;
			}
			o__dup102120(QpQ);
			bool flag2 = Math.Abs(QpQ.Left - num) > SystemParameters.MinimumHorizontalDragDistance || Math.Abs(QpQ.Top - top) > SystemParameters.MinimumVerticalDragDistance;
			if (arg.o() != IslandHit.None && !flag2)
			{
				Window window = QpQ;
				Window window2 = QpQ;
				double left2 = num;
				double top2 = top;
				window.Left = left2;
				window2.Top = top2;
				P_3(P_0, arg);
			}
			else if (QpQ.Left != num || QpQ.Top != top)
			{
				P_1(new global::W.WS(P_0, QpQ.Left, QpQ.Top));
			}
		};
		QpQ.MouseMove += (object obj, MouseEventArgs e2) =>
		{
			QpQ.Cursor = ((o__dup102117(P_0, e2.GetPosition(QpQ)).o() != IslandHit.None) ? Cursors.Hand : Cursors.SizeAll);
		};
		MenuItem menuItem = new MenuItem
		{
			Header = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxN())
		};
		menuItem.Click += delegate
		{
			P_3(P_0, new XW(IslandHit.WidgetSettings));
		};
		MenuItem menuItem2 = new MenuItem
		{
			Header = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxl())
		};
		menuItem2.Click += delegate
		{
			P_2(P_0);
		};
		MenuItem menuItem3 = new MenuItem
		{
			Header = "Keep on top",
			IsCheckable = true,
			IsChecked = vjQ
		};
		menuItem3.Click += delegate
		{
			vjQ = menuItem3.IsChecked;
			foreach (Window value4 in vjr.Values)
			{
				o__dup102120(value4);
			}
		};
		ContextMenu contextMenu = new ContextMenu();
		if (flag)
		{
			o__dup102115(contextMenu, (int arg) =>
			{
				P_4(P_0, arg);
			}, P_5);
		}
		contextMenu.Opened += delegate
		{
			menuItem3.IsChecked = vjQ;
		};
		contextMenu.Items.Add(menuItem);
		contextMenu.Items.Add(menuItem3);
		contextMenu.Items.Add(menuItem2);
		QpQ.ContextMenu = contextMenu;
		return QpQ;
	}

	private static void o__dup102115(ContextMenu P_0, Action<int> P_1, Action<string> P_2)
	{
		MenuItem menuItem = new MenuItem
		{
			Header = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxC(),
			InputGestureText = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxM()
		};
		menuItem.Click += delegate
		{
			P_1(1);
		};
		MenuItem menuItem2 = new MenuItem
		{
			Header = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxD(),
			InputGestureText = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxF()
		};
		menuItem2.Click += delegate
		{
			P_1(-1);
		};
		MenuItem menuItem3 = new MenuItem
		{
			Header = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxx()
		};
		menuItem3.Click += delegate
		{
			o__dup102116(P_2);
		};
		P_0.Items.Add(menuItem);
		P_0.Items.Add(menuItem2);
		P_0.Items.Add(menuItem3);
		P_0.Items.Add(new Separator());
	}

	private static void o__dup102116(Action<string> P_0)
	{
		string text = global::o.Y.v__dup244(Q__dup102263()) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxp();
		Window QpZ = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxZ()),
			WindowStyle = WindowStyle.None,
			AllowsTransparency = true,
			Background = System.Windows.Media.Brushes.Transparent,
			ShowInTaskbar = false,
			ResizeMode = ResizeMode.NoResize,
			SizeToContent = SizeToContent.WidthAndHeight,
			WindowStartupLocation = WindowStartupLocation.Manual,
			Topmost = true,
			Content = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(22, 22, 24)),
				BorderBrush = vnt,
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(14.0),
				Padding = new Thickness(16.0),
				Child = new No(text, vnO, vJM, P_0)
			}
		};
		QpZ.Deactivated += delegate
		{
			QpZ.Close();
		};
		QpZ.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				QpZ.Close();
			}
		};
		System.Windows.Point point = Mouse.GetPosition(null);
		if (ZV.o__dup100907(out ZU zU))
		{
			double dpiScaleX = VisualTreeHelper.GetDpi(Application.Current?.MainWindow ?? QpZ).DpiScaleX;
			point = new System.Windows.Point((double)zU.vrf / dpiScaleX, (double)zU.vrA / dpiScaleX);
		}
		QpZ.Left = Math.Min(point.X, SystemParameters.VirtualScreenLeft + SystemParameters.VirtualScreenWidth - 190.0);
		QpZ.Top = Math.Min(point.Y, SystemParameters.VirtualScreenTop + SystemParameters.VirtualScreenHeight - 250.0);
		QpZ.Show();
		QpZ.Activate();
	}

	private static XW o__dup102117(string P_0, System.Windows.Point P_1)
	{
		if (!vjT.TryGetValue(P_0, out XZ value))
		{
			return XW.vdm;
		}
		return value.o(P_1.X, P_1.Y);
	}

	private static void o__dup102118(Window P_0, XZ P_1)
	{
		WriteableBitmap writeableBitmap = P_0.Tag as WriteableBitmap;
		if (writeableBitmap == null || writeableBitmap.PixelWidth != P_1.R() || writeableBitmap.PixelHeight != P_1.Q())
		{
			writeableBitmap = (WriteableBitmap)(P_0.Tag = new WriteableBitmap(P_1.R(), P_1.Q(), 96.0, 96.0, PixelFormats.Pbgra32, null));
			P_0.Content = new System.Windows.Controls.Image
			{
				Source = writeableBitmap,
				Width = P_1.E(),
				Height = P_1.W(),
				Stretch = Stretch.Fill,
				SnapsToDevicePixels = true
			};
			RenderOptions.SetBitmapScalingMode((System.Windows.Controls.Image)P_0.Content, BitmapScalingMode.HighQuality);
		}
		writeableBitmap.WritePixels(new Int32Rect(0, 0, P_1.R(), P_1.Q()), P_1.v(), P_1.R() * 4, 0);
	}

	private static void o__dup102119(Window P_0, bool P_1)
	{
		nint handle = new WindowInteropHelper(P_0).Handle;
		long num = ZV.R__dup100977(handle, -20);
		num |= 0x8000080;
		if (P_1)
		{
			num |= 0x80020;
		}
		ZV.o__dup100919(handle, -20, (nint)num);
	}

	private static void o__dup102120(Window P_0)
	{
		if (vjQ)
		{
			P_0.Topmost = true;
			return;
		}
		P_0.Topmost = false;
		nint handle = new WindowInteropHelper(P_0).Handle;
		if (handle != 0)
		{
			nint num = v__DesktopHost();
			if (num != 0)
			{
				ZV.o__dup100919(handle, -8, num);
			}
			ZV.o__dup100901(handle, (num != 0) ? num : vjn, 0, 0, 0, 0, 19u);
		}
	}

	private static nint v__DesktopHost()
	{
		nint num = ZV.o__dup100931(0, 0, "Progman", null);
		nint num2 = ZV.o__dup100931(num, 0, "SHELLDLL_DefView", null);
		if (num2 != 0)
		{
			nint num3 = ZV.R__dup100976(num2, 1u);
			return (num3 != 0) ? num3 : num;
		}
		nint num4 = 0;
		while ((num4 = ZV.o__dup100931(0, num4, "WorkerW", null)) != 0)
		{
			if (ZV.o__dup100931(num4, 0, "SHELLDLL_DefView", null) != 0)
			{
				return num4;
			}
		}
		return num;
	}

	public static void o__dup102121(global::W.WI P_0, Func<string> P_1, Action<string> P_2)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			Window window = vnR;
			if (window != null && window.IsVisible)
			{
				E__dup102271(vnR);
			}
			else
			{
				vnR = o__dup102122(P_1, P_2);
				E__dup102271(vnR);
			}
		}));
	}

	private static Window o__dup102122(Func<string> P_0, Action<string> P_1)
	{
		WZ CS_0024_003C_003E8__locals39 = new WZ();
		CS_0024_003C_003E8__locals39.QpF = P_1;
		CS_0024_003C_003E8__locals39.QpM = o__dup102155(P_0(), 0.0);
		CS_0024_003C_003E8__locals39.QpM.Width = double.NaN;
		CS_0024_003C_003E8__locals39.QpM.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals39.QpM.AcceptsReturn = true;
		CS_0024_003C_003E8__locals39.QpM.TextWrapping = TextWrapping.Wrap;
		CS_0024_003C_003E8__locals39.QpM.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		CS_0024_003C_003E8__locals39.QpM.FontSize = 15.0;
		CS_0024_003C_003E8__locals39.QpM.Height = 220.0;
		CS_0024_003C_003E8__locals39.QpM.VerticalContentAlignment = VerticalAlignment.Top;
		CS_0024_003C_003E8__locals39.QpM.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		TextBlock element = new TextBlock
		{
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.5,
			Margin = new Thickness(2.0, 8.0, 0.0, 0.0),
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxg())
		};
		CS_0024_003C_003E8__locals39.Qpp = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxa()),
			Width = 440.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		CS_0024_003C_003E8__locals39.QpD = CS_0024_003C_003E8__locals39.QpM.Text;
		CS_0024_003C_003E8__locals39.Qpx = new DispatcherTimer
		{
			Interval = vnQ
		};
		CS_0024_003C_003E8__locals39.Qpx.Tick += delegate
		{
			CS_0024_003C_003E8__locals39.Qpx.Stop();
			CS_0024_003C_003E8__locals39.o();
		};
		CS_0024_003C_003E8__locals39.QpM.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals39.Qpx.Stop();
			CS_0024_003C_003E8__locals39.Qpx.Start();
		};
		CS_0024_003C_003E8__locals39.Qpp.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals39.Qpp.Close();
			}
		};
		CS_0024_003C_003E8__locals39.Qpp.Closed += delegate
		{
			CS_0024_003C_003E8__locals39.Qpx.Stop();
			CS_0024_003C_003E8__locals39.o();
			vnR = null;
		};
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TQ(), () =>
		{
			CS_0024_003C_003E8__locals39.QpM.Clear();
			CS_0024_003C_003E8__locals39.QpM.Focus();
		});
		button.Padding = new Thickness(14.0, 7.0, 14.0, 7.0);
		Button button2 = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA(), () =>
		{
			CS_0024_003C_003E8__locals39.Qpp.Close();
		});
		button2.Background = vnU;
		button2.Foreground = vnc;
		button2.FontWeight = FontWeights.SemiBold;
		button2.Template = U__dup102316();
		button2.Padding = new Thickness(18.0, 7.0, 18.0, 7.0);
		TextBlock textBlock = new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxa()),
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(1.0, 0.0, 0.0, 14.0)
		};
		textBlock.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals39.Qpp.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0),
			LastChildFill = false
		};
		DockPanel.SetDock(button, Dock.Left);
		DockPanel.SetDock(button2, Dock.Right);
		dockPanel.Children.Add(button);
		dockPanel.Children.Add(button2);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(24.0, 22.0, 24.0, 20.0),
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)CS_0024_003C_003E8__locals39.QpM,
				(UIElement)element,
				(UIElement)dockPanel
			}
		};
		o__dup102217(CS_0024_003C_003E8__locals39.Qpp, stackPanel, 20.0, false, true);
		CS_0024_003C_003E8__locals39.Qpp.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals39.Qpp);
		};
		CS_0024_003C_003E8__locals39.Qpp.Loaded += delegate
		{
			CS_0024_003C_003E8__locals39.QpM.Focus();
			CS_0024_003C_003E8__locals39.QpM.CaretIndex = CS_0024_003C_003E8__locals39.QpM.Text.Length;
		};
		return CS_0024_003C_003E8__locals39.Qpp;
	}

	private static Grid E__dup102269()
	{
		ContentControl Qpa = new ContentControl
		{
			Focusable = false,
			IsTabStop = false,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid grid = o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxe(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxt(), Qpa, true);
		TextBlock Qpg = grid.Children.OfType<StackPanel>().First().Children.OfType<TextBlock>().Skip(1).FirstOrDefault();
		o__dup102163(grid.Dispatcher, BB.X, (BB P_0) =>
		{
			bool flag = P_0.v() && P_0.R();
			if (Qpg != null)
			{
				Qpg.Text = Zm.v__dup100570(P_0.Z());
			}
			Qpa.Content = o__dup102145(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIq() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyY(), flag);
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxw(), () =>
		{
			Qpa.Content = o__dup102145(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyY(), false);
		});
		return grid;
	}

	private static Grid o__dup102123(string P_0, string P_1, string P_2, Action<Bi?> apply)
	{
		Wl CS_0024_003C_003E8__locals88 = new Wl();
		CS_0024_003C_003E8__locals88.QpO = apply;
		CS_0024_003C_003E8__locals88.QpA = o__dup102155(P_2, 220.0);
		CS_0024_003C_003E8__locals88.QpU = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals88.QpH = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.0);
		CS_0024_003C_003E8__locals88.QpH.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals88.QpH.TextWrapping = TextWrapping.Wrap;
		CS_0024_003C_003E8__locals88.QpH.MaxWidth = 300.0;
		CS_0024_003C_003E8__locals88.QpI = new ListBox
		{
			Background = vnM,
			Foreground = vnO,
			BorderThickness = new Thickness(0.0),
			FontFamily = vJM,
			FontSize = 12.0,
			MaxHeight = 240.0,
			MinWidth = 280.0
		};
		ScrollViewer.SetHorizontalScrollBarVisibility(CS_0024_003C_003E8__locals88.QpI, ScrollBarVisibility.Disabled);
		CS_0024_003C_003E8__locals88.Qpw = new Popup
		{
			PlacementTarget = CS_0024_003C_003E8__locals88.QpA,
			Placement = PlacementMode.Bottom,
			StaysOpen = false,
			AllowsTransparency = true,
			Child = new Border
			{
				Background = vnM,
				BorderBrush = vnt,
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(8.0),
				Padding = new Thickness(4.0),
				Margin = new Thickness(0.0, 4.0, 0.0, 0.0),
				Child = CS_0024_003C_003E8__locals88.QpI
			}
		};
		CS_0024_003C_003E8__locals88.Qpd = P_2;
		CS_0024_003C_003E8__locals88.Qpc = new List<Bi>();
		CS_0024_003C_003E8__locals88.Qph = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		CS_0024_003C_003E8__locals88.Qpf = false;
		CS_0024_003C_003E8__locals88.Qpe = null;
		CS_0024_003C_003E8__locals88.Qpt = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(350L)
		};
		CS_0024_003C_003E8__locals88.Qpt.Tick += async delegate
		{
			CS_0024_003C_003E8__locals88.Qpt.Stop();
			CS_0024_003C_003E8__locals88.Qpe?.Cancel();
			string text = CS_0024_003C_003E8__locals88.QpA.Text.Trim();
			if (text.Length < 2)
			{
				CS_0024_003C_003E8__locals88.Qpw.IsOpen = false;
			}
			else
			{
				CancellationTokenSource cancellationTokenSource = (CS_0024_003C_003E8__locals88.Qpe = new CancellationTokenSource());
				CS_0024_003C_003E8__locals88.QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTf());
				IReadOnlyList<Bi> source;
				try
				{
					source = await Bj.o__dup100445(text, cancellationTokenSource.Token);
				}
				catch (OperationCanceledException)
				{
					return;
				}
				if (!cancellationTokenSource.IsCancellationRequested)
				{
					CS_0024_003C_003E8__locals88.Qpc = source.ToList();
					CS_0024_003C_003E8__locals88.Qph = text;
					CS_0024_003C_003E8__locals88.QpI.Items.Clear();
					foreach (Bi item in CS_0024_003C_003E8__locals88.Qpc)
					{
						CS_0024_003C_003E8__locals88.QpI.Items.Add(new ListBoxItem
						{
							Content = item.k(),
							Foreground = vnO,
							Padding = new Thickness(8.0, 6.0, 8.0, 6.0),
							Cursor = Cursors.Hand
						});
					}
					CS_0024_003C_003E8__locals88.Qpw.IsOpen = CS_0024_003C_003E8__locals88.Qpc.Count > 0 && CS_0024_003C_003E8__locals88.QpA.IsKeyboardFocusWithin;
					CS_0024_003C_003E8__locals88.QpH.Text = ((CS_0024_003C_003E8__locals88.Qpc.Count > 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTd()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTA()));
				}
			}
		};
		CS_0024_003C_003E8__locals88.QpA.TextChanged += delegate
		{
			if (!CS_0024_003C_003E8__locals88.Qpf)
			{
				o__dup102158(CS_0024_003C_003E8__locals88.QpU, CS_0024_003C_003E8__locals88.QpA.Text.Trim() != CS_0024_003C_003E8__locals88.Qpd);
				CS_0024_003C_003E8__locals88.Qpt.Stop();
				CS_0024_003C_003E8__locals88.Qpt.Start();
			}
		};
		CS_0024_003C_003E8__locals88.QpA.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Down && CS_0024_003C_003E8__locals88.Qpw.IsOpen && CS_0024_003C_003E8__locals88.QpI.Items.Count > 0)
			{
				CS_0024_003C_003E8__locals88.QpI.SelectedIndex = 0;
				((ListBoxItem)CS_0024_003C_003E8__locals88.QpI.Items[0]).Focus();
				e2.Handled = true;
			}
			else if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals88.o();
				e2.Handled = true;
			}
			else if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals88.Qpw.IsOpen = false;
			}
		};
		CS_0024_003C_003E8__locals88.QpI.PreviewMouseLeftButtonUp += delegate
		{
			if (CS_0024_003C_003E8__locals88.QpI.SelectedIndex >= 0)
			{
				CS_0024_003C_003E8__locals88.o(CS_0024_003C_003E8__locals88.Qpc[CS_0024_003C_003E8__locals88.QpI.SelectedIndex]);
			}
		};
		CS_0024_003C_003E8__locals88.QpI.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return && CS_0024_003C_003E8__locals88.QpI.SelectedIndex >= 0)
			{
				CS_0024_003C_003E8__locals88.o(CS_0024_003C_003E8__locals88.Qpc[CS_0024_003C_003E8__locals88.QpI.SelectedIndex]);
				e2.Handled = true;
			}
		};
		CS_0024_003C_003E8__locals88.QpU.Click += delegate
		{
			CS_0024_003C_003E8__locals88.o();
		};
		Q__dup102267(async () =>
		{
			string text = CS_0024_003C_003E8__locals88.QpA.Text.Trim();
			if (!(text == CS_0024_003C_003E8__locals88.Qpd))
			{
				if (text.Length == 0)
				{
					CS_0024_003C_003E8__locals88.o(null);
				}
				else
				{
					if (CS_0024_003C_003E8__locals88.Qph != text)
					{
						CS_0024_003C_003E8__locals88.Qpt.Stop();
						CS_0024_003C_003E8__locals88.Qpe?.Cancel();
						CS_0024_003C_003E8__locals88.QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTf());
						CS_0024_003C_003E8__locals88.Qpc = (await Bj.o__dup100445(text)).ToList();
						CS_0024_003C_003E8__locals88.Qph = text;
						if (CS_0024_003C_003E8__locals88.QpA.Text.Trim() != text)
						{
							return;
						}
					}
					if (CS_0024_003C_003E8__locals88.Qpc.Count > 0)
					{
						CS_0024_003C_003E8__locals88.o(CS_0024_003C_003E8__locals88.Qpc[0]);
					}
					else
					{
						CS_0024_003C_003E8__locals88.QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTA());
					}
				}
			}
		});
		CS_0024_003C_003E8__locals88.Qpu = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxf(), () =>
		{
		});
		CS_0024_003C_003E8__locals88.Qpu.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals88.Qpu.HorizontalAlignment = HorizontalAlignment.Left;
		CS_0024_003C_003E8__locals88.Qpu.Click += async delegate
		{
			CS_0024_003C_003E8__locals88.Qpu.IsEnabled = false;
			CS_0024_003C_003E8__locals88.QpH.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTO());
			var (bi, text) = await Bj.W();
			CS_0024_003C_003E8__locals88.Qpu.IsEnabled = true;
			if ((object)bi != null)
			{
				CS_0024_003C_003E8__locals88.o(bi);
			}
			else
			{
				CS_0024_003C_003E8__locals88.QpH.Text = Zm.v__dup100570(text) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTH());
			}
		};
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(o__dup102157(CS_0024_003C_003E8__locals88.QpA, CS_0024_003C_003E8__locals88.QpU));
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel2.Children.Add(CS_0024_003C_003E8__locals88.Qpu);
		stackPanel.Children.Add(stackPanel2);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals88.QpH);
		return o__dup102139(P_0, P_1, stackPanel, true);
	}

	public static void o__dup102124(global::W.WI P_0, Action<global::o.P> P_1, string P_2 = "", Action? onClosed = null)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			Window window = vnE;
			if (window != null && window.IsVisible)
			{
				E__dup102271(vnE);
			}
			else
			{
				vnE = o__dup102125(P_1, P_2);
				if (onClosed != null)
				{
					vnE.Closed += delegate
					{
						onClosed();
					};
				}
				E__dup102271(vnE);
			}
		}));
	}

	private static Window o__dup102125(Action<global::o.P> P_0, string P_1 = "")
	{
		WM CS_0024_003C_003E8__locals71 = new WM();
		CS_0024_003C_003E8__locals71.Qgv = P_0;
		CS_0024_003C_003E8__locals71.QpL = DateTimeOffset.Now;
		CS_0024_003C_003E8__locals71.Qpn = CS_0024_003C_003E8__locals71.QpL.AddMinutes(30.0);
		CS_0024_003C_003E8__locals71.QpG = ReminderRepeat.None;
		CS_0024_003C_003E8__locals71.Qpb = o__dup102155(P_1, 0.0);
		CS_0024_003C_003E8__locals71.Qpb.Width = double.NaN;
		CS_0024_003C_003E8__locals71.Qpb.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals71.Qpb.FontSize = 15.0;
		CS_0024_003C_003E8__locals71.Qpb.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		CS_0024_003C_003E8__locals71.Qpi = new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxA()),
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 15.0,
			Margin = new Thickness(15.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		Grid grid = new Grid();
		grid.Children.Add(CS_0024_003C_003E8__locals71.Qpb);
		grid.Children.Add(CS_0024_003C_003E8__locals71.Qpi);
		DateTime[] source = (from num3 in Enumerable.Range(0, 14)
			select CS_0024_003C_003E8__locals71.QpL.Date.AddDays(num3)).ToArray();
		CS_0024_003C_003E8__locals71.Qpy = o__dup102150(source.Select((DateTime dateTime) => (dateTime.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc()), o__dup102129(dateTime, CS_0024_003C_003E8__locals71.QpL.Date))).ToArray(), CS_0024_003C_003E8__locals71.Qpn.Date.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kc()), 0.0);
		CS_0024_003C_003E8__locals71.Qpr = o__dup102150((from num3 in Enumerable.Range(1, 12)
			select (num3.ToString(), num3.ToString())).ToArray(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxd(), 0.0);
		CS_0024_003C_003E8__locals71.QpT = o__dup102150((from num3 in Enumerable.Range(0, 12)
			select ((num3 * 5).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd()), (num3 * 5).ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd()))).ToArray(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qd(), 0.0);
		CS_0024_003C_003E8__locals71.Qpq = o__dup102150(new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxO(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxO())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxH(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxH()))
		}), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxO(), 0.0);
		CS_0024_003C_003E8__locals71.Qpj = new Grid
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			Visibility = Visibility.Collapsed
		};
		double[] array = new double[4] { 2.2, 1.0, 1.0, 1.0 };
		foreach (double value in array)
		{
			CS_0024_003C_003E8__locals71.Qpj.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(value, GridUnitType.Star)
			});
		}
		int num2 = 0;
		ComboBox[] array2 = new ComboBox[4] { CS_0024_003C_003E8__locals71.Qpy, CS_0024_003C_003E8__locals71.Qpr, CS_0024_003C_003E8__locals71.QpT, CS_0024_003C_003E8__locals71.Qpq };
		foreach (ComboBox comboBox in array2)
		{
			comboBox.Width = double.NaN;
			comboBox.HorizontalAlignment = HorizontalAlignment.Stretch;
			comboBox.Margin = new Thickness((num2 != 0) ? 6 : 0, 0.0, 0.0, 0.0);
			Grid.SetColumn(comboBox, num2++);
			CS_0024_003C_003E8__locals71.Qpj.Children.Add(comboBox);
		}
		CS_0024_003C_003E8__locals71.QpJ = new TextBlock
		{
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 13.0,
			FontWeight = FontWeights.SemiBold,
			TextWrapping = TextWrapping.Wrap
		};
		CS_0024_003C_003E8__locals71.Qpm = new TextBlock
		{
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.5,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals71.Qpz = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxU(), () =>
		{
		});
		(string, Func<DateTimeOffset>)[] array3 = new (string, Func<DateTimeOffset>)[6]
		{
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxc()), () => DateTimeOffset.Now.AddMinutes(10.0)),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxh()), () => DateTimeOffset.Now.AddMinutes(30.0)),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxI()), () => DateTimeOffset.Now.AddHours(1.0)),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxu()), () => o__dup102128(DateTimeOffset.Now)),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxS()), () => new DateTimeOffset(DateTime.Today.AddDays(1.0).AddHours(9.0), DateTimeOffset.Now.Offset)),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxK()), null)
		};
		WrapPanel wrapPanel = new WrapPanel();
		CS_0024_003C_003E8__locals71.QpP = new List<Border>();
		(string, Func<DateTimeOffset>)[] array4 = array3;
		for (int num = 0; num < array4.Length; num++)
		{
			WM Qgk = CS_0024_003C_003E8__locals71;
			(string, Func<DateTimeOffset>) tuple = array4[num];
			string item = tuple.Item1;
			Func<DateTimeOffset> QgE = tuple.Item2;
			Border QgW = null;
			QgW = o__dup102126(item, () =>
			{
				foreach (Border item3 in Qgk.QpP)
				{
					o__dup102127(item3, item3 == QgW);
				}
				if (QgE == null)
				{
					Qgk.o(Qgk.Qpn);
					Qgk.Qpj.Visibility = Visibility.Visible;
				}
				else
				{
					Qgk.Qpj.Visibility = Visibility.Collapsed;
					Qgk.Qpn = QgE();
				}
				Qgk.v();
				Qgk.Qpb.Focus();
			});
			Qgk.QpP.Add(QgW);
			wrapPanel.Children.Add(QgW);
		}
		o__dup102127(CS_0024_003C_003E8__locals71.QpP[1], true);
		WrapPanel wrapPanel2 = new WrapPanel();
		CS_0024_003C_003E8__locals71.Qgo = new List<Border>();
		(string, ReminderRepeat)[] array5 = new (string, ReminderRepeat)[4]
		{
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxV()), ReminderRepeat.None),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxs()), ReminderRepeat.Daily),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxY()), ReminderRepeat.Weekdays),
			(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxL()), ReminderRepeat.Weekly)
		};
		for (int num = 0; num < array5.Length; num++)
		{
			WM QgZ = CS_0024_003C_003E8__locals71;
			(string, ReminderRepeat) tuple2 = array5[num];
			string item2 = tuple2.Item1;
			ReminderRepeat QgB = tuple2.Item2;
			Border QgX = null;
			QgX = o__dup102126(item2, () =>
			{
				foreach (Border item4 in QgZ.Qgo)
				{
					o__dup102127(item4, item4 == QgX);
				}
				QgZ.QpG = QgB;
				QgZ.v();
			});
			QgZ.Qgo.Add(QgX);
			wrapPanel2.Children.Add(QgX);
		}
		o__dup102127(CS_0024_003C_003E8__locals71.Qgo[0], true);
		array2 = new ComboBox[4] { CS_0024_003C_003E8__locals71.Qpy, CS_0024_003C_003E8__locals71.Qpr, CS_0024_003C_003E8__locals71.QpT, CS_0024_003C_003E8__locals71.Qpq };
		for (int num = 0; num < array2.Length; num++)
		{
			array2[num].SelectionChanged += delegate
			{
				CS_0024_003C_003E8__locals71.v();
			};
		}
		CS_0024_003C_003E8__locals71.Qpb.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals71.v();
		};
		CS_0024_003C_003E8__locals71.QgR = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HH()),
			Width = 440.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		CS_0024_003C_003E8__locals71.Qpz.Background = vnU;
		CS_0024_003C_003E8__locals71.Qpz.Foreground = vnc;
		CS_0024_003C_003E8__locals71.Qpz.FontWeight = FontWeights.SemiBold;
		CS_0024_003C_003E8__locals71.Qpz.Template = U__dup102316();
		CS_0024_003C_003E8__locals71.Qpz.Padding = new Thickness(18.0, 7.0, 18.0, 7.0);
		CS_0024_003C_003E8__locals71.Qpz.Click += delegate
		{
			CS_0024_003C_003E8__locals71.R();
		};
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFV(), () =>
		{
			CS_0024_003C_003E8__locals71.QgR.Close();
		});
		button.Padding = new Thickness(14.0, 7.0, 14.0, 7.0);
		button.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		CS_0024_003C_003E8__locals71.Qpb.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals71.R();
			}
		};
		CS_0024_003C_003E8__locals71.QgR.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals71.QgR.Close();
			}
		};
		CS_0024_003C_003E8__locals71.QgR.Closed += delegate
		{
			vnE = null;
		};
		Border element = new Border
		{
			Width = 34.0,
			Height = 34.0,
			CornerRadius = new CornerRadius(17.0),
			Background = vnU,
			Child = new TextBlock
			{
				Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxy(),
				FontFamily = new System.Windows.Media.FontFamily(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxr()),
				FontSize = 16.0,
				Foreground = vnc,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			},
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0)
		};
		StackPanel element2 = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HH()),
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 17.0,
					FontWeight = FontWeights.SemiBold,
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxT()),
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 11.5,
					Margin = new Thickness(1.0, 1.0, 0.0, 0.0)
				}
			}
		};
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 16.0),
			Background = System.Windows.Media.Brushes.Transparent,
			LastChildFill = true
		};
		DockPanel.SetDock(element, Dock.Left);
		dockPanel.Children.Add(element);
		dockPanel.Children.Add(element2);
		dockPanel.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals71.QgR.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		Border element3 = new Border
		{
			Background = vne,
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(14.0, 10.0, 14.0, 10.0),
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0),
			Child = new StackPanel
			{
				Children = 
				{
					(UIElement)CS_0024_003C_003E8__locals71.QpJ,
					(UIElement)CS_0024_003C_003E8__locals71.Qpm
				}
			}
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals71.Qpz);
		StackPanel stackPanel2 = new StackPanel
		{
			Margin = new Thickness(24.0, 22.0, 24.0, 20.0),
			Children = 
			{
				(UIElement)dockPanel,
				(UIElement)grid,
				(UIElement)Q__dup102264(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxq())),
				(UIElement)wrapPanel,
				(UIElement)CS_0024_003C_003E8__locals71.Qpj,
				(UIElement)Q__dup102264(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ff())),
				(UIElement)wrapPanel2,
				(UIElement)element3,
				(UIElement)stackPanel
			}
		};
		o__dup102217(CS_0024_003C_003E8__locals71.QgR, stackPanel2, 20.0, false, true);
		CS_0024_003C_003E8__locals71.QgR.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals71.QgR);
		};
		CS_0024_003C_003E8__locals71.QgR.Loaded += delegate
		{
			CS_0024_003C_003E8__locals71.Qpb.Focus();
			CS_0024_003C_003E8__locals71.Qpb.CaretIndex = CS_0024_003C_003E8__locals71.Qpb.Text.Length;
			CS_0024_003C_003E8__locals71.v();
		};
		return CS_0024_003C_003E8__locals71.QgR;
	}

	private static TextBlock Q__dup102264(string P_0)
	{
		return new TextBlock
		{
			Text = P_0,
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.5,
			FontWeight = FontWeights.SemiBold,
			Margin = new Thickness(2.0, 16.0, 0.0, 8.0)
		};
	}

	private static Border o__dup102126(string P_0, Action P_1)
	{
		Border Qgl = new Border
		{
			CornerRadius = new CornerRadius(15.0),
			Padding = new Thickness(13.0, 6.0, 13.0, 6.0),
			Margin = new Thickness(0.0, 0.0, 6.0, 6.0),
			Cursor = Cursors.Hand,
			Child = new TextBlock
			{
				Text = P_0,
				FontFamily = vJM,
				FontSize = 12.5
			}
		};
		o__dup102127(Qgl, false);
		Qgl.MouseLeftButtonUp += delegate
		{
			P_1();
		};
		Qgl.MouseEnter += delegate
		{
			object tag = Qgl.Tag;
			if (!(tag is bool) || !(bool)tag)
			{
				Qgl.Background = vnt;
			}
		};
		Qgl.MouseLeave += delegate
		{
			object tag = Qgl.Tag;
			if (!(tag is bool) || !(bool)tag)
			{
				Qgl.Background = vne;
			}
		};
		return Qgl;
	}

	private static void o__dup102127(Border P_0, bool P_1)
	{
		P_0.Tag = P_1;
		P_0.Background = (P_1 ? vnU : vne);
		P_0.BorderBrush = (P_1 ? vnU : vnt);
		P_0.BorderThickness = new Thickness(1.0);
		if (P_0.Child is TextBlock textBlock)
		{
			textBlock.Foreground = (P_1 ? vnc : vnO);
			textBlock.FontWeight = (P_1 ? FontWeights.SemiBold : FontWeights.Normal);
		}
	}

	private static DateTimeOffset o__dup102128(DateTimeOffset P_0)
	{
		DateTimeOffset dateTimeOffset = new DateTimeOffset(P_0.Date.AddHours(18.0), P_0.Offset);
		if (!(dateTimeOffset > P_0.AddMinutes(5.0)))
		{
			return dateTimeOffset.AddDays(1.0);
		}
		return dateTimeOffset;
	}

	private static string o__dup102129(DateTime P_0, DateTime P_1)
	{
		return (P_0 - P_1).Days switch
		{
			0 => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mI()), 
			1 => Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nO()), 
			_ => P_0.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxi()), 
		};
	}

	private static string o__dup102130(TimeSpan P_0)
	{
		double totalMinutes = P_0.TotalMinutes;
		if (!(totalMinutes < 60.0))
		{
			if (totalMinutes < 1440.0)
			{
				return (P_0.Minutes == 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxn(), P_0.Hours) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxj(), (int)P_0.TotalHours, P_0.Minutes);
			}
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxJ(), (int)Math.Round(P_0.TotalDays));
		}
		return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxb(), (int)Math.Ceiling(P_0.TotalMinutes));
	}

	private static IReadOnlyList<o> W__dup102272()
	{
		IReadOnlyList<o> readOnlyList = k__dup102275();
		foreach (o item in readOnlyList)
		{
			E__dup102270(item.QcH);
		}
		return readOnlyList;
	}

	private static IReadOnlyList<o> k__dup102275()
	{
		int processId = Environment.ProcessId;
		Dictionary<string, o> dictionary = new Dictionary<string, o>(StringComparer.OrdinalIgnoreCase);
		Process[] processes = Process.GetProcesses();
		foreach (Process process in processes)
		{
			using (process)
			{
				try
				{
					if (process.Id == processId || process.MainWindowHandle == 0 || string.IsNullOrEmpty(process.MainWindowTitle))
					{
						continue;
					}
					string text = global::R.RW.o(process.ProcessName);
					if (dictionary.ContainsKey(text) || vnX.Contains(text))
					{
						continue;
					}
					string text2 = null;
					string text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					try
					{
						text2 = process.MainModule?.FileName;
						if (text2 != null)
						{
							FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text2);
							text3 = (versionInfo.FileDescription ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Trim();
							if (text3.Length == 0)
							{
								text3 = (versionInfo.ProductName ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Trim();
							}
							if (text3.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KK(), StringComparison.Ordinal))
							{
								text3 = process.MainWindowTitle.Trim();
							}
						}
					}
					catch (Exception)
					{
					}
					dictionary[text] = new o(text, (text3.Length > 0) ? text3 : process.ProcessName, text2);
				}
				catch (InvalidOperationException)
				{
				}
			}
		}
		List<o> list = new List<o>();
		list.AddRange(dictionary.Values.OrderBy((o P_0) => P_0.R(), StringComparer.CurrentCultureIgnoreCase));
		return new _003C_003Ez__ReadOnlyList<o>(list);
	}

	private static (string Name, ImageSource? Icon) o__dup102131(string P_0, IReadOnlyList<o> P_1)
	{
		o o2 = P_1.FirstOrDefault((o o3) => string.Equals(o3.v(), P_0, StringComparison.OrdinalIgnoreCase));
		if ((object)o2 == null)
		{
			return (Name: (P_0.Length == 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxm()) : P_0, Icon: null);
		}
		return (Name: o2.R(), Icon: E__dup102270(o2.QcH));
	}

	private static ImageSource? E__dup102270(string? P_0)
	{
		if (P_0 == null)
		{
			return null;
		}
		lock (vnk)
		{
			if (vnk.TryGetValue(P_0, out ImageSource value))
			{
				return value;
			}
		}
		ImageSource imageSource = null;
		try
		{
			using Icon icon = Icon.ExtractAssociatedIcon(P_0);
			if (icon != null)
			{
				imageSource = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				imageSource.Freeze();
			}
		}
		catch (Exception)
		{
			imageSource = null;
		}
		lock (vnk)
		{
			vnk[P_0] = imageSource;
			return imageSource;
		}
	}

	private static void v__dup102230(Action<string> P_0)
	{
		Wa CS_0024_003C_003E8__locals47 = new Wa();
		CS_0024_003C_003E8__locals47.Qgp = P_0;
		vjh?.Close();
		CS_0024_003C_003E8__locals47.Qgx = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFY()),
			Width = 396.0,
			Height = 520.0,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		vjh = CS_0024_003C_003E8__locals47.Qgx;
		CS_0024_003C_003E8__locals47.Qgg = o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 356.0);
		CS_0024_003C_003E8__locals47.Qgg.FontSize = 14.0;
		CS_0024_003C_003E8__locals47.Qgg.Padding = new Thickness(10.0, 8.0, 10.0, 8.0);
		CS_0024_003C_003E8__locals47.Qgt = o__dup102174(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxz()), vnH, 11.5);
		CS_0024_003C_003E8__locals47.Qgt.Margin = new Thickness(2.0, 8.0, 0.0, 6.0);
		CS_0024_003C_003E8__locals47.Qgt.TextWrapping = TextWrapping.Wrap;
		CS_0024_003C_003E8__locals47.Qga = new ListBox
		{
			Background = System.Windows.Media.Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 13.0,
			Height = 320.0
		};
		ScrollViewer.SetHorizontalScrollBarVisibility(CS_0024_003C_003E8__locals47.Qga, ScrollBarVisibility.Disabled);
		CS_0024_003C_003E8__locals47.Qge = Array.Empty<o>();
		CS_0024_003C_003E8__locals47.Qgg.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals47.o();
		};
		CS_0024_003C_003E8__locals47.Qgg.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals47.o((CS_0024_003C_003E8__locals47.Qga.Items.Count > 0) ? ((string)((ListBoxItem)CS_0024_003C_003E8__locals47.Qga.Items[0]).Tag) : global::R.RW.o(CS_0024_003C_003E8__locals47.Qgg.Text));
			}
			else if (e2.Key == Key.Down && CS_0024_003C_003E8__locals47.Qga.Items.Count > 0)
			{
				CS_0024_003C_003E8__locals47.Qga.SelectedIndex = 0;
				((ListBoxItem)CS_0024_003C_003E8__locals47.Qga.Items[0]).Focus();
			}
		};
		Button element = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFV(), () =>
		{
			CS_0024_003C_003E8__locals47.Qgx.Close();
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		stackPanel.Children.Add(element);
		StackPanel stackPanel2 = new StackPanel
		{
			Background = System.Windows.Media.Brushes.Transparent,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxG()),
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 16.0,
					FontWeight = FontWeights.SemiBold,
					Padding = new Thickness(2.0, 0.0, 0.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxP()),
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 11.5,
					Margin = new Thickness(0.0, 2.0, 0.0, 12.0)
				}
			}
		};
		stackPanel2.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals47.Qgx.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		o__dup102217(CS_0024_003C_003E8__locals47.Qgx, new StackPanel
		{
			Margin = new Thickness(20.0),
			Children = 
			{
				(UIElement)stackPanel2,
				(UIElement)CS_0024_003C_003E8__locals47.Qgg,
				(UIElement)CS_0024_003C_003E8__locals47.Qgt,
				(UIElement)CS_0024_003C_003E8__locals47.Qga,
				(UIElement)stackPanel
			}
		}, 18.0, false, false);
		CS_0024_003C_003E8__locals47.Qgx.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals47.Qgx.Close();
			}
		};
		CS_0024_003C_003E8__locals47.Qgx.Closed += delegate
		{
			if (vjh == CS_0024_003C_003E8__locals47.Qgx)
			{
				vjh = null;
			}
		};
		CS_0024_003C_003E8__locals47.Qgx.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals47.Qgx);
		};
		CS_0024_003C_003E8__locals47.Qgx.Loaded += delegate
		{
			CS_0024_003C_003E8__locals47.Qgg.Focus();
			o__dup102163(CS_0024_003C_003E8__locals47.Qgx.Dispatcher, W__dup102272, (IReadOnlyList<o> qge) =>
			{
				CS_0024_003C_003E8__locals47.Qge = qge;
				vnB = qge;
				CS_0024_003C_003E8__locals47.o();
			}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyC(), () =>
			{
				string Qgf = CS_0024_003C_003E8__locals47.Qgg.Text.Trim();
				CS_0024_003C_003E8__locals47.Qga.Items.Clear();
				foreach (o item in CS_0024_003C_003E8__locals47.Qge.Where((o o2) => Qgf.Length == 0 || o2.R().Contains(Qgf, StringComparison.CurrentCultureIgnoreCase) || o2.v().Contains(Qgf, StringComparison.OrdinalIgnoreCase)))
				{
					CS_0024_003C_003E8__locals47.Qga.Items.Add(CS_0024_003C_003E8__locals47.o(item));
				}
				TextBlock textBlock = CS_0024_003C_003E8__locals47.Qgt;
				string text = ((CS_0024_003C_003E8__locals47.Qga.Items.Count > 0) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyz()) : ((Qgf.Length > 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vym(), global::R.RW.o(Qgf)) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyJ())));
				textBlock.Text = text;
			});
		};
		E__dup102271(CS_0024_003C_003E8__locals47.Qgx);
	}

	private static string B__dup102277()
	{
		AssemblyInformationalVersionAttribute? customAttribute = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>();
		object obj;
		if (customAttribute == null)
		{
			obj = null;
		}
		else
		{
			string informationalVersion = customAttribute.InformationalVersion;
			obj = ((informationalVersion != null) ? informationalVersion.Split('+')[0] : null);
		}
		if (obj == null)
		{
			obj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpo();
		}
		return (string)obj;
	}

	private static Grid X__dup102279()
	{
		Button Qgy = null;
		Qgy = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpv(), () =>
		{
			string text = kO.Q();
			if (text == null)
			{
				o__dup102135(Qgy, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpv(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrk()));
			}
			else
			{
				o__dup102135(Qgy, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrB()));
				try
				{
					Process.Start(new ProcessStartInfo(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.n(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.J() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m())
					{
						UseShellExecute = true
					});
				}
				catch (Exception ex)
				{
					global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrX() + ex.Message);
				}
				e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrZ() + Uri.EscapeDataString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrN() + B__dup102277()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IE() + Uri.EscapeDataString(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrl()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrC() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrM()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + System.IO.Path.GetFileName(text)));
			}
		});
		return o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpQ(), Qgy, true);
	}

	private static void o__dup102132(StackPanel P_0, Nk P_1)
	{
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpE()));
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ow() + B__dup102277(), vnO, 13.0, FontWeights.SemiBold));
		TextBlock publisherBlock = o__dup102174("Publisher: KESAV-DEV", vnH, 12.0);
		publisherBlock.Margin = new Thickness(0.0, 2.0, 0.0, 0.0);
		stackPanel.Children.Add(publisherBlock);
		P_0.Children.Add(stackPanel);
	}

	private static string o__dup102133(int? P_0, string P_1)
	{
		bool flag = P_1.Length > 0;
		if (!P_0.HasValue)
		{
			if (flag)
			{
				return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpA(), P_1);
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpd());
		}
		if (P_0 == 1)
		{
			if (flag)
			{
				return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpO(), P_1);
			}
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpH());
		}
		if (flag)
		{
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpU(), P_0, P_1);
		}
		return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpc(), P_0);
	}

	private static Button o__dup102134(Nk P_0)
	{
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Jb(), () =>
		{
			e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BG());
			P_0.l()();
		});
		button.Background = vnU;
		button.Foreground = vnc;
		button.FontWeight = FontWeights.SemiBold;
		button.Template = U__dup102316();
		return button;
	}

	private static void o__dup102135(Button P_0, string P_1, string P_2)
	{
		P_0.Content = P_2;
		DispatcherTimer Qao = new DispatcherTimer
		{
			Interval = vnN
		};
		Qao.Tick += delegate
		{
			Qao.Stop();
			P_0.Content = Zm.v__dup100570(P_1);
		};
		Qao.Start();
	}

	private static void v__dup102231(StackPanel P_0, global::W.WI P_1, Action<Func<global::W.WI, global::W.WI>> P_2)
	{
		Wc CS_0024_003C_003E8__locals30 = new Wc();
		CS_0024_003C_003E8__locals30.QaE = P_2;
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vph()));
		CS_0024_003C_003E8__locals30.QaQ = new List<FrameworkElement>();
		Grid grid = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpu(), P_1.u(), (bool flag) =>
		{
			CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.D(flag);
				return wI;
			});
			CS_0024_003C_003E8__locals30.o(flag);
			return flag;
		});
		CS_0024_003C_003E8__locals30.QaW = grid.Children.OfType<NZ>().First();
		Grid grid2 = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpK(), P_1.S(), (bool flag) =>
		{
			CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.F(flag);
				return wI;
			});
			return flag;
		});
		P_0.Children.Add(o__dup102138(grid, grid2));
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpV()));
		Grid[] array = new Grid[4]
		{
			o__dup102136(AgentKind.Claude, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vps(), P_1.RA(), () =>
			{
				if (!CS_0024_003C_003E8__locals30.QaW.o())
				{
					CS_0024_003C_003E8__locals30.QaW.o(true, true);
					CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.D(true);
						return wI;
					});
					CS_0024_003C_003E8__locals30.o(true);
				}
			}),
			o__dup102136(AgentKind.Codex, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpY(), P_1.RA(), () =>
			{
				if (!CS_0024_003C_003E8__locals30.QaW.o())
				{
					CS_0024_003C_003E8__locals30.QaW.o(true, true);
					CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.D(true);
						return wI;
					});
					CS_0024_003C_003E8__locals30.o(true);
				}
			}),
			o__dup102136(AgentKind.Antigravity, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpL(), P_1.RA(), () =>
			{
				if (!CS_0024_003C_003E8__locals30.QaW.o())
				{
					CS_0024_003C_003E8__locals30.QaW.o(true, true);
					CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.D(true);
						return wI;
					});
					CS_0024_003C_003E8__locals30.o(true);
				}
			}),
			o__dup102136(AgentKind.Hermes, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.rm(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpy(), P_1.RA(), () =>
			{
				if (!CS_0024_003C_003E8__locals30.QaW.o())
				{
					CS_0024_003C_003E8__locals30.QaW.o(true, true);
					CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.D(true);
						return wI;
					});
					CS_0024_003C_003E8__locals30.o(true);
				}
			})
		};
		UIElementCollection children = P_0.Children;
		UIElement[] rows = array;
		children.Add(o__dup102138(rows));
		CS_0024_003C_003E8__locals30.QaQ.Add(grid2);
		CS_0024_003C_003E8__locals30.QaQ.AddRange(array);
		CS_0024_003C_003E8__locals30.o(P_1.u());
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpr(), vnH, 11.5);
		textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		P_0.Children.Add(textBlock);
		v__dup102241(P_0, P_1, CS_0024_003C_003E8__locals30.QaE, () =>
		{
			if (!CS_0024_003C_003E8__locals30.QaW.o())
			{
				CS_0024_003C_003E8__locals30.QaW.o(true, true);
				CS_0024_003C_003E8__locals30.QaE((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.D(true);
					return wI;
				});
				CS_0024_003C_003E8__locals30.o(true);
			}
		});
	}

	private static Grid o__dup102136(AgentKind P_0, string P_1, string P_2, int P_3, Action P_4)
	{
		Wu CS_0024_003C_003E8__locals28 = new Wu();
		CS_0024_003C_003E8__locals28.QaN = P_0;
		CS_0024_003C_003E8__locals28.Qal = P_3;
		CS_0024_003C_003E8__locals28.QaC = P_4;
		CS_0024_003C_003E8__locals28.QaZ = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		CS_0024_003C_003E8__locals28.QaZ.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals28.QaZ.MaxWidth = 230.0;
		CS_0024_003C_003E8__locals28.QaZ.VerticalAlignment = VerticalAlignment.Center;
		CS_0024_003C_003E8__locals28.QaX = null;
		CS_0024_003C_003E8__locals28.QaX = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpT(), () =>
		{
			CS_0024_003C_003E8__locals28.QaX.IsEnabled = false;
			o__dup102163(CS_0024_003C_003E8__locals28.QaZ.Dispatcher, () =>
			{
				bool flag = WG.R__dup100048(CS_0024_003C_003E8__locals28.QaN);
				bool item;
				string item2;
				if (flag)
				{
					(item, item2) = WG.Q__dup100050(CS_0024_003C_003E8__locals28.QaN);
				}
				else
				{
					(item, item2) = WG.o__dup100043(CS_0024_003C_003E8__locals28.QaN, CS_0024_003C_003E8__locals28.Qal);
				}
				return (Connected: flag, Ok: item, Message: item2, Now: WG.R__dup100048(CS_0024_003C_003E8__locals28.QaN), Present: WG.v__dup100046(CS_0024_003C_003E8__locals28.QaN));
			}, ((bool Connected, bool Ok, string Message, bool Now, bool Present) done) =>
			{
				CS_0024_003C_003E8__locals28.o(done.Now, done.Present);
				if (!done.Ok)
				{
					CS_0024_003C_003E8__locals28.QaZ.Text = Zm.v__dup100570(done.Message);
				}
				else if (!done.Connected)
				{
					CS_0024_003C_003E8__locals28.QaC();
					if (CS_0024_003C_003E8__locals28.QaN == AgentKind.Codex)
					{
						o__dup102098(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					}
				}
			}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vre(), () =>
			{
				CS_0024_003C_003E8__locals28.QaX.IsEnabled = true;
			});
		});
		CS_0024_003C_003E8__locals28.QaX.IsEnabled = false;
		CS_0024_003C_003E8__locals28.QaZ.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpq());
		CS_0024_003C_003E8__locals28.o();
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(CS_0024_003C_003E8__locals28.QaX);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals28.QaZ);
		string text = WG.o__dup100040(CS_0024_003C_003E8__locals28.QaN);
		return o__dup102139(P_1, Zm.v__dup100570(P_2) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw() + text, stackPanel, true);
	}

	private static Border o__dup102137(Border P_0)
	{
		P_0.Margin = new Thickness(0.0, 18.0, 0.0, 0.0);
		return P_0;
	}

	private static Border o__dup102138(params UIElement[] rows)
	{
		StackPanel stackPanel = new StackPanel();
		for (int num = 0; num < rows.Length; num++)
		{
			if (num > 0)
			{
				Border border = new Border
				{
					Height = 1.0,
					Background = vnf
				};
				border.SetBinding(UIElement.VisibilityProperty, new Binding(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpi())
				{
					Source = rows[num],
					Mode = BindingMode.OneWay
				});
				stackPanel.Children.Add(border);
			}
			stackPanel.Children.Add(rows[num]);
		}
		return new Border
		{
			BorderBrush = vnf,
			BorderThickness = new Thickness(0.0, 1.0, 0.0, 1.0),
			Child = stackPanel
		};
	}

	private static Grid o__dup102139(string P_0, string P_1, UIElement P_2, bool P_3 = true)
	{
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 14.0),
			Opacity = (P_3 ? 1.0 : 0.5)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 24.0, 0.0)
		};
		stackPanel.Children.Add(o__dup102174(P_0, vnO, 14.0, FontWeights.SemiBold));
		if (P_1.Length > 0)
		{
			TextBlock textBlock = o__dup102174(P_1, vnH, 12.0);
			textBlock.Margin = new Thickness(0.0, 3.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock);
		}
		grid.Children.Add(stackPanel);
		Grid.SetColumn(P_2, 1);
		grid.Children.Add(P_2);
		o__dup102140(grid, stackPanel, P_2);
		o__dup102197(P_0, P_1, grid);
		return grid;
	}

	private static void o__dup102140(Grid P_0, FrameworkElement P_1, UIElement P_2)
	{
		X CS_0024_003C_003E8__locals36 = new X();
		CS_0024_003C_003E8__locals36.QWV = P_2;
		CS_0024_003C_003E8__locals36.QWs = P_0;
		CS_0024_003C_003E8__locals36.QWy = P_1;
		CS_0024_003C_003E8__locals36.QWL = false;
		CS_0024_003C_003E8__locals36.QWK = CS_0024_003C_003E8__locals36.QWV as FrameworkElement;
		CS_0024_003C_003E8__locals36.QWr = CS_0024_003C_003E8__locals36.QWK?.HorizontalAlignment ?? HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals36.QWY = CS_0024_003C_003E8__locals36.QWK?.Margin ?? default(Thickness);
		CS_0024_003C_003E8__locals36.QWS = ((CS_0024_003C_003E8__locals36.QWK == null) ? Array.Empty<(FrameworkElement, double)>() : (from frameworkElement in o__dup102143(CS_0024_003C_003E8__locals36.QWK)
			select (Part: frameworkElement, Width: frameworkElement.Width)).ToArray());
		CS_0024_003C_003E8__locals36.QWs.SizeChanged += (object obj, SizeChangedEventArgs e2) =>
		{
			if (e2.WidthChanged && !(CS_0024_003C_003E8__locals36.QWs.ActualWidth <= 0.0))
			{
				bool flag = CS_0024_003C_003E8__locals36.QWs.ActualWidth < CS_0024_003C_003E8__locals36.o() + 24.0 + 220.0;
				(FrameworkElement, double)[] array = CS_0024_003C_003E8__locals36.QWS;
				for (int num = 0; num < array.Length; num++)
				{
					(FrameworkElement, double) tuple = array[num];
					FrameworkElement item = tuple.Item1;
					double item2 = tuple.Item2;
					item.Width = (flag ? Math.Min(item2, CS_0024_003C_003E8__locals36.QWs.ActualWidth - CS_0024_003C_003E8__locals36.QWY.Left - CS_0024_003C_003E8__locals36.QWY.Right) : item2);
				}
				if (flag != CS_0024_003C_003E8__locals36.QWL)
				{
					CS_0024_003C_003E8__locals36.QWL = flag;
					Grid.SetRow(CS_0024_003C_003E8__locals36.QWV, flag ? 1 : 0);
					Grid.SetColumn(CS_0024_003C_003E8__locals36.QWV, (!flag) ? 1 : 0);
					Grid.SetColumnSpan(CS_0024_003C_003E8__locals36.QWy, (!flag) ? 1 : 2);
					CS_0024_003C_003E8__locals36.QWy.Margin = new Thickness(0.0, 0.0, (!flag) ? 24 : 0, 0.0);
					if (CS_0024_003C_003E8__locals36.QWK != null)
					{
						CS_0024_003C_003E8__locals36.QWK.HorizontalAlignment = ((!flag) ? CS_0024_003C_003E8__locals36.QWr : HorizontalAlignment.Left);
						CS_0024_003C_003E8__locals36.QWK.Margin = (flag ? new Thickness(CS_0024_003C_003E8__locals36.QWY.Left, CS_0024_003C_003E8__locals36.QWY.Top + 10.0, CS_0024_003C_003E8__locals36.QWY.Right, CS_0024_003C_003E8__locals36.QWY.Bottom) : CS_0024_003C_003E8__locals36.QWY);
					}
				}
			}
		};
	}

	private static Grid o__dup102141(TextBlock P_0, FrameworkElement P_1)
	{
		Grid grid = new Grid
		{
			Margin = new Thickness(16.0, 10.0, 16.0, 12.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			},
			RowDefinitions = 
			{
				new RowDefinition
				{
					Height = GridLength.Auto
				},
				new RowDefinition
				{
					Height = GridLength.Auto
				}
			}
		};
		P_0.TextWrapping = TextWrapping.Wrap;
		P_0.VerticalAlignment = VerticalAlignment.Center;
		P_0.Margin = new Thickness(0.0, 0.0, 12.0, 0.0);
		grid.Children.Add(P_0);
		grid.Children.Add(P_1);
		bool? QWT = null;
		grid.SizeChanged += (object obj, SizeChangedEventArgs e2) =>
		{
			bool flag = e2.NewSize.Width < 440.0;
			if (flag != QWT)
			{
				QWT = flag;
				Grid.SetColumnSpan(P_0, (!flag) ? 1 : 2);
				P_0.Margin = new Thickness(0.0, 0.0, (!flag) ? 12 : 0, 0.0);
				Grid.SetRow(P_1, flag ? 1 : 0);
				Grid.SetColumn(P_1, (!flag) ? 1 : 0);
				P_1.HorizontalAlignment = ((!flag) ? HorizontalAlignment.Stretch : HorizontalAlignment.Left);
				P_1.Margin = new Thickness(0.0, flag ? 10 : 0, 0.0, 0.0);
			}
		};
		Grid.SetColumn(P_1, 1);
		return grid;
	}

	private static Border o__dup102142(params string[] lines)
	{
		TextBox textBox = new TextBox
		{
			Text = string.Join(Environment.NewLine, lines),
			IsReadOnly = true,
			BorderThickness = new Thickness(0.0),
			Background = System.Windows.Media.Brushes.Transparent,
			Foreground = vnH,
			FontFamily = vJD,
			FontSize = 11.5,
			TextWrapping = TextWrapping.Wrap,
			CaretBrush = vnO
		};
		textBox.Resources[System.Windows.SystemColors.HighlightBrushKey] = vJC;
		return new Border
		{
			Background = vnA,
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(10.0, 8.0, 10.0, 8.0),
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0),
			Child = textBox
		};
	}

	private static IEnumerable<FrameworkElement> o__dup102143(FrameworkElement P_0)
	{
		if (P_0.Tag is string text && text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpJ() && !double.IsNaN(P_0.Width))
		{
			yield return P_0;
		}
		foreach (FrameworkElement item in LogicalTreeHelper.GetChildren(P_0).OfType<FrameworkElement>())
		{
			foreach (FrameworkElement item2 in o__dup102143(item))
			{
				yield return item2;
			}
		}
	}

	private static void o__dup102144(FrameworkElement? P_0, bool P_1)
	{
		if (P_0 != null)
		{
			P_0.IsEnabled = P_1;
			P_0.Opacity = (P_1 ? 1.0 : 0.45);
		}
	}

	private static Border o__dup102145(string P_0, bool P_1)
	{
		Ellipse element = new Ellipse
		{
			Width = 7.0,
			Height = 7.0,
			Margin = new Thickness(0.0, 0.0, 7.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Fill = (P_1 ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(48, 209, 88)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 184, 46)))
		};
		TextBlock textBlock = o__dup102174(P_0, vnO, 12.0, FontWeights.SemiBold);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		stackPanel.Children.Add(element);
		stackPanel.Children.Add(textBlock);
		return new Border
		{
			Background = vne,
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(12.0),
			Padding = new Thickness(10.0, 4.0, 12.0, 4.0),
			VerticalAlignment = VerticalAlignment.Center,
			Child = stackPanel
		};
	}

	private static Grid o__dup102146(string P_0, string P_1, bool P_2, Func<bool, bool> P_3, bool P_4 = true)
	{
		NZ QWj = new NZ(P_2)
		{
			VerticalAlignment = VerticalAlignment.Center,
			IsEnabled = P_4
		};
		QWj.o((bool flag2) =>
		{
			bool flag = P_3(flag2);
			if (flag != flag2)
			{
				QWj.o(flag, true);
			}
		});
		return o__dup102139(P_0, P_1, QWj, P_4);
	}

	private static bool o__dup102147(DependencyObject P_0, string P_1)
	{
		foreach (DependencyObject item in LogicalTreeHelper.GetChildren(P_0).OfType<DependencyObject>())
		{
			if (item is ToggleButton { Tag: string tag } toggleButton && tag == P_1)
			{
				toggleButton.IsChecked = true;
				return true;
			}
			if (o__dup102147(item, P_1))
			{
				return true;
			}
		}
		return false;
	}

	private static Grid o__dup102148(string P_0, string P_1, IReadOnlyList<(string Key, string Label)> options, string P_3, Action<string> P_4, double P_5 = 300.0)
	{
		return o__dup102139(P_0, P_1, o__dup102149(options, P_3, P_4, P_5), true);
	}

	private static Border o__dup102149(IReadOnlyList<(string Key, string Label)> options, string P_1, Action<string> P_2, double P_3 = 300.0)
	{
		WrapPanel QWz = new WrapPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			MaxWidth = P_3
		};
		List<ToggleButton> QWn = new List<ToggleButton>();
		foreach (var option in options)
		{
			string item = option.Key;
			string item2 = option.Label;
			ToggleButton toggleButton = new ToggleButton
			{
				Content = Zm.v__dup100570(item2),
				IsChecked = (item == P_1),
				Tag = item,
				Padding = new Thickness(12.0, 5.0, 12.0, 5.0),
				Margin = new Thickness(1.0),
				FontFamily = vJM,
				FontSize = 12.5,
				FontWeight = FontWeights.SemiBold,
				Cursor = Cursors.Hand,
				Template = Z__dup102281()
			};
			toggleButton.Checked += (object obj, RoutedEventArgs e2) =>
			{
				ToggleButton toggleButton2 = (ToggleButton)obj;
				foreach (ToggleButton item3 in QWn)
				{
					if (item3 != toggleButton2)
					{
						item3.IsChecked = false;
					}
				}
				P_2((string)toggleButton2.Tag);
			};
			toggleButton.Unchecked += (object obj, RoutedEventArgs e2) =>
			{
				if (QWn.All((ToggleButton toggleButton2) => toggleButton2.IsChecked != true))
				{
					((ToggleButton)obj).IsChecked = true;
				}
			};
			QWn.Add(toggleButton);
			QWz.Children.Add(toggleButton);
		}
		Border QWm = new Border
		{
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(17.0),
			Padding = new Thickness(2.0),
			Child = QWz,
			VerticalAlignment = VerticalAlignment.Center
		};
		QWz.SizeChanged += delegate
		{
			double num = ((QWn.Count > 0) ? (QWn[0].ActualHeight + 2.0) : 0.0);
			QWm.CornerRadius = new CornerRadius((num > 0.0 && QWz.ActualHeight > num * 1.5) ? 14 : 17);
		};
		return QWm;
	}

	private static ControlTemplate Z__dup102281()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb());
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(14.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj());
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory2.SetValue(TextElement.ForegroundProperty, vnH);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(ToggleButton))
		{
			VisualTree = frameworkElementFactory
		};
		MultiTrigger item = new MultiTrigger
		{
			Conditions = 
			{
				new System.Windows.Condition(ToggleButton.IsCheckedProperty, false),
				new System.Windows.Condition(UIElement.IsMouseOverProperty, true)
			},
			Setters = { (SetterBase)new Setter(TextElement.ForegroundProperty, vnO, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj()) }
		};
		controlTemplate.Triggers.Add(item);
		Trigger trigger = new Trigger
		{
			Property = ToggleButton.IsCheckedProperty,
			Value = true
		};
		trigger.Setters.Add(new Setter(Border.BackgroundProperty, vnU, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb()));
		trigger.Setters.Add(new Setter(TextElement.ForegroundProperty, vnc, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj()));
		controlTemplate.Triggers.Add(trigger);
		controlTemplate.Triggers.Add(o__dup102154(ToggleButton.IsCheckedProperty, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj()));
		return controlTemplate;
	}

	private static ComboBox o__dup102150(IReadOnlyList<(string Key, string Label)> options, string P_1, double P_2)
	{
		ComboBox comboBox = new ComboBox
		{
			Width = P_2,
			FontFamily = vJM,
			FontSize = 12.0,
			Foreground = vnO,
			Background = vnA,
			BorderBrush = vnt,
			VerticalAlignment = VerticalAlignment.Center,
			Template = N__dup102283(),
			MaxDropDownHeight = 320.0
		};
		foreach (var (tag, content) in options)
		{
			comboBox.Items.Add(new ComboBoxItem
			{
				Content = content,
				Tag = tag,
				FontFamily = vJM,
				Background = System.Windows.Media.Brushes.Transparent,
				Padding = new Thickness(10.0, 5.0, 10.0, 5.0),
				Template = C__dup102287()
			});
		}
		o__dup102152(comboBox, P_1);
		return comboBox;
	}

	private static string o__dup102151(ComboBox P_0)
	{
		if (!(P_0.SelectedItem is ComboBoxItem { Tag: string tag }))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return tag;
	}

	private static void o__dup102152(ComboBox P_0, string P_1)
	{
		for (int num = 0; num < P_0.Items.Count; num++)
		{
			if (P_0.Items[num] is ComboBoxItem { Tag: string tag } && tag == P_1)
			{
				P_0.SelectedIndex = num;
				return;
			}
		}
		if (P_0.SelectedIndex < 0 && P_0.Items.Count > 0)
		{
			P_0.SelectedIndex = 0;
		}
	}

	private static Grid o__dup102153(string P_0, string P_1, IReadOnlyList<(string Key, string Label)> options, string P_3, Action<string> P_4)
	{
		ComboBox Qkv = new ComboBox
		{
			Width = 200.0,
			FontFamily = vJM,
			FontSize = 12.0,
			Foreground = vnO,
			Background = vnA,
			BorderBrush = vnt,
			VerticalAlignment = VerticalAlignment.Center,
			Template = N__dup102283(),
			MaxDropDownHeight = 320.0
		};
		foreach (var (tag, content) in options)
		{
			Qkv.Items.Add(new ComboBoxItem
			{
				Content = content,
				Tag = tag,
				FontFamily = vJM,
				Background = System.Windows.Media.Brushes.Transparent,
				Padding = new Thickness(10.0, 5.0, 10.0, 5.0),
				Template = C__dup102287()
			});
		}
		Qkv.SelectedIndex = Math.Max(0, options.ToList().FindIndex(((string Key, string Label) tuple2) => tuple2.Key == P_3));
		Qkv.SelectionChanged += delegate
		{
			if (Qkv.SelectedItem is ComboBoxItem { Tag: string tag2 } && tag2 != P_3)
			{
				P_3 = tag2;
				P_4(tag2);
			}
		};
		return o__dup102139(P_0, P_1, Qkv, true);
	}

	private static ControlTemplate N__dup102283()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Grid));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory2.SetValue(Border.CornerRadiusProperty, new CornerRadius(8.0));
		frameworkElementFactory2.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		frameworkElementFactory2.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
		frameworkElementFactory2.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory2.SetValue(Border.PaddingProperty, new Thickness(10.0, 5.0, 28.0, 5.0));
		FrameworkElementFactory frameworkElementFactory3 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory3.SetValue(ContentPresenter.ContentProperty, new TemplateBindingExtension(ComboBox.SelectionBoxItemProperty));
		frameworkElementFactory3.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory2.AppendChild(frameworkElementFactory3);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		frameworkElementFactory.AppendChild(f__dup102307());
		FrameworkElementFactory frameworkElementFactory4 = new FrameworkElementFactory(typeof(ToggleButton));
		frameworkElementFactory4.SetValue(Control.BackgroundProperty, System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory4.SetValue(Control.BorderThicknessProperty, new Thickness(0.0));
		frameworkElementFactory4.SetValue(FrameworkElement.CursorProperty, Cursors.Hand);
		frameworkElementFactory4.SetValue(ToggleButton.IsCheckedProperty, new Binding(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpn())
		{
			RelativeSource = RelativeSource.TemplatedParent,
			Mode = BindingMode.TwoWay
		});
		frameworkElementFactory4.SetValue(Control.TemplateProperty, l__dup102285());
		frameworkElementFactory.AppendChild(frameworkElementFactory4);
		FrameworkElementFactory frameworkElementFactory5 = new FrameworkElementFactory(typeof(Popup));
		frameworkElementFactory5.SetValue(Popup.IsOpenProperty, new Binding(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpn())
		{
			RelativeSource = RelativeSource.TemplatedParent
		});
		frameworkElementFactory5.SetValue(Popup.PlacementProperty, PlacementMode.Bottom);
		frameworkElementFactory5.SetValue(Popup.AllowsTransparencyProperty, true);
		frameworkElementFactory5.SetValue(Popup.StaysOpenProperty, false);
		frameworkElementFactory5.SetValue(Popup.PopupAnimationProperty, PopupAnimation.Fade);
		FrameworkElementFactory frameworkElementFactory6 = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory6.SetValue(Border.BackgroundProperty, o__dup102175(28, 28, 30));
		frameworkElementFactory6.SetValue(Border.BorderBrushProperty, vnd);
		frameworkElementFactory6.SetValue(Border.BorderThicknessProperty, new Thickness(1.0));
		frameworkElementFactory6.SetValue(Border.CornerRadiusProperty, new CornerRadius(8.0));
		frameworkElementFactory6.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 4.0, 0.0, 0.0));
		frameworkElementFactory6.SetValue(FrameworkElement.MinWidthProperty, new TemplateBindingExtension(FrameworkElement.ActualWidthProperty));
		frameworkElementFactory6.SetValue(FrameworkElement.MaxHeightProperty, new TemplateBindingExtension(ComboBox.MaxDropDownHeightProperty));
		FrameworkElementFactory frameworkElementFactory7 = new FrameworkElementFactory(typeof(ScrollViewer));
		frameworkElementFactory7.SetValue(ScrollViewer.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Auto);
		frameworkElementFactory7.SetValue(FrameworkElement.MarginProperty, new Thickness(4.0));
		FrameworkElementFactory child = new FrameworkElementFactory(typeof(ItemsPresenter));
		frameworkElementFactory7.AppendChild(child);
		frameworkElementFactory6.AppendChild(frameworkElementFactory7);
		frameworkElementFactory5.AppendChild(frameworkElementFactory6);
		frameworkElementFactory.AppendChild(frameworkElementFactory5);
		return new ControlTemplate(typeof(ComboBox))
		{
			VisualTree = frameworkElementFactory
		};
	}

	private static ControlTemplate l__dup102285()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, System.Windows.Media.Brushes.Transparent);
		return new ControlTemplate(typeof(ToggleButton))
		{
			VisualTree = frameworkElementFactory
		};
	}

	private static ControlTemplate C__dup102287()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb());
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(6.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj());
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory2.SetValue(TextElement.ForegroundProperty, vnO);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(ComboBoxItem))
		{
			VisualTree = frameworkElementFactory
		};
		Trigger trigger = new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		trigger.Setters.Add(new Setter(Border.BackgroundProperty, vne, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb()));
		controlTemplate.Triggers.Add(trigger);
		Trigger trigger2 = new Trigger
		{
			Property = ListBoxItem.IsSelectedProperty,
			Value = true
		};
		trigger2.Setters.Add(new Setter(Border.BackgroundProperty, vnU, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb()));
		trigger2.Setters.Add(new Setter(TextElement.ForegroundProperty, vnc, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj()));
		controlTemplate.Triggers.Add(trigger2);
		controlTemplate.Triggers.Add(o__dup102154(ListBoxItem.IsSelectedProperty, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj()));
		return controlTemplate;
	}

	private static MultiTrigger o__dup102154(DependencyProperty P_0, string P_1, string P_2)
	{
		return new MultiTrigger
		{
			Conditions = 
			{
				new System.Windows.Condition(P_0, true),
				new System.Windows.Condition(UIElement.IsMouseOverProperty, true)
			},
			Setters = 
			{
				(SetterBase)new Setter(Border.BackgroundProperty, vnh, P_1),
				(SetterBase)new Setter(TextElement.ForegroundProperty, vnI, P_2)
			}
		};
	}

	private static TextBox o__dup102155(string P_0, double P_1 = 200.0)
	{
		TextBox textBox = new TextBox
		{
			Text = P_0,
			Width = P_1,
			Background = vnA,
			Foreground = vnO,
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
			FontFamily = vJM,
			FontSize = 12.0,
			CaretBrush = vnO,
			VerticalAlignment = VerticalAlignment.Center,
			Resources = { [(object)System.Windows.SystemColors.HighlightBrushKey] = vJC }
		};
		Style value = new Style(typeof(Border))
		{
			Setters = { (SetterBase)new Setter(Border.CornerRadiusProperty, new CornerRadius(8.0)) }
		};
		textBox.Resources[typeof(Border)] = value;
		return textBox;
	}

	private static Grid o__dup102156(string P_0, string P_1, string P_2, Action<string> P_3, double P_4 = 220.0, string P_5 = "Save", bool P_6 = false)
	{
		M CS_0024_003C_003E8__locals28 = new M();
		CS_0024_003C_003E8__locals28.QkW = P_3;
		CS_0024_003C_003E8__locals28.Qkk = P_6;
		CS_0024_003C_003E8__locals28.QkQ = o__dup102155(P_2, P_4);
		CS_0024_003C_003E8__locals28.QkE = P_2;
		CS_0024_003C_003E8__locals28.QkB = W__dup102273(P_5);
		CS_0024_003C_003E8__locals28.QkQ.TextChanged += delegate
		{
			o__dup102158(CS_0024_003C_003E8__locals28.QkB, CS_0024_003C_003E8__locals28.QkQ.Text.Trim() != CS_0024_003C_003E8__locals28.QkE);
		};
		CS_0024_003C_003E8__locals28.QkB.Click += delegate
		{
			CS_0024_003C_003E8__locals28.o();
			Keyboard.ClearFocus();
		};
		CS_0024_003C_003E8__locals28.QkQ.LostFocus += delegate
		{
			CS_0024_003C_003E8__locals28.o();
		};
		CS_0024_003C_003E8__locals28.QkQ.LostKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals28.o();
		};
		CS_0024_003C_003E8__locals28.QkQ.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals28.o();
				Keyboard.ClearFocus();
			}
		};
		Q__dup102267(() =>
		{
			string text = CS_0024_003C_003E8__locals28.QkQ.Text.Trim();
			if (!(text == CS_0024_003C_003E8__locals28.QkE))
			{
				CS_0024_003C_003E8__locals28.QkW(text);
				if (CS_0024_003C_003E8__locals28.Qkk)
				{
					CS_0024_003C_003E8__locals28.QkQ.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					CS_0024_003C_003E8__locals28.QkE = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					o__dup102159(CS_0024_003C_003E8__locals28.QkB, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sd());
				}
				else
				{
					CS_0024_003C_003E8__locals28.QkE = text;
					o__dup102159(CS_0024_003C_003E8__locals28.QkB, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
				}
			}
		});
		return o__dup102139(P_0, P_1, o__dup102157(CS_0024_003C_003E8__locals28.QkQ, CS_0024_003C_003E8__locals28.QkB), true);
	}

	private static Button W__dup102273(string P_0 = "Save")
	{
		Button button = v__dup102233(P_0, () =>
		{
		});
		button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		button.MinWidth = 64.0;
		button.Uid = P_0;
		o__dup102158(button, false);
		return button;
	}

	private static Grid o__dup102157(FrameworkElement P_0, Button P_1)
	{
		double num = (double.IsNaN(P_0.Width) ? 220.0 : P_0.Width);
		P_0.Width = double.NaN;
		P_0.MinWidth = Math.Min(num, 90.0);
		P_0.HorizontalAlignment = HorizontalAlignment.Stretch;
		P_1.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
		Grid grid = new Grid
		{
			VerticalAlignment = VerticalAlignment.Center,
			Width = num + P_1.DesiredSize.Width + P_1.Margin.Left,
			Tag = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpJ(),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			},
			Children = { (UIElement)P_0 }
		};
		Grid.SetColumn(P_1, 1);
		grid.Children.Add(P_1);
		return grid;
	}

	private static void o__dup102158(Button P_0, bool P_1)
	{
		if (!(P_0.Tag is DispatcherTimer { IsEnabled: not false }) || P_1)
		{
			P_0.Content = Zm.v__dup100570(string.IsNullOrEmpty(P_0.Uid) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz() : P_0.Uid);
			P_0.IsEnabled = P_1;
			P_0.Opacity = (P_1 ? 1.0 : 0.45);
		}
	}

	private static void o__dup102159(Button P_0, string P_1 = "Saved")
	{
		P_0.Content = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(P_1);
		P_0.IsEnabled = false;
		P_0.Opacity = 1.0;
		object tag = P_0.Tag;
		DispatcherTimer QkX = tag as DispatcherTimer;
		if (QkX == null)
		{
			QkX = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(2L)
			};
			QkX.Tick += delegate
			{
				QkX.Stop();
				o__dup102158(P_0, false);
			};
			P_0.Tag = QkX;
		}
		QkX.Stop();
		QkX.Start();
	}

	private static Grid o__dup102160(string P_0, string P_1, int P_2, int P_3, int P_4, Action<int> P_5, string P_6 = "")
	{
		NR nR = new NR(P_2, P_3, P_4)
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock QkM = o__dup102174(P_2 + P_6, vnO, 12.0);
		QkM.FontFamily = vJD;
		QkM.Width = 56.0;
		QkM.TextAlignment = TextAlignment.Right;
		QkM.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
		QkM.VerticalAlignment = VerticalAlignment.Center;
		int QkC = P_2;
		DispatcherTimer QkN = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(120L)
		};
		QkN.Tick += delegate
		{
			QkN.Stop();
			P_5(QkC);
		};
		nR.o((int num) =>
		{
			QkC = num;
			QkM.Text = num + P_6;
			QkN.Stop();
			QkN.Start();
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(nR);
		stackPanel.Children.Add(QkM);
		return o__dup102139(P_0, P_1, stackPanel, true);
	}

	private static Grid o__dup102161(string P_0, string P_1, int P_2, int P_3, int P_4, Action<int> P_5)
	{
		p CS_0024_003C_003E8__locals32 = new p();
		CS_0024_003C_003E8__locals32.Qke = P_3;
		CS_0024_003C_003E8__locals32.Qkt = P_4;
		CS_0024_003C_003E8__locals32.Qkf = P_5;
		CS_0024_003C_003E8__locals32.Qkg = o__dup102155(P_2.ToString(), 64.0);
		CS_0024_003C_003E8__locals32.Qkg.TextAlignment = TextAlignment.Center;
		CS_0024_003C_003E8__locals32.Qka = P_2;
		CS_0024_003C_003E8__locals32.Qkw = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals32.Qkg.TextChanged += delegate
		{
			o__dup102158(CS_0024_003C_003E8__locals32.Qkw, CS_0024_003C_003E8__locals32.Qkg.Text.Trim() != CS_0024_003C_003E8__locals32.Qka.ToString());
		};
		CS_0024_003C_003E8__locals32.Qkw.Click += delegate
		{
			CS_0024_003C_003E8__locals32.o();
			Keyboard.ClearFocus();
		};
		CS_0024_003C_003E8__locals32.Qkg.LostFocus += delegate
		{
			CS_0024_003C_003E8__locals32.o();
		};
		CS_0024_003C_003E8__locals32.Qkg.LostKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals32.o();
		};
		CS_0024_003C_003E8__locals32.Qkg.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals32.o();
				Keyboard.ClearFocus();
			}
		};
		Q__dup102267(() =>
		{
			if (!int.TryParse(CS_0024_003C_003E8__locals32.Qkg.Text.Trim(), out var result))
			{
				CS_0024_003C_003E8__locals32.Qkg.Text = CS_0024_003C_003E8__locals32.Qka.ToString();
			}
			else
			{
				result = Math.Clamp(result, CS_0024_003C_003E8__locals32.Qke, CS_0024_003C_003E8__locals32.Qkt);
				CS_0024_003C_003E8__locals32.Qkg.Text = result.ToString();
				if (result == CS_0024_003C_003E8__locals32.Qka)
				{
					o__dup102158(CS_0024_003C_003E8__locals32.Qkw, false);
				}
				else
				{
					CS_0024_003C_003E8__locals32.Qka = result;
					CS_0024_003C_003E8__locals32.Qkf(result);
					o__dup102159(CS_0024_003C_003E8__locals32.Qkw, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
				}
			}
		});
		return o__dup102139(P_0, P_1, o__dup102157(CS_0024_003C_003E8__locals32.Qkg, CS_0024_003C_003E8__locals32.Qkw), true);
	}

	private static Grid v__dup102232(string P_0, string P_1, Action<string> P_2)
	{
		g CS_0024_003C_003E8__locals56 = new g();
		CS_0024_003C_003E8__locals56.Qkd = P_1;
		CS_0024_003C_003E8__locals56.Qkc = P_2;
		CS_0024_003C_003E8__locals56.QkI = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpz());
		CS_0024_003C_003E8__locals56.QkA = o__dup102155(CS_0024_003C_003E8__locals56.Qkd, 170.0);
		CS_0024_003C_003E8__locals56.QkA.FontFamily = vJD;
		CS_0024_003C_003E8__locals56.QkA.IsReadOnly = true;
		CS_0024_003C_003E8__locals56.QkA.TextAlignment = TextAlignment.Center;
		CS_0024_003C_003E8__locals56.QkA.Cursor = Cursors.Hand;
		CS_0024_003C_003E8__locals56.QkH = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals56.QkU = CS_0024_003C_003E8__locals56.Qkd;
		CS_0024_003C_003E8__locals56.Qkh = false;
		CS_0024_003C_003E8__locals56.QkO = false;
		CS_0024_003C_003E8__locals56.o();
		CS_0024_003C_003E8__locals56.QkA.GotFocus += delegate
		{
			CS_0024_003C_003E8__locals56.Qkh = true;
			CS_0024_003C_003E8__locals56.QkO = CS_0024_003C_003E8__locals56.Qkd != CS_0024_003C_003E8__locals56.QkU;
			if (!CS_0024_003C_003E8__locals56.QkO)
			{
				CS_0024_003C_003E8__locals56.QkA.Text = CS_0024_003C_003E8__locals56.QkI;
				CS_0024_003C_003E8__locals56.QkA.Foreground = vnO;
			}
		};
		CS_0024_003C_003E8__locals56.QkA.LostFocus += delegate
		{
			CS_0024_003C_003E8__locals56.Qkh = false;
			CS_0024_003C_003E8__locals56.v();
			CS_0024_003C_003E8__locals56.o();
		};
		CS_0024_003C_003E8__locals56.QkH.Click += delegate
		{
			CS_0024_003C_003E8__locals56.v();
			Keyboard.ClearFocus();
		};
		Q__dup102267(() =>
		{
			if (!(CS_0024_003C_003E8__locals56.Qkd == CS_0024_003C_003E8__locals56.QkU))
			{
				CS_0024_003C_003E8__locals56.QkU = CS_0024_003C_003E8__locals56.Qkd;
				CS_0024_003C_003E8__locals56.Qkc(CS_0024_003C_003E8__locals56.Qkd);
				o__dup102159(CS_0024_003C_003E8__locals56.QkH, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
			}
		});
		CS_0024_003C_003E8__locals56.QkA.PreviewKeyUp += delegate
		{
			if (CS_0024_003C_003E8__locals56.Qkh && !CS_0024_003C_003E8__locals56.QkO)
			{
				string text = S__dup102321();
				CS_0024_003C_003E8__locals56.QkA.Text = ((text.Length > 0) ? (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR()) : CS_0024_003C_003E8__locals56.QkI);
			}
		};
		CS_0024_003C_003E8__locals56.QkA.PreviewKeyDown += (object obj, KeyEventArgs e2) =>
		{
			e2.Handled = true;
			Key key = ((e2.Key == Key.System) ? e2.SystemKey : e2.Key);
			if ((key == Key.Back || key == Key.Delete) ? true : false)
			{
				CS_0024_003C_003E8__locals56.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			else if (key == Key.Escape)
			{
				CS_0024_003C_003E8__locals56.Qkd = CS_0024_003C_003E8__locals56.QkU;
				o__dup102158(CS_0024_003C_003E8__locals56.QkH, false);
				Keyboard.ClearFocus();
			}
			else
			{
				string text = S__dup102321();
				if (key == Key.Return && text.Length == 0)
				{
					CS_0024_003C_003E8__locals56.v();
					Keyboard.ClearFocus();
				}
				else
				{
					CS_0024_003C_003E8__locals56.QkO = false;
					if (((uint)(key - 70) <= 1u || (uint)(key - 116) <= 5u) ? true : false)
					{
						CS_0024_003C_003E8__locals56.QkA.Text = ((text.Length > 0) ? (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR()) : CS_0024_003C_003E8__locals56.QkI);
					}
					else if (text.Length == 0)
					{
						CS_0024_003C_003E8__locals56.QkA.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLx());
					}
					else
					{
						string text2 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR() + global::R.RC.R((uint)KeyInterop.VirtualKeyFromKey(key));
						if (!global::R.RC.o(text2, out var _))
						{
							CS_0024_003C_003E8__locals56.QkA.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLp());
						}
						else
						{
							CS_0024_003C_003E8__locals56.o(text2);
						}
					}
				}
			}
		};
		return o__dup102139(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), o__dup102157(CS_0024_003C_003E8__locals56.QkA, CS_0024_003C_003E8__locals56.QkH), true);
	}

	private static Button v__dup102233(string P_0, Action P_1)
	{
		Button button = new Button();
		button.Content = Zm.v__dup100570(P_0);
		button.Padding = new Thickness(14.0, 5.0, 14.0, 5.0);
		button.Background = System.Windows.Media.Brushes.Transparent;
		button.Foreground = vnO;
		button.BorderBrush = vnt;
		button.BorderThickness = new Thickness(1.0);
		button.FontFamily = vJM;
		button.FontSize = 12.5;
		button.FontWeight = FontWeights.SemiBold;
		button.Cursor = Cursors.Hand;
		button.Template = e__dup102301();
		button.VerticalAlignment = VerticalAlignment.Center;
		button.Click += delegate
		{
			P_1();
		};
		return button;
	}

	[SpecialName]
	internal static System.Windows.Media.Brush M__dup102289()
	{
		return vnt;
	}

	private static void v__dup102234(Window P_0)
	{
		ZV.C(new WindowInteropHelper(P_0).Handle);
	}

	private static ImageSource? D__dup102291()
	{
		if (vnS != null)
		{
			return vnS;
		}
		try
		{
			string processPath = Environment.ProcessPath;
			if (processPath == null)
			{
				return null;
			}
			if (ZV.o__dup100936(processPath, 0, out var num, out var num2, 1u) == 0)
			{
				return null;
			}
			nint num3 = ((num != 0) ? num : num2);
			if (num3 != 0)
			{
				vnS = Imaging.CreateBitmapSourceFromHIcon(num3, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				vnS.Freeze();
			}
			if (num != 0)
			{
				ZV.N(num);
			}
			if (num2 != 0)
			{
				ZV.N(num2);
			}
		}
		catch (Exception ex)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vMP() + ex.Message);
		}
		return vnS;
	}

	private static void o__dup102162(global::W.WI P_0)
	{
		XH xH = XH.o(P_0.p(), P_0.g());
		vnM = o__dup102172(xH.R().Red, xH.R().Green, xH.R().Blue, byte.MaxValue);
		vnD = o__dup102172(xH.R().Red, xH.R().Green, xH.R().Blue, 242);
		vna = xH.Q();
		vnU = o__dup102172(xH.E().Red, xH.E().Green, xH.E().Blue, byte.MaxValue);
		global::W.Wa wa = xH.k();
		vnc = o__dup102175(wa.v().o(), wa.v().v(), wa.v().R());
		vnh = o__dup102175(wa.R().o(), wa.R().v(), wa.R().R());
		vnI = o__dup102175(wa.Q().o(), wa.Q().v(), wa.Q().R());
		vnu = o__dup102175(wa.E().o(), wa.E().v(), wa.E().R());
		o__dup102181(System.Windows.Media.Color.FromRgb(xH.E().Red, xH.E().Green, xH.E().Blue));
		vJm = global::W.We.o(P_0.s(), Zn.o__dup100612());
		vnH = (global::W.We.o(P_0.Y(), Zn.v()) ? o__dup102175(222, 219, 211) : o__dup102175(185, 182, 174));
	}

	[SpecialName]
	private static System.Windows.Media.Color F__dup102293()
	{
		if (!(vnM is SolidColorBrush solidColorBrush))
		{
			return Colors.Black;
		}
		return solidColorBrush.Color;
	}

	private static Dispatcher x__dup102295()
	{
		lock (vns)
		{
			if (vnL != null)
			{
				return vnL;
			}
			ManualResetEventSlim QkY = new ManualResetEventSlim();
			Thread thread = new Thread(() =>
			{
				vnL = Dispatcher.CurrentDispatcher;
				vnL.UnhandledException += (object P_0, DispatcherUnhandledExceptionEventArgs P_1) =>
				{
					global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLZ() + P_1.Exception);
					P_1.Handled = true;
				};
				QkY.Set();
				Dispatcher.Run();
			});
			thread.IsBackground = true;
			thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpG();
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
			QkY.Wait();
			return vnL;
		}
	}

	private static void o__dup102163<T>(Dispatcher P_0, Func<T> P_1, Action<T> P_2, string P_3, Action? failed = null)
	{
		o__dup102164(Task.Run(P_1), P_0, P_2, P_3, failed);
	}

	private static void v__dup102235<T>(Dispatcher P_0, Func<T> P_1, Action<T> P_2, string P_3, Action? failed = null)
	{
		TaskCompletionSource<T> QkL = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread(() =>
		{
			try
			{
				QkL.SetResult(P_1());
			}
			catch (Exception exception)
			{
				QkL.SetException(exception);
			}
		});
		thread.IsBackground = true;
		thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpP();
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		o__dup102164(QkL.Task, P_0, P_2, P_3, failed);
	}

	private static void o__dup102164<T>(Task<T> P_0, Dispatcher P_1, Action<T> P_2, string P_3, Action? failed)
	{
		P_0.ContinueWith((Task<T> task) =>
		{
			if (task.IsCompletedSuccessfully)
			{
				P_1.BeginInvoke((Action)(() =>
				{
					P_2(task.Result);
				}));
			}
			else
			{
				global::W.WA.o__dup100001(P_3 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + (task.Exception?.GetBaseException().Message ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLa()));
				if (failed != null)
				{
					P_1.BeginInvoke(failed);
				}
			}
		}, TaskScheduler.Default);
	}

	public static void k__dup102276(string P_0)
	{
		if (vnL == null)
		{
			return;
		}
		vnL.BeginInvoke((Action)(() =>
		{
			Window window = vny;
			if (window != null && window.IsVisible)
			{
				Grid grid = vnw;
				if (grid != null && o__dup102147(grid, P_0))
				{
					return;
				}
			}
			if ((object)vnV != null)
			{
				global::W.WI wI = vnV.Qa();
				wI.W(P_0);
				vnV = wI;
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? tuple = vnY;
			if (tuple.HasValue)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = tuple.GetValueOrDefault();
				global::W.WI wI2 = valueOrDefault.Item1.Qa();
				wI2.W(P_0);
				vnY = (wI2, valueOrDefault.Item2, valueOrDefault.Item3);
			}
		}));
	}

	public static void o__dup102165(IReadOnlyList<global::Q.Qt> P_0)
	{
		if (vnL == null)
		{
			return;
		}
		vnL.BeginInvoke((Action)(() =>
		{
			if ((object)vnV != null)
			{
				global::W.WI wI = vnV.Qa();
				wI.o__dup100312(P_0);
				vnV = wI;
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? tuple = vnY;
			if (tuple.HasValue)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = tuple.GetValueOrDefault();
				global::W.WI wI2 = valueOrDefault.Item1.Qa();
				wI2.o__dup100312(P_0);
				vnY = (wI2, valueOrDefault.Item2, valueOrDefault.Item3);
			}
			vJO?.Invoke();
		}));
	}

	public static void o__dup102166(Func<global::W.WI, global::W.WI> P_0)
	{
		if (vnL == null)
		{
			return;
		}
		vnL.BeginInvoke((Action)(() =>
		{
			if ((object)vnV != null)
			{
				vnV = P_0(vnV);
			}
			(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? tuple = vnY;
			if (tuple.HasValue)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = tuple.GetValueOrDefault();
				vnY = (P_0(valueOrDefault.Item1), valueOrDefault.Item2, valueOrDefault.Item3);
			}
			vJU?.Invoke();
		}));
	}

	public static void v__dup102236(global::W.WI P_0)
	{
		if (vnL == null)
		{
			return;
		}
		int Qkz = Volatile.Read(in vnz);
		vnL.BeginInvoke(DispatcherPriority.Send, (Action)(() =>
		{
			o__dup102195(Qkz);
			if (Qkz >= vnm)
			{
				if ((object)vnV != null)
				{
					vnV = P_0;
				}
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? tuple = vnY;
				if (tuple.HasValue)
				{
					(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) valueOrDefault = tuple.GetValueOrDefault();
					vnY = (P_0, valueOrDefault.Item2, valueOrDefault.Item3);
				}
			}
		}));
	}

	private static Func<global::W.WI, global::W.WI> v__dup102237(Func<global::W.WI, global::W.WI> P_0)
	{
		int QBo = ++vnm;
		return (global::W.WI arg) =>
		{
			try
			{
				return P_0(arg);
			}
			finally
			{
				Volatile.Write(ref vnz, QBo);
			}
		};
	}

	public static void o__dup102167(global::W.WI P_0, Nk P_1, Action<Func<global::W.WI, global::W.WI>> P_2)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			vnY = (P_0, P_1, P_2);
			Window window = vny;
			if (window != null && window.IsVisible && !QUK.HasValue)
			{
				E__dup102271(vny);
			}
			else
			{
				v__dup102238(P_0, P_1, P_2);
			}
		}));
	}

	private static void v__dup102238(global::W.WI P_0, Nk P_1, Action<Func<global::W.WI, global::W.WI>> P_2)
	{
		I CS_0024_003C_003E8__locals53 = new I();
		CS_0024_003C_003E8__locals53.QBk = Stopwatch.StartNew();
		FrameworkElement content = Q__dup102266(P_0, P_1, P_2);
		bool flag = Zm.o__dup100563().E();
		(double, bool, System.Windows.Media.Color, bool) tuple = (vJm, flag, F__dup102293(), vna);
		int qBB;
		if (vny != null)
		{
			(double, bool, System.Windows.Media.Color, bool) tuple2 = tuple;
			(double, bool, System.Windows.Media.Color, bool) tuple3 = vnT;
			qBB = ((tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2 && tuple2.Item3 == tuple3.Item3 && tuple2.Item4 == tuple3.Item4) ? 1 : 0);
		}
		else
		{
			qBB = 0;
		}
		CS_0024_003C_003E8__locals53.QBB = (byte)qBB != 0;
		if (!CS_0024_003C_003E8__locals53.QBB)
		{
			o__dup102168(tuple);
		}
		CS_0024_003C_003E8__locals53.QBE = vny;
		if (!CS_0024_003C_003E8__locals53.QBE.IsVisible)
		{
			Q__dup102265(CS_0024_003C_003E8__locals53.QBE);
		}
		CS_0024_003C_003E8__locals53.QBE.Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpG());
		CS_0024_003C_003E8__locals53.QBE.FlowDirection = (flag ? FlowDirection.RightToLeft : FlowDirection.LeftToRight);
		vnr.Content = content;
		CS_0024_003C_003E8__locals53.QBW = CS_0024_003C_003E8__locals53.QBk.ElapsedMilliseconds;
		if (!CS_0024_003C_003E8__locals53.QBE.IsVisible && !vnb)
		{
			CS_0024_003C_003E8__locals53.QBE.LayoutUpdated += delegate
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				CS_0024_003C_003E8__locals53.QBE.LayoutUpdated -= CS_0024_003C_003E8__locals53.o;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(61, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLe());
				defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals53.QBW);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLt());
				defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals53.QBk.ElapsedMilliseconds);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLw());
				defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals53.QBB);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			};
			if (!vnP && XV.vIV)
			{
				(Zc, float)? tuple4 = R__dup102256(CS_0024_003C_003E8__locals53.QBE);
				if (tuple4.HasValue)
				{
					(Zc, float) valueOrDefault = tuple4.GetValueOrDefault();
					u CS_0024_003C_003E8__locals44 = new u();
					vnP = true;
					CS_0024_003C_003E8__locals44.QBC = ++vJo;
					CS_0024_003C_003E8__locals44.QBM = vnL;
					CS_0024_003C_003E8__locals44.QBl = new DispatcherTimer(DispatcherPriority.Normal, CS_0024_003C_003E8__locals44.QBM)
					{
						Interval = vJv
					};
					CS_0024_003C_003E8__locals44.QBl.Tick += delegate
					{
						CS_0024_003C_003E8__locals44.o();
					};
					CS_0024_003C_003E8__locals44.QBl.Start();
					XV.o__dup102407(valueOrDefault.Item1, valueOrDefault.Item2, () =>
					{
						CS_0024_003C_003E8__locals44.QBM.BeginInvoke((Action)(() =>
						{
							CS_0024_003C_003E8__locals44.QBl.Stop();
							if (vnP && CS_0024_003C_003E8__locals44.QBC == vJo)
							{
								vnP = false;
								Window window = vny;
								if (window != null)
								{
									E__dup102271(window);
								}
							}
						}));
					});
					return;
				}
			}
			if (vnP)
			{
				return;
			}
		}
		CS_0024_003C_003E8__locals53.QBN = vnj;
		if (CS_0024_003C_003E8__locals53.QBN == null)
		{
			E__dup102271(CS_0024_003C_003E8__locals53.QBE);
			return;
		}
		vnj = null;
		CS_0024_003C_003E8__locals53.QBN.Topmost = true;
		CS_0024_003C_003E8__locals53.QBN.IsHitTestVisible = false;
		o__dup102170((DependencyObject)CS_0024_003C_003E8__locals53.QBN);
		CS_0024_003C_003E8__locals53.QBX = false;
		CS_0024_003C_003E8__locals53.QBZ = new DispatcherTimer(DispatcherPriority.Normal)
		{
			Interval = TimeSpan.FromSeconds(1L)
		};
		CS_0024_003C_003E8__locals53.QBZ.Tick += delegate
		{
			CS_0024_003C_003E8__locals53.o();
		};
		CS_0024_003C_003E8__locals53.QBZ.Start();
		CS_0024_003C_003E8__locals53.QBE.ContentRendered += delegate
		{
			CS_0024_003C_003E8__locals53.QBE.Dispatcher.BeginInvoke(DispatcherPriority.Normal, (Action)(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (CS_0024_003C_003E8__locals53.QBX)
				{
					return;
				}
				CS_0024_003C_003E8__locals53.QBX = true;
				CS_0024_003C_003E8__locals53.QBZ.Stop();
				CS_0024_003C_003E8__locals53.QBE.ContentRendered -= CS_0024_003C_003E8__locals53.v;
				try
				{
					if (vny == CS_0024_003C_003E8__locals53.QBE)
					{
						E__dup102271(CS_0024_003C_003E8__locals53.QBE);
					}
				}
				catch (InvalidOperationException ex)
				{
					global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLf() + ex.Message);
				}
				finally
				{
					vnq = true;
					try
					{
						if (vny != CS_0024_003C_003E8__locals53.QBN)
						{
							CS_0024_003C_003E8__locals53.QBN.Close();
						}
					}
					catch (InvalidOperationException ex2)
					{
						global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLA() + ex2.Message);
					}
					finally
					{
						vnq = false;
					}
				}
			}));
		};
		CS_0024_003C_003E8__locals53.QBE.ShowActivated = false;
		CS_0024_003C_003E8__locals53.QBE.Show();
	}

	private static (Zc Rect, float Radius)? R__dup102256(Window window)
	{
		if (window.WindowState != WindowState.Normal)
		{
			return null;
		}
		nint num = new WindowInteropHelper(window).EnsureHandle();
		if (num == 0)
		{
			return null;
		}
		Rect workArea = SystemParameters.WorkArea;
		if (window.WindowStartupLocation == WindowStartupLocation.CenterScreen || double.IsNaN(window.Left) || double.IsNaN(window.Top))
		{
			window.WindowStartupLocation = WindowStartupLocation.Manual;
			window.Left = workArea.Left + (workArea.Width - window.Width) / 2.0;
			window.Top = workArea.Top + (workArea.Height - window.Height) / 2.0;
		}
		double num2 = (double)ZV.E__dup100986(num) / 96.0;
		double num3 = (I__dup102319() ? 0.0 : 10.0);
		return (new Zc
		{
			vrd = (int)Math.Round((window.Left + num3) * num2),
			vrO = (int)Math.Round((window.Top + num3) * num2),
			vrH = (int)Math.Round((window.Left + window.Width - num3) * num2),
			vrU = (int)Math.Round((window.Top + window.Height - num3) * num2)
		}, (float)(16.0 * num2));
	}

	private static (string Key, string Label)[] B__dup102278(string P_0)
	{
		List<(string, string)> list = new List<(string, string)> { (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgo()) };
		foreach (Zu item in ZV.E__dup100987())
		{
			Zu monitor = item;
			string text = ZV.v__dup100971(in monitor);
			if (text.Length > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				defaultInterpolatedStringHandler.AppendFormatted(X__dup102280(text));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.a());
				defaultInterpolatedStringHandler.AppendFormatted(monitor.vrm.o());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ax());
				defaultInterpolatedStringHandler.AppendFormatted(monitor.vrm.v());
				list.Add((text, defaultInterpolatedStringHandler.ToStringAndClear()));
			}
		}
		if (P_0.Length > 0 && !list.Any(((string Key, string Label) tuple) => tuple.Key == P_0))
		{
			list.Add((P_0, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgv(), X__dup102280(P_0))));
		}
		return list.ToArray();
	}

	private static string X__dup102280(string P_0)
	{
		int num = P_0.Length - MemoryExtensions.TrimEnd(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgR()).Length;
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgQ();
		object[] array = new object[1];
		string text2;
		if (num <= 0)
		{
			text2 = P_0;
		}
		else
		{
			int num2 = num;
			text2 = P_0.Substring(P_0.Length - num2);
		}
		array[0] = text2;
		return Zm.o__dup100567(text, array);
	}

	private static void Q__dup102265(Window P_0)
	{
		Rect workArea = SystemParameters.WorkArea;
		double num = Math.Max(320.0, workArea.Width - 32.0);
		double num2 = Math.Max(320.0, workArea.Height - 32.0);
		P_0.MinWidth = Math.Min(P_0.MinWidth, num);
		P_0.MinHeight = Math.Min(P_0.MinHeight, num2);
		if (!double.IsNaN(P_0.Width) && P_0.Width > num)
		{
			P_0.Width = num;
		}
		if (!double.IsNaN(P_0.Height) && P_0.Height > num2)
		{
			P_0.Height = num2;
		}
		if (!double.IsNaN(P_0.Left) && !double.IsNaN(P_0.Top) && P_0.WindowStartupLocation != WindowStartupLocation.CenterScreen)
		{
			if (P_0.Left < workArea.Left)
			{
				P_0.Left = workArea.Left;
			}
			if (P_0.Top < workArea.Top)
			{
				P_0.Top = workArea.Top;
			}
			if (P_0.Left + P_0.Width > workArea.Right)
			{
				P_0.Left = Math.Max(workArea.Left, workArea.Right - P_0.Width);
			}
			if (P_0.Top + P_0.Height > workArea.Bottom)
			{
				P_0.Top = Math.Max(workArea.Top, workArea.Bottom - P_0.Height);
			}
		}
	}

	private static void o__dup102168((double Scale, bool RightToLeft, System.Windows.Media.Color Surface, bool Glass) key)
	{
		Window window = vny;
		Window QBF = new Window
		{
			Width = 800.0,
			Height = 740.0,
			MinWidth = 576.0,
			MinHeight = 496.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ShowInTaskbar = true,
			FontFamily = vJM,
			Icon = D__dup102291()
		};
		ContentControl QBx = new ContentControl
		{
			Focusable = false,
			IsTabStop = false
		};
		o__dup102217(QBF, QBx, 16.0, true, false);
		Q__dup102265(QBF);
		QBF.SourceInitialized += delegate
		{
			v__dup102234(QBF);
		};
		QBF.KeyDown += (object P_0, KeyEventArgs P_1) =>
		{
			if (P_1.Key == Key.Escape && !(Keyboard.FocusedElement is TextBox))
			{
				QBF.Close();
			}
		};
		QBF.Closing += (object? _, CancelEventArgs P_1) =>
		{
			if (!vnq)
			{
				P_1.Cancel = true;
				(Zc, float)? tuple = R__dup102256(QBF);
				QBF.Hide();
				if (tuple.HasValue)
				{
					(Zc, float) valueOrDefault = tuple.GetValueOrDefault();
					if (QBF.WindowState == WindowState.Normal)
					{
						XV.o__dup102409(valueOrDefault.Item1, valueOrDefault.Item2);
					}
				}
				d__dup102311();
				QBx.Content = null;
				a__dup102299();
			}
		};
		if (window != null)
		{
			QBF.Left = window.Left;
			QBF.Top = window.Top;
			QBF.WindowStartupLocation = WindowStartupLocation.Manual;
			if (vnb)
			{
				QBF.Width = window.Width;
				QBF.Height = window.Height;
				if (window.WindowState == WindowState.Maximized)
				{
					QBF.WindowState = WindowState.Maximized;
				}
				vnj = window;
			}
			else
			{
				vnq = true;
				try
				{
					window.Close();
				}
				finally
				{
					vnq = false;
				}
			}
		}
		vny = QBF;
		vnr = QBx;
		vnT = key;
	}

	public static void R__dup102257(global::W.WI P_0, Nk P_1, Action<Func<global::W.WI, global::W.WI>> P_2)
	{
		x__dup102295().BeginInvoke(DispatcherPriority.ApplicationIdle, (Action)(() =>
		{
			if (vny != null || QUK.HasValue)
			{
				return;
			}
			try
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				FrameworkElement frameworkElement = Q__dup102266(P_0, P_1, P_2);
				o__dup102168((Scale: vJm, RightToLeft: Zm.o__dup100563().E(), Surface: F__dup102293(), Glass: vna));
				new WindowInteropHelper(vny).EnsureHandle();
				frameworkElement.Measure(new System.Windows.Size(800.0, 740.0));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLd());
				defaultInterpolatedStringHandler.AppendFormatted(stopwatch.ElapsedMilliseconds);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZB());
				global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				a__dup102299();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLO() + ex.Message);
			}
		}));
	}

	private static void g__dup102297()
	{
		if (vny == null)
		{
			return;
		}
		(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? tuple = vnY;
		if (!tuple.HasValue)
		{
			return;
		}
		vnL.BeginInvoke((Action)(() =>
		{
			if (vny != null)
			{
				(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>)? tuple2 = vnY;
				if (tuple2.HasValue && vny.IsVisible)
				{
					d__dup102311();
					(global::W.WI, Nk, Action<Func<global::W.WI, global::W.WI>>) value = vnY.Value;
					global::W.WI item = value.Item1;
					Nk item2 = value.Item2;
					Action<Func<global::W.WI, global::W.WI>> item3 = value.Item3;
					item = vnV ?? item;
					string text = vnn;
					vni = ((text != null) ? new (string, double)?((text, vnJ?.VerticalOffset ?? 0.0)) : (((string, double)?)null));
					vnb = true;
					try
					{
						v__dup102238(item, item2, item3);
					}
					finally
					{
						vnb = false;
						vni = null;
					}
				}
			}
		}));
	}

	[SpecialName]
	[CompilerGenerated]
	public static void o__dup102169(Action? P_0)
	{
		Action action = vJR;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vJR, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void v__dup102239(Action? P_0)
	{
		Action action = vJR;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vJR, value, action2);
		}
		while ((object)action != action2);
	}

	private static void a__dup102299()
	{
		vJE?.Stop();
		vJE = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = vJQ
		};
		vJE.Tick += delegate
		{
			vJE?.Stop();
			vJE = null;
			Window window = vny;
			if (window != null && !window.IsVisible && !vnP)
			{
				vnq = true;
				try
				{
					window.Close();
				}
				finally
				{
					vnq = false;
				}
				vny = null;
				vnr = null;
				vnT = default;
				vnJ = null;
				vnn = null;
				vni = null;
				vnw = null;
				vJO = null;
				vJU = null;
				vJe.Clear();
				vJt.Clear();
				vJA.Clear();
				vJF.Clear();
				vju.Clear();
				lock (vnk)
				{
					vnk.Clear();
				}
				vjI = null;
				vnB = null;
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLN());
				vJR?.Invoke();
			}
		};
		vJE.Start();
	}

	private static void o__dup102170(DependencyObject P_0)
	{
		if (P_0 is NE nE)
		{
			nE.v__dup100153();
			return;
		}
		foreach (DependencyObject item in LogicalTreeHelper.GetChildren(P_0).OfType<DependencyObject>())
		{
			o__dup102170(item);
		}
	}

	private static void E__dup102271(Window P_0)
	{
		P_0.Show();
		if (P_0.WindowState == WindowState.Minimized)
		{
			P_0.WindowState = WindowState.Normal;
		}
		P_0.Topmost = true;
		P_0.Activate();
		P_0.Topmost = false;
		P_0.Focus();
	}

	private static FrameworkElement Q__dup102266(global::W.WI P_0, Nk P_1, Action<Func<global::W.WI, global::W.WI>> P_2)
	{
		Y CS_0024_003C_003E8__locals501 = new Y();
		CS_0024_003C_003E8__locals501.QBd = P_2;
		CS_0024_003C_003E8__locals501.QBO = P_1;
		d__dup102311();
		vJt.Clear();
		CS_0024_003C_003E8__locals501.QBA = P_0;
		vnV = P_0;
		CS_0024_003C_003E8__locals501.QBH = null;
		vnw = null;
		CS_0024_003C_003E8__locals501.QBH = new NE(CS_0024_003C_003E8__locals501.QBA, (string text10) =>
		{
			Grid grid7 = vnw;
			if (grid7 != null)
			{
				o__dup102147(grid7, text10);
			}
		});
		o__dup102162(CS_0024_003C_003E8__locals501.QBA);
		CS_0024_003C_003E8__locals501.QBU = new List<(string, StackPanel)>();
		vJA.Clear();
		StackPanel stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgE());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ()));
		List<(string, string)> list = new List<(string, string)> { (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FN(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFZ())) };
		list.AddRange(Zm.vjg.Select((Zm.o o2) => (Code: o2.v(), Name: o2.R())));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102153(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgW(), list, CS_0024_003C_003E8__locals501.QBA.RU(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.K(text10);
				return wI;
			});
			Zm.o__dup100566(text10);
			g__dup102297();
		}) }));
		o__dup102090(CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgk()), CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		}, g__dup102297);
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgE());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgE()));
		stackPanel.Children.Add(o__dup102138(new UIElement[3]
		{
			v__dup102240(CS_0024_003C_003E8__locals501.QBO),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgB(), CS_0024_003C_003E8__locals501.QBA.R__dup100298(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.o__dup100304(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgZ(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
			{
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgN()),
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgl())
			}), (CS_0024_003C_003E8__locals501.QBA.vl() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RM()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RM() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dj(), (string text10) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.C(text10);
					return wI;
				});
			}, 300.0)
		}));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgC());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgM()));
		Grid grid = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgD(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgF(), CS_0024_003C_003E8__locals501.QBA.RQ(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Y(flag3);
				return wI;
			});
			return flag3;
		});
		CS_0024_003C_003E8__locals501.QBc = grid.Children.OfType<NZ>().First();
		stackPanel.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgx(), CS_0024_003C_003E8__locals501.QBA.Q(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100293(flag3);
				return wI;
			});
			return flag3;
		}), grid, o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgp(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgg(), CS_0024_003C_003E8__locals501.QBA.RE(), (bool flag3) =>
		{
			if (flag3 && !CS_0024_003C_003E8__locals501.QBc.o())
			{
				CS_0024_003C_003E8__locals501.QBc.o(true, true);
			}
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.L(flag3);
				wI.Y(wI2.RQ() | flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vga(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vge(), CS_0024_003C_003E8__locals501.QBA.RW(), (bool flag3) =>
		{
			if (flag3 && !CS_0024_003C_003E8__locals501.QBc.o())
			{
				CS_0024_003C_003E8__locals501.QBc.o(true, true);
			}
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.y(flag3);
				wI.Y(wI2.RQ() | flag3);
				return wI;
			});
			return flag3;
		}), R__dup102258(CS_0024_003C_003E8__locals501.QBO)));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgC());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgt()));
		CS_0024_003C_003E8__locals501.QBh = o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nF(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgw(), CS_0024_003C_003E8__locals501.QBA.Rk(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.r(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA.RB(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.T(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.np(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA.RX(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.q(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA.RZ(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.i(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgA(), CS_0024_003C_003E8__locals501.QBA.RN(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.b(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgO(), CS_0024_003C_003E8__locals501.QBA.Rl(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.j(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgU(), CS_0024_003C_003E8__locals501.QBA.RC(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.n(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgh(), CS_0024_003C_003E8__locals501.QBA.RM(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.J(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgu(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[3]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBw()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBd()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nu())
		}), global::R.Ra.o(global::R.Ra.o(CS_0024_003C_003E8__locals501.QBA.RD())), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.I(text10);
				return wI;
			});
		}, 300.0));
		stackPanel.Children.Add(CS_0024_003C_003E8__locals501.QBh);
		o__dup102144((FrameworkElement?)CS_0024_003C_003E8__locals501.QBh, CS_0024_003C_003E8__locals501.QBA.RQ());
		CS_0024_003C_003E8__locals501.QBc.o((bool flag3) =>
		{
			o__dup102144((FrameworkElement?)CS_0024_003C_003E8__locals501.QBh, flag3);
		});
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS()));
		(string, string)[] options = new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgK(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgK())
		};
		Grid grid2 = o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgs(), CS_0024_003C_003E8__locals501.QBA.a(), 0, 100, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.v__dup100295(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
		grid2.Visibility = ((!XH.R(CS_0024_003C_003E8__locals501.QBA.p())) ? Visibility.Collapsed : Visibility.Visible);
		CS_0024_003C_003E8__locals501.QBI = o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgL(), CS_0024_003C_003E8__locals501.QBA.T(), 0, 60, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgy());
		o__dup102144(CS_0024_003C_003E8__locals501.QBI, CS_0024_003C_003E8__locals501.QBA.t() != IslandShape.Notch);
		CS_0024_003C_003E8__locals501.QBu = o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgT(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[3]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Di(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgq()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgi(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgb()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgn())
		}), global::o.T.o__dup203(global::o.T.v__dup206(CS_0024_003C_003E8__locals501.QBA.vX())), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.N(text10);
				return wI;
			});
		}, 300.0);
		o__dup102144(CS_0024_003C_003E8__locals501.QBu, global::o.T.o__dup201(CS_0024_003C_003E8__locals501.QBA.vB()) == IdleFaceKind.Pet);
		stackPanel.Children.Add(o__dup102138(o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgJ(), options, CS_0024_003C_003E8__locals501.QBA.t().ToString(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100308(Enum.Parse<IslandShape>(text10));
				return wI;
			});
			o__dup102144(CS_0024_003C_003E8__locals501.QBI, text10 != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgK());
		}, 300.0), CS_0024_003C_003E8__locals501.QBI, o__dup102153(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgm(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgz(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[9]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dq(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgG())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgP(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vao())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vav(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaR())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaQ(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mg())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaE(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaW())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vak(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaB(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaX())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaZ(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaN())),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.val(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaC()))
		}), global::o.T.o__dup202(global::o.T.o__dup201(CS_0024_003C_003E8__locals501.QBA.vB())), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(text10);
				return wI;
			});
			o__dup102144(CS_0024_003C_003E8__locals501.QBu, global::o.T.o__dup201(text10) == IdleFaceKind.Pet);
		}), CS_0024_003C_003E8__locals501.QBu, o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaM(), CS_0024_003C_003E8__locals501.QBA.f(), 70, 150, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od()), o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaD(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaF(), CS_0024_003C_003E8__locals501.QBA.A(), 80, 130, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.E(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od()), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vax(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[3]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vap()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DL(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.St()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.WA(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vag())
		}), CS_0024_003C_003E8__locals501.QBA.d(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(text10);
				return wI;
			});
		}, 300.0), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaa(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dy(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vae()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vat())
		}), CS_0024_003C_003E8__locals501.QBA.O(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.E(text10);
				return wI;
			});
		}, 300.0), o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaf(), CS_0024_003C_003E8__locals501.QBA.w(), 0, 100, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100301(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od()), o__dup102186(o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FP(), (XU.o__dup102081() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vad() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaA()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaO(), XH.vcV, CS_0024_003C_003E8__locals501.QBA.p(), (string text10) =>
		{
			if (global::E.Ew.o__dup596(text10) && !global::E.Ew.o__dup596((vnV ?? CS_0024_003C_003E8__locals501.QBA).p()) && !o__dup102098(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFV()))
			{
				g__dup102297();
			}
			else
			{
				NB.o(text10);
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.v__dup100294(text10);
					wI.R__dup100300(XH.v(text10) ?? wI2.g());
					return wI;
				});
				g__dup102297();
			}
		}, 460.0)), grid2, o__dup102183(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xo(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaH(), XH.vcs, CS_0024_003C_003E8__locals501.QBA.g(), (string text10) => v__dup102243(CS_0024_003C_003E8__locals501.QBA.p(), text10), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100300(text10);
				return wI;
			});
			g__dup102297();
		})));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaU()));
		vnw = o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vac(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vah()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaI())
		}), global::Q.Qv.v(CS_0024_003C_003E8__locals501.QBA.H()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QQ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.QE(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.W(text10);
				return wI;
			});
		}, 300.0);
		stackPanel.Children.Add(o__dup102138(vnw, o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vau(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaS(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[6]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaK()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dy(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vae()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.no(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaV()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vas()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaY()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaL())
		}), global::Q.Qv.o__dup509(CS_0024_003C_003E8__locals501.QBA.U()), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(text10);
				return wI;
			});
		}, 420.0)));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vay()));
		(string, string)[] options2 = new (string, string)[5]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.var(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.var()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaT()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaq()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vai(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vab()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.van())
		};
		CS_0024_003C_003E8__locals501.QBS = o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaJ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vam(), CS_0024_003C_003E8__locals501.QBA.r(), 0, 600, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.W(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgy());
		FrameworkElement frameworkElement = CS_0024_003C_003E8__locals501.QBS;
		IslandPosition islandPosition = CS_0024_003C_003E8__locals501.QBA.e();
		bool flag = (uint)(islandPosition - 1) <= 1u;
		o__dup102144(frameworkElement, flag);
		CS_0024_003C_003E8__locals501.QBK = o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaz(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaG(), CS_0024_003C_003E8__locals501.QBA.b(), 0, 100, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od());
		o__dup102144(CS_0024_003C_003E8__locals501.QBK, o__dup102227(CS_0024_003C_003E8__locals501.QBA.e()));
		Grid grid3 = o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vaP(), B__dup102278(CS_0024_003C_003E8__locals501.QBA.vv() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), CS_0024_003C_003E8__locals501.QBA.vv() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.X(text10);
				return wI;
			});
		}, 460.0);
		o__dup102144(grid3, CS_0024_003C_003E8__locals501.QBO.W() > 1 || !string.IsNullOrEmpty(CS_0024_003C_003E8__locals501.QBA.vv()));
		stackPanel.Children.Add(o__dup102138(o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veo(), options2, CS_0024_003C_003E8__locals501.QBA.e().ToString(), (string value) =>
		{
			IslandPosition QZW = Enum.Parse<IslandPosition>(value);
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100307(QZW);
				return wI;
			});
			FrameworkElement frameworkElement2 = CS_0024_003C_003E8__locals501.QBS;
			IslandPosition islandPosition2 = QZW;
			bool flag3 = (uint)(islandPosition2 - 1) <= 1u;
			o__dup102144(frameworkElement2, flag3);
			o__dup102144(CS_0024_003C_003E8__locals501.QBK, o__dup102227(QZW));
		}, 460.0), CS_0024_003C_003E8__locals501.QBS, CS_0024_003C_003E8__locals501.QBK, grid3, o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vev(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veR(), CS_0024_003C_003E8__locals501.QBA.vQ(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.f(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veQ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veE(), CS_0024_003C_003E8__locals501.QBA.vR(), 0, 1500, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.X(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZB()), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vek(), CS_0024_003C_003E8__locals501.QBA.vE(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.A(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veX(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[3]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veN()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vel()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veM())
		}), CS_0024_003C_003E8__locals501.QBA.c(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(text10);
				return wI;
			});
		}, 300.0), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veD(), (CS_0024_003C_003E8__locals501.QBO.W() > 1) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vex() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veF(), CS_0024_003C_003E8__locals501.QBA.j(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.p(flag3);
				return wI;
			});
			return flag3;
		}, CS_0024_003C_003E8__locals501.QBO.W() > 1 || CS_0024_003C_003E8__locals501.QBA.j())));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xg());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xa()));
		CS_0024_003C_003E8__locals501.QBV = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vep(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veg(), CS_0024_003C_003E8__locals501.QBA.J(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.a(flag3);
				return wI;
			});
			return flag3;
		});
		CS_0024_003C_003E8__locals501.QBs = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vea(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vee(), CS_0024_003C_003E8__locals501.QBA.n(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.g(flag3);
				return wI;
			});
			o__dup102144(CS_0024_003C_003E8__locals501.QBV, !flag3);
			return flag3;
		});
		CS_0024_003C_003E8__locals501.QBY = o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vet(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vew(), CS_0024_003C_003E8__locals501.QBA.P(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.w(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vef(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veA(), v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ved(), () =>
		{
			e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLl());
		}), true));
		CS_0024_003C_003E8__locals501.QBL = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veO(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veH(), CS_0024_003C_003E8__locals501.QBA.z(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.t(flag3);
				return wI;
			});
			return flag3;
		});
		CS_0024_003C_003E8__locals501.t(CS_0024_003C_003E8__locals501.QBA.m());
		stackPanel.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veU(), CS_0024_003C_003E8__locals501.QBA.m(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.e(flag3);
				return wI;
			});
			CS_0024_003C_003E8__locals501.t(flag3);
			return flag3;
		}), CS_0024_003C_003E8__locals501.QBL));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xg());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vec()));
		stackPanel.Children.Add(CS_0024_003C_003E8__locals501.QBY);
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xg());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veh()));
		stackPanel.Children.Add(o__dup102138(CS_0024_003C_003E8__locals501.QBs, CS_0024_003C_003E8__locals501.QBV));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veI()));
		UIElementCollection children = stackPanel.Children;
		UIElement[] array = new UIElement[6]
		{
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veu(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veS(), CS_0024_003C_003E8__locals501.QBA.k(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.E(flag3);
					return wI;
				});
				return flag3;
			}),
			null,
			null,
			null,
			null,
			null
		};
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veK();
		string text2;
		if (CS_0024_003C_003E8__locals501.QBA.W())
		{
			Func<bool>? func = CS_0024_003C_003E8__locals501.QBO.QUr;
			if (func != null && !func())
			{
				text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ves();
				goto IL_1816;
			}
		}
		text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veV();
		goto IL_1816;
		IL_1816:
		array[1] = o__dup102146(text, text2, CS_0024_003C_003E8__locals501.QBA.W(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(flag3);
				return wI;
			});
			return flag3;
		});
		array[2] = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veY(), CS_0024_003C_003E8__locals501.QBA.B(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.W(flag3);
				return wI;
			});
			return flag3;
		});
		array[3] = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veL(), CS_0024_003C_003E8__locals501.QBA.X(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.k(flag3);
				return wI;
			});
			return flag3;
		});
		array[4] = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vey(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ver(), CS_0024_003C_003E8__locals501.QBA.Z(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.B(flag3);
				return wI;
			});
			return flag3;
		});
		array[5] = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veq(), CS_0024_003C_003E8__locals501.QBA.N(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.X(flag3);
				return wI;
			});
			return flag3;
		});
		children.Add(o__dup102138(array));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XS()));
		string text3;
		if (CS_0024_003C_003E8__locals501.QBO.v())
		{
			text3 = ((!CS_0024_003C_003E8__locals501.QBO.R()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veb() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vei());
		}
		else
		{
			text3 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vej();
		}
		bool flag2 = CS_0024_003C_003E8__locals501.QBO.v() && CS_0024_003C_003E8__locals501.QBO.R();
		CS_0024_003C_003E8__locals501.QBy = o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ven(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veJ(), global::Q.Qy.o(CS_0024_003C_003E8__locals501.QBA.C()), 2, 15, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100305(num);
				return wI;
			});
		}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
		o__dup102144(CS_0024_003C_003E8__locals501.QBy, flag2 && CS_0024_003C_003E8__locals501.QBA.l());
		stackPanel.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vem(), text3, CS_0024_003C_003E8__locals501.QBA.l() & flag2, (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(flag3);
				return wI;
			});
			o__dup102144(CS_0024_003C_003E8__locals501.QBy, flag3);
			return flag3;
		}, flag2), CS_0024_003C_003E8__locals501.QBy, o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vez(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veG(), v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ved(), () =>
		{
			e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLC());
		}), true), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.veP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vto(), CS_0024_003C_003E8__locals501.QBA.RK(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vW(flag3);
				return wI;
			});
			return flag3;
		})));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtv()));
		stackPanel.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtQ(), CS_0024_003C_003E8__locals501.QBA.vM(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.H(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtW(), CS_0024_003C_003E8__locals501.QBA.vD(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.U(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Br(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtk(), CS_0024_003C_003E8__locals501.QBA.Rd(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vv(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtX(), CS_0024_003C_003E8__locals501.QBA.RO(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vR(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtN(), CS_0024_003C_003E8__locals501.QBA.vF(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.c(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtl(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtC(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtD()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtF(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtx())
		}), CS_0024_003C_003E8__locals501.QBA.vg() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtF() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtM(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.h(text10 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtF());
				return wI;
			});
		}, 300.0), o__dup102161(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtp(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtg(), CS_0024_003C_003E8__locals501.QBA.vx(), 3, 50, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Z(num);
				return wI;
			});
		}), o__dup102161(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vta(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vte(), CS_0024_003C_003E8__locals501.QBA.vp(), 1, 720, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.N(num);
				return wI;
			});
		})));
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pv()));
		stackPanel.Children.Add(o__dup102200(() => (vnV ?? CS_0024_003C_003E8__locals501.QBA).va(), (IReadOnlyList<global::Q.Qt> readOnlyList) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100312(readOnlyList);
				return wI;
			});
		}));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rm()));
		Grid grid4 = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtw(), CS_0024_003C_003E8__locals501.QBA.Rm(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vF(flag3);
				return wI;
			});
			return flag3;
		});
		CS_0024_003C_003E8__locals501.QBr = v__dup102246(CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		}, CS_0024_003C_003E8__locals501.QBO);
		o__dup102144(CS_0024_003C_003E8__locals501.QBr, CS_0024_003C_003E8__locals501.QBA.Rm());
		grid4.Children.OfType<NZ>().First().o((bool flag3) =>
		{
			o__dup102144(CS_0024_003C_003E8__locals501.QBr, flag3);
		});
		stackPanel.Children.Add(o__dup102138(new UIElement[3]
		{
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ua(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtf(), CS_0024_003C_003E8__locals501.QBA.RJ(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.vD(flag3);
					return wI;
				});
				return flag3;
			}),
			grid4,
			CS_0024_003C_003E8__locals501.QBr
		}));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtA()));
		stackPanel.Children.Add(o__dup102138(new UIElement[3]
		{
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtO(), CS_0024_003C_003E8__locals501.QBA.vW(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.d(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtU(), CS_0024_003C_003E8__locals501.QBA.vk(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.O(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102184(CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
			{
				global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
				CS_0024_003C_003E8__locals501.QBA = func2(wI);
				vnV = CS_0024_003C_003E8__locals501.QBA;
				CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
				vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
				CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
			}, CS_0024_003C_003E8__locals501.QBO)
		}));
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtc(), vnH, 11.5);
		textBlock.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vth()));
		stackPanel.Children.Add(v__dup102247(CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		}));
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj()));
		stackPanel.Children.Add(o__dup102207(() => vnV ?? CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		}, CS_0024_003C_003E8__locals501.QBO));
		TextBlock textBlock2 = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtI(), vnH, 11.5);
		textBlock2.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
		stackPanel.Children.Add(textBlock2);
		Action action = CS_0024_003C_003E8__locals501.QBO.QUY;
		if (action != null)
		{
			Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtu(), action);
			button.HorizontalAlignment = HorizontalAlignment.Left;
			button.Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
			stackPanel.Children.Add(button);
		}
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtK(), CS_0024_003C_003E8__locals501.QBA.ve(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.D(text10);
				return wI;
			});
		}, 220.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()) }));
		stackPanel.Children.Add(o__dup102137(o__dup102138(o__dup102161(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vts(), CS_0024_003C_003E8__locals501.QBA.vP(), 1, 180, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.C(num);
				return wI;
			});
		}), o__dup102161(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA.Ro(), 1, 60, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.M(num);
				return wI;
			});
		}))));
		stackPanel.Children.Add(o__dup102137(o__dup102138(new UIElement[3]
		{
			o__dup102123(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtL(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vty(), CS_0024_003C_003E8__locals501.QBA.vt(), (Bi? bi) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.F(bi?.k() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					wI.o__dup100313(bi?.E());
					wI.v__dup100297(bi?.W());
					return wI;
				});
			}),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA.vA(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.I(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtT(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtq(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
			{
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DJ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vti()),
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtj())
			}), global::v.ve.v(global::v.ve.o(CS_0024_003C_003E8__locals501.QBA.vd())), (string text10) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.x(text10);
					return wI;
				});
			}, 300.0)
		})));
		UIElementCollection children2 = stackPanel.Children;
		UIElement[] array2 = new UIElement[5]
		{
			o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtJ(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[3]
			{
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Dm(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtm()),
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtz(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtG()),
				(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwo())
			}), global::o.K.v(global::o.K.o__dup106(CS_0024_003C_003E8__locals501.QBA.vO())), (string text10) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.p(text10);
					return wI;
				});
			}, 300.0),
			null,
			null,
			null,
			null
		};
		string text4 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwv();
		string text5 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwR();
		List<(string, string)> list2 = new List<(string, string)>();
		list2.AddRange(from vH2 in global::v.vU.o__dup585()
			select (vH2.v(), vH2.v()));
		array2[1] = o__dup102153(text4, text5, new _003C_003Ez__ReadOnlyList<(string, string)>(list2), global::v.vU.o__dup587(CS_0024_003C_003E8__locals501.QBA.vV(), DateTimeOffset.Now.Offset).v(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.g(text10);
				return wI;
			});
		});
		string text6 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwQ();
		string text7 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwE();
		List<(string, string)> list3 = new List<(string, string)>();
		list3.Add((A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nu())));
		list3.AddRange(from vH2 in global::v.vU.o__dup585()
			select (vH2.v(), vH2.v()));
		array2[2] = o__dup102153(text6, text7, new _003C_003Ez__ReadOnlyList<(string, string)>(list3), CS_0024_003C_003E8__locals501.QBA.vs(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.a(text10);
				return wI;
			});
		});
		string text8 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwW();
		string text9 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		List<(string, string)> list4 = new List<(string, string)>();
		list4.Add((A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nu())));
		list4.AddRange(from vH2 in global::v.vU.o__dup585()
			select (vH2.v(), vH2.v()));
		array2[3] = o__dup102153(text8, text9, new _003C_003Ez__ReadOnlyList<(string, string)>(list4), CS_0024_003C_003E8__locals501.QBA.vY(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.e(text10);
				return wI;
			});
		});
		array2[4] = o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwk(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwB(), CS_0024_003C_003E8__locals501.QBA.vz(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.h(text10.Trim().Trim('"'));
				return wI;
			});
		}, 260.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		children2.Add(o__dup102137(o__dup102138(array2)));
		Grid grid5 = o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwZ(), CS_0024_003C_003E8__locals501.QBA.vr(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.f(text10.Trim());
				return wI;
			});
		}, 140.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		stackPanel.Children.Add(o__dup102137(o__dup102138(o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ms(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwN(), CS_0024_003C_003E8__locals501.QBA.vy(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.w(text10.Trim());
				return wI;
			});
		}, 220.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()), grid5, o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwl(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwC(), CS_0024_003C_003E8__locals501.QBA.vi(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.O(global::v.vp.o__dup521(global::v.vp.o__dup520(text10).Base, global::v.vp.o__dup520(text10).Targets));
				return wI;
			});
		}, 220.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()), o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwD(), CS_0024_003C_003E8__locals501.QBA.vb(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.H(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), from uri in global::v.vp.R__dup525(text10)
					select (!uri.IsDefaultPort || !(uri.AbsolutePath == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew()) || !(uri.Scheme == Uri.UriSchemeHttps)) ? uri.ToString() : uri.Host));
				return wI;
			});
		}, 260.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()), o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwF(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwx(), CS_0024_003C_003E8__locals501.QBA.vj(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.U((text10.Trim().Length > 0) ? text10.Trim() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DG());
				return wI;
			});
		}, 180.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()))));
		stackPanel.Children.Add(o__dup102137(o__dup102138(o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwp(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwg(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwe()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vww())
		}), CS_0024_003C_003E8__locals501.QBA.h() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwt() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwa(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.M(text10 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwt());
				return wI;
			});
		}, 300.0), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwA(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[2]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwO()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ma())
		}), (CS_0024_003C_003E8__locals501.QBA.I() ?? CS_0024_003C_003E8__locals501.QBA.vA()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwH() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwd(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100309((bool?)(text10 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwH()));
				return wI;
			});
		}, 300.0))));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwU());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwU()));
		stackPanel.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwh(), CS_0024_003C_003E8__locals501.QBA.Rx(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.m(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwu(), CS_0024_003C_003E8__locals501.QBA.Rn(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vM(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwK(), CS_0024_003C_003E8__locals501.QBA.RG(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vx(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vws(), CS_0024_003C_003E8__locals501.QBA.Rp(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.z(flag3);
				return wI;
			});
			return flag3;
		})));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kR());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwY()));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102185(CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		}) }));
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kQ()));
		CS_0024_003C_003E8__locals501.QBT = null;
		CS_0024_003C_003E8__locals501.QBi = null;
		CS_0024_003C_003E8__locals501.QBb = null;
		CS_0024_003C_003E8__locals501.QBn = null;
		CS_0024_003C_003E8__locals501.QBq = CS_0024_003C_003E8__locals501.QBA.Rg();
		CS_0024_003C_003E8__locals501.QBj = CS_0024_003C_003E8__locals501.QBA.Re();
		Grid grid6 = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwL(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwy(), CS_0024_003C_003E8__locals501.QBA.Rg(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.G(flag3);
				return wI;
			});
			CS_0024_003C_003E8__locals501.QBq = flag3;
			CS_0024_003C_003E8__locals501.R();
			return flag3;
		});
		CS_0024_003C_003E8__locals501.QBT = E__dup102269();
		CS_0024_003C_003E8__locals501.QBi = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwr(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwT(), CS_0024_003C_003E8__locals501.QBA.Re(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.P(flag3);
				return wI;
			});
			CS_0024_003C_003E8__locals501.QBj = flag3;
			CS_0024_003C_003E8__locals501.R();
			return flag3;
		});
		CS_0024_003C_003E8__locals501.QBb = o__dup102161(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwi(), CS_0024_003C_003E8__locals501.QBA.Ra(), 1, 65535, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.D(num);
				return wI;
			});
		});
		CS_0024_003C_003E8__locals501.QBn = o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwj(), CS_0024_003C_003E8__locals501.QBA.QdJ, (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.QdJ = text10;
				return wI;
			});
		}, 200.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals501.R();
		stackPanel.Children.Add(o__dup102138(grid6, CS_0024_003C_003E8__locals501.QBT, CS_0024_003C_003E8__locals501.QBi, CS_0024_003C_003E8__locals501.QBb, CS_0024_003C_003E8__locals501.QBn));
		o__dup102103(CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kR()), CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		});
		v__dup102231(CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwn()), CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		});
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwJ()));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwm(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwz(), CS_0024_003C_003E8__locals501.QBA.RH(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vQ(flag3);
				return wI;
			});
			return flag3;
		}) }));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwG()));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwP(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfo(), CS_0024_003C_003E8__locals501.QBA.Rc(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vE(flag3);
				return wI;
			});
			return flag3;
		}) }));
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zs()));
		stackPanel.Children.Add(o__dup102179(() => (vnV ?? CS_0024_003C_003E8__locals501.QBA).RI(), (IReadOnlyList<global::Q.QE> readOnlyList) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100319(readOnlyList);
				return wI;
			});
		}));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.bA()));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfv(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfR(), CS_0024_003C_003E8__locals501.QBA.Rs(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vB(flag3);
				return wI;
			});
			return flag3;
		}) }));
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfQ()));
		stackPanel.Children.Add(o__dup102138(new UIElement[3]
		{
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfE(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfW(), CS_0024_003C_003E8__locals501.QBA.RV(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.vk(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfk(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfB(), CS_0024_003C_003E8__locals501.QBA.RL(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.vX(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfZ(), CS_0024_003C_003E8__locals501.QBA.Ry(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.vZ(flag3);
					return wI;
				});
				return flag3;
			})
		}));
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfN(), vnH, 11.5));
		stackPanel.Children.Add(o__dup102138(((IEnumerable<UIElement>)Enumerable.Range(0, 6).Select((int num) =>
		{
			Y QXB = CS_0024_003C_003E8__locals501;
			return o__dup102095(num, (num < CS_0024_003C_003E8__locals501.QBA.Rr().Count) ? CS_0024_003C_003E8__locals501.QBA.Rr()[num] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA, (string text10) =>
			{
				QXB.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.k(o__dup102173(wI2.Rr(), num, text10));
					return wI;
				});
			});
		})).ToArray()));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfl());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfC()));
		stackPanel.Children.Add(o__dup102138(new UIElement[3]
		{
			o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfM(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfD(), CS_0024_003C_003E8__locals501.QBA.RT().Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfF()), (string text10) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.s(text10.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXj(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw()));
					return wI;
				});
			}, 260.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz()),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfx(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfp(), CS_0024_003C_003E8__locals501.QBA.Rq(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.vN(flag3);
					return wI;
				});
				return flag3;
			}),
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfa(), CS_0024_003C_003E8__locals501.QBA.Ri(), (bool flag3) =>
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.vl(flag3);
					return wI;
				});
				return flag3;
			})
		}));
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfe(), vnH, 11.5));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfl());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vft()));
		stackPanel.Children.Add(o__dup102138(o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vff(), CS_0024_003C_003E8__locals501.QBA.Rf(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vo(flag3);
				return wI;
			});
			return flag3;
		}), o__dup102161(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwq(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), CS_0024_003C_003E8__locals501.QBA.RA(), 1024, 65535, (int num) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.F(num);
				return wI;
			});
		})));
		UIElementCollection children3 = stackPanel.Children;
		string[] array3 = new string[4];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfA());
		defaultInterpolatedStringHandler.AppendFormatted(CS_0024_003C_003E8__locals501.QBA.RA());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfd());
		array3[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(69, 1);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfA());
		defaultInterpolatedStringHandler2.AppendFormatted(CS_0024_003C_003E8__locals501.QBA.RA());
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfO());
		array3[1] = defaultInterpolatedStringHandler2.ToStringAndClear();
		array3[2] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfH();
		array3[3] = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfU();
		children3.Add(o__dup102142(array3));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gD()));
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfc(), vnH, 11.5));
		stackPanel.Children.Add(o__dup102138(o__dup102156(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfh(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (string text10) =>
		{
			global::o.P QXF = global::v.vo.o__dup440(text10, DateTimeOffset.Now, Zm.o__dup100563().v());
			if ((object)QXF != null)
			{
				CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					global::W.WI wI3 = wI;
					IReadOnlyList<global::o.P> readOnlyList = wI2.RS();
					int num = 0;
					global::o.P[] array4 = new global::o.P[1 + readOnlyList.Count];
					foreach (global::o.P item6 in readOnlyList)
					{
						array4[num] = item6;
						num++;
					}
					array4[num] = QXF;
					wI3.o__dup100320(new _003C_003Ez__ReadOnlyArray<global::o.P>(array4));
					return wI;
				});
			}
		}, 200.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jy(), true), o__dup102148(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfu(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfS(), new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[3]
		{
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Fl(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfK()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tL(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxV()),
			(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GZ())
		}), CS_0024_003C_003E8__locals501.QBA.Ru(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.V(text10);
				return wI;
			});
		}, 300.0)));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfV()));
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfs(), vnH, 11.5));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102203(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfL(), CS_0024_003C_003E8__locals501.QBA.Rb(), (string text10) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Y(text10);
				return wI;
			});
		}) }));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SH()));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfy(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfr(), CS_0024_003C_003E8__locals501.QBA.Rj(), (bool flag3) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.vC(flag3);
				return wI;
			});
			return flag3;
		}) }));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfT()));
		stackPanel.Children.Add(o__dup102138(new UIElement[1] { o__dup102185(CS_0024_003C_003E8__locals501.QBA, (Func<global::W.WI, global::W.WI> func2) =>
		{
			global::W.WI wI = vnV ?? CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBA = func2(wI);
			vnV = CS_0024_003C_003E8__locals501.QBA;
			CS_0024_003C_003E8__locals501.QBd(v__dup102237(func2));
			vnY = (CS_0024_003C_003E8__locals501.QBA, CS_0024_003C_003E8__locals501.QBO, CS_0024_003C_003E8__locals501.QBd);
			CS_0024_003C_003E8__locals501.QBH?.o(CS_0024_003C_003E8__locals501.QBA, wI);
		}) }));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgC());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfq()));
		stackPanel.Children.Add(o__dup102188(() => CS_0024_003C_003E8__locals501.QBA.Rv(), (IReadOnlyList<global::W.WO> readOnlyList) =>
		{
			CS_0024_003C_003E8__locals501.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.o__dup100316(readOnlyList);
				return wI;
			});
		}));
		stackPanel = CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfi());
		stackPanel.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.pV()));
		TextBlock textBlock3 = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfb(), vnH, 11.5);
		textBlock3.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
		stackPanel.Children.Add(textBlock3);
		UIElement[] rows = ((IEnumerable<UIElement>)kY.vRL.Select(((string Key, string Label) tuple5) =>
		{
			Y QXw = CS_0024_003C_003E8__locals501;
			return v__dup102232(tuple5.Label, CS_0024_003C_003E8__locals501.QBA.RR().FirstOrDefault((global::W.WH wH) => wH.v() == tuple5.Key)?.R() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), (string text10) =>
			{
				QXw.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.o__dup100317(o__dup102171(wI2.RR(), tuple5.Key, text10));
					return wI;
				});
			});
		})).ToArray();
		stackPanel.Children.Add(o__dup102138(rows));
		o__dup102132(CS_0024_003C_003E8__locals501.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpE()), CS_0024_003C_003E8__locals501.QBO);
		stackPanel = CS_0024_003C_003E8__locals501.o("Wallpaper");
		stackPanel.Children.Add(new global::NotchPixel.Wallpaper.WallpaperSettingsPage());
		vJd = null;
		CS_0024_003C_003E8__locals501.QBP = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
			PanningMode = PanningMode.VerticalOnly
		};
		vnJ = CS_0024_003C_003E8__locals501.QBP;
		FrameworkElement element = o__dup102224(CS_0024_003C_003E8__locals501.QBP);
		StackPanel stackPanel2 = new StackPanel
		{
			Margin = new Thickness(12.0, 4.0, 12.0, 16.0)
		};
		CS_0024_003C_003E8__locals501.QBJ = new string[15]
		{
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgE(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgk(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS(),
			"Wallpaper",
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xg(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwU(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kR(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgC(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwn(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfl(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfi(),
			A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpE()
		};
		CS_0024_003C_003E8__locals501.QBU.Sort(((string Name, StackPanel Panel) tuple5, (string Name, StackPanel Panel) tuple6) => CS_0024_003C_003E8__locals501.Y__dup102395(tuple5.Name).CompareTo(CS_0024_003C_003E8__locals501.Y__dup102395(tuple6.Name)));
		CS_0024_003C_003E8__locals501.QBG = new List<(string, Button, UIElement)>();
		FrameworkElement element2;
		(element2, CS_0024_003C_003E8__locals501.QBz) = O__dup102313();
		stackPanel2.Children.Add(element2);
		CS_0024_003C_003E8__locals501.QBm = new Border
		{
			Margin = new Thickness(36.0, 10.0, 36.0, 4.0),
			Child = CS_0024_003C_003E8__locals501.QBH,
			Visibility = Visibility.Collapsed
		};
		CS_0024_003C_003E8__locals501.QXo = null;
		CS_0024_003C_003E8__locals501.QBz.TextChanged += delegate
		{
			string text10 = CS_0024_003C_003E8__locals501.QBz.Text.Trim();
			if (text10.Length == 0)
			{
				if (CS_0024_003C_003E8__locals501.QXo != null)
				{
					CS_0024_003C_003E8__locals501.QBP.Content = CS_0024_003C_003E8__locals501.QXo;
					CS_0024_003C_003E8__locals501.QXo = null;
				}
				Border border = CS_0024_003C_003E8__locals501.QBm;
				string text11 = vnn;
				bool flag3 = ((text11 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS() || text11 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ() || text11 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgk()) ? true : false);
				border.Visibility = ((!flag3) ? Visibility.Collapsed : Visibility.Visible);
			}
			else
			{
				if (CS_0024_003C_003E8__locals501.QXo == null)
				{
					CS_0024_003C_003E8__locals501.QXo = CS_0024_003C_003E8__locals501.QBP.Content as StackPanel;
				}
				CS_0024_003C_003E8__locals501.QBm.Visibility = Visibility.Collapsed;
				foreach (var item7 in CS_0024_003C_003E8__locals501.QBG)
				{
					Button item4 = item7.Button;
					UIElement item5 = item7.Pixel;
					item4.Background = System.Windows.Media.Brushes.Transparent;
					item4.Foreground = vnH;
					item4.FontWeight = FontWeights.Normal;
					item5.Visibility = Visibility.Hidden;
				}
				CS_0024_003C_003E8__locals501.QBP.Content = o__dup102198(text10, (string text12, FrameworkElement frameworkElement2) =>
				{
					CS_0024_003C_003E8__locals501.QXo = null;
					CS_0024_003C_003E8__locals501.L(text12);
					o__dup102199(CS_0024_003C_003E8__locals501.QBP, frameworkElement2);
				});
				CS_0024_003C_003E8__locals501.QBP.ScrollToTop();
			}
		};
		CS_0024_003C_003E8__locals501.QBz.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape && CS_0024_003C_003E8__locals501.QBz.Text.Length > 0)
			{
				CS_0024_003C_003E8__locals501.QBz.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				e2.Handled = true;
			}
		};
		foreach (var item8 in CS_0024_003C_003E8__locals501.QBU)
		{
			string item = item8.Name;
			Y QXO = CS_0024_003C_003E8__locals501;
			(UIElement Content, UIElement Pixel) tuple2 = M__dup102290(item);
			UIElement item2 = tuple2.Content;
			UIElement item3 = tuple2.Pixel;
			Button button2 = new Button
			{
				Content = item2,
				HorizontalContentAlignment = HorizontalAlignment.Stretch,
				Height = 36.0,
				Padding = new Thickness(12.0, 0.0, 12.0, 0.0),
				Margin = new Thickness(0.0, 0.0, 0.0, 2.0),
				Background = System.Windows.Media.Brushes.Transparent,
				Foreground = vnH,
				BorderThickness = new Thickness(0.0),
				FontFamily = vJM,
				FontSize = 13.5,
				Cursor = Cursors.Hand,
				Template = t__dup102303()
			};
			AutomationProperties.SetName(button2, Zm.v__dup100570(item));
			string QXd = item;
			button2.Click += delegate
			{
				QXO.L(QXd);
			};
			QXO.QBG.Add((item, button2, item3));
			stackPanel2.Children.Add(button2);
		}
		Border element3 = new Border
		{
			Width = 216.0,
			BorderBrush = vnf,
			BorderThickness = new Thickness(0.0, 0.0, 1.0, 0.0),
			Child = stackPanel2
		};
		DockPanel dockPanel = new DockPanel();
		DockPanel.SetDock(element3, Dock.Left);
		dockPanel.Children.Add(element3);
		DockPanel dockPanel2 = new DockPanel();
		DockPanel.SetDock(CS_0024_003C_003E8__locals501.QBm, Dock.Top);
		dockPanel2.Children.Add(CS_0024_003C_003E8__locals501.QBm);
		dockPanel2.Children.Add(element);
		dockPanel.Children.Add(dockPanel2);
		DockPanel dockPanel3 = new DockPanel();
		UIElement element4 = Z__dup102282(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lc());
		DockPanel.SetDock(element4, Dock.Top);
		dockPanel3.Children.Add(element4);
		dockPanel3.Children.Add(dockPanel);
		CS_0024_003C_003E8__locals501.L(CS_0024_003C_003E8__locals501.QBU[0].Name);
		(string, double)? tuple3 = vni;
		if (tuple3.HasValue)
		{
			CS_0024_003C_003E8__locals501.QXv = tuple3.GetValueOrDefault();
			if (CS_0024_003C_003E8__locals501.QBU.Any(((string Name, StackPanel Panel) tuple5) => tuple5.Name == CS_0024_003C_003E8__locals501.QXv.Page))
			{
				CS_0024_003C_003E8__locals501.L(CS_0024_003C_003E8__locals501.QXv.Page);
				CS_0024_003C_003E8__locals501.QBP.Loaded += delegate
				{
					CS_0024_003C_003E8__locals501.QBP.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
					{
						CS_0024_003C_003E8__locals501.QBP.ScrollToVerticalOffset(CS_0024_003C_003E8__locals501.QXv.Offset);
					}));
				};
				return dockPanel3;
			}
		}
		Y QXU = CS_0024_003C_003E8__locals501;
		(string, string)? tuple4 = QUK;
		if (tuple4.HasValue)
		{
			(string Page, string Section) QXH = tuple4.GetValueOrDefault();
			if (QXU.QBU.Any(((string Name, StackPanel Panel) tuple5) => tuple5.Name == QXH.Page))
			{
				QUK = null;
				QXU.L(QXH.Page);
				string QXc = Zm.v__dup100570(QXH.Section).ToUpperInvariant();
				QXU.QBP.Loaded += delegate
				{
					QXU.QBP.Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
					{
						if (QXU.QBP.Content is Panel panel)
						{
							TextBlock textBlock4 = panel.Children.OfType<TextBlock>().FirstOrDefault((TextBlock textBlock5) => textBlock5.Text == QXc);
							if (textBlock4 != null)
							{
								double num = textBlock4.TransformToAncestor(panel).Transform(new System.Windows.Point(0.0, 0.0)).Y;
								QXU.QBP.ScrollToVerticalOffset(Math.Max(0.0, num - 8.0));
							}
						}
					}));
				};
			}
		}
		return dockPanel3;
	}

	private static Grid v__dup102240(Nk P_0)
	{
		NZ QNH = null;
		int QNd = 0;
		Grid grid = o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wi(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfj(), P_0.Q()(), (bool flag) =>
		{
			int QNc = ++QNd;
			Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
			o__dup102164((Task<bool>)(vJW = vJW.ContinueWith(delegate
			{
				return P_0.E()(flag);
			}, TaskScheduler.Default)), currentDispatcher, (bool flag2) =>
			{
				if (QNc == QNd && QNH != null)
				{
					NZ nZ = QNH;
					if (nZ.o() != flag2)
					{
						nZ.o(flag2, true);
					}
				}
			}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wi(), null);
			return flag;
		});
		QNH = grid.Children.OfType<NZ>().First();
		return grid;
	}

	private static Grid R__dup102258(Nk P_0)
	{
		if (P_0.k()())
		{
			return o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfJ(), o__dup102145(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jZ(), true), true);
		}
		if (P_0.B()())
		{
			return o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfm(), o__dup102145(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfz(), false), true);
		}
		TextBlock QNu = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		Button QNI = null;
		QNI = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfG(), () =>
		{
			QNI.IsEnabled = false;
			QNu.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLh());
			o__dup102163(QNu.Dispatcher, P_0.X(), (bool flag) =>
			{
				QNu.Text = (flag ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLS()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLu()));
				QNI.IsEnabled = !flag;
			}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLI(), () =>
			{
				QNu.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLu());
				QNI.IsEnabled = true;
			});
		});
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(QNI);
		stackPanel.Children.Add(QNu);
		return o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfn(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfP(), stackPanel, true);
	}

	private static IReadOnlyList<global::W.WH> o__dup102171(IReadOnlyList<global::W.WH> P_0, string P_1, string P_2)
	{
		List<global::W.WH> list = new List<global::W.WH>();
		list.AddRange(P_0.Where((global::W.WH wH) => wH.v() != P_1));
		list.Add(new global::W.WH(P_1, P_2));
		return new _003C_003Ez__ReadOnlyList<global::W.WH>(list);
	}

	private static UIElement Z__dup102282(string P_0 = "Settings")
	{
		Grid grid = new Grid();
		grid.Height = 56.0;
		grid.Background = System.Windows.Media.Brushes.Transparent;
		grid.MouseLeftButtonDown += (object obj, MouseButtonEventArgs e2) =>
		{
			Window.GetWindow((DependencyObject)obj)?.DragMove();
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(22.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		BitmapImage bitmapImage = c__dup102317();
		if (bitmapImage != null)
		{
			stackPanel.Children.Add(new System.Windows.Controls.Image
			{
				Source = bitmapImage,
				Width = 26.0,
				Height = 26.0,
				Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			});
		}
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW(), vnO, 15.0, FontWeights.Bold);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.Children.Add(textBlock);
		TextBlock element = new TextBlock
		{
			Text = B__dup102277(),
			Foreground = vJl,
			FontFamily = vJD,
			FontSize = 10.5,
			Margin = new Thickness(10.0, 1.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(element);
		grid.Children.Add(stackPanel);
		Button button = new Button
		{
			Content = o__dup102182(LucideIcon.X, 16.0),
			Width = 32.0,
			Height = 32.0,
			Margin = new Thickness(0.0, 0.0, 14.0, 0.0),
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center,
			Background = System.Windows.Media.Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = vnH,
			FontSize = 14.0,
			Cursor = Cursors.Hand
		};
		button.Template = e__dup102301();
		button.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nt());
		AutomationProperties.SetName(button, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nt()));
		button.Click += (object obj, RoutedEventArgs e2) =>
		{
			Window.GetWindow((DependencyObject)obj)?.Close();
		};
		grid.Children.Add(button);
		return grid;
	}

	private static ControlTemplate e__dup102301()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(16.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		frameworkElementFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
		frameworkElementFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button))
		{
			VisualTree = frameworkElementFactory
		};
		Trigger trigger = new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		trigger.Setters.Add(new Setter(Control.BackgroundProperty, vne));
		controlTemplate.Triggers.Add(trigger);
		return controlTemplate;
	}

	private static ControlTemplate t__dup102303()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border));
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(9.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		frameworkElementFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter));
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, new TemplateBindingExtension(Control.HorizontalContentAlignmentProperty));
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button))
		{
			VisualTree = frameworkElementFactory
		};
		Trigger trigger = new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		trigger.Setters.Add(new Setter(Control.ForegroundProperty, vnO));
		controlTemplate.Triggers.Add(trigger);
		return controlTemplate;
	}

	private static TextBlock N__dup102284(string P_0)
	{
		return new TextBlock
		{
			Text = Zm.v__dup100570(P_0).ToUpperInvariant(),
			Foreground = vJl,
			FontSize = 10.5,
			Margin = new Thickness(0.0, 26.0, 0.0, 6.0),
			FontFamily = vJD
		};
	}

	private static System.Windows.Media.Brush o__dup102172(byte P_0, byte P_1, byte P_2, byte P_3)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(P_3, P_0, P_1, P_2));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	private static IReadOnlyList<string> o__dup102173(IReadOnlyList<string> P_0, int P_1, string P_2)
	{
		string[] array = new string[6];
		for (int num = 0; num < array.Length; num++)
		{
			array[num] = ((num < P_0.Count) ? P_0[num] : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		array[P_1] = P_2;
		return array;
	}

	private static TextBlock o__dup102174(string P_0, System.Windows.Media.Brush P_1, double P_2, FontWeight? P_3 = null)
	{
		return new TextBlock
		{
			Text = Zm.v__dup100570(P_0),
			Foreground = P_1,
			FontSize = P_2,
			FontWeight = (P_3 ?? FontWeights.Normal),
			FontFamily = vJM,
			TextWrapping = TextWrapping.Wrap
		};
	}

	private static System.Windows.Media.Brush o__dup102175(byte P_0, byte P_1, byte P_2)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(P_0, P_1, P_2));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	private static void v__dup102241(StackPanel P_0, global::W.WI P_1, Action<Func<global::W.WI, global::W.WI>> P_2, Action P_3)
	{
		QE CS_0024_003C_003E8__locals36 = new QE();
		CS_0024_003C_003E8__locals36.QNm = P_2;
		CS_0024_003C_003E8__locals36.QNz = P_3;
		P_0.Children.Add(N__dup102284(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAo()));
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAv(), vnH, 11.5);
		textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
		P_0.Children.Add(textBlock);
		CS_0024_003C_003E8__locals36.QNj = new StackPanel();
		CS_0024_003C_003E8__locals36.QNn = P_1.K();
		CS_0024_003C_003E8__locals36.QNJ = P_1.RA();
		CS_0024_003C_003E8__locals36.QNG = o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 220.0);
		CS_0024_003C_003E8__locals36.QNG.MaxLength = 24;
		CS_0024_003C_003E8__locals36.QNP = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnU, 11.5);
		CS_0024_003C_003E8__locals36.QNP.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals36.Qlo = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jy());
		CS_0024_003C_003E8__locals36.QNG.TextChanged += delegate
		{
			o__dup102158(CS_0024_003C_003E8__locals36.Qlo, CS_0024_003C_003E8__locals36.QNG.Text.Trim().Length > 0);
			CS_0024_003C_003E8__locals36.QNP.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		};
		CS_0024_003C_003E8__locals36.QNG.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals36.o();
			}
		};
		CS_0024_003C_003E8__locals36.Qlo.Click += delegate
		{
			CS_0024_003C_003E8__locals36.o();
		};
		Q__dup102267(() =>
		{
			string text = CS_0024_003C_003E8__locals36.QNG.Text.Trim();
			if (text.Length != 0)
			{
				TextBlock textBlock2 = CS_0024_003C_003E8__locals36.QNP;
				string text2 = ((!global::E.EP.o__dup591(text)) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLT(), 24) : ((global::E.EP.o__dup592(CS_0024_003C_003E8__locals36.QNn, text) != null) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLr()) : ((CS_0024_003C_003E8__locals36.QNn.Count >= 8) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLy(), 8) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())));
				textBlock2.Text = text2;
				if (CS_0024_003C_003E8__locals36.QNP.Text.Length <= 0)
				{
					IReadOnlyList<string> readOnlyList = CS_0024_003C_003E8__locals36.QNn;
					int num = 0;
					string[] array = new string[1 + readOnlyList.Count];
					foreach (string item in readOnlyList)
					{
						array[num] = item;
						num++;
					}
					array[num] = text;
					CS_0024_003C_003E8__locals36.QNn = new _003C_003Ez__ReadOnlyArray<string>(array);
					CS_0024_003C_003E8__locals36.QNm((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.o__dup100310(CS_0024_003C_003E8__locals36.QNn);
						return wI;
					});
					CS_0024_003C_003E8__locals36.QNz();
					CS_0024_003C_003E8__locals36.QNG.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					o__dup102159(CS_0024_003C_003E8__locals36.Qlo, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sd());
					CS_0024_003C_003E8__locals36.o(text);
				}
			}
		});
		Grid grid = o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAR(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAQ(), new StackPanel
		{
			Children = 
			{
				(UIElement)o__dup102157(CS_0024_003C_003E8__locals36.QNG, CS_0024_003C_003E8__locals36.Qlo),
				(UIElement)CS_0024_003C_003E8__locals36.QNP
			}
		}, true);
		CS_0024_003C_003E8__locals36.o((string?)null);
		P_0.Children.Add(o__dup102138(grid, CS_0024_003C_003E8__locals36.QNj));
	}

	private static StackPanel o__dup102176(string P_0, int P_1, bool P_2, Action P_3, Action P_4)
	{
		TextBlock QlX = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		QlX.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		QlX.TextAlignment = TextAlignment.Right;
		StackPanel QlW = o__dup102177(P_0, P_1);
		QlW.Visibility = ((!P_2) ? Visibility.Collapsed : Visibility.Visible);
		Button Qlk = null;
		Qlk = v__dup102233(P_2 ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAW() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAE(), () =>
		{
			bool flag = QlW.Visibility != Visibility.Visible;
			QlW.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			Qlk.Content = Zm.v__dup100570(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAW() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAE());
		});
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.qo(), () =>
		{
			P_4();
			QlX.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLq());
			o__dup102178(P_0, P_1, QlX);
		});
		Button button2 = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAk(), P_3);
		Thickness margin = (button2.Margin = new Thickness(6.0, 0.0, 0.0, 0.0));
		button.Margin = margin;
		StackPanel element = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Children = 
			{
				(UIElement)Qlk,
				(UIElement)button,
				(UIElement)button2
			}
		};
		Grid element2 = o__dup102139(P_0, Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAB(), global::E.EP.o__dup594(P_0, P_1)), new StackPanel
		{
			Children = 
			{
				(UIElement)element,
				(UIElement)QlX
			}
		}, true);
		return new StackPanel
		{
			Children = 
			{
				(UIElement)element2,
				(UIElement)QlW
			}
		};
	}

	private static StackPanel o__dup102177(string P_0, int P_1)
	{
		string Qll = global::E.EP.v__dup595(P_0, P_1);
		TextBox textBox = o__dup102155(Qll, double.NaN);
		textBox.FontFamily = vJD;
		textBox.FontSize = 11.0;
		textBox.IsReadOnly = true;
		textBox.TextWrapping = TextWrapping.NoWrap;
		textBox.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
		textBox.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
		textBox.HorizontalAlignment = HorizontalAlignment.Stretch;
		TextBlock QlC = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		QlC.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
		QlC.VerticalAlignment = VerticalAlignment.Center;
		Button element = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mJ(), () =>
		{
			try
			{
				Clipboard.SetText(Qll);
				QlC.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLi());
			}
			catch (Exception ex) when ((ex is ExternalException || ex is InvalidOperationException) ? true : false)
			{
				QlC.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLb());
			}
		});
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAX(), vnH, 11.5);
		textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
		StackPanel element2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0),
			Children = 
			{
				(UIElement)element,
				(UIElement)QlC
			}
		};
		return new StackPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0),
			Children = 
			{
				(UIElement)textBlock,
				(UIElement)textBox,
				(UIElement)element2
			}
		};
	}

	private static async Task o__dup102178(string P_0, int P_1, TextBlock P_2)
	{
		string text = global::E.EP.o__dup594(P_0, P_1) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrd();
		try
		{
			bool flag = false;
			for (int num = 0; num < 5; num++)
			{
				if (flag)
				{
					break;
				}
				await Task.Delay(400);
				using HttpResponseMessage httpResponseMessage = await vJk.PostAsync(text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrO() + Uri.EscapeDataString(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrH())), new StringContent(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				httpResponseMessage.EnsureSuccessStatusCode();
				flag = httpResponseMessage.StatusCode == HttpStatusCode.Accepted;
			}
			if (!flag)
			{
				await P_2.Dispatcher.InvokeAsync(() => P_2.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLj()));
				return;
			}
			await Task.Delay(TimeSpan.FromSeconds(4L));
			using HttpResponseMessage httpResponseMessage2 = await vJk.PostAsync(text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrU(), new StringContent(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			httpResponseMessage2.EnsureSuccessStatusCode();
			await P_2.Dispatcher.InvokeAsync(() => P_2.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLn()));
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException) ? true : false)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrc() + ex.Message);
			await P_2.Dispatcher.InvokeAsync(() => P_2.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLJ()));
		}
	}

	private static UIElement o__dup102179(Func<IReadOnlyList<global::Q.QE>> P_0, Action<IReadOnlyList<global::Q.QE>> P_1)
	{
		QZ qZ = new QZ();
		qZ.QlF = P_0;
		qZ.Qlx = P_1;
		qZ.QlD = new StackPanel();
		qZ.Qlp = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		qZ.Qlp.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		qZ.Qla = null;
		qZ.Qlg = false;
		qZ.o();
		return qZ.QlD;
	}

	private static System.Windows.Media.FontFamily o__dup102180(string P_0, string P_1)
	{
		try
		{
			if (Directory.Exists(BG.QHL))
			{
				return new System.Windows.Media.FontFamily(new Uri(BG.QHL.TrimEnd('\\') + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAZ()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAN() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C() + P_1);
			}
		}
		catch (Exception ex)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAl() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
		return new System.Windows.Media.FontFamily(P_1);
	}

	private static void o__dup102181(System.Windows.Media.Color P_0)
	{
		vJC = o__dup102172(P_0.R, P_0.G, P_0.B, byte.MaxValue);
		vnU = vJZ;
		vnc = vJN;
		vnh = o__dup102175(220, 217, 210);
		vnI = vJN;
		NZ.o(vJB, vJX);
		NR.o(vJB);
	}

	private static FrameworkElement o__dup102182(LucideIcon P_0, double P_1 = 17.0)
	{
		System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle();
		rectangle.Width = P_1;
		rectangle.Height = P_1;
		rectangle.OpacityMask = new ImageBrush(v__dup102242(P_0, P_1));
		rectangle.SnapsToDevicePixels = true;
		rectangle.SetBinding(Shape.FillProperty, new Binding(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAC())
		{
			RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(Control), 1)
		});
		return rectangle;
	}

	private static ImageSource v__dup102242(LucideIcon P_0, double P_1)
	{
		int num = (int)Math.Ceiling(P_1 * 3.0);
		if (vJF.TryGetValue((P_0, num), out ImageSource value))
		{
			return value;
		}
		using SKBitmap sKBitmap = new SKBitmap(new SKImageInfo(num, num, SKColorType.Bgra8888, SKAlphaType.Premul));
		using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
		{
			sKCanvas.Clear(SKColors.Transparent);
			XM.o__dup101901(sKCanvas, P_0, SKRect.Create(0f, 0f, num, num), SKColors.White);
		}
		BitmapSource bitmapSource = BitmapSource.Create(num, num, 96.0, 96.0, PixelFormats.Pbgra32, null, sKBitmap.Bytes, sKBitmap.RowBytes);
		bitmapSource.Freeze();
		vJF[(P_0, num)] = bitmapSource;
		return bitmapSource;
	}

	private static LucideIcon l__dup102286(string P_0)
	{
		if (P_0 == "Wallpaper")
		{
			return LucideIcon.Image;
		}
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 7:
				switch (P_0[0])
				{
				case 'G':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgE()))
					{
						break;
					}
					return LucideIcon.Sliders;
				case 'T':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xg()))
					{
						break;
					}
					return LucideIcon.PanelBottom;
				case 'W':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rj()))
					{
						break;
					}
					return LucideIcon.Gauge;
				}
				break;
			case 6:
				switch (P_0[0])
				{
				case 'I':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RJ()))
					{
						break;
					}
					return LucideIcon.AppWindow;
				case 'P':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZV()))
					{
						break;
					}
					return LucideIcon.LayoutGrid;
				case 'G':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgC()))
					{
						break;
					}
					return LucideIcon.Gamepad;
				}
				break;
			case 5:
				switch (P_0[0])
				{
				case 'C':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwU()))
					{
						break;
					}
					return LucideIcon.Mic;
				case 'T':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfl()))
					{
						break;
					}
					return LucideIcon.Zap;
				case 'A':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpE()))
					{
						break;
					}
					return LucideIcon.Info;
				}
				break;
			case 9:
				switch (P_0[0])
				{
				case 'S':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.kR()))
					{
						break;
					}
					return LucideIcon.Radio;
				case 'A':
					if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwn()))
					{
						break;
					}
					return LucideIcon.Terminal;
				}
				break;
			case 13:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgk()))
				{
					break;
				}
				return LucideIcon.Eye;
			case 10:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgS()))
				{
					break;
				}
				return LucideIcon.Palette;
			case 4:
				if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vfi()))
				{
					break;
				}
				return LucideIcon.Keyboard;
			}
		}
		return LucideIcon.LayoutGrid;
	}

	private static UIElement C__dup102288(string P_0)
	{
		return new StackPanel
		{
			Margin = new Thickness(0.0, 6.0, 0.0, 4.0),
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lc()).ToUpperInvariant(),
					Foreground = vJl,
					FontFamily = vJD,
					FontSize = 10.5
				},
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(P_0),
					Foreground = vJZ,
					FontFamily = vJM,
					FontSize = 30.0,
					FontWeight = FontWeights.Bold,
					Margin = new Thickness(0.0, 2.0, 0.0, 0.0),
					TextWrapping = TextWrapping.Wrap
				}
			}
		};
	}

	private static (UIElement Content, UIElement Pixel) M__dup102290(string P_0)
	{
		Grid grid = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		FrameworkElement frameworkElement = o__dup102182(l__dup102286(P_0));
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(frameworkElement);
		TextBlock element = new TextBlock
		{
			Text = Zm.v__dup100570(P_0),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(11.0, 0.0, 8.0, 0.0),
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		Grid.SetColumn(element, 1);
		grid.Children.Add(element);
		System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
		{
			Width = 5.0,
			Height = 5.0,
			Fill = vJC,
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = Visibility.Hidden
		};
		Grid.SetColumn(rectangle, 2);
		grid.Children.Add(rectangle);
		return (Content: grid, Pixel: rectangle);
	}

	private static Grid o__dup102183(string P_0, string P_1, IReadOnlyList<(string Key, string Label)> options, string P_3, Func<string, System.Windows.Media.Color> P_4, Action<string> P_5)
	{
		WrapPanel wrapPanel = new WrapPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			MaxWidth = 300.0
		};
		List<ToggleButton> QlK = new List<ToggleButton>();
		string QlV = P_3;
		foreach (var option in options)
		{
			string item = option.Key;
			string item2 = option.Label;
			ToggleButton toggleButton = new ToggleButton
			{
				IsChecked = (item == P_3),
				Tag = item,
				Width = 30.0,
				Height = 30.0,
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
				Cursor = Cursors.Hand,
				ToolTip = Zm.v__dup100570(item2),
				Background = new SolidColorBrush(P_4(item)),
				Template = w__dup102305()
			};
			AutomationProperties.SetName(toggleButton, Zm.v__dup100570(item2));
			toggleButton.Checked += (object obj, RoutedEventArgs e2) =>
			{
				ToggleButton toggleButton2 = (ToggleButton)obj;
				foreach (ToggleButton item3 in QlK)
				{
					if (item3 != toggleButton2)
					{
						item3.IsChecked = false;
					}
				}
				if (!((string)toggleButton2.Tag == QlV))
				{
					QlV = (string)toggleButton2.Tag;
					P_5(QlV);
				}
			};
			toggleButton.Unchecked += (object obj, RoutedEventArgs e2) =>
			{
				if (QlK.All((ToggleButton toggleButton2) => toggleButton2.IsChecked != true))
				{
					((ToggleButton)obj).IsChecked = true;
				}
			};
			QlK.Add(toggleButton);
			wrapPanel.Children.Add(toggleButton);
		}
		return o__dup102139(P_0, P_1, wrapPanel, true);
	}

	private static ControlTemplate w__dup102305()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Grid));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(Ellipse), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAM());
		frameworkElementFactory2.SetValue(Shape.StrokeProperty, System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory2.SetValue(Shape.StrokeThicknessProperty, 1.5);
		frameworkElementFactory2.SetValue(Shape.FillProperty, System.Windows.Media.Brushes.Transparent);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		FrameworkElementFactory frameworkElementFactory3 = new FrameworkElementFactory(typeof(Ellipse));
		frameworkElementFactory3.SetValue(FrameworkElement.WidthProperty, 20.0);
		frameworkElementFactory3.SetValue(FrameworkElement.HeightProperty, 20.0);
		frameworkElementFactory3.SetValue(Shape.FillProperty, new TemplateBindingExtension(Control.BackgroundProperty));
		frameworkElementFactory3.SetValue(Shape.StrokeProperty, vnt);
		frameworkElementFactory3.SetValue(Shape.StrokeThicknessProperty, 1.0);
		frameworkElementFactory.AppendChild(frameworkElementFactory3);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(ToggleButton))
		{
			VisualTree = frameworkElementFactory
		};
		Trigger trigger = new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		trigger.Setters.Add(new Setter(Shape.StrokeProperty, vnt, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAM()));
		controlTemplate.Triggers.Add(trigger);
		Trigger trigger2 = new Trigger
		{
			Property = ToggleButton.IsCheckedProperty,
			Value = true
		};
		trigger2.Setters.Add(new Setter(Shape.StrokeProperty, vJZ, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAM()));
		controlTemplate.Triggers.Add(trigger2);
		Trigger trigger3 = new Trigger
		{
			Property = UIElement.IsKeyboardFocusedProperty,
			Value = true
		};
		trigger3.Setters.Add(new Setter(Shape.StrokeProperty, vJZ, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAM()));
		controlTemplate.Triggers.Add(trigger3);
		return controlTemplate;
	}

	private static FrameworkElementFactory f__dup102307()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(System.Windows.Shapes.Rectangle));
		frameworkElementFactory.SetValue(FrameworkElement.WidthProperty, 13.0);
		frameworkElementFactory.SetValue(FrameworkElement.HeightProperty, 13.0);
		frameworkElementFactory.SetValue(Shape.FillProperty, vnH);
		frameworkElementFactory.SetValue(UIElement.OpacityMaskProperty, new ImageBrush(v__dup102242(LucideIcon.ChevronDown, 13.0)));
		frameworkElementFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Right);
		frameworkElementFactory.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory.SetValue(FrameworkElement.MarginProperty, new Thickness(0.0, 0.0, 10.0, 0.0));
		frameworkElementFactory.SetValue(UIElement.IsHitTestVisibleProperty, false);
		return frameworkElementFactory;
	}

	private static System.Windows.Media.Color v__dup102243(string P_0, string P_1)
	{
		SKColor sKColor = XH.o(P_0, P_1).E();
		return System.Windows.Media.Color.FromRgb(sKColor.Red, sKColor.Green, sKColor.Blue);
	}

	private static bool R__dup102259(string P_0, string P_1)
	{
		return global::R.RJ.v(P_0) == global::R.RJ.v(P_1);
	}

	private static FrameworkElement o__dup102184(global::W.WI P_0, Action<Func<global::W.WI, global::W.WI>> P_1, Nk P_2)
	{
		Qd CS_0024_003C_003E8__locals44 = new Qd();
		CS_0024_003C_003E8__locals44.QCW = P_2;
		CS_0024_003C_003E8__locals44.QCk = P_1;
		CS_0024_003C_003E8__locals44.Qlz = global::R.RJ.o__dup134(P_0.vZ());
		CS_0024_003C_003E8__locals44.QlP = P_0.vN();
		CS_0024_003C_003E8__locals44.Qlm = CS_0024_003C_003E8__locals44.Qlz;
		CS_0024_003C_003E8__locals44.QlG = CS_0024_003C_003E8__locals44.QlP;
		CS_0024_003C_003E8__locals44.QCR = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals44.QCQ = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAD(), () =>
		{
		});
		CS_0024_003C_003E8__locals44.QCQ.Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
		CS_0024_003C_003E8__locals44.QCE = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		CS_0024_003C_003E8__locals44.QCE.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals44.QCo = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals44.QCo.Margin = new Thickness(0.0);
		CS_0024_003C_003E8__locals44.QCv = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAF(), vnu, 11.5);
		CS_0024_003C_003E8__locals44.QCv.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals44.QCv.VerticalAlignment = VerticalAlignment.Center;
		CS_0024_003C_003E8__locals44.QCQ.Click += delegate
		{
			ContextMenu contextMenu = new ContextMenu
			{
				PlacementTarget = CS_0024_003C_003E8__locals44.QCQ,
				Placement = PlacementMode.Bottom
			};
			string[] array = (CS_0024_003C_003E8__locals44.QCW.QUL?.Invoke() ?? Array.Empty<string>()).Where((string text2) => !CS_0024_003C_003E8__locals44.QlG.Any((string text3) => R__dup102259(text3, text2))).OrderBy(global::R.RJ.R, StringComparer.CurrentCultureIgnoreCase).ToArray();
			if (array.Length == 0)
			{
				contextMenu.Items.Add(new MenuItem
				{
					Header = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyN()),
					IsEnabled = false
				});
			}
			string[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				Qd QCM = CS_0024_003C_003E8__locals44;
				string QCC = array2[num];
				string text = global::R.RJ.R(QCC);
				MenuItem menuItem = new MenuItem
				{
					Header = (string.Equals(text, QCC, StringComparison.OrdinalIgnoreCase) ? text : (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyl() + QCC + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq()))
				};
				menuItem.Click += delegate
				{
					string text2 = QCM.Qlm;
					IReadOnlyList<string> readOnlyList = QCM.QlG;
					int num2 = 0;
					string[] array3 = new string[1 + readOnlyList.Count];
					foreach (string item in readOnlyList)
					{
						array3[num2] = item;
						num2++;
					}
					array3[num2] = QCC;
					QCM.o(text2, new _003C_003Ez__ReadOnlyArray<string>(array3));
				};
				contextMenu.Items.Add(menuItem);
			}
			contextMenu.IsOpen = true;
		};
		CS_0024_003C_003E8__locals44.QCo.Click += delegate
		{
			CS_0024_003C_003E8__locals44.Q();
		};
		Q__dup102267(() =>
		{
			Qd QCx = CS_0024_003C_003E8__locals44;
			if (CS_0024_003C_003E8__locals44.o())
			{
				string text = CS_0024_003C_003E8__locals44.Qlm;
				IReadOnlyList<string> readOnlyList = CS_0024_003C_003E8__locals44.QlG;
				IReadOnlyList<string> QCF = readOnlyList;
				string QCD = text;
				o__dup102196(CS_0024_003C_003E8__locals44.QCo, () =>
				{
					QCx.QCk((global::W.WI wI2) =>
					{
						global::W.WI wI = wI2.Qa();
						wI.l(QCD);
						wI.R__dup100303(QCF);
						return wI;
					});
				}, () =>
				{
					QCx.Qlz = QCD;
					QCx.QlP = QCF;
					QCx.R();
					QCx.QCv.Visibility = ((!QCx.o()) ? Visibility.Collapsed : Visibility.Visible);
				}, () => CS_0024_003C_003E8__locals44.Qlm != CS_0024_003C_003E8__locals44.Qlz || !CS_0024_003C_003E8__locals44.QlG.SequenceEqual(CS_0024_003C_003E8__locals44.QlP, StringComparer.OrdinalIgnoreCase));
			}
		});
		Border border = o__dup102149(vJx, CS_0024_003C_003E8__locals44.Qlm, (string text) =>
		{
			CS_0024_003C_003E8__locals44.o(text, CS_0024_003C_003E8__locals44.QlG);
		}, 460.0);
		border.HorizontalAlignment = HorizontalAlignment.Left;
		border.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals44.R();
		CS_0024_003C_003E8__locals44.v();
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 14.0)
		};
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAx(), vnO, 14.0, FontWeights.SemiBold));
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAp(), vnH, 12.0);
		textBlock.Margin = new Thickness(0.0, 3.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(border);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals44.QCR);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals44.QCE);
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.Children.Add(CS_0024_003C_003E8__locals44.QCo);
		Grid.SetColumn(CS_0024_003C_003E8__locals44.QCv, 1);
		grid.Children.Add(CS_0024_003C_003E8__locals44.QCv);
		stackPanel.Children.Add(grid);
		o__dup102197(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAx(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAp(), stackPanel);
		return stackPanel;
	}

	private static StackPanel o__dup102185(global::W.WI P_0, Action<Func<global::W.WI, global::W.WI>> P_1)
	{
		NZ QCa = new NZ(P_0.E())
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		vJp.RemoveAll((WeakReference<NZ> weakReference) => !weakReference.TryGetTarget(out NZ _));
		vJp.Add(new WeakReference<NZ>(QCa));
		QCa.o((bool flag) =>
		{
			P_1((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.R__dup100299(flag);
				return wI;
			});
			foreach (WeakReference<NZ> item in vJp)
			{
				if (item.TryGetTarget(out var target) && target != QCa)
				{
					target.o(flag, false);
				}
			}
		});
		return o__dup102186(o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAa(), QCa, true));
	}

	private static StackPanel o__dup102186(Grid P_0)
	{
		P_0.Margin = new Thickness(P_0.Margin.Left, P_0.Margin.Top, P_0.Margin.Right, 6.0);
		return new StackPanel
		{
			Children = 
			{
				(UIElement)P_0,
				(UIElement)o__dup102187(new Thickness(0.0, 0.0, 0.0, 14.0))
			}
		};
	}

	private static TextBlock o__dup102187(Thickness P_0)
	{
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAe(), vnu, 11.5);
		textBlock.Margin = P_0;
		return textBlock;
	}

	private static UIElement o__dup102188(Func<IReadOnlyList<global::W.WO>> P_0, Action<IReadOnlyList<global::W.WO>> P_1)
	{
		Qu CS_0024_003C_003E8__locals31 = new Qu();
		CS_0024_003C_003E8__locals31.QCd = P_1;
		CS_0024_003C_003E8__locals31.QCO = new StackPanel();
		CS_0024_003C_003E8__locals31.QCH = false;
		CS_0024_003C_003E8__locals31.QCw = (from wO in P_0()
			where wO.v().Length > 0
			select wO).ToArray();
		CS_0024_003C_003E8__locals31.QCt = CS_0024_003C_003E8__locals31.QCw;
		CS_0024_003C_003E8__locals31.QCf = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnu, 12.0, FontWeights.SemiBold);
		CS_0024_003C_003E8__locals31.QCf.Margin = new Thickness(16.0, 0.0, 16.0, 12.0);
		CS_0024_003C_003E8__locals31.QCf.Visibility = Visibility.Collapsed;
		CS_0024_003C_003E8__locals31.QCA = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals31.QCA.Click += delegate
		{
			CS_0024_003C_003E8__locals31.R();
		};
		Q__dup102267(() =>
		{
			Qu QCu = CS_0024_003C_003E8__locals31;
			if (CS_0024_003C_003E8__locals31.o())
			{
				IReadOnlyList<global::W.WO> QCh = CS_0024_003C_003E8__locals31.QCt;
				IReadOnlyList<global::W.WO> QCI = CS_0024_003C_003E8__locals31.QCw;
				o__dup102196(CS_0024_003C_003E8__locals31.QCA, () =>
				{
					QCu.QCd(QCh);
				}, () =>
				{
					QCu.QCw = QCh;
					QCu.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + o__dup102192(QCI, QCh, (string text) => o__dup102131(text, vnB ?? Array.Empty<o>()).Name));
					QCu.Q();
				}, () => CS_0024_003C_003E8__locals31.QCt.Count != CS_0024_003C_003E8__locals31.QCw.Count || CS_0024_003C_003E8__locals31.QCt.Any((global::W.WO value) => !CS_0024_003C_003E8__locals31.QCw.Contains(value)));
			}
		});
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAt(), vnH, 11.5);
		Button element = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAw(), () =>
		{
			v__dup102230((string text) =>
			{
				if (CS_0024_003C_003E8__locals31.QCt.Any((global::W.WO wO2) => string.Equals(wO2.v(), text, StringComparison.OrdinalIgnoreCase)))
				{
					CS_0024_003C_003E8__locals31.o(Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyg(), d__dup102312(text)));
				}
				else
				{
					global::W.WO wO = CS_0024_003C_003E8__locals31.QCw.FirstOrDefault((global::W.WO wO2) => string.Equals(wO2.v(), text, StringComparison.OrdinalIgnoreCase));
					IReadOnlyList<global::W.WO> readOnlyList = CS_0024_003C_003E8__locals31.QCt;
					int num = 0;
					global::W.WO[] array = new global::W.WO[1 + readOnlyList.Count];
					foreach (global::W.WO item in readOnlyList)
					{
						array[num] = item;
						num++;
					}
					array[num] = wO ?? new global::W.WO(text, AppBehaviour.Hide);
					CS_0024_003C_003E8__locals31.o(new _003C_003Ez__ReadOnlyArray<global::W.WO>(array));
				}
			});
		});
		CS_0024_003C_003E8__locals31.QCA.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children = 
			{
				(UIElement)element,
				(UIElement)CS_0024_003C_003E8__locals31.QCA
			}
		};
		CS_0024_003C_003E8__locals31.Q();
		return new Border
		{
			Background = vne,
			CornerRadius = new CornerRadius(10.0),
			Child = new StackPanel
			{
				Children = 
				{
					(UIElement)CS_0024_003C_003E8__locals31.QCO,
					(UIElement)o__dup102141(textBlock, stackPanel),
					(UIElement)CS_0024_003C_003E8__locals31.QCf
				}
			}
		};
	}

	private static Grid A__dup102309()
	{
		return new Grid
		{
			Margin = new Thickness(16.0, 10.0, 16.0, 12.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			},
			RowDefinitions = 
			{
				new RowDefinition
				{
					Height = GridLength.Auto
				},
				new RowDefinition
				{
					Height = GridLength.Auto
				}
			}
		};
	}

	private static StackPanel v__dup102244(Grid P_0)
	{
		return new StackPanel
		{
			Children = 
			{
				(UIElement)P_0,
				(UIElement)new Border
				{
					Height = 1.0,
					Background = vnf,
					Margin = new Thickness(16.0, 0.0, 16.0, 0.0)
				}
			}
		};
	}

	private static Button o__dup102189(Button P_0)
	{
		P_0.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		P_0.VerticalAlignment = VerticalAlignment.Center;
		Grid.SetColumn(P_0, 1);
		return P_0;
	}

	private static StackPanel o__dup102190(string P_0, string P_1, ImageSource? icon, UIElement P_3, bool P_4)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0),
			Children = { (UIElement)((icon == null) ? o__dup102182(LucideIcon.AppWindow, 18.0) : new System.Windows.Controls.Image
			{
				Source = icon,
				Width = 20.0,
				Height = 20.0
			}) }
		};
		StackPanel stackPanel2 = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0)
		};
		TextBlock textBlock = o__dup102174(P_0, vnO, 13.0, FontWeights.SemiBold);
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.TextWrapping = TextWrapping.NoWrap;
		if (P_4)
		{
			textBlock.TextDecorations = TextDecorations.Strikethrough;
		}
		stackPanel2.Children.Add(textBlock);
		if (!string.Equals(P_0, P_1, StringComparison.OrdinalIgnoreCase))
		{
			stackPanel2.Children.Add(o__dup102174(P_1, vnH, 11.0));
		}
		stackPanel.Children.Add(stackPanel2);
		stackPanel.Children.Add(P_3);
		return stackPanel;
	}

	private static bool o__dup102191(global::W.WO P_0, global::W.WO P_1)
	{
		return string.Equals(P_0.v(), P_1.v(), StringComparison.OrdinalIgnoreCase);
	}

	private static string o__dup102192(IReadOnlyList<global::W.WO> P_0, IReadOnlyList<global::W.WO> P_1, Func<string, string> P_2)
	{
		global::W.WO[] array = P_1.Where((global::W.WO value) => !P_0.Contains(value)).ToArray();
		global::W.WO[] array2 = P_0.Where((global::W.WO wO) => !P_1.Any((global::W.WO wO2) => o__dup102191(wO2, wO))).ToArray();
		if (array.Length == 1 && array2.Length == 0)
		{
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAf(), P_2(array[0].v()), Zm.v__dup100570(o__dup102193(array[0].R())));
		}
		if (array.Length == 0 && array2.Length == 1)
		{
			return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAA(), P_2(array2[0].v()));
		}
		return Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAd(), array.Length + array2.Length);
	}

	private static string o__dup102193(AppBehaviour P_0)
	{
		return P_0 switch
		{
			AppBehaviour.Normal => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAO(), 
			AppBehaviour.Slim => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAH(), 
			AppBehaviour.Game => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAU(), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mR(), 
		};
	}

	private static string v__dup102245(AppBehaviour P_0)
	{
		return P_0 switch
		{
			AppBehaviour.Normal => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAc(), 
			AppBehaviour.Slim => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAh(), 
			AppBehaviour.Game => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAI(), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAu(), 
		};
	}

	private static IReadOnlyList<global::W.WO> o__dup102194(IReadOnlyList<global::W.WO> P_0, int P_1, global::W.WO P_2)
	{
		return P_0.Select((global::W.WO wO, int num) => (num != P_1) ? wO : P_2).ToArray();
	}

	private static void R__dup102260(Action P_0)
	{
		if (vJa >= vnm)
		{
			P_0();
		}
		else
		{
			vJe.Add((vnm, P_0));
		}
	}

	private static void o__dup102195(int P_0)
	{
		if (P_0 <= vJa)
		{
			return;
		}
		vJa = P_0;
		(int Number, Action Done)[] array = vJe.Where(((int Number, Action Done) tuple) => tuple.Number <= P_0).ToArray();
		vJe.RemoveAll(((int Number, Action Done) tuple) => tuple.Number <= P_0);
		(int, Action)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			Action item = array2[num].Item2;
			try
			{
				item();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAS() + ex.Message);
			}
		}
	}

	private static void Q__dup102267(Action P_0)
	{
		vJt.Add(P_0);
	}

	private static void d__dup102311()
	{
		Action[] array = vJt.ToArray();
		foreach (Action action in array)
		{
			try
			{
				action();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAK() + ex.Message);
			}
		}
	}

	private static void o__dup102196(Button P_0, Action P_1, Action P_2, Func<bool> P_3)
	{
		P_1();
		P_0.Content = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAV());
		P_0.IsEnabled = false;
		P_0.Opacity = 1.0;
		bool QMW = false;
		DispatcherTimer QME = new DispatcherTimer
		{
			Interval = vJw
		};
		QME.Tick += delegate
		{
			QME.Stop();
			if (!QMW)
			{
				o__dup102158(P_0, true);
			}
		};
		QME.Start();
		R__dup102260(() =>
		{
			QMW = true;
			QME.Stop();
			P_2();
			if (P_3())
			{
				o__dup102158(P_0, true);
			}
			else
			{
				o__dup102159(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
			}
		});
	}

	private static Border D__dup102292(string P_0 = "Not saved")
	{
		TextBlock textBlock = o__dup102174(P_0, vnu, 10.5, FontWeights.SemiBold);
		textBlock.TextWrapping = TextWrapping.NoWrap;
		return new Border
		{
			BorderBrush = vnu,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(8.0),
			Padding = new Thickness(6.0, 1.0, 6.0, 1.0),
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Child = textBlock,
			ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAs())
		};
	}

	private static void o__dup102197(string P_0, string P_1, FrameworkElement P_2)
	{
		string text = vJd;
		if (text != null && P_0.Length > 0)
		{
			vJA.Add((text, Zm.v__dup100570(P_0), (P_1.Length > 0) ? Zm.v__dup100570(P_1) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_2));
		}
	}

	private static List<(string Page, string Title, string Description, FrameworkElement Row)> F__dup102294(string P_0)
	{
		string[] QMZ = P_0.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		if (QMZ.Length == 0)
		{
			return new List<(string, string, string, FrameworkElement)>();
		}
		return (from tuple in vJA
			where QMZ.All((string text) => Q__dup102268(tuple.Title, text) || Q__dup102268(tuple.Description, text) || Q__dup102268(Zm.v__dup100570(tuple.Page), text))
			orderby QMZ.Count((string text) => Q__dup102268(tuple.Title, text)) descending
			select tuple).Take(40).ToList();
	}

	private static (FrameworkElement Box, TextBox Input) O__dup102313()
	{
		TextBox QMM = new TextBox
		{
			Background = System.Windows.Media.Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = vnO,
			CaretBrush = vnO,
			FontFamily = vJM,
			FontSize = 13.0,
			VerticalContentAlignment = VerticalAlignment.Center,
			Padding = new Thickness(0.0)
		};
		QMM.Resources[System.Windows.SystemColors.HighlightBrushKey] = vJC;
		TextBlock QMC = new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAY()),
			Foreground = vJl,
			FontFamily = vJM,
			FontSize = 13.0,
			IsHitTestVisible = false,
			VerticalAlignment = VerticalAlignment.Center,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		QMM.TextChanged += delegate
		{
			QMC.Visibility = ((QMM.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		};
		FrameworkElement frameworkElement = o__dup102182(LucideIcon.Search, 15.0);
		frameworkElement.Margin = new Thickness(0.0, 0.0, 9.0, 0.0);
		frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		Grid grid = new Grid();
		grid.Children.Add(QMC);
		grid.Children.Add(QMM);
		DockPanel dockPanel = new DockPanel();
		DockPanel.SetDock(frameworkElement, Dock.Left);
		dockPanel.Children.Add(frameworkElement);
		dockPanel.Children.Add(grid);
		Border QMD = new Border
		{
			Height = 34.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0),
			Padding = new Thickness(11.0, 0.0, 11.0, 0.0),
			CornerRadius = new CornerRadius(17.0),
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			Background = vnA,
			Child = new ContentControl
			{
				Content = dockPanel,
				Foreground = vnH,
				Focusable = false,
				IsTabStop = false
			},
			Cursor = Cursors.IBeam
		};
		QMD.MouseLeftButtonDown += delegate
		{
			QMM.Focus();
		};
		QMM.GotKeyboardFocus += delegate
		{
			QMD.BorderBrush = vnd;
		};
		QMM.LostKeyboardFocus += delegate
		{
			QMD.BorderBrush = vnt;
		};
		return (Box: QMD, Input: QMM);
	}

	private static StackPanel o__dup102198(string P_0, Action<string, FrameworkElement> P_1)
	{
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(36.0, 4.0, 36.0, 28.0)
		};
		List<(string, string, string, FrameworkElement)> list = F__dup102294(P_0);
		StackPanel stackPanel2 = new StackPanel
		{
			Margin = new Thickness(0.0, 6.0, 0.0, 18.0)
		};
		stackPanel2.Children.Add(new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAL()).ToUpperInvariant(),
			Foreground = vJl,
			FontFamily = vJD,
			FontSize = 10.5
		});
		stackPanel2.Children.Add(new TextBlock
		{
			Text = ((list.Count == 0) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAq(), P_0) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAy(), (list.Count == 1) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAT()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAr(), list.Count), P_0)),
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 24.0,
			FontWeight = FontWeights.Bold,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
		});
		stackPanel.Children.Add(stackPanel2);
		if (list.Count == 0)
		{
			stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAi(), vnH, 12.5));
			return stackPanel;
		}
		StackPanel stackPanel3 = new StackPanel();
		foreach (var item in list)
		{
			(string Page, string Title, string Description, FrameworkElement Row) QMp = item;
			TextBlock element = o__dup102174(QMp.Title, vnO, 14.0, FontWeights.SemiBold);
			TextBlock element2 = new TextBlock
			{
				Text = Zm.v__dup100570(QMp.Page),
				Foreground = vJl,
				FontFamily = vJD,
				FontSize = 10.5,
				Margin = new Thickness(0.0, 3.0, 0.0, 0.0)
			};
			StackPanel stackPanel4 = new StackPanel();
			stackPanel4.Children.Add(element);
			if (QMp.Description.Length > 0)
			{
				TextBlock element3 = new TextBlock
				{
					Text = QMp.Description.Split('\n')[0],
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 12.0,
					TextTrimming = TextTrimming.CharacterEllipsis,
					Margin = new Thickness(0.0, 3.0, 0.0, 0.0)
				};
				stackPanel4.Children.Add(element3);
			}
			stackPanel4.Children.Add(element2);
			Button QMx = new Button
			{
				Content = stackPanel4,
				HorizontalContentAlignment = HorizontalAlignment.Stretch,
				Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
				Background = System.Windows.Media.Brushes.Transparent,
				Foreground = vnO,
				BorderThickness = new Thickness(0.0),
				Cursor = Cursors.Hand,
				Template = t__dup102303()
			};
			QMx.MouseEnter += delegate
			{
				QMx.Background = vne;
			};
			QMx.MouseLeave += delegate
			{
				QMx.Background = System.Windows.Media.Brushes.Transparent;
			};
			QMx.Click += delegate
			{
				P_1(QMp.Page, QMp.Row);
			};
			stackPanel3.Children.Add(QMx);
			stackPanel3.Children.Add(new Border
			{
				Height = 1.0,
				Background = vnf,
				Margin = new Thickness(12.0, 0.0, 12.0, 0.0)
			});
		}
		stackPanel.Children.Add(new Border
		{
			BorderBrush = vnf,
			BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0),
			Child = stackPanel3
		});
		return stackPanel;
	}

	private static void o__dup102199(ScrollViewer P_0, FrameworkElement P_1)
	{
		P_0.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)(() =>
		{
			if (P_0.Content is Visual ancestor && P_1.IsDescendantOf(ancestor))
			{
				double num = P_1.TransformToAncestor(ancestor).Transform(new System.Windows.Point(0.0, 0.0)).Y;
				P_0.ScrollToVerticalOffset(Math.Max(0.0, num - 80.0));
				Panel QMw = P_1 as Panel;
				if (QMw != null)
				{
					System.Windows.Media.Brush QMf = QMw.Background;
					QMw.Background = vne;
					DispatcherTimer QMt = new DispatcherTimer
					{
						Interval = TimeSpan.FromMilliseconds(1400L)
					};
					QMt.Tick += delegate
					{
						QMt.Stop();
						QMw.Background = QMf;
					};
					QMt.Start();
				}
			}
		}));
	}

	private static FrameworkElement v__dup102246(global::W.WI P_0, Action<Func<global::W.WI, global::W.WI>> P_1, Nk P_2)
	{
		Ev CS_0024_003C_003E8__locals16 = new Ev();
		CS_0024_003C_003E8__locals16.QMd = P_1;
		CS_0024_003C_003E8__locals16.QMc = P_2;
		CS_0024_003C_003E8__locals16.QMA = P_0.Rz();
		CS_0024_003C_003E8__locals16.QMO = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals16.QMH = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAD(), () =>
		{
		});
		CS_0024_003C_003E8__locals16.QMH.Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
		CS_0024_003C_003E8__locals16.QMU = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		CS_0024_003C_003E8__locals16.QMU.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals16.QMH.Click += delegate
		{
			ContextMenu contextMenu = new ContextMenu
			{
				PlacementTarget = CS_0024_003C_003E8__locals16.QMH,
				Placement = PlacementMode.Bottom
			};
			IReadOnlyList<string> source;
			try
			{
				source = CS_0024_003C_003E8__locals16.QMc.QUy?.Invoke() ?? Array.Empty<string>();
			}
			catch (Exception ex)
			{
				global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyw() + ex.Message);
				source = Array.Empty<string>();
			}
			(string Id, string Name)[] array = (from text2 in source
				where !global::W.WF.o__dup147(CS_0024_003C_003E8__locals16.QMA, text2)
				select (Id: text2, Name: BO.o(text2))).OrderBy(((string Id, string Name) tuple2) => tuple2.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
			if (array.Length == 0)
			{
				contextMenu.Items.Add(new MenuItem
				{
					Header = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyf()),
					IsEnabled = false
				});
			}
			(string, string)[] array2 = array;
			for (int num = 0; num < array2.Length; num++)
			{
				Ev QMs = CS_0024_003C_003E8__locals16;
				(string, string) tuple = array2[num];
				string QMV = tuple.Item1;
				string item = tuple.Item2;
				string text = global::W.WF.R__dup155(QMV);
				MenuItem menuItem = new MenuItem
				{
					Header = (string.Equals(item, text, StringComparison.CurrentCultureIgnoreCase) ? item : (item + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyl() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq()))
				};
				menuItem.Click += delegate
				{
					IReadOnlyList<string> readOnlyList = QMs.QMA;
					int num2 = 0;
					string[] array3 = new string[1 + readOnlyList.Count];
					foreach (string item2 in readOnlyList)
					{
						array3[num2] = item2;
						num2++;
					}
					array3[num2] = QMV;
					QMs.o(new _003C_003Ez__ReadOnlyArray<string>(array3));
				};
				contextMenu.Items.Add(menuItem);
			}
			contextMenu.IsOpen = true;
		};
		CS_0024_003C_003E8__locals16.o();
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 14.0)
		};
		stackPanel.Children.Add(o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAb(), vnO, 14.0, FontWeights.SemiBold));
		TextBlock textBlock = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAj(), vnH, 12.0);
		textBlock.Margin = new Thickness(0.0, 3.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals16.QMO);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals16.QMU);
		o__dup102197(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAb(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAj(), stackPanel);
		return stackPanel;
	}

	private static UIElement o__dup102200(Func<IReadOnlyList<global::Q.Qt>> P_0, Action<IReadOnlyList<global::Q.Qt>> P_1)
	{
		EW CS_0024_003C_003E8__locals9 = new EW();
		CS_0024_003C_003E8__locals9.QMy = P_0;
		CS_0024_003C_003E8__locals9.QMr = P_1;
		CS_0024_003C_003E8__locals9.QML = new StackPanel();
		CS_0024_003C_003E8__locals9.QMY = new List<Action>();
		Q__dup102267(() =>
		{
			Action[] array = CS_0024_003C_003E8__locals9.QMY.ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				array[num]();
			}
		});
		CS_0024_003C_003E8__locals9.v();
		vJO = () =>
		{
			CS_0024_003C_003E8__locals9.o();
			CS_0024_003C_003E8__locals9.v();
		};
		return new Border
		{
			Background = vne,
			CornerRadius = new CornerRadius(10.0),
			Child = CS_0024_003C_003E8__locals9.QML
		};
	}

	private static Grid o__dup102201(global::Q.Qt P_0, Func<IReadOnlyList<global::Q.Qt>> P_1, Action<IReadOnlyList<global::Q.Qt>> P_2, Action P_3, List<Action> P_4)
	{
		Ek CS_0024_003C_003E8__locals82 = new Ek();
		CS_0024_003C_003E8__locals82.QMb = P_1;
		CS_0024_003C_003E8__locals82.QMj = P_2;
		CS_0024_003C_003E8__locals82.QMm = P_4;
		CS_0024_003C_003E8__locals82.QMz = P_3;
		CS_0024_003C_003E8__locals82.QMq = P_0;
		CS_0024_003C_003E8__locals82.QMJ = new Grid
		{
			Margin = new Thickness(16.0, 10.0, 16.0, 10.0)
		};
		CS_0024_003C_003E8__locals82.QMJ.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		CS_0024_003C_003E8__locals82.QMJ.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		CS_0024_003C_003E8__locals82.QMT = o__dup102155(CS_0024_003C_003E8__locals82.QMq.v(), double.NaN);
		CS_0024_003C_003E8__locals82.QMT.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals82.QMT.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAn());
		CS_0024_003C_003E8__locals82.QMi = o__dup102155(CS_0024_003C_003E8__locals82.QMq.R(), double.NaN);
		CS_0024_003C_003E8__locals82.QMi.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals82.QMi.AcceptsReturn = true;
		CS_0024_003C_003E8__locals82.QMi.TextWrapping = TextWrapping.Wrap;
		CS_0024_003C_003E8__locals82.QMi.MinHeight = 52.0;
		CS_0024_003C_003E8__locals82.QMi.MaxHeight = 140.0;
		CS_0024_003C_003E8__locals82.QMi.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		CS_0024_003C_003E8__locals82.QMi.Margin = new Thickness(0.0, 6.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals82.QMi.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAJ());
		CS_0024_003C_003E8__locals82.QMJ.Children.Add(new StackPanel
		{
			Children = 
			{
				(UIElement)CS_0024_003C_003E8__locals82.QMT,
				(UIElement)CS_0024_003C_003E8__locals82.QMi
			}
		});
		CS_0024_003C_003E8__locals82.QMn = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals82.QMm.Add(() =>
		{
			if (CS_0024_003C_003E8__locals82.o())
			{
				IReadOnlyList<global::Q.Qt> readOnlyList = CS_0024_003C_003E8__locals82.QMb();
				int QMG = o__dup102202(readOnlyList, CS_0024_003C_003E8__locals82.QMq);
				if (QMG >= 0)
				{
					string text = CS_0024_003C_003E8__locals82.QMT.Text.Trim();
					string text2 = ((text.Length > 0) ? text : ((CS_0024_003C_003E8__locals82.QMi.Text.Length > 0) ? global::Q.Qw.R__dup530(CS_0024_003C_003E8__locals82.QMi.Text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
					global::Q.Qt QMP = new global::Q.Qt(text2, CS_0024_003C_003E8__locals82.QMi.Text);
					CS_0024_003C_003E8__locals82.QMj(readOnlyList.Select((global::Q.Qt qt, int num) => (num != QMG) ? qt : QMP).ToArray());
					CS_0024_003C_003E8__locals82.QMq = QMP;
					if (QMP.v() != CS_0024_003C_003E8__locals82.QMT.Text)
					{
						CS_0024_003C_003E8__locals82.QMT.Text = QMP.v();
					}
					o__dup102159(CS_0024_003C_003E8__locals82.QMn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
				}
			}
		});
		CS_0024_003C_003E8__locals82.QMT.TextChanged += delegate
		{
			o__dup102158(CS_0024_003C_003E8__locals82.QMn, CS_0024_003C_003E8__locals82.o());
		};
		CS_0024_003C_003E8__locals82.QMi.TextChanged += delegate
		{
			o__dup102158(CS_0024_003C_003E8__locals82.QMn, CS_0024_003C_003E8__locals82.o());
		};
		CS_0024_003C_003E8__locals82.QMT.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals82.v();
				Keyboard.ClearFocus();
			}
		};
		CS_0024_003C_003E8__locals82.QMi.PreviewKeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return && Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
			{
				e2.Handled = true;
				CS_0024_003C_003E8__locals82.v();
				Keyboard.ClearFocus();
			}
		};
		CS_0024_003C_003E8__locals82.QMT.LostKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals82.QMJ.Dispatcher.InvokeAsync(() =>
			{
				if (!CS_0024_003C_003E8__locals82.QMT.IsKeyboardFocusWithin && !CS_0024_003C_003E8__locals82.QMi.IsKeyboardFocusWithin)
				{
					CS_0024_003C_003E8__locals82.v();
				}
			});
		};
		CS_0024_003C_003E8__locals82.QMi.LostKeyboardFocus += delegate
		{
			CS_0024_003C_003E8__locals82.QMJ.Dispatcher.InvokeAsync(() =>
			{
				if (!CS_0024_003C_003E8__locals82.QMT.IsKeyboardFocusWithin && !CS_0024_003C_003E8__locals82.QMi.IsKeyboardFocusWithin)
				{
					CS_0024_003C_003E8__locals82.v();
				}
			});
		};
		CS_0024_003C_003E8__locals82.QMn.Click += delegate
		{
			CS_0024_003C_003E8__locals82.v();
			Keyboard.ClearFocus();
		};
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAm(), () =>
		{
			IReadOnlyList<global::Q.Qt> readOnlyList = CS_0024_003C_003E8__locals82.QMb();
			int QDo = o__dup102202(readOnlyList, CS_0024_003C_003E8__locals82.QMq);
			if (QDo >= 0)
			{
				CS_0024_003C_003E8__locals82.QMj(readOnlyList.Where((global::Q.Qt qt, int num) => num != QDo).ToArray());
			}
			CS_0024_003C_003E8__locals82.QMm.Remove(() =>
			{
				if (CS_0024_003C_003E8__locals82.o())
				{
					IReadOnlyList<global::Q.Qt> readOnlyList2 = CS_0024_003C_003E8__locals82.QMb();
					int QMG = o__dup102202(readOnlyList2, CS_0024_003C_003E8__locals82.QMq);
					if (QMG >= 0)
					{
						string text = CS_0024_003C_003E8__locals82.QMT.Text.Trim();
						string text2 = ((text.Length > 0) ? text : ((CS_0024_003C_003E8__locals82.QMi.Text.Length > 0) ? global::Q.Qw.R__dup530(CS_0024_003C_003E8__locals82.QMi.Text) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
						global::Q.Qt QMP = new global::Q.Qt(text2, CS_0024_003C_003E8__locals82.QMi.Text);
						CS_0024_003C_003E8__locals82.QMj(readOnlyList2.Select((global::Q.Qt qt, int num) => (num != QMG) ? qt : QMP).ToArray());
						CS_0024_003C_003E8__locals82.QMq = QMP;
						if (QMP.v() != CS_0024_003C_003E8__locals82.QMT.Text)
						{
							CS_0024_003C_003E8__locals82.QMT.Text = QMP.v();
						}
						o__dup102159(CS_0024_003C_003E8__locals82.QMn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSN());
					}
				}
			});
			CS_0024_003C_003E8__locals82.QMz();
		});
		button.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAz());
		button.Margin = new Thickness(8.0, 6.0, 0.0, 0.0);
		button.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals82.QMn.HorizontalAlignment = HorizontalAlignment.Stretch;
		StackPanel element = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Top,
			Children = 
			{
				(UIElement)CS_0024_003C_003E8__locals82.QMn,
				(UIElement)button
			}
		};
		Grid.SetColumn(element, 1);
		CS_0024_003C_003E8__locals82.QMJ.Children.Add(element);
		return CS_0024_003C_003E8__locals82.QMJ;
	}

	private static int o__dup102202(IReadOnlyList<global::Q.Qt> P_0, global::Q.Qt P_1)
	{
		for (int num = 0; num < P_0.Count; num++)
		{
			if ((object)P_0[num] == P_1 || P_0[num] == P_1)
			{
				return num;
			}
		}
		return -1;
	}

	private static FrameworkElement o__dup102203(string P_0, string P_1, string P_2, Action<string> P_3)
	{
		EZ CS_0024_003C_003E8__locals52 = new EZ();
		CS_0024_003C_003E8__locals52.QDk = P_3;
		CS_0024_003C_003E8__locals52.QDR = P_2;
		CS_0024_003C_003E8__locals52.QDv = P_2;
		CS_0024_003C_003E8__locals52.QDB = new WrapPanel
		{
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals52.QDZ = new WrapPanel
		{
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals52.QDW = o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 150.0);
		CS_0024_003C_003E8__locals52.QDW.Margin = new Thickness(0.0, 3.0, 6.0, 3.0);
		CS_0024_003C_003E8__locals52.QDW.ToolTip = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAG());
		CS_0024_003C_003E8__locals52.QDX = v__dup102233(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jy()), () =>
		{
		});
		CS_0024_003C_003E8__locals52.QDX.Margin = new Thickness(0.0, 3.0, 0.0, 3.0);
		CS_0024_003C_003E8__locals52.QDQ = W__dup102273(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFz());
		CS_0024_003C_003E8__locals52.QDQ.Margin = new Thickness(0.0);
		CS_0024_003C_003E8__locals52.QDE = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAP(), vnu, 11.5);
		CS_0024_003C_003E8__locals52.QDE.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals52.QDE.VerticalAlignment = VerticalAlignment.Center;
		CS_0024_003C_003E8__locals52.QDW.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			bool flag;
			switch (e2.Key)
			{
			case Key.Tab:
			case Key.Return:
			case Key.Space:
			case Key.OemComma:
				flag = true;
				break;
			default:
				flag = false;
				break;
			}
			if (flag && CS_0024_003C_003E8__locals52.QDW.Text.Trim().Length > 0)
			{
				CS_0024_003C_003E8__locals52.R();
				e2.Handled = e2.Key != Key.Tab || CS_0024_003C_003E8__locals52.QDW.Text.Length == 0;
			}
			else if (e2.Key == Key.Back && CS_0024_003C_003E8__locals52.QDW.Text.Length == 0)
			{
				IReadOnlyList<string> readOnlyList = global::v.vD.o__dup287(CS_0024_003C_003E8__locals52.QDv);
				if (readOnlyList != null && readOnlyList.Count > 0)
				{
					CS_0024_003C_003E8__locals52.o(global::v.vD.v__dup290(CS_0024_003C_003E8__locals52.QDv, readOnlyList[readOnlyList.Count - 1]));
				}
			}
		};
		CS_0024_003C_003E8__locals52.QDW.PreviewTextInput += (object obj, TextCompositionEventArgs e2) =>
		{
			string text = e2.Text;
			if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXj()) ? true : false)
			{
				CS_0024_003C_003E8__locals52.R();
				e2.Handled = true;
			}
		};
		CS_0024_003C_003E8__locals52.QDX.Click += delegate
		{
			CS_0024_003C_003E8__locals52.R();
			CS_0024_003C_003E8__locals52.QDW.Focus();
		};
		CS_0024_003C_003E8__locals52.QDQ.Click += delegate
		{
			CS_0024_003C_003E8__locals52.Q();
		};
		Q__dup102267(() =>
		{
			EZ QDC = CS_0024_003C_003E8__locals52;
			CS_0024_003C_003E8__locals52.R();
			if (CS_0024_003C_003E8__locals52.o())
			{
				string QDl = CS_0024_003C_003E8__locals52.QDv;
				o__dup102196(CS_0024_003C_003E8__locals52.QDQ, () =>
				{
					QDC.QDk(QDl);
				}, () =>
				{
					QDC.QDR = QDl;
					QDC.E();
					QDC.QDE.Visibility = ((!QDC.o()) ? Visibility.Collapsed : Visibility.Visible);
				}, () => CS_0024_003C_003E8__locals52.QDv != CS_0024_003C_003E8__locals52.QDR);
			}
		});
		CS_0024_003C_003E8__locals52.E();
		CS_0024_003C_003E8__locals52.v();
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 14.0)
		};
		stackPanel.Children.Add(o__dup102174(P_0, vnO, 14.0, FontWeights.SemiBold));
		TextBlock textBlock = o__dup102174(P_1, vnH, 12.0);
		textBlock.Margin = new Thickness(0.0, 3.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals52.QDB);
		CS_0024_003C_003E8__locals52.QDN = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdo(), vnH, 11.5);
		CS_0024_003C_003E8__locals52.QDN.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
		CS_0024_003C_003E8__locals52.QDZ.IsVisibleChanged += delegate
		{
			CS_0024_003C_003E8__locals52.QDN.Visibility = CS_0024_003C_003E8__locals52.QDZ.Visibility;
		};
		CS_0024_003C_003E8__locals52.QDN.Visibility = CS_0024_003C_003E8__locals52.QDZ.Visibility;
		stackPanel.Children.Add(CS_0024_003C_003E8__locals52.QDN);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals52.QDZ);
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.Children.Add(CS_0024_003C_003E8__locals52.QDQ);
		Grid.SetColumn(CS_0024_003C_003E8__locals52.QDE, 1);
		grid.Children.Add(CS_0024_003C_003E8__locals52.QDE);
		stackPanel.Children.Add(grid);
		o__dup102197(P_0, P_1, stackPanel);
		return stackPanel;
	}

	private static Border o__dup102204(string P_0, Action P_1, bool P_2 = false)
	{
		Button button = new Button();
		button.Content = o__dup102182(LucideIcon.X, 11.0);
		button.Width = 18.0;
		button.Height = 18.0;
		button.Padding = new Thickness(0.0);
		button.Margin = new Thickness(4.0, 0.0, -4.0, 0.0);
		button.Background = System.Windows.Media.Brushes.Transparent;
		button.BorderThickness = new Thickness(0.0);
		button.Foreground = vnH;
		button.Cursor = Cursors.Hand;
		button.ToolTip = Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdv(), P_0);
		button.Focusable = true;
		Button button2 = button;
		button2.Click += delegate
		{
			P_1();
		};
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock textBlock = o__dup102174(P_0, vnO, 12.0, FontWeights.SemiBold);
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(button2);
		return new Border
		{
			Background = vne,
			BorderBrush = (P_2 ? vnu : vnt),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(13.0),
			ToolTip = (P_2 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdR()) : null),
			Padding = new Thickness(10.0, 3.0, 8.0, 3.0),
			Margin = new Thickness(0.0, 3.0, 6.0, 3.0),
			Child = stackPanel
		};
	}

	private static Button R__dup102261(string P_0, Action P_1)
	{
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdQ() + P_0, P_1);
		button.Margin = new Thickness(0.0, 2.0, 6.0, 2.0);
		return button;
	}

	private static (string Name, string Description) o__dup102205(WidgetTiles P_0)
	{
		return P_0 switch
		{
			WidgetTiles.Date => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mI()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdE())), 
			WidgetTiles.Timer => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xc()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdW())), 
			WidgetTiles.Weather => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.mg()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdk())), 
			WidgetTiles.Stats => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdB()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdX())), 
			WidgetTiles.Clock => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgH()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdZ())), 
			WidgetTiles.Todo => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jb()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdN())), 
			WidgetTiles.Photos => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdl()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdC())), 
			WidgetTiles.Battery => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdM()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdD())), 
			WidgetTiles.DayClock => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vth()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdF())), 
			WidgetTiles.Note => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxa()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdx())), 
			WidgetTiles.Countdown => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ms()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdp())), 
			WidgetTiles.Calculator => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFi()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdg())), 
			WidgetTiles.Currency => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vda()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vde())), 
			WidgetTiles.Website => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdt()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdw())), 
			WidgetTiles.Ping => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vwF()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdf())), 
			WidgetTiles.PlayTime => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdA()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdd())), 
			WidgetTiles.ScreenTime => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdO()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdH())), 
			WidgetTiles.Air => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdU()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdc())), 
			WidgetTiles.Sun => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdh()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdI())), 
			WidgetTiles.Progress => (Name: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdu()), Description: Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdS())), 
			_ => (Name: P_0.ToString(), Description: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()), 
		};
	}

	private static FrameworkElement v__dup102247(global::W.WI P_0, Action<Func<global::W.WI, global::W.WI>> P_1)
	{
		return o__dup102138(new UIElement[3]
		{
			o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdK(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdV(), P_0.vG().Any((global::W.WS wS) => wS.v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF()), (bool flag) =>
			{
				P_1((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.o__dup100315(o__dup102206(wI2.vG(), flag));
					return wI;
				});
				return flag;
			}),
			o__dup102160(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xW(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_0.vn(), 50, 300, (int num) =>
			{
				P_1((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.l(global::o.Y.o__dup240(num));
					return wI;
				});
			}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od()),
			o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Wa(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vds(), new No(global::o.Y.v__dup244(P_0.vJ()) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxp(), vnO, vJM, (string key) =>
			{
				P_1((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.c(global::o.Y.o__dup242(key));
					return wI;
				});
			}), true)
		});
	}

	private static IReadOnlyList<global::W.WS> o__dup102206(IReadOnlyList<global::W.WS> P_0, bool P_1)
	{
		if (!P_1)
		{
			List<global::W.WS> list = new List<global::W.WS>();
			list.AddRange(P_0.Where((global::W.WS wS) => wS.v() != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF()));
			return new _003C_003Ez__ReadOnlyList<global::W.WS>(list);
		}
		if (P_0.Any((global::W.WS wS) => wS.v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF()))
		{
			return P_0;
		}
		Rect workArea = SystemParameters.WorkArea;
		int num = 0;
		global::W.WS[] array = new global::W.WS[1 + P_0.Count];
		foreach (global::W.WS item in P_0)
		{
			array[num] = item;
			num++;
		}
		array[num] = new global::W.WS(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZF(), workArea.Left + (workArea.Width - 440.0) / 2.0, workArea.Top + workArea.Height * 0.12);
		return new _003C_003Ez__ReadOnlyArray<global::W.WS>(array);
	}

	private static LucideIcon v__dup102248(WidgetTiles P_0)
	{
		return P_0 switch
		{
			WidgetTiles.Date => LucideIcon.Calendar, 
			WidgetTiles.Timer => LucideIcon.Timer, 
			WidgetTiles.Weather => LucideIcon.CloudSun, 
			WidgetTiles.Stats => LucideIcon.Cpu, 
			WidgetTiles.Clock => LucideIcon.Clock, 
			WidgetTiles.Todo => LucideIcon.Check, 
			WidgetTiles.Photos => LucideIcon.Image, 
			WidgetTiles.Battery => LucideIcon.Battery, 
			WidgetTiles.DayClock => LucideIcon.Clock, 
			WidgetTiles.Note => LucideIcon.Pencil, 
			WidgetTiles.Countdown => LucideIcon.Hourglass, 
			WidgetTiles.Calculator => LucideIcon.Calculator, 
			WidgetTiles.Currency => LucideIcon.Banknote, 
			WidgetTiles.Website => LucideIcon.Globe, 
			WidgetTiles.Ping => LucideIcon.Activity, 
			WidgetTiles.PlayTime => LucideIcon.Gamepad, 
			WidgetTiles.ScreenTime => LucideIcon.Monitor, 
			WidgetTiles.Air => LucideIcon.Wind, 
			WidgetTiles.Sun => LucideIcon.Sunrise, 
			WidgetTiles.Progress => LucideIcon.Gauge, 
			_ => LucideIcon.LayoutGrid, 
		};
	}

	private static FrameworkElement o__dup102207(Func<global::W.WI> P_0, Action<Func<global::W.WI, global::W.WI>> P_1, Nk P_2)
	{
		Ee CS_0024_003C_003E8__locals17 = new Ee();
		CS_0024_003C_003E8__locals17.QDU = P_0;
		CS_0024_003C_003E8__locals17.QDI = P_1;
		CS_0024_003C_003E8__locals17.QDu = P_2;
		CS_0024_003C_003E8__locals17.QDc = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), vnH, 11.5);
		CS_0024_003C_003E8__locals17.QDc.Margin = new Thickness(0.0, 2.0, 0.0, 10.0);
		CS_0024_003C_003E8__locals17.QDH = new WrapPanel
		{
			Margin = new Thickness(0.0, 0.0, -10.0, 0.0)
		};
		CS_0024_003C_003E8__locals17.QDH.SizeChanged += (object obj, SizeChangedEventArgs e2) =>
		{
			if (!e2.WidthChanged || CS_0024_003C_003E8__locals17.QDH.ActualWidth <= 0.0)
			{
				return;
			}
			int num = Math.Max(1, (int)(CS_0024_003C_003E8__locals17.QDH.ActualWidth / 216.0));
			double width = Math.Floor(CS_0024_003C_003E8__locals17.QDH.ActualWidth / (double)num - 10.0);
			foreach (FrameworkElement item3 in CS_0024_003C_003E8__locals17.QDH.Children.OfType<FrameworkElement>())
			{
				item3.Width = width;
			}
		};
		StackPanel result = new StackPanel
		{
			Children = 
			{
				(UIElement)CS_0024_003C_003E8__locals17.QDc,
				(UIElement)CS_0024_003C_003E8__locals17.QDH
			}
		};
		CS_0024_003C_003E8__locals17.QDh = new Dictionary<WidgetTiles, (Border, TextBlock, Border)>();
		using (IEnumerator<WidgetTiles> enumerator = global::v.vt.Qf.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Ee QDK = CS_0024_003C_003E8__locals17;
				WidgetTiles QDS = enumerator.Current;
				(string Name, string Description) tuple = o__dup102205(QDS);
				string item = tuple.Name;
				string item2 = tuple.Description;
				System.Windows.Controls.Image QDs = new System.Windows.Controls.Image
				{
					Stretch = Stretch.Uniform,
					Height = 80.0,
					HorizontalAlignment = HorizontalAlignment.Center
				};
				RenderOptions.SetBitmapScalingMode(QDs, BitmapScalingMode.HighQuality);
				FrameworkElement QDV = o__dup102182(v__dup102248(QDS), 26.0);
				QDV.Opacity = 0.55;
				QDV.HorizontalAlignment = HorizontalAlignment.Center;
				QDV.VerticalAlignment = VerticalAlignment.Center;
				Border element = new Border
				{
					Height = 86.0,
					CornerRadius = new CornerRadius(12.0),
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(64, 0, 0, 0)),
					Child = new Grid
					{
						Children = 
						{
							(UIElement)QDV,
							(UIElement)QDs
						}
					},
					Margin = new Thickness(0.0, 0.0, 0.0, 10.0)
				};
				TextBlock textBlock = new TextBlock
				{
					FontFamily = vJM,
					FontSize = 11.5,
					FontWeight = FontWeights.SemiBold,
					HorizontalAlignment = HorizontalAlignment.Center,
					VerticalAlignment = VerticalAlignment.Center
				};
				Border border = new Border
				{
					Width = 22.0,
					Height = 22.0,
					CornerRadius = new CornerRadius(11.0),
					BorderThickness = new Thickness(1.0),
					Child = textBlock,
					VerticalAlignment = VerticalAlignment.Center,
					Margin = new Thickness(6.0, 0.0, 0.0, 0.0)
				};
				DockPanel dockPanel = new DockPanel
				{
					Margin = new Thickness(2.0, 0.0, 0.0, 2.0),
					LastChildFill = true
				};
				DockPanel.SetDock(border, Dock.Right);
				dockPanel.Children.Add(border);
				dockPanel.Children.Add(new TextBlock
				{
					Text = item,
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 13.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center,
					TextTrimming = TextTrimming.CharacterEllipsis
				});
				Border border2 = new Border
				{
					Width = 206.0,
					Margin = new Thickness(0.0, 0.0, 10.0, 10.0),
					Padding = new Thickness(10.0),
					CornerRadius = new CornerRadius(14.0),
					Background = vne,
					BorderThickness = new Thickness(1.5),
					Cursor = Cursors.Hand,
					Child = new StackPanel
					{
						Children = 
						{
							(UIElement)element,
							(UIElement)dockPanel,
							(UIElement)new TextBlock
							{
								Text = item2,
								Foreground = vnH,
								FontFamily = vJM,
								FontSize = 11.5,
								TextWrapping = TextWrapping.Wrap,
								Margin = new Thickness(2.0, 0.0, 0.0, 0.0)
							}
						}
					}
				};
				o__dup102197(item, item2, border2);
				border2.MouseLeftButtonUp += delegate
				{
					IReadOnlyList<WidgetTiles> readOnlyList = QDK.QDU().vK();
					IReadOnlyList<WidgetTiles> QDr = global::v.vt.o__dup551(readOnlyList, QDS);
					if (QDr == readOnlyList)
					{
						QDK.o(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyc()));
					}
					else
					{
						QDK.QDI((global::W.WI wI2) =>
						{
							global::W.WI wI = wI2.Qa();
							wI.Qdj = global::v.vt.o__dup550(QDr);
							return wI;
						});
						QDK.o(null);
					}
				};
				QDK.QDh[QDS] = (border, textBlock, border2);
				QDK.QDH.Children.Add(border2);
				o__dup102208(QDK.QDu, QDS, QDs, () =>
				{
					QDV.Visibility = Visibility.Collapsed;
				});
				if (QDS != WidgetTiles.Photos)
				{
					continue;
				}
				Task.Delay(2500).ContinueWith((Task _) => QDs.Dispatcher.BeginInvoke((Action)(() =>
				{
					o__dup102208(QDK.QDu, QDS, QDs, () =>
					{
						QDV.Visibility = Visibility.Collapsed;
					});
				})), TaskScheduler.Default);
			}
		}
		vJU = () =>
		{
			CS_0024_003C_003E8__locals17.o(null);
		};
		CS_0024_003C_003E8__locals17.o(null);
		return result;
	}

	private static void o__dup102208(Nk P_0, WidgetTiles P_1, System.Windows.Controls.Image P_2, Action P_3)
	{
		Func<WidgetTiles, Task<XZ>> func = P_0.QUs;
		if (func == null)
		{
			return;
		}
		Dispatcher QDT = P_2.Dispatcher;
		func(P_1).ContinueWith((Task<XZ?> task) =>
		{
			if (task.Status == TaskStatus.RanToCompletion)
			{
				XZ QDb = task.Result;
				if ((object)QDb != null)
				{
					QDT.BeginInvoke((Action)(() =>
					{
						WriteableBitmap writeableBitmap = new WriteableBitmap(QDb.R(), QDb.Q(), 96.0, 96.0, PixelFormats.Pbgra32, null);
						writeableBitmap.WritePixels(new Int32Rect(0, 0, QDb.R(), QDb.Q()), QDb.v(), QDb.R() * 4, 0);
						writeableBitmap.Freeze();
						P_2.Source = writeableBitmap;
						P_3();
					}));
				}
			}
		}, TaskScheduler.Default);
	}

	public static void R__dup102262(global::W.WI P_0)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			Window window = vJS;
			if (window != null && window.IsVisible)
			{
				E__dup102271(vJS);
			}
			else
			{
				vJS = H__dup102314();
				E__dup102271(vJS);
			}
		}));
	}

	private static Window H__dup102314()
	{
		Window QDJ = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdY()),
			Width = 300.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = true,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			FlowDirection = (Zm.o__dup100563().E() ? FlowDirection.RightToLeft : FlowDirection.LeftToRight),
			FontFamily = vJM,
			Icon = D__dup102291()
		};
		StackPanel stackPanel = new StackPanel
		{
			Background = System.Windows.Media.Brushes.Transparent,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdY()),
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 16.0,
					FontWeight = FontWeights.SemiBold,
					Padding = new Thickness(2.0, 0.0, 0.0, 0.0)
				},
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdL()),
					Foreground = vnH,
					FontFamily = vJM,
					FontSize = 11.5,
					Margin = new Thickness(0.0, 2.0, 0.0, 14.0),
					TextWrapping = TextWrapping.Wrap
				}
			}
		};
		stackPanel.MouseLeftButtonDown += delegate
		{
			try
			{
				QDJ.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		System.Windows.Controls.Image child = x__dup102296(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdy());
		Border element = new Border
		{
			Background = System.Windows.Media.Brushes.White,
			CornerRadius = new CornerRadius(14.0),
			HorizontalAlignment = HorizontalAlignment.Center,
			Child = child
		};
		TextBlock element2 = new TextBlock
		{
			Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdy().Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 12.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 12.0, 0.0, 0.0)
		};
		Button QDm = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdr(), () =>
		{
		});
		QDm.Background = vnU;
		QDm.Foreground = vnc;
		QDm.FontWeight = FontWeights.SemiBold;
		QDm.Template = U__dup102316();
		QDm.Padding = new Thickness(16.0, 6.0, 16.0, 6.0);
		QDm.Click += delegate
		{
			o__dup102135(QDm, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdr(), p__dup102315(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdy()) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.il())) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyh()));
		};
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.nt(), () =>
		{
			QDJ.Close();
		});
		button.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0)
		};
		stackPanel2.Children.Add(QDm);
		stackPanel2.Children.Add(button);
		QDJ.KeyDown += (object P_0, KeyEventArgs P_1) =>
		{
			if (P_1.Key == Key.Escape)
			{
				QDJ.Close();
			}
		};
		QDJ.Closed += delegate
		{
			vJS = null;
		};
		o__dup102217(QDJ, new StackPanel
		{
			Margin = new Thickness(20.0),
			Children = 
			{
				(UIElement)stackPanel,
				(UIElement)element,
				(UIElement)element2,
				(UIElement)stackPanel2
			}
		}, 18.0, false, false);
		QDJ.SourceInitialized += delegate
		{
			v__dup102234(QDJ);
		};
		QDJ.Loaded += delegate
		{
			QDm.Focus();
		};
		return QDJ;
	}

	private static System.Windows.Controls.Image x__dup102296(string P_0)
	{
		bool[][] array = BN.E__dup100705(P_0);
		int num = array.Length + 8;
		byte[] array2 = new byte[num * num];
		Array.Fill(array2, byte.MaxValue);
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			for (int num3 = 0; num3 < array[num2].Length; num3++)
			{
				if (array[num2][num3])
				{
					array2[(num2 + 4) * num + num3 + 4] = 0;
				}
			}
		}
		BitmapSource bitmapSource = BitmapSource.Create(num, num, 96.0, 96.0, PixelFormats.Gray8, null, array2, num);
		bitmapSource.Freeze();
		double num4 = (double)num * Math.Max(1.0, Math.Floor(196.0 / (double)num));
		System.Windows.Controls.Image image = new System.Windows.Controls.Image
		{
			Source = bitmapSource,
			Width = num4,
			Height = num4,
			SnapsToDevicePixels = true
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);
		return image;
	}

	private static bool p__dup102315(string P_0)
	{
		try
		{
			Clipboard.SetText(P_0);
			return true;
		}
		catch (Exception ex)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdT() + ex.Message);
			return false;
		}
	}

	public static void o__dup102209(global::W.WI P_0, Func<IReadOnlyList<global::v.vF>> P_1, Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>> P_2)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			Window window = vJK;
			if (window != null && window.IsVisible)
			{
				E__dup102271(vJK);
			}
			else
			{
				vJK = o__dup102210(P_1, P_2);
				E__dup102271(vJK);
			}
		}));
	}

	private static Window o__dup102210(Func<IReadOnlyList<global::v.vF>> P_0, Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>> P_1)
	{
		Ec CS_0024_003C_003E8__locals51 = new Ec();
		CS_0024_003C_003E8__locals51.QFv = P_1;
		CS_0024_003C_003E8__locals51.QFZ = P_0;
		CS_0024_003C_003E8__locals51.QFo = CS_0024_003C_003E8__locals51.QFZ();
		CS_0024_003C_003E8__locals51.QFR = new StackPanel();
		CS_0024_003C_003E8__locals51.QFE = new ScrollViewer
		{
			Content = CS_0024_003C_003E8__locals51.QFR,
			MaxHeight = 320.0,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0)
		};
		CS_0024_003C_003E8__locals51.QFQ = new TextBlock
		{
			Foreground = vnu,
			FontFamily = vJM,
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(8.0, 0.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals51.QFW = o__dup102155(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 0.0);
		CS_0024_003C_003E8__locals51.QFW.Width = double.NaN;
		CS_0024_003C_003E8__locals51.QFW.HorizontalAlignment = HorizontalAlignment.Stretch;
		CS_0024_003C_003E8__locals51.QFW.FontSize = 15.0;
		CS_0024_003C_003E8__locals51.QFW.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		CS_0024_003C_003E8__locals51.QFX = new TextBlock
		{
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdq()),
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 15.0,
			Margin = new Thickness(15.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		Grid grid = new Grid();
		grid.Children.Add(CS_0024_003C_003E8__locals51.QFW);
		grid.Children.Add(CS_0024_003C_003E8__locals51.QFX);
		CS_0024_003C_003E8__locals51.QFB = new TextBlock
		{
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.5,
			Margin = new Thickness(2.0, 8.0, 0.0, 0.0),
			Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdi())
		};
		CS_0024_003C_003E8__locals51.QFk = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jb()),
			Width = 420.0,
			SizeToContent = SizeToContent.Height,
			ShowInTaskbar = false,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Topmost = true,
			Icon = D__dup102291()
		};
		CS_0024_003C_003E8__locals51.QFW.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals51.QFX.Visibility = ((CS_0024_003C_003E8__locals51.QFW.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		};
		CS_0024_003C_003E8__locals51.QFW.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Return)
			{
				CS_0024_003C_003E8__locals51.v();
			}
		};
		CS_0024_003C_003E8__locals51.QFk.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals51.QFk.Close();
			}
		};
		CS_0024_003C_003E8__locals51.QFk.Activated += delegate
		{
			CS_0024_003C_003E8__locals51.QFo = CS_0024_003C_003E8__locals51.QFZ();
			CS_0024_003C_003E8__locals51.o();
		};
		CS_0024_003C_003E8__locals51.QFk.Closed += delegate
		{
			vJK = null;
		};
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jy(), () =>
		{
			string QFN = CS_0024_003C_003E8__locals51.QFW.Text.Trim();
			if (QFN.Length == 0)
			{
				CS_0024_003C_003E8__locals51.QFk.Close();
			}
			else
			{
				string QFl = global::v.vx.o__dup684();
				int count = CS_0024_003C_003E8__locals51.QFo.Count;
				CS_0024_003C_003E8__locals51.o((IReadOnlyList<global::v.vF> readOnlyList) => global::v.vx.o__dup685(readOnlyList, QFN, QFl));
				CS_0024_003C_003E8__locals51.QFW.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				CS_0024_003C_003E8__locals51.QFB.Text = ((CS_0024_003C_003E8__locals51.QFo.Count > count) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyu()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyI()));
			}
		});
		button.Background = vnU;
		button.Foreground = vnc;
		button.FontWeight = FontWeights.SemiBold;
		button.Template = U__dup102316();
		button.Padding = new Thickness(18.0, 7.0, 18.0, 7.0);
		Button button2 = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FA(), () =>
		{
			CS_0024_003C_003E8__locals51.QFk.Close();
		});
		button2.Padding = new Thickness(14.0, 7.0, 14.0, 7.0);
		button2.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		Button button3 = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdb(), () =>
		{
			CS_0024_003C_003E8__locals51.o(global::v.vx.o__dup686);
			CS_0024_003C_003E8__locals51.QFB.Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyS());
		});
		button3.Padding = new Thickness(14.0, 7.0, 14.0, 7.0);
		Border element = new Border
		{
			Width = 34.0,
			Height = 34.0,
			CornerRadius = new CornerRadius(17.0),
			Background = vnU,
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0),
			Child = new TextBlock
			{
				Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdj(),
				FontFamily = new System.Windows.Media.FontFamily(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxr()),
				FontSize = 16.0,
				Foreground = vnc,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			}
		};
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 14.0),
			Background = System.Windows.Media.Brushes.Transparent
		};
		DockPanel.SetDock(element, Dock.Left);
		dockPanel.Children.Add(element);
		dockPanel.Children.Add(new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Children = 
			{
				(UIElement)new TextBlock
				{
					Text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jb()),
					Foreground = vnO,
					FontFamily = vJM,
					FontSize = 17.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center,
					Padding = new Thickness(1.0, 0.0, 0.0, 0.0)
				},
				(UIElement)CS_0024_003C_003E8__locals51.QFQ
			}
		});
		dockPanel.MouseLeftButtonDown += delegate
		{
			try
			{
				CS_0024_003C_003E8__locals51.QFk.DragMove();
			}
			catch (InvalidOperationException)
			{
			}
		};
		DockPanel dockPanel2 = new DockPanel
		{
			Margin = new Thickness(0.0, 16.0, 0.0, 0.0),
			LastChildFill = false
		};
		DockPanel.SetDock(button3, Dock.Left);
		DockPanel.SetDock(button, Dock.Right);
		DockPanel.SetDock(button2, Dock.Right);
		dockPanel2.Children.Add(button3);
		dockPanel2.Children.Add(button);
		dockPanel2.Children.Add(button2);
		CS_0024_003C_003E8__locals51.o();
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(24.0, 22.0, 24.0, 20.0),
			Children = 
			{
				(UIElement)dockPanel,
				(UIElement)CS_0024_003C_003E8__locals51.QFE,
				(UIElement)grid,
				(UIElement)CS_0024_003C_003E8__locals51.QFB,
				(UIElement)dockPanel2
			}
		};
		o__dup102217(CS_0024_003C_003E8__locals51.QFk, stackPanel, 20.0, false, true);
		CS_0024_003C_003E8__locals51.QFk.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals51.QFk);
		};
		CS_0024_003C_003E8__locals51.QFk.Loaded += delegate
		{
			CS_0024_003C_003E8__locals51.QFW.Focus();
		};
		return CS_0024_003C_003E8__locals51.QFk;
	}

	private static FrameworkElement o__dup102211(global::v.vF P_0, Action<Func<IReadOnlyList<global::v.vF>, IReadOnlyList<global::v.vF>>> P_1)
	{
		Button button = o__dup102212(P_0.Q() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdj() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdn(), P_0.Q() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdm()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdJ()), () =>
		{
			P_1((IReadOnlyList<global::v.vF> readOnlyList) => global::v.vx.v__dup687(readOnlyList, P_0.v()));
		});
		if (P_0.Q())
		{
			button.Background = vnU;
			button.Foreground = vnc;
		}
		Button button2 = o__dup102212(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdz(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAk()), () =>
		{
			P_1((IReadOnlyList<global::v.vF> readOnlyList) => global::v.vx.R__dup689(readOnlyList, P_0.v()));
		});
		button2.Foreground = vnH;
		TextBlock element = new TextBlock
		{
			Text = P_0.R(),
			Foreground = (P_0.Q() ? vnH : vnO),
			FontFamily = vJM,
			FontSize = 14.0,
			TextWrapping = TextWrapping.Wrap,
			TextDecorations = (P_0.Q() ? TextDecorations.Strikethrough : null),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(10.0, 0.0, 8.0, 0.0)
		};
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
		};
		DockPanel.SetDock(button, Dock.Left);
		DockPanel.SetDock(button2, Dock.Right);
		dockPanel.Children.Add(button);
		dockPanel.Children.Add(button2);
		dockPanel.Children.Add(element);
		return dockPanel;
	}

	private static Button o__dup102212(string P_0, string P_1, Action P_2)
	{
		Button button = new Button
		{
			Content = P_0,
			Width = 30.0,
			Height = 30.0,
			Padding = new Thickness(0.0),
			Background = System.Windows.Media.Brushes.Transparent,
			Foreground = vnO,
			BorderThickness = new Thickness(0.0),
			FontFamily = new System.Windows.Media.FontFamily(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vxr()),
			FontSize = 13.0,
			Cursor = Cursors.Hand,
			Template = e__dup102301(),
			VerticalAlignment = VerticalAlignment.Center,
			ToolTip = P_1
		};
		AutomationProperties.SetName(button, P_1);
		button.Click += delegate
		{
			P_2();
		};
		return button;
	}

	public static void o__dup102213(global::W.WI P_0, IReadOnlyList<NN> P_1, Action P_2)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			o__dup102162(P_0);
			vJY?.Close();
			vJY = o__dup102214(P_1, P_2);
			vJY.Show();
			vJY.Activate();
		}));
	}

	private static Window o__dup102214(IReadOnlyList<NN> P_0, Action P_1)
	{
		EK CS_0024_003C_003E8__locals58 = new EK();
		CS_0024_003C_003E8__locals58.QFw = P_1;
		CS_0024_003C_003E8__locals58.QFA = P_0;
		CS_0024_003C_003E8__locals58.QFc = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
		CS_0024_003C_003E8__locals58.QFt = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdG()),
			WindowStyle = WindowStyle.None,
			AllowsTransparency = true,
			Background = System.Windows.Media.Brushes.Transparent,
			ShowInTaskbar = false,
			ResizeMode = ResizeMode.NoResize,
			Topmost = true,
			Left = CS_0024_003C_003E8__locals58.QFc.Left,
			Top = CS_0024_003C_003E8__locals58.QFc.Top,
			Width = CS_0024_003C_003E8__locals58.QFc.Width,
			Height = CS_0024_003C_003E8__locals58.QFc.Height
		};
		Canvas canvas = new Canvas();
		CS_0024_003C_003E8__locals58.QFh = new System.Windows.Shapes.Path
		{
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(184, 0, 0, 0))
		};
		CS_0024_003C_003E8__locals58.QFI = new Ellipse
		{
			StrokeThickness = 3.0,
			Stroke = vnU,
			IsHitTestVisible = false
		};
		CS_0024_003C_003E8__locals58.QFu = new Ellipse
		{
			StrokeThickness = 14.0,
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromArgb(64, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			IsHitTestVisible = false
		};
		canvas.Children.Add(CS_0024_003C_003E8__locals58.QFh);
		canvas.Children.Add(CS_0024_003C_003E8__locals58.QFu);
		canvas.Children.Add(CS_0024_003C_003E8__locals58.QFI);
		CS_0024_003C_003E8__locals58.QFd = new TextBlock
		{
			Foreground = vnO,
			FontFamily = vJM,
			FontSize = 17.0,
			FontWeight = FontWeights.SemiBold,
			TextWrapping = TextWrapping.Wrap
		};
		CS_0024_003C_003E8__locals58.QFO = new TextBlock
		{
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 13.0,
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
		CS_0024_003C_003E8__locals58.QFH = new TextBlock
		{
			Foreground = vnH,
			FontFamily = vJM,
			FontSize = 11.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		CS_0024_003C_003E8__locals58.QFU = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdP(), () =>
		{
		});
		CS_0024_003C_003E8__locals58.QFU.Background = vnU;
		CS_0024_003C_003E8__locals58.QFU.Foreground = vnc;
		CS_0024_003C_003E8__locals58.QFU.FontWeight = FontWeights.SemiBold;
		CS_0024_003C_003E8__locals58.QFU.Padding = new Thickness(18.0, 6.0, 18.0, 6.0);
		CS_0024_003C_003E8__locals58.QFU.Template = U__dup102316();
		Button button = v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOo(), () =>
		{
		});
		button.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(0.0, 14.0, 0.0, 0.0),
			LastChildFill = false
		};
		DockPanel.SetDock(CS_0024_003C_003E8__locals58.QFH, Dock.Left);
		DockPanel.SetDock(CS_0024_003C_003E8__locals58.QFU, Dock.Right);
		DockPanel.SetDock(button, Dock.Right);
		dockPanel.Children.Add(CS_0024_003C_003E8__locals58.QFH);
		dockPanel.Children.Add(CS_0024_003C_003E8__locals58.QFU);
		dockPanel.Children.Add(button);
		Border border = new Border
		{
			Background = vnM,
			CornerRadius = new CornerRadius(16.0),
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(18.0),
			Child = new StackPanel
			{
				Children = 
				{
					(UIElement)CS_0024_003C_003E8__locals58.QFd,
					(UIElement)CS_0024_003C_003E8__locals58.QFO,
					(UIElement)dockPanel
				}
			}
		};
		RenderOptions.SetClearTypeHint(border, ClearTypeHint.Enabled);
		TextOptions.SetTextFormattingMode(border, TextFormattingMode.Display);
		CS_0024_003C_003E8__locals58.QFS = new Grid
		{
			Width = 340.0 * vJm
		};
		CS_0024_003C_003E8__locals58.QFS.Children.Add(new Border
		{
			Background = vnM,
			CornerRadius = new CornerRadius(16.0),
			Effect = new DropShadowEffect
			{
				BlurRadius = 24.0,
				ShadowDepth = 3.0,
				Opacity = 0.4,
				Color = Colors.Black
			}
		});
		CS_0024_003C_003E8__locals58.QFS.Children.Add(border);
		if (vJm > 1.001)
		{
			border.LayoutTransform = new ScaleTransform(vJm, vJm);
		}
		canvas.Children.Add(CS_0024_003C_003E8__locals58.QFS);
		CS_0024_003C_003E8__locals58.QFt.Content = canvas;
		CS_0024_003C_003E8__locals58.QFf = -1;
		CS_0024_003C_003E8__locals58.QFe = false;
		CS_0024_003C_003E8__locals58.QFU.Click += delegate
		{
			if (CS_0024_003C_003E8__locals58.QFf + 1 < CS_0024_003C_003E8__locals58.QFA.Count)
			{
				CS_0024_003C_003E8__locals58.o(CS_0024_003C_003E8__locals58.QFf + 1);
			}
			else
			{
				CS_0024_003C_003E8__locals58.o();
			}
		};
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals58.o();
		};
		CS_0024_003C_003E8__locals58.QFt.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals58.o();
			}
			else
			{
				Key key = e2.Key;
				if ((key == Key.Return || key == Key.Space || key == Key.Right) ? true : false)
				{
					if (CS_0024_003C_003E8__locals58.QFf + 1 < CS_0024_003C_003E8__locals58.QFA.Count)
					{
						CS_0024_003C_003E8__locals58.o(CS_0024_003C_003E8__locals58.QFf + 1);
					}
					else
					{
						CS_0024_003C_003E8__locals58.o();
					}
				}
			}
		};
		CS_0024_003C_003E8__locals58.QFt.Loaded += delegate
		{
			CS_0024_003C_003E8__locals58.o(0);
		};
		CS_0024_003C_003E8__locals58.QFt.Closed += delegate
		{
			if (vJY == CS_0024_003C_003E8__locals58.QFt)
			{
				vJY = null;
			}
			if (!CS_0024_003C_003E8__locals58.QFe)
			{
				CS_0024_003C_003E8__locals58.QFe = true;
				CS_0024_003C_003E8__locals58.QFw();
			}
		};
		return CS_0024_003C_003E8__locals58.QFt;
	}

	public static void o__dup102215(global::W.WI P_0, Nk P_1, Action<global::W.WI> P_2, Func<bool> P_3, Action P_4)
	{
		x__dup102295().BeginInvoke((Action)(() =>
		{
			Window window = vJr;
			if (window != null && window.IsVisible)
			{
				E__dup102271(vJr);
			}
			else
			{
				vJr = v__dup102249(P_0, P_1, P_2, P_3, P_4);
				E__dup102271(vJr);
			}
		}));
	}

	private static Window v__dup102249(global::W.WI P_0, Nk P_1, Action<global::W.WI> P_2, Func<bool> P_3, Action P_4)
	{
		EY CS_0024_003C_003E8__locals83 = new EY();
		CS_0024_003C_003E8__locals83.QFi = P_2;
		CS_0024_003C_003E8__locals83.QFj = P_1;
		CS_0024_003C_003E8__locals83.QFn = P_3;
		CS_0024_003C_003E8__locals83.QFJ = P_4;
		CS_0024_003C_003E8__locals83.QFq = P_0;
		vnV = P_0;
		o__dup102162(CS_0024_003C_003E8__locals83.QFq);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(32.0, 8.0, 32.0, 0.0)
		};
		BitmapImage bitmapImage = c__dup102317();
		if (bitmapImage != null)
		{
			stackPanel.Children.Add(new System.Windows.Controls.Image
			{
				Source = bitmapImage,
				Width = 88.0,
				Height = 88.0,
				HorizontalAlignment = HorizontalAlignment.Left,
				Margin = new Thickness(-6.0, 0.0, 0.0, 10.0)
			});
		}
		stackPanel.Children.Add(g__dup102298(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOv()));
		stackPanel.Children.Add(a__dup102300(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOR()));
		List<(string, string)> list = new List<(string, string)> { (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FN(), Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFZ())) };
		list.AddRange(Zm.vjg.Select((Zm.o o2) => (Code: o2.v(), Name: o2.R())));
		CS_0024_003C_003E8__locals83.QFb = null;
		Border border = o__dup102138(new UIElement[1] { o__dup102153(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.gZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOQ(), list, CS_0024_003C_003E8__locals83.QFq.RU(), (string text) =>
		{
			CS_0024_003C_003E8__locals83.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.K(text);
				return wI;
			});
			Zm.o__dup100566(text);
			Window window = CS_0024_003C_003E8__locals83.QFb;
			Window window2 = v__dup102249(CS_0024_003C_003E8__locals83.QFq, CS_0024_003C_003E8__locals83.QFj, CS_0024_003C_003E8__locals83.QFi, CS_0024_003C_003E8__locals83.QFn, CS_0024_003C_003E8__locals83.QFJ);
			window2.WindowStartupLocation = WindowStartupLocation.Manual;
			window2.Left = window?.Left ?? window2.Left;
			window2.Top = window?.Top ?? window2.Top;
			vJT = true;
			window?.Close();
			vJT = false;
			vJr = window2;
			E__dup102271(window2);
		}) });
		border.Margin = new Thickness(0.0, 16.0, 0.0, 0.0);
		stackPanel.Children.Add(border);
		CS_0024_003C_003E8__locals83.Qxk = o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOE(), vnu, 13.5, FontWeights.SemiBold);
		CS_0024_003C_003E8__locals83.Qxk.Margin = new Thickness(0.0, 18.0, 0.0, 0.0);
		stackPanel.Children.Add(CS_0024_003C_003E8__locals83.Qxk);
		TextBlock textBlock = a__dup102300(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOW());
		textBlock.Margin = new Thickness(0.0, 18.0, 0.0, 0.0);
		stackPanel.Children.Add(textBlock);
		StackPanel stackPanel2 = new StackPanel
		{
			Margin = new Thickness(32.0, 8.0, 32.0, 0.0)
		};
		stackPanel2.Children.Add(g__dup102298(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOk()));
		stackPanel2.Children.Add(a__dup102300(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOB()));
		CS_0024_003C_003E8__locals83.QxQ = new NZ(true)
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		Border border2 = o__dup102138(new UIElement[1] { o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOX(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOZ(), CS_0024_003C_003E8__locals83.QxQ, true) });
		border2.Margin = new Thickness(0.0, 18.0, 0.0, 0.0);
		stackPanel2.Children.Add(border2);
		StackPanel stackPanel3 = new StackPanel
		{
			Margin = new Thickness(32.0, 8.0, 32.0, 0.0)
		};
		stackPanel3.Children.Add(g__dup102298(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vON()));
		stackPanel3.Children.Add(a__dup102300(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOl()));
		UIElement uIElement;
		if (CS_0024_003C_003E8__locals83.QFj.v())
		{
			uIElement = (CS_0024_003C_003E8__locals83.QFj.R() ? o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOx(), CS_0024_003C_003E8__locals83.QFq.l(), (bool flag) =>
			{
				CS_0024_003C_003E8__locals83.o((global::W.WI wI2) =>
				{
					global::W.WI wI = wI2.Qa();
					wI.Z(flag);
					return wI;
				});
				return flag;
			}) : o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOF(), v__dup102233(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ved(), () =>
			{
				e__dup102302(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLM());
			}), true));
		}
		else
		{
			uIElement = o__dup102139(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOC(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOM(), o__dup102174(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOD(), vnH, 12.0), false);
		}
		Border border3 = o__dup102138(uIElement, o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vAU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOp(), CS_0024_003C_003E8__locals83.QFq.RQ(), (bool flag) =>
		{
			CS_0024_003C_003E8__locals83.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Y(flag);
				return wI;
			});
			return flag;
		}), R__dup102258(CS_0024_003C_003E8__locals83.QFj), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOg(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOa(), CS_0024_003C_003E8__locals83.QFq.W(), (bool flag) =>
		{
			CS_0024_003C_003E8__locals83.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.Q(flag);
				return wI;
			});
			return flag;
		}), o__dup102146(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vtZ(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOe(), CS_0024_003C_003E8__locals83.QFq.vF(), (bool flag) =>
		{
			CS_0024_003C_003E8__locals83.o((global::W.WI wI2) =>
			{
				global::W.WI wI = wI2.Qa();
				wI.c(flag);
				return wI;
			});
			return flag;
		}));
		border3.Margin = new Thickness(0.0, 16.0, 0.0, 0.0);
		stackPanel3.Children.Add(border3);
		CS_0024_003C_003E8__locals83.QFG = new UIElement[3] { stackPanel, stackPanel2, stackPanel3 };
		CS_0024_003C_003E8__locals83.QFm = 0;
		CS_0024_003C_003E8__locals83.QFz = new ContentControl();
		CS_0024_003C_003E8__locals83.QFP = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		CS_0024_003C_003E8__locals83.Qxo = v__dup102250(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jo(), false);
		CS_0024_003C_003E8__locals83.Qxv = v__dup102250(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vdP(), true);
		CS_0024_003C_003E8__locals83.QxE = null;
		CS_0024_003C_003E8__locals83.QxR = false;
		CS_0024_003C_003E8__locals83.Qxo.Click += delegate
		{
			CS_0024_003C_003E8__locals83.o(Math.Max(0, CS_0024_003C_003E8__locals83.QFm - 1));
		};
		CS_0024_003C_003E8__locals83.Qxv.Click += delegate
		{
			if (CS_0024_003C_003E8__locals83.QFm == 1 && !CS_0024_003C_003E8__locals83.QxR)
			{
				EY QxM = CS_0024_003C_003E8__locals83;
				CS_0024_003C_003E8__locals83.QxR = true;
				bool QxC = CS_0024_003C_003E8__locals83.QxQ.o();
				o__dup102164((Task<bool>)(vJW = vJW.ContinueWith(delegate
				{
					return QxM.QFj.E()(QxC);
				}, TaskScheduler.Default)), CS_0024_003C_003E8__locals83.QxE.Dispatcher, (bool value) =>
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vLD());
					defaultInterpolatedStringHandler.AppendFormatted(value);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lW());
					global::W.WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyK(), null);
			}
			if (CS_0024_003C_003E8__locals83.QFm == CS_0024_003C_003E8__locals83.QFG.Length - 1)
			{
				CS_0024_003C_003E8__locals83.QxE.Close();
			}
			else
			{
				CS_0024_003C_003E8__locals83.o(CS_0024_003C_003E8__locals83.QFm + 1);
			}
		};
		CS_0024_003C_003E8__locals83.QxQ.o(delegate
		{
			CS_0024_003C_003E8__locals83.QxR = false;
		});
		CS_0024_003C_003E8__locals83.QxW = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(250L)
		};
		CS_0024_003C_003E8__locals83.QxW.Tick += delegate
		{
			if (CS_0024_003C_003E8__locals83.QFn())
			{
				CS_0024_003C_003E8__locals83.QxW.Stop();
				CS_0024_003C_003E8__locals83.Qxk.Text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpm() + Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vyV());
			}
		};
		CS_0024_003C_003E8__locals83.QxW.Start();
		DockPanel dockPanel = new DockPanel
		{
			Margin = new Thickness(32.0, 0.0, 32.0, 24.0),
			LastChildFill = false
		};
		DockPanel.SetDock(CS_0024_003C_003E8__locals83.QFP, Dock.Left);
		DockPanel.SetDock(CS_0024_003C_003E8__locals83.Qxv, Dock.Right);
		DockPanel.SetDock(CS_0024_003C_003E8__locals83.Qxo, Dock.Right);
		dockPanel.Children.Add(CS_0024_003C_003E8__locals83.QFP);
		dockPanel.Children.Add(CS_0024_003C_003E8__locals83.Qxv);
		dockPanel.Children.Add(CS_0024_003C_003E8__locals83.Qxo);
		CS_0024_003C_003E8__locals83.Qxo.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		DockPanel dockPanel2 = new DockPanel();
		UIElement element = Z__dup102282(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOt());
		DockPanel.SetDock(element, Dock.Top);
		DockPanel.SetDock(dockPanel, Dock.Bottom);
		dockPanel2.Children.Add(element);
		dockPanel2.Children.Add(dockPanel);
		ScrollViewer scrollViewer = new ScrollViewer
		{
			VerticalScrollBarVisibility = ScrollBarVisibility.Hidden,
			Content = CS_0024_003C_003E8__locals83.QFz
		};
		dockPanel2.Children.Add(o__dup102224(scrollViewer));
		CS_0024_003C_003E8__locals83.o(0);
		CS_0024_003C_003E8__locals83.QxE = new Window
		{
			Title = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOv()),
			FlowDirection = (Zm.o__dup100563().E() ? FlowDirection.RightToLeft : FlowDirection.LeftToRight),
			Width = 596.0,
			Height = 616.0,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			ShowInTaskbar = true,
			FontFamily = vJM,
			Icon = D__dup102291()
		};
		o__dup102217(CS_0024_003C_003E8__locals83.QxE, dockPanel2, 16.0, false, false);
		CS_0024_003C_003E8__locals83.QxE.SourceInitialized += delegate
		{
			v__dup102234(CS_0024_003C_003E8__locals83.QxE);
		};
		CS_0024_003C_003E8__locals83.QxE.KeyDown += (object obj, KeyEventArgs e2) =>
		{
			if (e2.Key == Key.Escape)
			{
				CS_0024_003C_003E8__locals83.QxE.Close();
			}
		};
		CS_0024_003C_003E8__locals83.QxE.Closed += delegate
		{
			CS_0024_003C_003E8__locals83.QxW.Stop();
			if (!vJT)
			{
				vJr = null;
				CS_0024_003C_003E8__locals83.QFJ();
			}
		};
		CS_0024_003C_003E8__locals83.QFb = CS_0024_003C_003E8__locals83.QxE;
		return CS_0024_003C_003E8__locals83.QxE;
	}

	private static TextBlock g__dup102298(string P_0)
	{
		TextBlock textBlock = o__dup102174(P_0, vnO, 24.0, FontWeights.SemiBold);
		textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 8.0);
		return textBlock;
	}

	private static TextBlock a__dup102300(string P_0)
	{
		TextBlock textBlock = o__dup102174(P_0, vnH, 13.5);
		textBlock.LineHeight = 20.0;
		return textBlock;
	}

	private static Button v__dup102250(string P_0, bool P_1)
	{
		Button button = v__dup102233(P_0, () =>
		{
		});
		button.Padding = new Thickness(22.0, 8.0, 22.0, 8.0);
		button.FontSize = 13.0;
		if (P_1)
		{
			button.Background = vnU;
			button.Foreground = vnc;
			button.FontWeight = FontWeights.SemiBold;
			button.Template = U__dup102316();
		}
		return button;
	}

	private static ControlTemplate U__dup102316()
	{
		FrameworkElementFactory frameworkElementFactory = new FrameworkElementFactory(typeof(Border), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb());
		frameworkElementFactory.SetValue(Border.CornerRadiusProperty, new CornerRadius(16.0));
		frameworkElementFactory.SetValue(Border.BackgroundProperty, vnU);
		frameworkElementFactory.SetValue(Border.PaddingProperty, new TemplateBindingExtension(Control.PaddingProperty));
		FrameworkElementFactory frameworkElementFactory2 = new FrameworkElementFactory(typeof(ContentPresenter), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj());
		frameworkElementFactory2.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
		frameworkElementFactory2.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
		frameworkElementFactory2.SetValue(TextElement.ForegroundProperty, vnc);
		frameworkElementFactory.AppendChild(frameworkElementFactory2);
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button))
		{
			VisualTree = frameworkElementFactory
		};
		Trigger trigger = new Trigger
		{
			Property = UIElement.IsMouseOverProperty,
			Value = true
		};
		trigger.Setters.Add(new Setter(Border.BackgroundProperty, vnh, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpb()));
		trigger.Setters.Add(new Setter(TextElement.ForegroundProperty, vnI, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vpj()));
		controlTemplate.Triggers.Add(trigger);
		return controlTemplate;
	}

	private static void e__dup102302(string P_0)
	{
		try
		{
			Process.Start(new ProcessStartInfo(P_0)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOw() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
	}

	private static BitmapImage? c__dup102317()
	{
		if (vJq != null)
		{
			return vJq;
		}
		try
		{
			using Stream stream = typeof(ZG).Assembly.GetManifestResourceStream(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oh());
			if (stream == null)
			{
				return null;
			}
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.StreamSource = stream;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			vJq = bitmapImage;
		}
		catch (Exception ex)
		{
			global::W.WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOf() + ex.Message);
		}
		return vJq;
	}

	[DllImport("dwmapi.dll", EntryPoint = "DwmSetWindowAttribute")]
	private static extern int o__dup102216(nint P_0, int P_1, ref int P_2, int P_3);

	[SpecialName]
	private static bool h__dup102318()
	{
		if (!Nv.o__dup100616())
		{
			return Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vOA()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();
		}
		return true;
	}

	[SpecialName]
	private static bool I__dup102319()
	{
		return h__dup102318();
	}

	private static void o__dup102217(Window P_0, FrameworkElement P_1, double P_2, bool P_3, bool P_4 = false)
	{
		P_0.UseLayoutRounding = true;
		P_0.SnapsToDevicePixels = true;
		P_0.ResizeMode = (P_3 ? ResizeMode.CanResize : ResizeMode.NoResize);
		double num = o__dup102218(P_0, vJm);
		TextOptions.SetTextFormattingMode(P_0, (!(num > 1.001)) ? TextFormattingMode.Display : TextFormattingMode.Ideal);
		TextOptions.SetTextRenderingMode(P_0, TextRenderingMode.ClearType);
		if (num > 1.001)
		{
			P_1.LayoutTransform = new ScaleTransform(num, num);
			v__dup102251(P_0, num);
		}
		if (I__dup102319())
		{
			o__dup102219(P_0, P_1, P_3, P_4);
		}
		else if (vna)
		{
			v__dup102252(P_0, P_1, P_2, P_3, P_4);
		}
		else
		{
			o__dup102220(P_0, P_1, P_2, P_3);
		}
	}

	private static double o__dup102218(Window P_0, double P_1)
	{
		if (P_0.ResizeMode == ResizeMode.CanResize)
		{
			return P_1;
		}
		Rect workArea = SystemParameters.WorkArea;
		if (!double.IsNaN(P_0.Width) && P_0.Width > 0.0)
		{
			P_1 = Math.Min(P_1, (workArea.Width - 40.0) / P_0.Width);
		}
		if (!double.IsNaN(P_0.Height) && P_0.Height > 0.0)
		{
			P_1 = Math.Min(P_1, (workArea.Height - 40.0) / P_0.Height);
		}
		return Math.Max(1.0, P_1);
	}

	private static void v__dup102251(Window P_0, double P_1)
	{
		Rect workArea = SystemParameters.WorkArea;
		if (!double.IsNaN(P_0.Width))
		{
			P_0.Width = Math.Min(P_0.Width * P_1, workArea.Width - 40.0);
		}
		if (!double.IsNaN(P_0.Height))
		{
			P_0.Height = Math.Min(P_0.Height * P_1, workArea.Height - 40.0);
		}
		P_0.MinWidth = Math.Min(P_0.MinWidth * P_1, workArea.Width - 40.0);
		P_0.MinHeight = Math.Min(P_0.MinHeight * P_1, workArea.Height - 40.0);
	}

	private static void o__dup102219(Window P_0, FrameworkElement P_1, bool P_2, bool P_3 = false)
	{
		P_0.AllowsTransparency = false;
		P_0.WindowStyle = WindowStyle.SingleBorderWindow;
		P_0.Background = vnM;
		Border border = new Border
		{
			Background = vnM,
			Child = P_1
		};
		P_0.Content = border;
		NQ.o__dup100577(P_0, border, 0.0, F__dup102293(), vna, P_3);
		WindowChrome.SetWindowChrome(P_0, new WindowChrome
		{
			CaptionHeight = 0.0,
			GlassFrameThickness = new Thickness(0.0),
			CornerRadius = new CornerRadius(0.0),
			ResizeBorderThickness = (P_2 ? new Thickness(6.0) : new Thickness(0.0)),
			UseAeroCaptionButtons = false
		});
		P_0.SourceInitialized += delegate
		{
			nint handle = new WindowInteropHelper(P_0).Handle;
			int num = 1;
			o__dup102216(handle, 20, ref num, 4);
			int num2 = 2;
			o__dup102216(handle, 33, ref num2, 4);
			int num3 = 4209210;
			o__dup102216(handle, 34, ref num3, 4);
		};
	}

	private static void o__dup102220(Window P_0, FrameworkElement P_1, double P_2, bool P_3)
	{
		u__dup102320();
		P_0.ContentRendered += delegate
		{
			v__dup102253((DependencyObject)P_0);
		};
		P_0.WindowStyle = WindowStyle.None;
		P_0.AllowsTransparency = true;
		P_0.Background = System.Windows.Media.Brushes.Transparent;
		if (!double.IsNaN(P_0.Width))
		{
			P_0.Width += 20.0;
		}
		if (!double.IsNaN(P_0.Height))
		{
			P_0.Height += 20.0;
		}
		P_0.MinWidth += 20.0;
		P_0.MinHeight += 20.0;
		Border element = new Border
		{
			Background = vnM,
			CornerRadius = new CornerRadius(P_2),
			Effect = new DropShadowEffect
			{
				BlurRadius = 18.0,
				ShadowDepth = 2.0,
				Opacity = 0.32,
				Color = Colors.Black
			},
			CacheMode = new BitmapCache()
		};
		Border border = new Border
		{
			Background = vnM,
			CornerRadius = new CornerRadius(P_2),
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			Child = P_1
		};
		NQ.o__dup100577(P_0, border, 10.0, F__dup102293(), vna);
		RenderOptions.SetClearTypeHint(border, ClearTypeHint.Enabled);
		o__dup102223(P_1, (P_2 - 1.0) / Math.Max(1.0, vJm));
		Grid grid = new Grid
		{
			Margin = new Thickness(10.0)
		};
		grid.Children.Add(element);
		grid.Children.Add(border);
		P_0.Content = grid;
		if (P_3)
		{
			WindowChrome.SetWindowChrome(P_0, new WindowChrome
			{
				CaptionHeight = 0.0,
				CornerRadius = new CornerRadius(0.0),
				GlassFrameThickness = new Thickness(0.0),
				ResizeBorderThickness = new Thickness(10.0),
				UseAeroCaptionButtons = false
			});
		}
	}

	private static void v__dup102252(Window P_0, FrameworkElement P_1, double P_2, bool P_3, bool P_4 = false)
	{
		u__dup102320();
		P_0.ContentRendered += delegate
		{
			v__dup102253((DependencyObject)P_0);
		};
		P_0.WindowStyle = WindowStyle.None;
		P_0.AllowsTransparency = false;
		P_0.ResizeMode = ResizeMode.NoResize;
		P_0.Background = System.Windows.Media.Brushes.Transparent;
		if (!double.IsNaN(P_0.Width))
		{
			P_0.Width += 20.0;
		}
		if (!double.IsNaN(P_0.Height))
		{
			P_0.Height += 20.0;
		}
		P_0.MinWidth += 20.0;
		P_0.MinHeight += 20.0;
		WindowChrome.SetWindowChrome(P_0, new WindowChrome
		{
			CaptionHeight = 0.0,
			GlassFrameThickness = new Thickness(-1.0),
			CornerRadius = new CornerRadius(0.0),
			ResizeBorderThickness = new Thickness(0.0),
			UseAeroCaptionButtons = false
		});
		Border element = new Border
		{
			Background = vnM,
			CornerRadius = new CornerRadius(P_2),
			Effect = new DropShadowEffect
			{
				BlurRadius = 18.0,
				ShadowDepth = 2.0,
				Opacity = 0.32,
				Color = Colors.Black
			},
			CacheMode = new BitmapCache()
		};
		Border border = new Border
		{
			Background = vnM,
			CornerRadius = new CornerRadius(P_2),
			BorderBrush = vnt,
			BorderThickness = new Thickness(1.0),
			Child = P_1
		};
		NQ.o__dup100577(P_0, border, 10.0, F__dup102293(), true, P_4);
		RenderOptions.SetClearTypeHint(border, ClearTypeHint.Enabled);
		o__dup102223(P_1, (P_2 - 1.0) / Math.Max(1.0, vJm));
		Grid grid = new Grid
		{
			Margin = new Thickness(10.0)
		};
		grid.Children.Add(element);
		grid.Children.Add(border);
		Grid grid2 = new Grid();
		grid2.Children.Add(grid);
		if (P_3)
		{
			o__dup102221(P_0, grid2);
		}
		P_0.Content = grid2;
	}

	private static void o__dup102221(Window P_0, Grid P_1)
	{
		(HorizontalAlignment, VerticalAlignment, int, int, Cursor)[] array = new (HorizontalAlignment, VerticalAlignment, int, int, Cursor)[8]
		{
			(HorizontalAlignment.Left, VerticalAlignment.Stretch, -1, 0, Cursors.SizeWE),
			(HorizontalAlignment.Right, VerticalAlignment.Stretch, 1, 0, Cursors.SizeWE),
			(HorizontalAlignment.Stretch, VerticalAlignment.Top, 0, -1, Cursors.SizeNS),
			(HorizontalAlignment.Stretch, VerticalAlignment.Bottom, 0, 1, Cursors.SizeNS),
			(HorizontalAlignment.Left, VerticalAlignment.Top, -1, -1, Cursors.SizeNWSE),
			(HorizontalAlignment.Right, VerticalAlignment.Bottom, 1, 1, Cursors.SizeNWSE),
			(HorizontalAlignment.Right, VerticalAlignment.Top, 1, -1, Cursors.SizeNESW),
			(HorizontalAlignment.Left, VerticalAlignment.Bottom, -1, 1, Cursors.SizeNESW)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(HorizontalAlignment, VerticalAlignment, int, int, Cursor) tuple = array[num];
			HorizontalAlignment item = tuple.Item1;
			VerticalAlignment item2 = tuple.Item2;
			int item3 = tuple.Item3;
			int item4 = tuple.Item4;
			Cursor item5 = tuple.Item5;
			bool flag = item3 != 0 && item4 != 0;
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
			{
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(1, 0, 0, 0)),
				HorizontalAlignment = item,
				VerticalAlignment = item2,
				Width = ((item3 != 0) ? (10.0 * (double)((!flag) ? 1 : 2)) : double.NaN),
				Height = ((item4 != 0) ? (10.0 * (double)((!flag) ? 1 : 2)) : double.NaN),
				Cursor = item5
			};
			o__dup102222(P_0, rectangle, item3, item4);
			P_1.Children.Add(rectangle);
		}
	}

	private static void o__dup102222(Window P_0, System.Windows.Shapes.Rectangle P_1, int P_2, int P_3)
	{
		ZU Qxg = default;
		Zc Qxa = default;
		P_1.MouseLeftButtonDown += (object obj, MouseButtonEventArgs e2) =>
		{
			nint handle = new WindowInteropHelper(P_0).Handle;
			if (handle != 0 && P_0.WindowState == WindowState.Normal && ZV.o__dup100907(out Qxg) && ZV.o__dup100941(handle, out Qxa))
			{
				P_1.CaptureMouse();
				e2.Handled = true;
			}
		};
		P_1.MouseMove += delegate
		{
			if (P_1.IsMouseCaptured && ZV.o__dup100907(out ZU zU))
			{
				nint handle = new WindowInteropHelper(P_0).Handle;
				double num = (double)ZV.E__dup100986(handle) / 96.0;
				int num2 = (int)Math.Ceiling(P_0.MinWidth * num);
				int num3 = (int)Math.Ceiling(P_0.MinHeight * num);
				int num4 = zU.vrf - Qxg.vrf;
				int num5 = zU.vrA - Qxg.vrA;
				int num6 = Qxa.vrd;
				int num7 = Qxa.vrO;
				int num8 = Qxa.vrH;
				int num9 = Qxa.vrU;
				if (P_2 < 0)
				{
					num6 = Math.Min(Qxa.vrd + num4, num8 - num2);
				}
				if (P_2 > 0)
				{
					num8 = Math.Max(Qxa.vrH + num4, num6 + num2);
				}
				if (P_3 < 0)
				{
					num7 = Math.Min(Qxa.vrO + num5, num9 - num3);
				}
				if (P_3 > 0)
				{
					num9 = Math.Max(Qxa.vrU + num5, num7 + num3);
				}
				ZV.o__dup100901(handle, 0, num6, num7, num8 - num6, num9 - num7, 20u);
			}
		};
		P_1.MouseLeftButtonUp += delegate
		{
			P_1.ReleaseMouseCapture();
		};
	}

	private static void o__dup102223(FrameworkElement P_0, double P_1)
	{
		Em CS_0024_003C_003E8__locals4 = new Em();
		CS_0024_003C_003E8__locals4.Qxf = P_0;
		CS_0024_003C_003E8__locals4.QxA = P_1;
		CS_0024_003C_003E8__locals4.Qxf.SizeChanged += delegate
		{
			CS_0024_003C_003E8__locals4.o();
		};
	}

	private static FrameworkElement o__dup102224(ScrollViewer P_0, double P_1 = 22.0)
	{
		Ez CS_0024_003C_003E8__locals14 = new Ez();
		CS_0024_003C_003E8__locals14.QxO = P_1;
		CS_0024_003C_003E8__locals14.QxH = P_0;
		CS_0024_003C_003E8__locals14.Qxd = ((vnM is SolidColorBrush solidColorBrush) ? solidColorBrush.Color : Colors.Black);
		CS_0024_003C_003E8__locals14.QxU = CS_0024_003C_003E8__locals14.o(true);
		CS_0024_003C_003E8__locals14.Qxc = CS_0024_003C_003E8__locals14.o(false);
		CS_0024_003C_003E8__locals14.QxH.SizeChanged += delegate
		{
			CS_0024_003C_003E8__locals14.o();
		};
		CS_0024_003C_003E8__locals14.QxH.ScrollChanged += delegate
		{
			CS_0024_003C_003E8__locals14.o();
		};
		return new Grid
		{
			Children = 
			{
				(UIElement)CS_0024_003C_003E8__locals14.QxH,
				(UIElement)CS_0024_003C_003E8__locals14.QxU,
				(UIElement)CS_0024_003C_003E8__locals14.Qxc
			}
		};
	}

	private static void u__dup102320()
	{
		if (!vJz)
		{
			vJz = true;
			EventManager.RegisterClassHandler(typeof(FrameworkElement), FrameworkElement.LoadedEvent, new RoutedEventHandler(o__dup102225));
		}
	}

	private static bool W__dup102274(Window P_0)
	{
		if (!P_0.AllowsTransparency)
		{
			if (P_0.Background is SolidColorBrush { Color: var color })
			{
				return color.A == 0;
			}
			return false;
		}
		return true;
	}

	private static void v__dup102253(DependencyObject P_0)
	{
		if (P_0 is UIElement uIElement)
		{
			RenderOptions.SetClearTypeHint(uIElement, ClearTypeHint.Enabled);
			uIElement.InvalidateVisual();
		}
		for (int num = 0; num < VisualTreeHelper.GetChildrenCount(P_0); num++)
		{
			v__dup102253(VisualTreeHelper.GetChild(P_0, num));
		}
	}

	private static void o__dup102225(object P_0, RoutedEventArgs P_1)
	{
		if (P_0 is FrameworkElement frameworkElement)
		{
			Window window = Window.GetWindow(frameworkElement);
			if (window != null && W__dup102274(window))
			{
				RenderOptions.SetClearTypeHint(frameworkElement, ClearTypeHint.Enabled);
			}
		}
	}

	[CompilerGenerated]
	internal static string o__dup102226(bool? P_0)
	{
		if (P_0.HasValue)
		{
			if (P_0 == true)
			{
				return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFN();
			}
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tY();
		}
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.FN();
	}

	[CompilerGenerated]
	internal static bool? t__dup102304(string P_0)
	{
		if (!(P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vFN()))
		{
			if (P_0 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tY())
			{
				return false;
			}
			return null;
		}
		return true;
	}

	[CompilerGenerated]
	internal static string w__dup102306(string P_0)
	{
		if (P_0.Length != 0)
		{
			return kT.v__dup102016(P_0);
		}
		return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHk());
	}

	[CompilerGenerated]
	internal static string f__dup102308(string P_0)
	{
		return Regex.Replace(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHB(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHX(), RegexOptions.IgnoreCase);
	}

	[CompilerGenerated]
	internal static string A__dup102310(string P_0)
	{
		return (P_0.Trim().StartsWith('#') ? P_0.Trim() : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BL() + P_0.Trim())).ToUpperInvariant();
	}

	[CompilerGenerated]
	internal static string S__dup102321()
	{
		List<string> list = new List<string>(4);
		ModifierKeys modifiers = Keyboard.Modifiers;
		if (modifiers.HasFlag(ModifierKeys.Control))
		{
			list.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHZ());
		}
		if (modifiers.HasFlag(ModifierKeys.Alt))
		{
			list.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHN());
		}
		if (modifiers.HasFlag(ModifierKeys.Shift))
		{
			list.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHl());
		}
		if (modifiers.HasFlag(ModifierKeys.Windows))
		{
			list.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vHC());
		}
		return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.TR(), list);
	}

	[CompilerGenerated]
	internal static bool o__dup102227(IslandPosition P_0)
	{
		if ((uint)(P_0 - 3) <= 1u)
		{
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	internal static string d__dup102312(string P_0)
	{
		return o__dup102131(P_0, vnB ?? Array.Empty<o>()).Name;
	}

	[CompilerGenerated]
	internal static bool Q__dup102268(string P_0, string P_1)
	{
		return P_0.Contains(P_1, StringComparison.CurrentCultureIgnoreCase);
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Q;
using SkiaSharp;
using W;
using Z;

namespace X;

internal static class XY
{
	[CompilerGenerated]
	private static class o
	{
		public static ThreadStart Rzz;
	}

	private const int vIG = 83;

	private const int vIP = 1000;

	private const int vuo = 2000;

	private const int vuv = 500;

	private static readonly object vuR = new object();

	private static IReadOnlyDictionary<string, Zc> vuQ = new Dictionary<string, Zc>();

	private static long vuE = -4611686018427387904L;

	private static Thread? vuW;

	private static Dictionary<string, Xc>? vuk;

	[CompilerGenerated]
	private static Action? vuB;

	[SpecialName]
	[CompilerGenerated]
	public static Action? o__dup102086()
	{
		return vuB;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void o__dup102087(Action? P_0)
	{
		vuB = P_0;
	}

	public static void o__dup102088(IReadOnlyDictionary<string, Zc> P_0)
	{
		lock (vuR)
		{
			vuQ = P_0;
			Interlocked.Exchange(ref vuE, Environment.TickCount64);
			if (vuW == null)
			{
				vuW = new Thread(R)
				{
					IsBackground = true,
					Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXn(),
					Priority = ThreadPriority.BelowNormal
				};
				vuW.Start();
			}
		}
	}

	public static Dictionary<string, Xc>? v()
	{
		return Interlocked.Exchange(ref vuk, null);
	}

	private static void R()
	{
		using Xs xs = new Xs();
		IReadOnlyList<(nint, Zc)> readOnlyList = Array.Empty<(nint, Zc)>();
		long num = -4611686018427387904L;
		ulong num2 = 0uL;
		try
		{
			while (true)
			{
				long tickCount = Environment.TickCount64;
				IReadOnlyDictionary<string, Zc> readOnlyDictionary;
				lock (vuR)
				{
					if (tickCount - Interlocked.Read(in vuE) > 1000)
					{
						vuW = null;
						break;
					}
					readOnlyDictionary = vuQ;
				}
				if (tickCount - num >= 2000)
				{
					readOnlyList = Xs.o__dup102430();
					num = tickCount;
				}
				if (readOnlyList.Count == 0 || readOnlyDictionary.Count == 0)
				{
					xs.v__dup102450();
					num2 = 0uL;
					Thread.Sleep(500);
					continue;
				}
				try
				{
					o__dup102089(xs.o__dup102433(readOnlyList, Xy.QUO, readOnlyDictionary, Xy.R__dup102332().v(), Xy.R__dup102332().R(), ref num2));
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXJ() + ex.Message);
					num = -4611686018427387904L;
					Thread.Sleep(500);
				}
				int num3 = (int)(Environment.TickCount64 - tickCount);
				Thread.Sleep(Math.Max(10, 83 - num3));
			}
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXm() + ex2.Message);
			lock (vuR)
			{
				vuW = null;
			}
		}
	}

	private static void o__dup102089(Dictionary<string, Xc>? pictures)
	{
		if (pictures == null || pictures.Count == 0)
		{
			return;
		}
		Dictionary<string, Xc> dictionary = Interlocked.Exchange(ref vuk, pictures);
		if (dictionary != null)
		{
			foreach (Xc value in dictionary.Values)
			{
				value.v().Dispose();
			}
		}
		o__dup102086()?.Invoke();
	}
}
internal static class Xy
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string RzG;

		[CompilerGenerated]
		private  Zc RzP;

		[CompilerGenerated]
		private  string RGo;

		[CompilerGenerated]
		private Type Qcf
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, Zc P_1, string P_2)
		{
			RzG = P_0;
			RzP = P_1;
			RGo = P_2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return RzG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102339(string P_0)
		{
			RzG = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Zc R()
		{
			return RzP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102340(Zc P_0)
		{
			RzP = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string Q()
		{
			return RGo;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(string P_0)
		{
			RGo = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.xV());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup102341(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup102341(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aj());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gr());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vUe());
			P_0.Append((object?)Q());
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
			return ((EqualityComparer<Type>.Default.GetHashCode(Qcf) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RzG)) * -1521134295 + EqualityComparer<Zc>.Default.GetHashCode(RzP)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RGo);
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
				if ((object)P_0 != null && Qcf == P_0.Qcf && EqualityComparer<string>.Default.Equals(RzG, P_0.RzG) && EqualityComparer<Zc>.Default.Equals(RzP, P_0.RzP))
				{
					return EqualityComparer<string>.Default.Equals(RGo, P_0.RGo);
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
			RzG = P_0.RzG;
			RzP = P_0.RzP;
			RGo = P_0.RGo;
		}

		[CompilerGenerated]
		public void o__dup102342(out string P_0, out Zc P_1, out string P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
		}
	}

	private enum Position
	{
		Center,
		Tile,
		Stretch,
		Fit,
		Fill,
		Span
	}

	[ComImport]
	[Guid("C2CF3110-460E-4fc1-B9D0-8A1C0C9CC4BD")]
	private class R
	{
	}

	[ComImport]
	[Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface Q
	{
		void o([MarshalAs(UnmanagedType.LPWStr)] string P_0, [MarshalAs(UnmanagedType.LPWStr)] string P_1);

		[return: MarshalAs(UnmanagedType.LPWStr)]
		string o([MarshalAs(UnmanagedType.LPWStr)] string P_0);

		[return: MarshalAs(UnmanagedType.LPWStr)]
		string o(uint P_0);

		uint o();

		Zc v([MarshalAs(UnmanagedType.LPWStr)] string P_0);

		void v(uint P_0);

		uint v();

		void o(Position P_0);

		Position R();
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class E
	{
		public static readonly E RGv = new E();

		public static TimerCallback RGR;

		public static Func<o, string> RGQ;

		public static Func<o, int> RGE;

		public static Func<o, int> RGW;

		public static Func<o, int> RGk;

		public static Func<o, int> RGB;

		internal void o(object? P_0)
		{
			k__dup102335();
		}

		internal string o(o P_0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 6);
			defaultInterpolatedStringHandler.AppendFormatted(P_0.R().vrd);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.R().vrO);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.R().vrH);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.R().vrU);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.Q());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(Xy.o__dup102328(P_0.Q()));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal int v(o P_0)
		{
			return P_0.R().vrd;
		}

		internal int R(o P_0)
		{
			return P_0.R().vrO;
		}

		internal int Q(o P_0)
		{
			return P_0.R().vrH;
		}

		internal int E__dup102347(o P_0)
		{
			return P_0.R().vrU;
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public Qd RGX;

		internal void o()
		{
			try
			{
				v(RGX);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXz() + ex.Message);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct k
	{
		public Dictionary<string, SKImage?> RGZ;
	}

	private const double vuF = 60.0;

	private const int vux = 5000;

	private const int vup = 2500;

	private const int vug = 2;

	private const int vua = 25000;

	private const float vue = 4f;

	private const int vut = 700;

	private const int vuw = 400;

	private static volatile Qd vuf = QO.o(50, 4f);

	private static Qd? vuA;

	private static volatile Xc? vud;

	private static volatile Xc? vuO;

	private static string vuH = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private static long vuU = -4611686018427387904L;

	private static long vuc;

	private static long vuh;

	private static Timer? vuI;

	private static string vuu = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private static int vuS;

	private static readonly Xs vuK = new Xs();

	private static readonly object vuV = new object();

	private static volatile bool vus;

	[CompilerGenerated]
	private static Action? vuY;

	public static Xc? QUO => vuO;

	public static Action? QUH
	{
		[CompilerGenerated]
		get
		{
			return vuY;
		}
		[CompilerGenerated]
		set
		{
			vuY = value;
		}
	}

	[SpecialName]
	public static bool o__dup102322()
	{
		return vus;
	}

	[SpecialName]
	public static Qd R__dup102332()
	{
		return vuf;
	}

	public static Xc? o__dup102323(double P_0)
	{
		long tickCount = Environment.TickCount64;
		bool flag = tickCount - Interlocked.Exchange(ref vuh, tickCount) > 25000;
		if ((Interlocked.CompareExchange(ref vuI, new Timer(delegate
		{
			k__dup102335();
		}, null, -1, -1), null) == null) | flag)
		{
			vuI.Change(0, -1);
		}
		return vud;
	}

	public static void E__dup102333()
	{
		Interlocked.Exchange(ref vuU, -4611686018427387904L);
		vuI?.Change(400, -1);
	}

	public static void W__dup102334()
	{
		Interlocked.Exchange(ref vuh, -4611686018427387904L);
	}

	public static void o__dup102324(int P_0)
	{
		vuf = QO.o(P_0, 4f);
		vuI?.Change(700, -1);
	}

	private static void k__dup102335()
	{
		int dueTime = 5000;
		lock (vuV)
		{
			try
			{
				long tickCount = Environment.TickCount64;
				if (tickCount - Interlocked.Read(in vuh) <= 25000)
				{
					Qd qd = vuf;
					long num = o__dup102328(X());
					if ((double)(tickCount - Interlocked.Read(in vuU)) >= 60000.0 || (object)qd != vuA || num != vuc)
					{
						Interlocked.Exchange(ref vuU, tickCount);
						vuA = qd;
						vuc = num;
						o__dup102326(qd);
					}
					dueTime = B();
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXz() + ex.Message);
			}
		}
		vuI?.Change(dueTime, -1);
	}

	private static int B()
	{
		IReadOnlyList<(nint, Zc)> readOnlyList = Xs.o__dup102430();
		vus = readOnlyList.Count > 0;
		if (readOnlyList.Count == 0)
		{
			if (vuu.Length > 0)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXG());
			}
			vuu = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			o__dup102325(vuO);
			return 5000;
		}
		string text = Xs.o__dup102435(readOnlyList) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v() + RuntimeHelpers.GetHashCode(vuO);
		if (text != vuu)
		{
			vuu = text;
			vuS = 2;
			return 2500;
		}
		if (vuS == 0)
		{
			return 5000;
		}
		Qd qd = vuA ?? vuf;
		Xc xc = vuK.o__dup102432(readOnlyList, vuO, qd.v(), qd.R());
		if ((object)xc != null)
		{
			vuS--;
			o__dup102325(xc);
			if (vuS == 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXP());
				defaultInterpolatedStringHandler.AppendFormatted(readOnlyList.Count);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZo());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		vuK.v__dup102450();
		if (vuS <= 0)
		{
			return 5000;
		}
		return 2500;
	}

	private static void o__dup102325(Xc? P_0)
	{
		if ((object)P_0 != vud)
		{
			vud = P_0;
			QUH?.Invoke();
		}
	}

	private static void o__dup102326(Qd P_0)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				v(P_0);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXz() + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZv();
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		thread.Join();
	}

	public static Xc o__dup102327(Xc P_0, SKRectI P_1)
	{
		using SKPixmap sKPixmap = P_0.v().PeekPixels();
		if (sKPixmap == null)
		{
			return P_0;
		}
		float num = P_0.E();
		int num2 = Math.Clamp((int)((float)(P_1.Left - P_0.R().X) * num), 0, P_0.v().Width - 1);
		int num3 = Math.Clamp((int)((float)(P_1.Top - P_0.R().Y) * num), 0, P_0.v().Height - 1);
		int num4 = Math.Clamp((int)((float)(P_1.Right - P_0.R().X) * num), num2 + 1, P_0.v().Width);
		int num5 = Math.Clamp((int)((float)(P_1.Bottom - P_0.R().Y) * num), num3 + 1, P_0.v().Height);
		double num6 = 0.0;
		int num7 = 0;
		int num8 = Math.Max(1, (num4 - num2) / 16);
		int num9 = Math.Max(1, (num5 - num3) / 16);
		for (int i = num3; i < num5; i += num9)
		{
			for (int j = num2; j < num4; j += num8)
			{
				SKColor pixelColor = sKPixmap.GetPixelColor(j, i);
				num6 += (0.2126 * (double)(int)pixelColor.Red + 0.7152 * (double)(int)pixelColor.Green + 0.0722 * (double)(int)pixelColor.Blue) / 255.0;
				num7++;
			}
		}
		Xc xc = P_0.W();
		xc.o((num7 == 0) ? P_0.Q() : ((float)(num6 / (double)num7)));
		return xc;
	}

	private static void v(Qd P_0)
	{
		Q q = (Q)new R();
		try
		{
			List<o> list = new List<o>();
			for (uint num = 0u; num < q.o(); num++)
			{
				string text = q.o(num);
				Zc zc;
				try
				{
					zc = q.v(text);
				}
				catch (COMException)
				{
					continue;
				}
				if (zc.o() > 0 && zc.v() > 0)
				{
					string text2;
					try
					{
						text2 = q.o(text) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					}
					catch (COMException)
					{
						text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					}
					if (text2.Length == 0 || !File.Exists(text2))
					{
						text2 = X();
					}
					list.Add(new o(text, zc, text2));
				}
			}
			if (list.Count != 0)
			{
				Position position = q.R();
				uint num2 = q.v();
				string text3 = string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v(), list.Select((o o2) =>
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(5, 6);
					defaultInterpolatedStringHandler3.AppendFormatted(o2.R().vrd);
					defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
					defaultInterpolatedStringHandler3.AppendFormatted(o2.R().vrO);
					defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
					defaultInterpolatedStringHandler3.AppendFormatted(o2.R().vrH);
					defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
					defaultInterpolatedStringHandler3.AppendFormatted(o2.R().vrU);
					defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
					defaultInterpolatedStringHandler3.AppendFormatted(o2.Q());
					defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
					defaultInterpolatedStringHandler3.AppendFormatted(o__dup102328(o2.Q()));
					return defaultInterpolatedStringHandler3.ToStringAndClear();
				}));
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
				defaultInterpolatedStringHandler.AppendFormatted(position);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.v());
				defaultInterpolatedStringHandler.AppendFormatted(P_0.v());
				string text4 = text3 + defaultInterpolatedStringHandler.ToStringAndClear();
				if (!(text4 == vuH) || (object)vuO == null)
				{
					vuH = text4;
					vuO = o__dup102329(list, position, num2, P_0);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(30, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXz());
					defaultInterpolatedStringHandler2.AppendFormatted(list.Count);
					defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZR());
					defaultInterpolatedStringHandler2.AppendFormatted(position);
					WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
				}
			}
		}
		finally
		{
			Marshal.ReleaseComObject(q);
		}
	}

	private static string X()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZQ());
		if (!File.Exists(text))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return text;
	}

	private static long o__dup102328(string P_0)
	{
		try
		{
			return (P_0.Length > 0) ? File.GetLastWriteTimeUtc(P_0).Ticks : 0;
		}
		catch (IOException)
		{
			return 0L;
		}
	}

	private static Xc? o__dup102329(IReadOnlyList<o> P_0, Position P_1, uint P_2, Qd P_3)
	{
		int num = P_0.Min((o o2) => o2.R().vrd);
		int num2 = P_0.Min((o o2) => o2.R().vrO);
		int num3 = P_0.Max((o o2) => o2.R().vrH) - num;
		int num4 = P_0.Max((o o2) => o2.R().vrU) - num2;
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(num3, num4, SKColorType.Bgra8888, SKAlphaType.Premul));
		if (sKSurface == null)
		{
			return null;
		}
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(new SKColor((byte)(P_2 & 0xFF), (byte)((P_2 >> 8) & 0xFF), (byte)((P_2 >> 16) & 0xFF)));
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true
		};
		SKSamplingOptions sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
		k k2 = default;
		k2.RGZ = new Dictionary<string, SKImage>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (P_1 == Position.Span)
			{
				SKImage sKImage = o__dup102331(P_0[0].Q(), ref k2);
				if (sKImage != null)
				{
					canvas.DrawImage(sKImage, o__dup102330(sKImage, SKRect.Create(0f, 0f, num3, num4), Position.Fill), sampling, paint);
				}
			}
			else
			{
				foreach (o item in P_0)
				{
					SKImage sKImage2 = o__dup102331(item.Q(), ref k2);
					if (sKImage2 == null)
					{
						continue;
					}
					SKRect sKRect = SKRect.Create(item.R().vrd - num, item.R().vrO - num2, item.R().o(), item.R().v());
					canvas.Save();
					canvas.ClipRect(sKRect);
					if (P_1 == Position.Tile)
					{
						for (float num5 = sKRect.Top; num5 < sKRect.Bottom; num5 += (float)sKImage2.Height)
						{
							for (float num6 = sKRect.Left; num6 < sKRect.Right; num6 += (float)sKImage2.Width)
							{
								canvas.DrawImage(sKImage2, num6, num5, sampling, paint);
							}
						}
					}
					else
					{
						canvas.DrawImage(sKImage2, o__dup102330(sKImage2, sKRect, P_1), sampling, paint);
					}
					canvas.Restore();
				}
			}
		}
		finally
		{
			foreach (SKImage value in k2.RGZ.Values)
			{
				value?.Dispose();
			}
		}
		using SKImage sKImage3 = sKSurface.Snapshot();
		return new Xc(XI.v.o(sKImage3, P_3.v(), P_3.R()), new SKPointI(num, num2), 0.5f, XI.v.v__dup101211(sKImage3, P_3.R()));
	}

	private static SKRect o__dup102330(SKImage P_0, SKRect P_1, Position P_2)
	{
		float num = P_0.Width;
		float num2 = P_0.Height;
		switch (P_2)
		{
		case Position.Center:
			return SKRect.Create(P_1.MidX - num / 2f, P_1.MidY - num2 / 2f, num, num2);
		case Position.Stretch:
			return P_1;
		case Position.Fit:
		{
			float num4 = Math.Min(P_1.Width / num, P_1.Height / num2);
			return SKRect.Create(P_1.MidX - num * num4 / 2f, P_1.MidY - num2 * num4 / 2f, num * num4, num2 * num4);
		}
		default:
		{
			float num3 = Math.Max(P_1.Width / num, P_1.Height / num2);
			return SKRect.Create(P_1.MidX - num * num3 / 2f, P_1.MidY - num2 * num3 / 2f, num * num3, num2 * num3);
		}
		}
	}

	[CompilerGenerated]
	internal static SKImage? o__dup102331(string P_0, ref k P_1)
	{
		if (P_1.RGZ.TryGetValue(P_0, out SKImage value))
		{
			return value;
		}
		SKImage sKImage = null;
		try
		{
			if (P_0.Length > 0)
			{
				sKImage = SKImage.FromEncodedData(P_0);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXz() + Path.GetFileName(P_0) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
		P_1.RGZ[P_0] = sKImage;
		return sKImage;
	}
}

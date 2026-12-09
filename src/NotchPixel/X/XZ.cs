using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using Z;

namespace X;

public sealed class XZ : IEquatable<XZ>
{
	[CompilerGenerated]
	private  byte[] vOA;

	[CompilerGenerated]
	private  int vOd;

	[CompilerGenerated]
	private  int vOO;

	[CompilerGenerated]
	private  double vOH;

	[CompilerGenerated]
	private  double vOU;

	[CompilerGenerated]
	private readonly IReadOnlyList<XN>? vOc;

	[CompilerGenerated]
	private Type QUW
	{
		[CompilerGenerated]
		get
		{
			return typeof(XZ);
		}
	}

	public IReadOnlyList<XN>? QUk
	{
		[CompilerGenerated]
		get
		{
			return vOc;
		}
		[CompilerGenerated]
		init
		{
			vOc = value;
		}
	}

	public XZ(byte[] P_0, int P_1, int P_2, double P_3, double P_4, IReadOnlyList<XN>? Hits = null)
	{
		vOA = P_0;
		vOd = P_1;
		vOO = P_2;
		vOH = P_3;
		vOU = P_4;
		vOc = Hits;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public byte[] v()
	{
		return vOA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(byte[] P_0)
	{
		vOA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int R()
	{
		return vOd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vOd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Q()
	{
		return vOO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(int P_0)
	{
		vOO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return vOH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vOH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double W()
	{
		return vOU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		vOU = P_0;
	}

	public XW o(double P_0, double P_1)
	{
		IReadOnlyList<XN> readOnlyList = QUk ?? Array.Empty<XN>();
		for (int num = readOnlyList.Count - 1; num >= 0; num--)
		{
			if (readOnlyList[num].v().Contains((float)P_0, (float)P_1))
			{
				return readOnlyList[num].o();
			}
		}
		return XW.vdm;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GK());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wY());
		P_0.Append(v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wL());
		P_0.Append(R().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wy());
		P_0.Append(Q().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GV());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gs());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GY());
		P_0.Append(QUk);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(XZ? P_0, XZ? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(XZ? P_0, XZ? P_1)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(QUW) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(vOA)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vOd)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vOO)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vOH)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vOU)) * -1521134295 + EqualityComparer<IReadOnlyList<XN>>.Default.GetHashCode(vOc);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as XZ);
	}

	[CompilerGenerated]
	public bool Equals(XZ? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QUW == P_0.QUW && EqualityComparer<byte[]>.Default.Equals(vOA, P_0.vOA) && EqualityComparer<int>.Default.Equals(vOd, P_0.vOd) && EqualityComparer<int>.Default.Equals(vOO, P_0.vOO) && EqualityComparer<double>.Default.Equals(vOH, P_0.vOH) && EqualityComparer<double>.Default.Equals(vOU, P_0.vOU))
			{
				return EqualityComparer<IReadOnlyList<XN>>.Default.Equals(vOc, P_0.vOc);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public XZ B()
	{
		return new XZ(this);
	}

	[CompilerGenerated]
	private XZ(XZ P_0)
	{
		vOA = P_0.vOA;
		vOd = P_0.vOd;
		vOO = P_0.vOO;
		vOH = P_0.vOH;
		vOU = P_0.vOU;
		vOc = P_0.vOc;
	}

	[CompilerGenerated]
	public void o(out byte[] P_0, out int P_1, out int P_2, out double P_3, out double P_4, out IReadOnlyList<XN>? Hits)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		Hits = QUk;
	}
}
internal static class Xz
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  long RPO;

		[CompilerGenerated]
		private  v RPH;

		[CompilerGenerated]
		private  bool RPU;

		[CompilerGenerated]
		private Type QcA
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(long P_0, v P_1, bool P_2)
		{
			RPO = P_0;
			RPH = P_1;
			RPU = P_2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public long v()
		{
			return RPO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102396(long P_0)
		{
			RPO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public v R()
		{
			return RPH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102397(v P_0)
		{
			RPH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return RPU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup102398(bool P_0)
		{
			RPU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYy());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup102399(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup102399(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYr());
			P_0.Append(v().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gr());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYT());
			P_0.Append(Q().ToString());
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
			return ((EqualityComparer<Type>.Default.GetHashCode(QcA) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(RPO)) * -1521134295 + EqualityComparer<Xz.v>.Default.GetHashCode(RPH)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RPU);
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
				if ((object)P_0 != null && QcA == P_0.QcA && EqualityComparer<long>.Default.Equals(RPO, P_0.RPO) && EqualityComparer<Xz.v>.Default.Equals(RPH, P_0.RPH))
				{
					return EqualityComparer<bool>.Default.Equals(RPU, P_0.RPU);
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
			RPO = P_0.RPO;
			RPH = P_0.RPH;
			RPU = P_0.RPU;
		}

		[CompilerGenerated]
		public void o__dup102400(out long P_0, out v P_1, out bool P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
		}
	}

	private struct v(int P_0, int P_1, int P_2, int P_3) : IEquatable<v>
	{
		[CompilerGenerated]
		private int RPc = P_0;

		[CompilerGenerated]
		private int RPh = P_1;

		[CompilerGenerated]
		private int RPI = P_2;

		[CompilerGenerated]
		private int RPu = P_3;

		[SpecialName]
		[CompilerGenerated]
		public readonly int o()
		{
			return RPc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int P_0)
		{
			RPc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public readonly int v__dup102402()
		{
			return RPh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup102403(int P_0)
		{
			RPh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public readonly int R()
		{
			return RPI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(int P_0)
		{
			RPI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public readonly int Q()
		{
			return RPu;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(int P_0)
		{
			RPu = P_0;
		}

		[CompilerGenerated]
		public override readonly string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYq());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private readonly bool o(StringBuilder P_0)
		{
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsH());
			P_0.Append(o().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsU());
			P_0.Append(v__dup102402().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsT());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsh());
			P_0.Append(Q().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(v P_0, v P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(v P_0, v P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override readonly int GetHashCode()
		{
			return ((EqualityComparer<int>.Default.GetHashCode(RPc) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RPh)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RPI)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RPu);
		}

		[CompilerGenerated]
		public override readonly bool Equals(object P_0)
		{
			if (P_0 is v)
			{
				return Equals((v)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public readonly bool Equals(v P_0)
		{
			if (EqualityComparer<int>.Default.Equals(RPc, P_0.RPc) && EqualityComparer<int>.Default.Equals(RPh, P_0.RPh) && EqualityComparer<int>.Default.Equals(RPI, P_0.RPI))
			{
				return EqualityComparer<int>.Default.Equals(RPu, P_0.RPu);
			}
			return false;
		}

		[CompilerGenerated]
		public readonly void o(out int P_0, out int P_1, out int P_2, out int P_3)
		{
			P_0 = o();
			P_1 = v__dup102402();
			P_2 = R();
			P_3 = Q();
		}
	}

	private struct R
	{
		public int RPS;

		public int RPK;
	}

	private struct Q
	{
		public int RPV;

		public v RPs;

		public v RPY;

		public uint RPL;
	}

	private const int vSI = 700;

	private const int vSu = 50;

	private const int vSS = -16;

	private const int vSK = 9;

	private const int vSV = 3;

	private const long vSs = 12582912L;

	private const long vSY = 262144L;

	private const uint vSL = 4u;

	private const uint vSy = 32u;

	private const uint vSr = 64u;

	private const uint vST = 2u;

	private const ushort vSq = 27;

	private static readonly HashSet<string> vSi = new HashSet<string>(StringComparer.Ordinal)
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXb(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZq(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ZT(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZi()
	};

	private static readonly object vSb = new object();

	private static readonly Dictionary<nint, o> vSj = new Dictionary<nint, o>();

	public static string o__dup102372()
	{
		nint num = R__dup102391();
		if (num == 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		o__dup102378(num, out uint processId);
		try
		{
			using Process process = Process.GetProcessById((int)processId);
			return process.ProcessName;
		}
		catch (ArgumentException)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
	}

	public static void v__dup102385()
	{
		XG.v__dup100831();
		nint num = R__dup102391();
		if (!o__dup102373(num))
		{
			return;
		}
		lock (vSb)
		{
			if (vSj.Remove(num, out o value))
			{
				o__dup102376(num, value);
				return;
			}
			foreach (ushort[] item in Es.v(o__dup102372()))
			{
				v__dup102388(num, out var v2);
				Zp.o__dup100762(item);
				if (o__dup102374(num, v2))
				{
					return;
				}
			}
			if (v__dup102386(num))
			{
				Zp.o__dup100762(27);
			}
			else
			{
				R__dup102390(num);
			}
		}
	}

	private static bool o__dup102373(nint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		o__dup102378(P_0, out uint num);
		if (num == Environment.ProcessId)
		{
			return false;
		}
		char[] array = new char[64];
		int val = o__dup102377(P_0, array, array.Length);
		return !vSi.Contains(new string(array, 0, Math.Max(val, 0)));
	}

	private static bool o__dup102374(nint P_0, v P_1)
	{
		for (int i = 0; i < 700; i += 50)
		{
			Thread.Sleep(50);
			if (R__dup102391() != P_0 || !v__dup102388(P_0, out var v2) || !v2.Equals(P_1))
			{
				return true;
			}
		}
		return false;
	}

	private static bool v__dup102386(nint P_0)
	{
		if (Q__dup102393(P_0) || !v__dup102388(P_0, out var v2) || !o__dup102375(P_0, out v v3))
		{
			return false;
		}
		if (v2.o() <= v3.o() && v2.v__dup102402() <= v3.v__dup102402() && v2.R() >= v3.R())
		{
			return v2.Q() >= v3.Q();
		}
		return false;
	}

	private static bool o__dup102375(nint P_0, out v P_1)
	{
		P_1 = default;
		Q q = new Q
		{
			RPV = Marshal.SizeOf<Q>()
		};
		if (!o__dup102382(o__dup102381(P_0, 2u), ref q))
		{
			return false;
		}
		P_1 = q.RPs;
		return true;
	}

	private static void R__dup102390(nint P_0)
	{
		if (o__dup102375(P_0, out v v2) && v__dup102388(P_0, out var v3))
		{
			bool flag = Q__dup102393(P_0);
			if (flag)
			{
				o__dup102380(P_0, 9);
				v__dup102388(P_0, out v3);
			}
			long num = v__dup102389(P_0, -16);
			vSj[P_0] = new o(num, v3, flag);
			o__dup102383(P_0, -16, num & -12845057);
			o__dup102384(P_0, 0, v2.o(), v2.v__dup102402(), v2.R() - v2.o(), v2.Q() - v2.v__dup102402(), 100u);
			v__dup102387(P_0, v2);
		}
	}

	private static void v__dup102387(nint P_0, v P_1)
	{
		if (!R__dup102392(P_0, out var v2))
		{
			return;
		}
		R r = default;
		if (o__dup102379(P_0, ref r))
		{
			int num = Math.Max(Math.Max(r.RPS - P_1.o(), r.RPK - P_1.v__dup102402()), Math.Max(P_1.R() - (r.RPS + v2.R()), P_1.Q() - (r.RPK + v2.Q())));
			if (num > 0)
			{
				o__dup102384(P_0, 0, P_1.o() - num, P_1.v__dup102402() - num, P_1.R() - P_1.o() + num * 2, P_1.Q() - P_1.v__dup102402() + num * 2, 100u);
			}
		}
	}

	private static void o__dup102376(nint P_0, o P_1)
	{
		o__dup102383(P_0, -16, P_1.v());
		v v2 = P_1.R();
		o__dup102384(P_0, 0, v2.o(), v2.v__dup102402(), v2.R() - v2.o(), v2.Q() - v2.v__dup102402(), 100u);
		if (P_1.Q())
		{
			o__dup102380(P_0, 3);
		}
	}

	[DllImport("user32.dll", EntryPoint = "GetForegroundWindow")]
	private static extern nint R__dup102391();

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassName")]
	private static extern int o__dup102377(nint P_0, [Out] char[] P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o__dup102378(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	private static extern bool v__dup102388(nint P_0, out v P_1);

	[DllImport("user32.dll", EntryPoint = "GetClientRect")]
	private static extern bool R__dup102392(nint P_0, out v P_1);

	[DllImport("user32.dll", EntryPoint = "ClientToScreen")]
	private static extern bool o__dup102379(nint P_0, ref R P_1);

	[DllImport("user32.dll", EntryPoint = "IsZoomed")]
	private static extern bool Q__dup102393(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ShowWindow")]
	private static extern bool o__dup102380(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "MonitorFromWindow")]
	private static extern nint o__dup102381(nint P_0, uint P_1);

	[DllImport("user32.dll", EntryPoint = "GetMonitorInfo")]
	private static extern bool o__dup102382(nint P_0, ref Q P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
	private static extern long v__dup102389(nint P_0, int P_1);

	[DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
	private static extern long o__dup102383(nint P_0, int P_1, long P_2);

	[DllImport("user32.dll", EntryPoint = "SetWindowPos")]
	private static extern bool o__dup102384(nint P_0, nint P_1, int P_2, int P_3, int P_4, int P_5, uint P_6);
}

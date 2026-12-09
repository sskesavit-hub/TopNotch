using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using N;
using NotchPixel.Core.Diagnostics;
using W;
using Z;

namespace k;

internal  struct kS(double P_0, double P_1) : IEquatable<kS>
{
	[CompilerGenerated]
	private  double vvc = P_0;

	[CompilerGenerated]
	private  double vvh = P_1;

	[SpecialName]
	[CompilerGenerated]
	public double o()
	{
		return vvc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(double P_0)
	{
		vvc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v()
	{
		return vvh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		vvh = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oa());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oe());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ot());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kS P_0, kS P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kS P_0, kS P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<double>.Default.GetHashCode(vvc) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vvh);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kS)
		{
			return Equals((kS)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kS P_0)
	{
		if (EqualityComparer<double>.Default.Equals(vvc, P_0.vvc))
		{
			return EqualityComparer<double>.Default.Equals(vvh, P_0.vvh);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out double P_0, out double P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}
internal sealed class ks : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  int[] RHC;

		[CompilerGenerated]
		private  IReadOnlyList<int> RHM;

		[CompilerGenerated]
		private Type QcB
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(int[] P_0, IReadOnlyList<int> P_1)
		{
			RHC = P_0;
			RHM = P_1;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public int[] v()
		{
			return RHC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101936(int[] P_0)
		{
			RHC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<int> R()
		{
			return RHM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101937(IReadOnlyList<int> P_0)
		{
			RHM = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhT());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup101938(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup101938(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhq());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhi());
			P_0.Append(R());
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
			return (EqualityComparer<Type>.Default.GetHashCode(QcB) * -1521134295 + EqualityComparer<int[]>.Default.GetHashCode(RHC)) * -1521134295 + EqualityComparer<IReadOnlyList<int>>.Default.GetHashCode(RHM);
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
				if ((object)P_0 != null && QcB == P_0.QcB && EqualityComparer<int[]>.Default.Equals(RHC, P_0.RHC))
				{
					return EqualityComparer<IReadOnlyList<int>>.Default.Equals(RHM, P_0.RHM);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o Q()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			RHC = P_0.RHC;
			RHM = P_0.RHM;
		}

		[CompilerGenerated]
		public void o__dup101939(out int[] P_0, out IReadOnlyList<int> P_1)
		{
			P_0 = v();
			P_1 = R();
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<bool> RHD;
	}

	[CompilerGenerated]
	private sealed class R
	{
		public int[] RHF;

		public ks RHx;

		internal void o()
		{
			try
			{
				List<int> list = new List<int>();
				int[] array = RHF;
				for (int i = 0; i < array.Length; i++)
				{
					foreach (int item in ZF.o__dup100281(array[i]))
					{
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				RHx.vRM = new o(RHF, list);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhb() + ex.Message);
			}
			finally
			{
				Volatile.Write(ref RHx.vRD, 0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public ulong RHp;

		internal void o()
		{
			ZR.o__dup100787(new ulong[1] { RHp }, 1u, 0, 0);
		}
	}

	private const string vvq = "NotchPixel.Fps";

	private readonly ZR.v vvi;

	private readonly Stopwatch vvb = Stopwatch.StartNew();

	private readonly El vvj = new El(Stopwatch.Frequency);

	private ulong vvn;

	private ulong vvJ = ulong.MaxValue;

	private nint vvm;

	private Thread? vvz;

	private int vvG;

	private int vvP;

	private int vRo;

	private double vRv;

	private (uint Dxgi, uint D3D9) vRR;

	private const double vRQ = 10.0;

	private static readonly object vRE = new object();

	private static Task<bool>? vRW;

	private static readonly SecurityIdentifier vRk = new SecurityIdentifier(WellKnownSidType.BuiltinPerformanceLoggingUsersSid, null);

	private const uint vRB = uint.MaxValue;

	private const double vRX = 3.0;

	private const double vRZ = 5.0;

	private double vRN = double.NegativeInfinity;

	private int[] vRl = Array.Empty<int>();

	private IReadOnlyList<int> vRC = Array.Empty<int>();

	private volatile o? vRM;

	private int vRD;

	private double vRF;

	private static readonly bool vRx = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HD()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private double vRp;

	[SpecialName]
	public FpsState o__dup101926()
	{
		return vvj.o();
	}

	[SpecialName]
	public float? v__dup101932()
	{
		double? num = vvj.v();
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			return (float)valueOrDefault;
		}
		return null;
	}

	public ks()
	{
		vvi = v__dup101933;
	}

	public static bool R__dup101934()
	{
		try
		{
			using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(ntIdentity);
			return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator) || windowsPrincipal.IsInRole(new SecurityIdentifier(WellKnownSidType.BuiltinPerformanceLoggingUsersSid, null));
		}
		catch
		{
			return false;
		}
	}

	private static string Q__dup101935()
	{
		try
		{
			string value = ((NTAccount)vRk.Translate(typeof(NTAccount))).Value;
			int num = value.LastIndexOf('\\');
			return (num >= 0) ? value.Substring(num + 1) : value;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ou() + ex.Message);
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OS();
		}
	}

	public static void E()
	{
		lock (vRE)
		{
			if (vRW == null)
			{
				vRW = Task.Run((Func<bool>)B);
			}
		}
	}

	public static bool W()
	{
		E();
		Task<bool> task;
		lock (vRE)
		{
			task = vRW;
		}
		if (task.IsCompletedSuccessfully)
		{
			return task.Result;
		}
		return false;
	}

	public static bool k()
	{
		bool result = B();
		lock (vRE)
		{
			vRW = Task.FromResult(result);
			return result;
		}
	}

	private static bool B()
	{
		nint num = 0;
		try
		{
			using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
			SecurityIdentifier user = windowsIdentity.User;
			if ((object)user == null)
			{
				return false;
			}
			uint num2 = o__dup101927(null, Q__dup101935(), 0u, out num, uint.MaxValue, out var num3, out var _, 0);
			if (num2 != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OK());
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				return false;
			}
			for (int i = 0; i < num3; i++)
			{
				nint num5 = Marshal.ReadIntPtr(num, i * IntPtr.Size);
				if (num5 != 0 && new SecurityIdentifier(num5) == user)
				{
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OV() + ex.Message);
			return false;
		}
		finally
		{
			if (num != 0)
			{
				o__dup101928(num);
			}
		}
	}

	[DllImport("netapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "NetLocalGroupGetMembers")]
	private static extern uint o__dup101927(string? server, string P_1, uint P_2, out nint P_3, uint P_4, out uint P_5, out uint P_6, nint P_7);

	[DllImport("netapi32.dll", EntryPoint = "NetApiBufferFree")]
	private static extern uint o__dup101928(nint P_0);

	public static bool X()
	{
		if (k())
		{
			return true;
		}
		try
		{
			string value;
			using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
			{
				value = windowsIdentity.Name.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			string text = Q__dup101935().Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Os() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m());
			string fileName = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OY();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OL());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oy());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Or());
			using Process process = Process.Start(new ProcessStartInfo(fileName, defaultInterpolatedStringHandler.ToStringAndClear())
			{
				UseShellExecute = true,
				Verb = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OT(),
				WindowStyle = ProcessWindowStyle.Hidden
			});
			process?.WaitForExit(30000);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oq() + ex.Message);
			return false;
		}
		return k();
	}

	public void o__dup101929(int P_0, int P_1, int P_2)
	{
		double totalSeconds = vvb.Elapsed.TotalSeconds;
		Span<int> span = stackalloc int[3];
		int length = 0;
		InlineArray3<int> buffer = default;
		NC.v__dup100016<InlineArray3<int>, int>(ref buffer, 0) = P_0;
		NC.v__dup100016<InlineArray3<int>, int>(ref buffer, 1) = P_1;
		NC.v__dup100016<InlineArray3<int>, int>(ref buffer, 2) = P_2;
		ReadOnlySpan<int> readOnlySpan = NC.o__dup100015<InlineArray3<int>, int>(in buffer, 3);
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			int num = readOnlySpan[i];
			if (num > 0 && num != Environment.ProcessId && !((ReadOnlySpan<int>)span.Slice(0, length)).Contains(num))
			{
				span[length++] = num;
			}
		}
		span = span.Slice(0, length);
		span.Sort();
		bool flag = !((ReadOnlySpan<int>)span).SequenceEqual((ReadOnlySpan<int>)vRl);
		int[] RHF = vRl;
		if (flag)
		{
			vRl = (RHF = span.ToArray());
			vRC = RHF;
			vvj.o(RHF);
		}
		o o2 = Interlocked.Exchange(ref vRM, null);
		if ((object)o2 != null && ((ReadOnlySpan<int>)o2.v().AsSpan()).SequenceEqual((ReadOnlySpan<int>)vRl))
		{
			vRC = o2.R();
			vvj.o(o2.R());
		}
		if (RHF.Length == 0 || (!flag && totalSeconds - vRN < 3.0) || Interlocked.CompareExchange(ref vRD, 1, 0) != 0)
		{
			return;
		}
		vRN = totalSeconds;
		Task.Run(() =>
		{
			try
			{
				List<int> list = new List<int>();
				int[] array = RHF;
				for (int j = 0; j < array.Length; j++)
				{
					foreach (int item in ZF.o__dup100281(array[j]))
					{
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
				}
				vRM = new o(RHF, list);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhb() + ex.Message);
			}
			finally
			{
				Volatile.Write(ref vRD, 0);
			}
		});
	}

	public void Z()
	{
		if (!vvj.E())
		{
			return;
		}
		double totalSeconds = vvb.Elapsed.TotalSeconds;
		if (totalSeconds < vRF)
		{
			return;
		}
		vRF = totalSeconds + 5.0;
		if (!R__dup101934())
		{
			vvj.W();
			return;
		}
		vvm = ZR.o__dup100781();
		ZR.o__dup100783(0uL, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oi(), vvm, 1u);
		Marshal.FreeHGlobal(vvm);
		vvm = ZR.o__dup100781();
		uint num = ZR.o__dup100782(out vvn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oi(), vvm);
		if (num == 87)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ob());
			Marshal.FreeHGlobal(vvm);
			vvm = ZR.o__dup100781(false);
			num = ZR.o__dup100782(out vvn, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oi(), vvm);
		}
		if (num != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oj());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			o__dup101931(true);
			vvj.o(num == 5);
			return;
		}
		vRR = (Dxgi: o__dup101930(EN.CG, 42), D3D9: o__dup101930(EN.CP, 1));
		(uint, uint) tuple = vRR;
		if (tuple.Item1 != 0 || tuple.Item2 != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(55, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.On());
			defaultInterpolatedStringHandler2.AppendFormatted(vRR.Dxgi);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OJ());
			defaultInterpolatedStringHandler2.AppendFormatted(vRR.D3D9);
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		if (vRR.Dxgi != 0 && vRR.D3D9 != 0)
		{
			o__dup101931(true);
			vvj.o(vRR.Dxgi == 5 || vRR.D3D9 == 5);
			return;
		}
		nint num2 = Marshal.StringToHGlobalUni(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oi());
		ZR.o o2 = new ZR.o
		{
			QoV = num2,
			Qos = 268439808u,
			QoY = Marshal.GetFunctionPointerForDelegate(vvi)
		};
		vvJ = ZR.o__dup100786(ref o2);
		Marshal.FreeHGlobal(num2);
		if (vvJ == ulong.MaxValue)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Om());
			defaultInterpolatedStringHandler3.AppendFormatted(Marshal.GetLastWin32Error());
			WA.o__dup100001(defaultInterpolatedStringHandler3.ToStringAndClear());
			o__dup101931(true);
			vvj.o(false);
			return;
		}
		vRv = vvb.Elapsed.TotalSeconds;
		vvj.v(Stopwatch.GetTimestamp());
		vRF = 0.0;
		vvG = 0;
		vvP = 0;
		vRo = 0;
		ulong RHp = vvJ;
		vvz = new Thread(() =>
		{
			ZR.o__dup100787(new ulong[1] { RHp }, 1u, 0, 0);
		})
		{
			IsBackground = true,
			Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oz()
		};
		vvz.Start();
	}

	private uint o__dup101930(Guid P_0, ushort P_1)
	{
		uint num = ZR.o__dup100785(vvn, P_0, 4, new ReadOnlySpan<ushort>((ushort)P_1));
		if (num == 0)
		{
			return num;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OG());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OP());
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ho());
		WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		return ZR.o__dup100784(vvn, ref P_0, 1u, 4, 0uL, 0uL, 0u, 0);
	}

	private unsafe void v__dup101933(nint P_0)
	{
		Interlocked.Increment(ref vvG);
		int num = Marshal.ReadInt32(P_0, 12);
		long num2 = Marshal.ReadInt64(P_0, 16);
		ushort num3 = (ushort)Marshal.ReadInt16(P_0, 40);
		Guid guid = *(Guid*)(P_0 + 24);
		ulong num4 = 0uL;
		bool flag = ((ushort)Marshal.ReadInt16(P_0, 4) & 0x20) != 0;
		int num5 = (flag ? 4 : 8);
		if ((ushort)Marshal.ReadInt16(P_0, 86) >= num5)
		{
			nint num6 = Marshal.ReadIntPtr(P_0, 96);
			if (num6 != 0)
			{
				num4 = (ulong)(flag ? ((uint)Marshal.ReadInt32(num6)) : Marshal.ReadInt64(num6));
			}
		}
		if (EN.o(guid, num3))
		{
			Interlocked.Increment(ref vvP);
		}
		vvj.o(num, guid, num3, num4, num2);
	}

	public void N()
	{
		double totalSeconds = vvb.Elapsed.TotalSeconds;
		vvj.o(Stopwatch.GetTimestamp());
		if (vvj.o() == FpsState.Running && totalSeconds - vRv >= 10.0 && Interlocked.Exchange(ref vRo, 1) == 0)
		{
			int num = Volatile.Read(in vvP);
			string text;
			if (num != 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(70, 4);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hv());
				defaultInterpolatedStringHandler.AppendFormatted(num);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HR());
				defaultInterpolatedStringHandler.AppendFormatted(10.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HQ());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HE());
				defaultInterpolatedStringHandler.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), vRC));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HW());
				double? num2 = vvj.v();
				string value;
				if (num2.HasValue)
				{
					double valueOrDefault = num2.GetValueOrDefault();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(10, 2);
					defaultInterpolatedStringHandler2.AppendFormatted(valueOrDefault, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HQ());
					defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hk());
					defaultInterpolatedStringHandler2.AppendFormatted(vvj.R());
					value = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				else
				{
					value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg();
				}
				defaultInterpolatedStringHandler.AppendFormatted(value);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(124, 5);
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HB());
				defaultInterpolatedStringHandler3.AppendFormatted(10.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HQ());
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HX());
				defaultInterpolatedStringHandler3.AppendFormatted(Volatile.Read(in vvG));
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HZ());
				defaultInterpolatedStringHandler3.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), vRC));
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HN());
				defaultInterpolatedStringHandler3.AppendFormatted(vRR.Dxgi);
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OJ());
				defaultInterpolatedStringHandler3.AppendFormatted(vRR.D3D9);
				defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				text = defaultInterpolatedStringHandler3.ToStringAndClear();
			}
			WA.o__dup100001(text);
		}
		if (vRx && totalSeconds - vRp >= 1.0)
		{
			vRp = totalSeconds;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(41, 3);
			defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hl());
			defaultInterpolatedStringHandler4.AppendFormatted(vvG);
			defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HC());
			defaultInterpolatedStringHandler4.AppendFormatted(string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), vRC));
			defaultInterpolatedStringHandler4.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HW());
			double? num2 = vvj.v();
			string value2;
			if (num2.HasValue)
			{
				double valueOrDefault2 = num2.GetValueOrDefault();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler5 = new DefaultInterpolatedStringHandler(10, 2);
				defaultInterpolatedStringHandler5.AppendFormatted(valueOrDefault2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HM());
				defaultInterpolatedStringHandler5.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hk());
				defaultInterpolatedStringHandler5.AppendFormatted(vvj.R());
				value2 = defaultInterpolatedStringHandler5.ToStringAndClear();
			}
			else
			{
				value2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg();
			}
			defaultInterpolatedStringHandler4.AppendFormatted(value2);
			WA.o__dup100001(defaultInterpolatedStringHandler4.ToStringAndClear());
		}
	}

	public void l()
	{
		if (vvj.o() == FpsState.Running)
		{
			o__dup101931(false);
		}
		vvj.k();
		vRF = 0.0;
	}

	private void o__dup101931(bool P_0 = true)
	{
		if (vvJ != ulong.MaxValue)
		{
			ZR.o__dup100788(vvJ);
			vvJ = ulong.MaxValue;
		}
		if (vvn != 0L)
		{
			ZR.o__dup100783(vvn, null, vvm, 1u);
			vvn = 0uL;
		}
		Thread thread = vvz;
		vvz = null;
		if ((thread != null) & P_0)
		{
			thread.Join(2000);
		}
		if (vvm != 0)
		{
			Marshal.FreeHGlobal(vvm);
		}
		vvm = 0;
	}

	public void Dispose()
	{
		o__dup101931(true);
		GC.KeepAlive(vvi);
	}
}

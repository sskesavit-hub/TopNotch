using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using E;
using NotchPixel.Core.Deck;
using NotchPixel.Services;
using W;
using Z;

namespace k;

internal sealed class kU : IDisposable
{
	private sealed record Stored(int Port = 0, IReadOnlyList<DeckDevice>? Devices = null)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhF());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhd());
			builder.Append(Port.ToString());
			builder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GU());
			builder.Append(Devices);
			return true;
		}
	}

	[CompilerGenerated]
	private static class v
	{
		public static Func<string, EH?> ROe;

		public static Action<string> ROt;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R ROw = new R();

		public static Func<DateTimeOffset> ROf;

		public static Func<DateTimeOffset> ROA;

		public static Func<TimeSpan, Action, IDisposable> ROd;

		public static Action<string, Exception> ROO;

		internal DateTimeOffset o()
		{
			return DateTimeOffset.UtcNow;
		}

		internal DateTimeOffset v()
		{
			return DateTimeOffset.UtcNow;
		}

		internal IDisposable o(TimeSpan P_0, Action P_1)
		{
			return new Timer(delegate
			{
				P_1();
			}, null, P_0, Timeout.InfiniteTimeSpan);
		}

		internal void o(string P_0, Exception P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhO() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf() + P_1.Message);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public kU ROH;

		public ES ROU;

		internal void o()
		{
			ROH.v__dup101855(ROU);
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Action ROc;

		internal void o(object? P_0)
		{
			ROc();
		}
	}

	private const int vou = 49152;

	private const int voS = 65000;

	private static readonly TimeSpan voK = TimeSpan.FromSeconds(5L);

	private const long voV = 5000L;

	private readonly object vos = new object();

	private EV? voY;

	private EY? voL;

	private X509Certificate2? voy;

	private ES? vor;

	private IPAddress? voT;

	private int voq;

	private volatile DeckState voi;

	private volatile bool[][] vob = Array.Empty<bool[]>();

	private long voj = -4611686018427387904L;

	private DateTimeOffset von;

	private int voJ;

	[CompilerGenerated]
	private Action? vom;

	public string? QHk
	{
		get
		{
			if (Q__dup101857().Length == 0)
			{
				return null;
			}
			return voY?.QdF;
		}
	}

	public DeckPendingPhone? QHB => voY?.Qdx;

	[SpecialName]
	private static string o()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dV());
	}

	[SpecialName]
	private static string v__dup101853()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ds());
	}

	[SpecialName]
	public DeckState R__dup101856()
	{
		return voi;
	}

	[SpecialName]
	public bool[][] Q__dup101857()
	{
		EV eV = voY;
		if (eV == null || !eV.v__dup620())
		{
			return Array.Empty<bool[]>();
		}
		return vob;
	}

	[SpecialName]
	public IReadOnlyList<DeckDevice> k()
	{
		return voY?.o__dup614() ?? Array.Empty<DeckDevice>();
	}

	[SpecialName]
	public bool B()
	{
		if (voi == DeckState.On)
		{
			return Environment.TickCount64 - Interlocked.Read(in voj) < 5000;
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vom;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vom, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101854(Action? P_0)
	{
		Action action = vom;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vom, value, action2);
		}
		while ((object)action != action2);
	}

	public void o(ES P_0)
	{
		lock (vos)
		{
			DeckState deckState = voi;
			if ((uint)(deckState - 1) <= 1u)
			{
				return;
			}
			voi = DeckState.Starting;
			vor = P_0;
		}
		vom?.Invoke();
		Task.Run(() =>
		{
			v__dup101855(P_0);
		});
	}

	private void v__dup101855(ES P_0)
	{
		try
		{
			IPAddress iPAddress = BN.Z();
			if (iPAddress == null)
			{
				o(DeckState.NoNetwork);
				return;
			}
			if (BN.Q__dup100703(iPAddress))
			{
				o(DeckState.PublicNetwork);
				return;
			}
			Stored stored = D();
			EV eV = voY;
			if (eV == null)
			{
				eV = new EV(() => DateTimeOffset.UtcNow, stored.Devices);
				eV.o__dup613(M);
				voY = eV;
			}
			X509Certificate2 x509Certificate = o(iPAddress);
			EO eO = new EO(P_0, eV, C, EU.o, () => DateTimeOffset.UtcNow, (TimeSpan dueTime, Action action) => new Timer(delegate
			{
				action();
			}, null, dueTime, Timeout.InfiniteTimeSpan));
			eO.QdM = (string text, Exception ex2) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhO() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf() + ex2.Message);
			};
			eO.o__dup490(() =>
			{
				Interlocked.Exchange(ref voj, Environment.TickCount64);
			});
			EY eY = new EY(eO, x509Certificate, WA.o__dup100001);
			int value = o(eY, iPAddress, stored.Port);
			lock (vos)
			{
				if (voi != DeckState.Starting)
				{
					eY.Dispose();
					x509Certificate.Dispose();
					return;
				}
				voL = eY;
				voy = x509Certificate;
				voT = iPAddress;
				voq = value;
				voi = DeckState.On;
			}
			F();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dY());
			defaultInterpolatedStringHandler.AppendFormatted(iPAddress);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			if (eV.o__dup614().Count == 0)
			{
				Z();
			}
			else
			{
				vom?.Invoke();
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is SocketException || ex is CryptographicException || ex is UnauthorizedAccessException || ex is InvalidOperationException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dL() + ex.Message);
			o(DeckState.Failed);
		}
	}

	private void o(DeckState P_0)
	{
		lock (vos)
		{
			if (voi != DeckState.Starting)
			{
				return;
			}
			voi = P_0;
		}
		vom?.Invoke();
	}

	private static int o(EY P_0, IPAddress P_1, int P_2)
	{
		if (P_2 >= 49152 && P_2 <= 65000)
		{
			try
			{
				P_0.o__dup693(P_1, P_2);
				return P_0.o__dup691();
			}
			catch (SocketException ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dy());
				defaultInterpolatedStringHandler.AppendFormatted(P_2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dr());
				defaultInterpolatedStringHandler.AppendFormatted(ex.SocketErrorCode);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dT());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		int num = 0;
		while (true)
		{
			try
			{
				P_0.o__dup693(P_1, RandomNumberGenerator.GetInt32(49152, 65000));
				return P_0.o__dup691();
			}
			catch (SocketException) when (num < 8)
			{
			}
			num++;
		}
	}

	public void X()
	{
		EY eY;
		X509Certificate2 x509Certificate;
		lock (vos)
		{
			if (voi == DeckState.Off)
			{
				return;
			}
			eY = voL;
			x509Certificate = voy;
			voL = null;
			voy = null;
			voT = null;
			vob = Array.Empty<bool[]>();
			voi = DeckState.Off;
		}
		eY?.Dispose();
		x509Certificate?.Dispose();
		voY?.W();
		F();
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dq());
		vom?.Invoke();
	}

	public void Z()
	{
		IPAddress iPAddress;
		int value;
		lock (vos)
		{
			iPAddress = voT;
			value = voq;
		}
		if (iPAddress != null)
		{
			EV eV = voY;
			if (eV != null)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu());
				defaultInterpolatedStringHandler.AppendFormatted(iPAddress);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.di());
				defaultInterpolatedStringHandler.AppendFormatted(eV.E());
				vob = BN.E__dup100705(defaultInterpolatedStringHandler.ToStringAndClear());
				vom?.Invoke();
			}
		}
	}

	public void N()
	{
		vob = Array.Empty<bool[]>();
		voY?.W();
		vom?.Invoke();
	}

	public void o(bool P_0)
	{
		voY?.o__dup616(P_0);
	}

	public void o(string P_0)
	{
		voY?.R__dup622(P_0);
	}

	public void l()
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		if (voi != DeckState.On || utcNow - von < voK)
		{
			return;
		}
		von = utcNow;
		if (Interlocked.Exchange(ref voJ, 1) != 0)
		{
			return;
		}
		Task.Run(() =>
		{
			try
			{
				IPAddress iPAddress = BN.Z();
				if (iPAddress != null && !iPAddress.Equals(voT))
				{
					ES eS = vor;
					if (eS != null)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dJ());
						X();
						o(eS);
					}
				}
			}
			finally
			{
				Volatile.Write(ref voJ, 0);
			}
		});
	}

	private IReadOnlySet<string> C()
	{
		IPAddress iPAddress = voT;
		if (iPAddress != null)
		{
			HashSet<string> hashSet = new HashSet<string>();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(iPAddress);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(voq);
			hashSet.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			return hashSet;
		}
		return new HashSet<string>();
	}

	private void M()
	{
		F();
		vom?.Invoke();
	}

	private static Stored D()
	{
		try
		{
			return File.Exists(o()) ? (JsonSerializer.Deserialize<Stored>(File.ReadAllText(o())) ?? new Stored()) : new Stored();
		}
		catch (Exception ex) when ((ex is IOException || ex is JsonException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.db() + ex.Message);
			return new Stored();
		}
	}

	private void F()
	{
		try
		{
			Directory.CreateDirectory(ZP.vJG);
			lock (vos)
			{
				int port = ((voq != 0) ? voq : D().Port);
				File.WriteAllText(o(), JsonSerializer.Serialize(new Stored(port, voY?.o__dup614())));
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dj() + ex.Message);
		}
	}

	private static X509Certificate2 o(IPAddress P_0)
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		try
		{
			if (File.Exists(v__dup101853()))
			{
				X509Certificate2 x509Certificate = Eh.o__dup313(ProtectedData.Unprotect(File.ReadAllBytes(v__dup101853()), null, DataProtectionScope.CurrentUser));
				if (Eh.o__dup314(x509Certificate, P_0, utcNow))
				{
					return x509Certificate;
				}
				x509Certificate.Dispose();
			}
		}
		catch (Exception ex) when ((ex is CryptographicException || ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dn() + ex.Message);
		}
		byte[] array = Eh.o__dup312(P_0, Environment.MachineName, utcNow);
		Directory.CreateDirectory(ZP.vJG);
		File.WriteAllBytes(v__dup101853(), ProtectedData.Protect(array, null, DataProtectionScope.CurrentUser));
		return Eh.o__dup313(array);
	}

	public void Dispose()
	{
		X();
	}

	[CompilerGenerated]
	private void x()
	{
		Interlocked.Exchange(ref voj, Environment.TickCount64);
	}

	[CompilerGenerated]
	private void p()
	{
		try
		{
			IPAddress iPAddress = BN.Z();
			if (iPAddress != null && !iPAddress.Equals(voT))
			{
				ES eS = vor;
				if (eS != null)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dJ());
					X();
					o(eS);
				}
			}
		}
		finally
		{
			Volatile.Write(ref voJ, 0);
		}
	}
}
internal static class ku
{
	[ComImport]
	[Guid("6bff4732-81ec-4ffb-ae67-b6c1bc29631f")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface o
	{
		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] out string P_0);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0);
	}

	public const string vvd = "Microsoft.QuietHoursProfile.Unrestricted";

	public const string vvO = "Microsoft.QuietHoursProfile.PriorityOnly";

	private static readonly Guid vvH = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Og());

	private const ulong vvU = 973628810547108981uL;

	[DllImport("ntdll.dll", EntryPoint = "NtQueryWnfStateData")]
	private static extern int o__dup101895(ref ulong P_0, nint P_1, nint P_2, out uint P_3, out int P_4, ref uint P_5);

	public static int? o__dup101896()
	{
		ulong num = 973628810547108981uL;
		uint num2 = 4u;
		if (o__dup101895(ref num, 0, 0, out var _, out var num4, ref num2) != 0 || num2 != 4 || num4 < 0 || num4 > 2)
		{
			return null;
		}
		return num4;
	}

	[SpecialName]
	public static bool v()
	{
		return o__dup101896().HasValue;
	}

	public static bool R()
	{
		int? num = o__dup101896();
		if (num.HasValue)
		{
			return num.GetValueOrDefault() > 0;
		}
		return false;
	}

	public static bool? Q()
	{
		bool flag = !R();
		try
		{
			Type typeFromCLSID = Type.GetTypeFromCLSID(vvH);
			if ((object)typeFromCLSID == null || !(Activator.CreateInstance(typeFromCLSID) is o o2))
			{
				return null;
			}
			int num = o2.o(flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OF() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OD());
			if (num < 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ox());
				defaultInterpolatedStringHandler.AppendFormatted(num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			return flag;
		}
		catch (Exception ex) when ((ex is COMException || ex is InvalidCastException || ex is MissingMethodException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Op() + ex.Message);
			return null;
		}
	}
}

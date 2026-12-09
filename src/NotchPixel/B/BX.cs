using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using NotchPixel.Core.Activities;
using Q;
using W;
using Z;

namespace B;

internal sealed class BX : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Ruy = new o();

		public static Action<Task> Rur;

		internal void o__dup101966(Task P_0)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuB() + P_0.Exception?.GetBaseException().Message);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public int RuT;

		public string Ruq;

		internal (int Port, string Password) o()
		{
			return (Port: RuT, Password: Ruq);
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public BX Rui;

		public Func<(int Port, string Password)> Rub;

		public int Ruj;

		public CancellationTokenSource Run;

		internal Task? o()
		{
			return Rui.o__dup101956(Rub, Ruj, Run.Token);
		}
	}

	private const int vkA = 15;

	private const int vkd = 60;

	private const int vkO = 1048576;

	private readonly object vkH = new object();

	private readonly Func<double> vkU;

	private CancellationTokenSource? vkc;

	private ClientWebSocket? vkh;

	private int vkI;

	private int vku;

	private Qj vkS = Qj.ln;

	[CompilerGenerated]
	private Action? vkK;

	[SpecialName]
	public Qj o__dup101952()
	{
		lock (vkH)
		{
			return vkS;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101953(Action? P_0)
	{
		Action action = vkK;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vkK, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101963(Action? P_0)
	{
		Action action = vkK;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vkK, value, action2);
		}
		while ((object)action != action2);
	}

	public BX(Func<double> P_0)
	{
		vkU = P_0;
	}

	public void o__dup101954(bool P_0, int P_1, string P_2)
	{
		o__dup101955(P_0, () => (Port: P_1, Password: P_2));
	}

	public void o__dup101955(bool P_0, Func<(int Port, string Password)> credentials)
	{
		v__dup101964();
		if (P_0)
		{
			CancellationTokenSource Run = new CancellationTokenSource();
			vkc = Run;
			int Ruj = Interlocked.Increment(ref vku);
			Task.Run(() => o__dup101956(credentials, Ruj, Run.Token), Run.Token);
		}
	}

	public void v__dup101964()
	{
		CancellationTokenSource cancellationTokenSource = Interlocked.Exchange(ref vkc, null);
		if (cancellationTokenSource != null)
		{
			Interlocked.Increment(ref vku);
			cancellationTokenSource.Cancel();
			cancellationTokenSource.Dispose();
			o__dup101962(Qj.ln, 0);
		}
	}

	public void R__dup101965()
	{
		o__dup101959(Qn.o__dup457(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uD(), E()));
	}

	public void Q()
	{
		o__dup101959(Qn.o__dup457(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uF(), E()));
	}

	private async Task o__dup101956(Func<(int Port, string Password)> credentials, int P_1, CancellationToken P_2)
	{
		int num = 0;
		while (!P_2.IsCancellationRequested)
		{
			try
			{
				(int, string) tuple = credentials();
				int item = tuple.Item1;
				string item2 = tuple.Item2;
				num = ((!(await o__dup101958(item, item2, P_1, P_2))) ? (num + 1) : 0);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex2)
			{
				if (o__dup101952().o())
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuZ() + ex2.Message);
					num = 0;
				}
				else
				{
					num++;
				}
			}
			o__dup101962(Qj.ln, P_1);
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(o__dup101957(num)), P_2);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private static int o__dup101957(int P_0)
	{
		if (P_0 >= 4)
		{
			if (P_0 >= 8)
			{
				return 60;
			}
			return 30;
		}
		return 15;
	}

	private async Task<bool> o__dup101958(int P_0, string P_1, int P_2, CancellationToken P_3)
	{
		using ClientWebSocket clientWebSocket = new ClientWebSocket();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuN());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew());
		await clientWebSocket.ConnectAsync(new Uri(defaultInterpolatedStringHandler.ToStringAndClear()), P_3);
		lock (vkH)
		{
			if (P_2 != vku)
			{
				return false;
			}
			vkh = clientWebSocket;
		}
		try
		{
			Qn.o? o2 = Qn.v((await o__dup101961(clientWebSocket, P_3)) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			if (!o2.HasValue)
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vul());
			}
			string authentication = null;
			string text = o2.Value.o__dup486();
			if (text != null)
			{
				string text2 = o2.Value.v();
				if (text2 != null)
				{
					if (P_1.Length == 0)
					{
						throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuC());
					}
					authentication = Qn.o__dup455(P_1, text2, text);
				}
			}
			await o__dup101960(clientWebSocket, Qn.o__dup456(authentication), P_3);
			if (!Qn.R((await o__dup101961(clientWebSocket, P_3)) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()))
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuM());
			}
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuD());
			BX bX = this;
			Qj ln = Qj.ln;
			ln.o(true);
			bX.o__dup101962(ln, P_2);
			await o__dup101960(clientWebSocket, Qn.o__dup457(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuF(), E()), P_3);
			await o__dup101960(clientWebSocket, Qn.o__dup457(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vux(), E()), P_3);
			await o__dup101960(clientWebSocket, Qn.o__dup457(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vup(), E()), P_3);
			while (!P_3.IsCancellationRequested)
			{
				string text3 = await o__dup101961(clientWebSocket, P_3);
				if (text3 == null)
				{
					break;
				}
				Qj qj = Qn.o__dup458(o__dup101952(), text3, vkU());
				if (qj != o__dup101952())
				{
					o__dup101962(qj, P_2);
				}
			}
			return true;
		}
		finally
		{
			lock (vkH)
			{
				if (vkh == clientWebSocket)
				{
					vkh = null;
				}
			}
		}
	}

	private void o__dup101959(string P_0)
	{
		ClientWebSocket clientWebSocket;
		lock (vkH)
		{
			clientWebSocket = vkh;
		}
		if (clientWebSocket != null && clientWebSocket.State == WebSocketState.Open)
		{
			o__dup101960(clientWebSocket, P_0, CancellationToken.None).ContinueWith((Task task) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuB() + task.Exception?.GetBaseException().Message);
			}, TaskContinuationOptions.OnlyOnFaulted);
		}
	}

	private static Task o__dup101960(ClientWebSocket P_0, string P_1, CancellationToken P_2)
	{
		return P_0.SendAsync(Encoding.UTF8.GetBytes(P_1), WebSocketMessageType.Text, endOfMessage: true, P_2);
	}

	private static async Task<string?> o__dup101961(ClientWebSocket P_0, CancellationToken P_1)
	{
		byte[] array = new byte[16384];
		using MemoryStream memoryStream = new MemoryStream();
		WebSocketReceiveResult webSocketReceiveResult;
		do
		{
			webSocketReceiveResult = await P_0.ReceiveAsync(array, P_1);
			if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
			{
				return null;
			}
			memoryStream.Write(array, 0, webSocketReceiveResult.Count);
			if (memoryStream.Length > 1048576)
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuX());
			}
		}
		while (!webSocketReceiveResult.EndOfMessage);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	private string E()
	{
		return Interlocked.Increment(ref vkI).ToString();
	}

	private void o__dup101962(Qj P_0, int P_1)
	{
		lock (vkH)
		{
			if ((P_1 != 0 && P_1 != vku) || vkS == P_0)
			{
				return;
			}
			vkS = P_0;
		}
		vkK?.Invoke();
	}

	public void Dispose()
	{
		v__dup101964();
	}
}
internal sealed class Bx : IDisposable
{
	private sealed class o
	{
		private readonly Dictionary<string, bool> RVE = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

		private HashSet<string>? RVW;

		private bool RVk;

		private const uint RVB = 4096u;

		private const int RVX = 127;

		public bool o__dup102041(string P_0)
		{
			if (RVE.TryGetValue(P_0, out var value))
			{
				return value;
			}
			bool flag = v(P_0);
			RVE[P_0] = flag;
			return flag;
		}

		private static bool v(string P_0)
		{
			string text = Wx.o__dup389(P_0);
			if (text == null)
			{
				return true;
			}
			Process[] processesByName = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(text));
			Process[] array = processesByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
			return processesByName.Length != 0;
		}

		public bool? R(string P_0)
		{
			if (RVW == null && !RVk)
			{
				o__dup102042();
			}
			if (!RVk)
			{
				return RVW.Contains(P_0);
			}
			return null;
		}

		private void o__dup102042()
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			Process[] processes = Process.GetProcesses();
			try
			{
				char[] array = new char[128];
				Process[] array2 = processes;
				foreach (Process process in array2)
				{
					nint num = o__dup102043(4096u, false, (uint)process.Id);
					if (num == 0)
					{
						continue;
					}
					try
					{
						uint num2 = (uint)array.Length;
						if (o__dup102045(num, ref num2, array) == 0 && num2 > 1)
						{
							hashSet.Add(new string(array, 0, (int)(num2 - 1)));
						}
					}
					finally
					{
						o__dup102044(num);
					}
				}
				RVW = hashSet;
			}
			catch (Exception ex) when ((ex is EntryPointNotFoundException || ex is DllNotFoundException) ? true : false)
			{
				RVk = true;
			}
			finally
			{
				Process[] array2 = processes;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Dispose();
				}
			}
		}

		[DllImport("kernel32.dll", EntryPoint = "OpenProcess", SetLastError = true)]
		private static extern nint o__dup102043(uint P_0, bool P_1, uint P_2);

		[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
		private static extern bool o__dup102044(nint P_0);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetPackageFamilyName")]
		private static extern int o__dup102045(nint P_0, ref uint P_1, char[] P_2);
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RVZ = new v();

		public static Func<(WD Use, long Start), (string Id, long Start)> RVN;

		public static Func<(WD Use, long Start), WD> RVl;

		public static Func<(WD Use, long Start), string> RVC;

		public static Func<string, WD> RVM;

		public static Func<string, WD> RVD;

		public static Func<(WD Use, long Start), WD> RVF;

		public static Func<WD, bool> RVx;

		public static Func<WD, bool> RVp;

		public static Func<WD, bool> RVg;

		internal (string Id, long Start) o((WD Use, long Start) s)
		{
			return (Id: s.Use.v(), Start: s.Start);
		}

		internal WD v__dup102065((WD Use, long Start) s)
		{
			return s.Use;
		}

		internal string R((WD Use, long Start) c)
		{
			return c.Use.v();
		}

		internal WD o(string P_0)
		{
			return new WD(Sensor.Screen, P_0);
		}

		internal WD v__dup102066(string P_0)
		{
			return new WD(Sensor.Microphone, P_0);
		}

		internal WD Q((WD Use, long Start) c)
		{
			return c.Use;
		}

		internal bool o(WD P_0)
		{
			return P_0.o() == Sensor.Microphone;
		}

		internal bool v__dup102067(WD P_0)
		{
			return P_0.o() == Sensor.Camera;
		}

		internal bool R(WD P_0)
		{
			return P_0.o() == Sensor.Screen;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public o RVa;

		public Bx RVe;

		internal IEnumerable<(WD Use, long Start)> o(string P_0)
		{
			return Bx.o__dup102026(P_0, Sensor.Screen, RVa);
		}

		internal bool v(string P_0)
		{
			return Bx.o__dup102031(P_0, RVa);
		}

		internal bool o((WD Use, long Start) s)
		{
			return RVe.vXt.o__dup237(s.Use.v(), s.Start);
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public WD[] RVt;

		internal bool o(string P_0)
		{
			return !RVt.Any((WD wD) => WF.v__dup154(wD.v()) == WF.v__dup154(P_0));
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public string RVw;

		internal bool o(WD P_0)
		{
			return WF.v__dup154(P_0.v()) == WF.v__dup154(RVw);
		}
	}

	private const string vXW = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\CapabilityAccessManager\\ConsentStore";

	private static readonly string[] vXk = new string[2]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SJ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sm()
	};

	private const int vXB = 5000;

	private static readonly Wx.v vXX = new Wx.v(Environment.ProcessPath ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), ZD.o());

	private readonly List<Zx> vXZ = new List<Zx>();

	private readonly Timer vXN;

	private bool vXl;

	private bool vXC;

	[CompilerGenerated]
	private WM vXM = WM.gK;

	[CompilerGenerated]
	private Action? vXD;

	private readonly object vXF = new object();

	private IReadOnlyList<string> vXx = Array.Empty<string>();

	private IReadOnlyCollection<string> vXp = Array.Empty<string>();

	private long vXg;

	[CompilerGenerated]
	private IReadOnlyList<WD> vXa = Array.Empty<WD>();

	[CompilerGenerated]
	private IReadOnlyList<WD> vXe = Array.Empty<WD>();

	private readonly Wo vXt = new Wo();

	private readonly WR vXw = new WR();

	private readonly Zk vXf = new Zk();

	[SpecialName]
	[CompilerGenerated]
	public WM o__dup102018()
	{
		return vXM;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102019(WM P_0)
	{
		vXM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup102020(Action? P_0)
	{
		Action action = vXD;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vXD, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup102034(Action? P_0)
	{
		Action action = vXD;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vXD, value, action2);
		}
		while ((object)action != action2);
	}

	public Bx()
	{
		vXN = new Timer(delegate
		{
			W();
		}, null, -1, -1);
	}

	public void v__dup102035()
	{
		o__dup102021(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ss());
		string[] array = vXk;
		foreach (string text in array)
		{
			o__dup102021(text);
		}
		W();
	}

	private void o__dup102021(string P_0)
	{
		Zx zx = new Zx(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SY() + P_0);
		if (!zx.o())
		{
			zx.Dispose();
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SL() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sy());
		}
		else
		{
			zx.o(W);
			vXZ.Add(zx);
		}
	}

	public void o__dup102022(bool P_0)
	{
		lock (vXF)
		{
			if (vXl == P_0)
			{
				return;
			}
			vXl = P_0;
		}
		E__dup102040();
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WD> R__dup102038()
	{
		return vXa;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102023(IReadOnlyList<WD> P_0)
	{
		vXa = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<WD> Q__dup102039()
	{
		return vXe;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup102036(IReadOnlyList<WD> P_0)
	{
		vXe = P_0;
	}

	public void o__dup102024(bool P_0, IReadOnlyList<string> P_1)
	{
		lock (vXF)
		{
			vXt.o__dup236(P_1, DateTime.UtcNow.ToFileTimeUtc());
			if (vXl == P_0 && vXx.SequenceEqual(P_1, StringComparer.OrdinalIgnoreCase))
			{
				return;
			}
			vXl = P_0;
			vXx = P_1;
		}
		E__dup102040();
	}

	public void o__dup102025(IReadOnlyCollection<string> P_0)
	{
		lock (vXF)
		{
			if (vXp.SequenceEqual(P_0, StringComparer.OrdinalIgnoreCase))
			{
				return;
			}
			vXp = P_0;
		}
		E__dup102040();
	}

	private void E__dup102040()
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			W();
		});
	}

	private void W()
	{
		long num;
		IReadOnlyCollection<string> readOnlyCollection;
		IReadOnlyList<string> readOnlyList2;
		bool flag2;
		lock (vXF)
		{
			if (vXC)
			{
				return;
			}
			num = ++vXg;
			bool flag = vXl;
			IReadOnlyList<string> readOnlyList = vXx;
			readOnlyCollection = vXp;
			readOnlyList2 = readOnlyList;
			flag2 = flag;
		}
		o RVa = new o();
		IReadOnlyList<(WD, long)> source = o__dup102026(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ss(), Sensor.Camera, RVa);
		(WD, long)[] source2 = vXk.SelectMany((string P_0) => o__dup102026(P_0, Sensor.Screen, RVa)).ToArray();
		bool flag3 = o__dup102031(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ss(), RVa);
		bool flag4 = vXk.Any((string P_0) => o__dup102031(P_0, RVa));
		IReadOnlyList<string> readOnlyList3 = WR.o__dup300(readOnlyList2);
		IReadOnlyList<WR.o> readOnlyList4 = o__dup102029(readOnlyList3);
		long num2 = DateTime.UtcNow.ToFileTimeUtc();
		lock (vXF)
		{
			if (vXC || num != vXg)
			{
				return;
			}
			vXt.o__dup238(source2.Select(((WD Use, long Start) s) => (Id: s.Use.v(), Start: s.Start)));
			WD[] RVt = source2.Where(((WD Use, long Start) s) => vXt.o__dup237(s.Use.v(), s.Start)).Select(((WD Use, long Start) s) => s.Use).ToArray();
			WD[] array = (from P_0 in vXw.o__dup301(readOnlyList4, source.Select(((WD Use, long Start) c) => c.Use.v()).ToArray(), num2)
				where !RVt.Any((WD wD) => WF.v__dup154(wD.v()) == WF.v__dup154(P_0))
				select new WD(Sensor.Screen, P_0)).ToArray();
			List<WD> list = new List<WD>();
			list.AddRange(readOnlyList2.Select((string P_0) => new WD(Sensor.Microphone, P_0)));
			list.AddRange(source.Select(((WD Use, long Start) c) => c.Use));
			list.AddRange(RVt);
			list.AddRange(array);
			IReadOnlyList<WD> readOnlyList5 = new _003C_003Ez__ReadOnlyList<WD>(list);
			IReadOnlyList<WD> readOnlyList6 = WF.o__dup148(readOnlyList5, readOnlyCollection);
			WM wM = new WM(flag2 && (readOnlyList2.Count == 0 || readOnlyList6.Any((WD P_0) => P_0.o() == Sensor.Microphone)), flag3 && readOnlyList6.Any((WD P_0) => P_0.o() == Sensor.Camera), (flag4 || array.Length != 0) && readOnlyList6.Any((WD P_0) => P_0.o() == Sensor.Screen));
			vXN.Change(((flag3 | flag4) || readOnlyList3.Count > 0) ? 5000 : (-1), -1);
			bool flag5 = readOnlyList5.SequenceEqual(R__dup102038()) && readOnlyList6.SequenceEqual(Q__dup102039());
			if ((wM == o__dup102018()) & flag5)
			{
				return;
			}
			o__dup102023(readOnlyList5);
			v__dup102036(readOnlyList6);
			o__dup102019(wM);
		}
		vXD?.Invoke();
	}

	private static IReadOnlyList<(WD Use, long Start)> o__dup102026(string P_0, Sensor P_1, o P_2)
	{
		List<(WD, long)> list = new List<(WD, long)>();
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SY() + P_0);
			if (registryKey == null)
			{
				return list;
			}
			string[] subKeyNames = registryKey.GetSubKeyNames();
			foreach (string text in subKeyNames)
			{
				using RegistryKey registryKey2 = registryKey.OpenSubKey(text);
				if (registryKey2 == null)
				{
					continue;
				}
				if (o__dup102027(registryKey2, text, false, P_2))
				{
					list.Add((new WD(P_1, text), o__dup102028(registryKey2)));
				}
				string[] subKeyNames2 = registryKey2.GetSubKeyNames();
				foreach (string text2 in subKeyNames2)
				{
					using RegistryKey registryKey3 = registryKey2.OpenSubKey(text2);
					if (registryKey3 != null && o__dup102027(registryKey3, text2, true, P_2))
					{
						list.Add((new WD(P_1, WF.o__dup146(text2)), o__dup102028(registryKey3)));
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sr() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
		}
		return list;
	}

	private static bool o__dup102027(RegistryKey P_0, string P_1, bool P_2, o P_3)
	{
		return Wx.o__dup391(new Wx.o(P_1, P_2, P_0.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ST()) as long?, P_0.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sq()) as long?), vXX, P_3.o__dup102041, P_3.R);
	}

	private static long o__dup102028(RegistryKey P_0)
	{
		return (P_0.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ST()) as long?).GetValueOrDefault();
	}

	private IReadOnlyList<WR.o> o__dup102029(IReadOnlyList<string> P_0)
	{
		if (P_0.Count == 0)
		{
			return Array.Empty<WR.o>();
		}
		List<WR.o> list = new List<WR.o>();
		foreach (string item in P_0)
		{
			try
			{
				Process[] processesByName = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(item));
				foreach (Process process in processesByName)
				{
					using (process)
					{
						list.Add(new WR.o(item, process.Id, vXf.o__dup100457(process.Id)));
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Si() + WF.v__dup154(item) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			}
		}
		return list;
	}

	public static IReadOnlyList<string> k()
	{
		List<string> list = new List<string>();
		DateTimeOffset now = DateTimeOffset.Now;
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sb();
		string text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ss();
		string[] array = vXk;
		int num = 0;
		string[] array2 = new string[2 + array.Length];
		array2[num] = text;
		num++;
		array2[num] = text2;
		num++;
		ReadOnlySpan<string> readOnlySpan = new ReadOnlySpan<string>(array);
		readOnlySpan.CopyTo(new Span<string>(array2).Slice(num, readOnlySpan.Length));
		num += readOnlySpan.Length;
		string[] array3 = array2;
		foreach (string text3 in array3)
		{
			try
			{
				using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SY() + text3);
				if (registryKey == null)
				{
					continue;
				}
				array2 = registryKey.GetSubKeyNames();
				foreach (string text4 in array2)
				{
					using RegistryKey registryKey2 = registryKey.OpenSubKey(text4);
					if (registryKey2 == null)
					{
						continue;
					}
					if (o__dup102030(registryKey2, now))
					{
						list.Add(text4);
					}
					array = registryKey2.GetSubKeyNames();
					foreach (string text5 in array)
					{
						using RegistryKey registryKey3 = registryKey2.OpenSubKey(text5);
						if (registryKey3 != null && o__dup102030(registryKey3, now))
						{
							list.Add(WF.o__dup146(text5));
						}
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sj() + text3 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			}
		}
		return WF.o__dup152(list);
	}

	private static bool o__dup102030(RegistryKey P_0, DateTimeOffset P_1)
	{
		if (P_0.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ST()) != null && P_0.GetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sq()) is long num)
		{
			return WF.o__dup153(num, P_1);
		}
		return false;
	}

	private static bool o__dup102031(string P_0, o P_1)
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SY() + P_0);
			return registryKey != null && o__dup102032(registryKey, false, P_1);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sn() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cf() + ex.Message);
			return false;
		}
	}

	private static bool o__dup102032(RegistryKey P_0, bool P_1, o P_2)
	{
		string[] subKeyNames = P_0.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			using RegistryKey registryKey = P_0.OpenSubKey(text);
			if (registryKey != null)
			{
				if (o__dup102027(registryKey, text, P_1, P_2))
				{
					return true;
				}
				if (!P_1 && o__dup102032(registryKey, true, P_2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Dispose()
	{
		lock (vXF)
		{
			vXC = true;
		}
		vXN.Dispose();
		foreach (Zx item in vXZ)
		{
			item.Dispose();
		}
		vXZ.Clear();
	}

	[CompilerGenerated]
	private void o__dup102033(object? P_0)
	{
		W();
	}

	[CompilerGenerated]
	private void v__dup102037(object? P_0)
	{
		W();
	}
}

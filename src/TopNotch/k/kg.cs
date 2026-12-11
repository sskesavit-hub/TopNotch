using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Integrations;
using NotchPixel.Services;
using Q;
using W;
using Z;

namespace k;

internal sealed class kg : IDisposable
{
	private sealed class o(ChatPlatform P_0)
	{
		public string RwH = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

		public CancellationTokenSource? RwU;

		public int Rwc;

		public kp Rwh = kp.v(P_0);
	}

	private  struct v(int P_0, CancellationToken P_1) : IEquatable<v>
	{
		[CompilerGenerated]
		private  int RwI = P_0;

		[CompilerGenerated]
		private  CancellationToken Rwu = P_1;

		[SpecialName]
		[CompilerGenerated]
		public int o()
		{
			return RwI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(int P_0)
		{
			RwI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public CancellationToken v__dup100868()
		{
			return Rwu;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(CancellationToken P_0)
		{
			Rwu = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcn());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcJ());
			P_0.Append(o().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcm());
			P_0.Append(v__dup100868().ToString());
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
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(RwI) * -1521134295 + EqualityComparer<CancellationToken>.Default.GetHashCode(Rwu);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is v)
			{
				return Equals((v)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(v P_0)
		{
			if (EqualityComparer<int>.Default.Equals(RwI, P_0.RwI))
			{
				return EqualityComparer<CancellationToken>.Default.Equals(Rwu, P_0.Rwu);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out int P_0, out CancellationToken P_1)
		{
			P_0 = o();
			P_1 = v__dup100868();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R RwS = new R();

		public static Func<string, string> RwK;

		public static Func<string, string> RwV;

		public static Func<kp, kp> Rws;

		public static Func<kp, kp> RwY;

		public static Func<kp, kp> RwL;

		public static Func<QC, bool> Rwy;

		public static Func<kp, kp> Rwr;

		public static Func<kp, kp> RwT;

		public static Func<kp, kp> Rwq;

		public static Func<kp, kp> Rwi;

		internal string o(string P_0)
		{
			return QF.o(P_0) ?? P_0;
		}

		internal string v(string P_0)
		{
			return P_0;
		}

		internal kp o(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.Failed);
			result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcz()));
			return result;
		}

		internal kp v(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.Failed);
			result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcG()));
			return result;
		}

		internal kp R__dup100869(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.Live);
			result.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return result;
		}

		internal bool o(QC P_0)
		{
			return P_0.v() == ChatPlatform.Twitch;
		}

		internal kp Q(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.Failed);
			result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcP()));
			return result;
		}

		internal kp E(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.NotLive);
			result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vho()));
			return result;
		}

		internal kp W(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.Live);
			result.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return result;
		}

		internal kp k(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.NotLive);
			result.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public string Rwb;

		public kg Rwj;

		internal Task o(v P_0)
		{
			return Rwj.o__dup100850(Rwb, P_0.o(), P_0.v__dup100868());
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public Qp Rwn;

		public kg RwJ;

		internal Task o(v P_0)
		{
			return RwJ.o__dup100853(Rwn, P_0.o(), P_0.v__dup100868());
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public o Rwm;

		public Func<v, Task> Rwz;

		public v RwG;

		internal bool o(QC P_0)
		{
			return P_0.v() == Rwm.Rwh.o();
		}

		internal Task? o()
		{
			return kg.o__dup100846(Rwz, RwG);
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public QD RwP;

		internal bool o(QC P_0)
		{
			if (P_0.v() == ChatPlatform.Twitch)
			{
				return P_0.R() == RwP.R();
			}
			return false;
		}

		internal bool v(QC P_0)
		{
			if (P_0.v() == ChatPlatform.Twitch)
			{
				return P_0.X() == RwP.R();
			}
			return false;
		}

		internal kp o(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.Failed);
			result.v(RwP.R());
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public string Rfo;

		internal kp o(kp P_0)
		{
			kp result = P_0;
			result.o(ChatStatus.NotLive);
			result.v(Rfo);
			return result;
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public HashSet<string> Rfv;

		internal bool o(QC P_0)
		{
			if (P_0.v() == ChatPlatform.YouTube)
			{
				return Rfv.Contains(P_0.R());
			}
			return false;
		}
	}

	private const int Gb = 200;

	private const int Gj = 60;

	private const int Gn = 15;

	private const int GJ = 180;

	private const int Gm = 16384;

	private const int Gz = 512;

	private const long GG = 4194304L;

	private const int GP = 120;

	private const int Po = 262144;

	private const int Pv = 12;

	private const int PR = 1000;

	private const int PQ = 5000;

	private readonly object PE = new object();

	private readonly HttpClient PW;

	private readonly o Pk = new o(ChatPlatform.Twitch);

	private readonly o PB = new o(ChatPlatform.YouTube);

	private QM PX = QM.ZY;

	private bool PZ;

	[CompilerGenerated]
	private Action? PN;

	[CompilerGenerated]
	private Action<QC>? Pl;

	[SpecialName]
	public QM o__dup100841()
	{
		lock (PE)
		{
			return PX;
		}
	}

	[SpecialName]
	public kp v__dup100861()
	{
		lock (PE)
		{
			return Pk.Rwh;
		}
	}

	[SpecialName]
	public kp R__dup100866()
	{
		lock (PE)
		{
			return PB.Rwh;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100842(Action? P_0)
	{
		Action action = PN;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref PN, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100862(Action? P_0)
	{
		Action action = PN;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref PN, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100843(Action<QC>? value)
	{
		Action<QC> action = Pl;
		Action<QC> action2;
		do
		{
			action2 = action;
			Action<QC> value2 = (Action<QC>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref Pl, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100863(Action<QC>? value)
	{
		Action<QC> action = Pl;
		Action<QC> action2;
		do
		{
			action2 = action;
			Action<QC> value2 = (Action<QC>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref Pl, value2, action2);
		}
		while ((object)action != action2);
	}

	public kg()
	{
		HttpClientHandler handler = new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All,
			UseCookies = false
		};
		PW = new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(20L)
		};
		PW.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fg());
		PW.DefaultRequestHeaders.AcceptLanguage.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fa());
		PW.DefaultRequestHeaders.Add(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fe(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ft());
	}

	public void o__dup100844(string P_0, string P_1)
	{
		if (o__dup100845(Pk, P_0.Trim(), (string text) =>
		{
			string Rwb = QF.o(text);
			return (Rwb == null) ? null : ((Func<v, Task>)((v v2) => o__dup100850(Rwb, v2.o(), v2.v__dup100868())));
		}, (string text) => QF.o(text) ?? text) | o__dup100845(PB, P_1.Trim(), (string text) =>
		{
			Qp? qp = Qe.v(text);
			if (!qp.HasValue)
			{
				return (Func<v, Task>?)null;
			}
			Qp Rwn = qp.GetValueOrDefault();
			return (v v2) => o__dup100853(Rwn, v2.o(), v2.v__dup100868());
		}, (string result) => result))
		{
			Q__dup100867();
		}
	}

	private bool o__dup100845(o P_0, string P_1, Func<string, Func<v, Task>?> loopFor, Func<string, string> P_3)
	{
		CancellationTokenSource rwU;
		Func<v, Task> Rwz;
		v RwG;
		lock (PE)
		{
			if (PZ || P_1 == P_0.RwH)
			{
				return false;
			}
			P_0.RwH = P_1;
			rwU = P_0.RwU;
			P_0.RwU = null;
			int num = ++P_0.Rwc;
			PX = PX.o__dup326((QC qC) => qC.v() == P_0.Rwh.o());
			Rwz = ((P_1.Length == 0) ? null : loopFor(P_1));
			ref kp rwh = ref P_0.Rwh;
			kp kp2;
			if (P_1.Length != 0)
			{
				kp2 = ((Rwz == null) ? new kp(P_0.Rwh.o(), P_1, ChatStatus.Invalid, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : new kp(P_0.Rwh.o(), P_3(P_1), ChatStatus.Connecting, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			}
			else
			{
				kp2 = kp.v(P_0.Rwh.o());
			}
			rwh = kp2;
			if (Rwz != null)
			{
				P_0.RwU = new CancellationTokenSource();
				RwG = new v(num, P_0.RwU.Token);
			}
			else
			{
				RwG = default;
			}
		}
		rwU?.Cancel();
		rwU?.Dispose();
		if (Rwz != null)
		{
			Task.Run(() => o__dup100846(Rwz, RwG));
		}
		return true;
	}

	private static async Task o__dup100846(Func<v, Task> P_0, v P_1)
	{
		try
		{
			await P_0(P_1);
		}
		catch (OperationCanceledException) when (P_1.v__dup100868().IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhv() + ex2.Message);
		}
	}

	public void o__dup100847(IEnumerable<QC> P_0)
	{
		lock (PE)
		{
			foreach (QC item in P_0)
			{
				PX = PX.o__dup325(item, 200);
			}
			Pk.Rwh = new kp(ChatPlatform.Twitch, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fw(), ChatStatus.Live, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			PB.Rwh = new kp(ChatPlatform.YouTube, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ff(), ChatStatus.Live, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		Q__dup100867();
	}

	public void o__dup100848(QC P_0)
	{
		lock (PE)
		{
			PX = PX.o__dup325(P_0, 200);
		}
		Q__dup100867();
		try
		{
			Pl?.Invoke(P_0);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fA() + ex.Message);
		}
	}

	private static int o__dup100849(int P_0)
	{
		return Math.Min(120, 2 << Math.Min(P_0, 6));
	}

	private async Task o__dup100850(string P_0, int P_1, CancellationToken P_2)
	{
		int num = 0;
		while (!P_2.IsCancellationRequested)
		{
			try
			{
				num = ((!(await v__dup100864(P_0, P_1, P_2))) ? (num + 1) : 0);
			}
			catch (OperationCanceledException) when (P_2.IsCancellationRequested)
			{
				break;
			}
			catch (Exception ex2)
			{
				if (num++ == 0)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhE() + ex2.Message);
				}
				o__dup100858(Pk, P_1, (kp kp2) =>
				{
					kp result = kp2;
					result.o(ChatStatus.Failed);
					result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcz()));
					return result;
				});
			}
			try
			{
				await Task.Delay(TimeSpan.FromSeconds((num == 0) ? 2 : o__dup100849(num)), P_2);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private async Task<bool> v__dup100864(string P_0, int P_1, CancellationToken P_2)
	{
		using ClientWebSocket clientWebSocket = new ClientWebSocket();
		clientWebSocket.Options.KeepAliveInterval = TimeSpan.FromSeconds(30L);
		await clientWebSocket.ConnectAsync(new Uri(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhW()), P_2);
		foreach (string item in QF.o(P_0, Random.Shared.Next(10000, 99999)))
		{
			await o__dup100851(clientWebSocket, item, P_2);
		}
		bool flag = false;
		byte[] array = new byte[16384];
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_2);
		cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(12L));
		while (!P_2.IsCancellationRequested)
		{
			string text;
			try
			{
				text = await o__dup100852(clientWebSocket, array, flag ? P_2 : cancellationTokenSource.Token);
			}
			catch (OperationCanceledException) when (!P_2.IsCancellationRequested)
			{
				o__dup100858(Pk, P_1, (kp kp2) =>
				{
					kp result = kp2;
					result.o(ChatStatus.Failed);
					result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcG()));
					return result;
				});
				return false;
			}
			if (text == null)
			{
				return flag;
			}
			string[] array2 = text.Split(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fd(), StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array2)
			{
				QD RwP = QF.o(text2, DateTimeOffset.Now);
				switch (RwP.o())
				{
				case TwitchLineKind.Ping:
					await o__dup100851(clientWebSocket, QF.v(text2), P_2);
					break;
				case TwitchLineKind.Joined:
					if (!flag)
					{
						flag = true;
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhk() + P_0);
						o__dup100858(Pk, P_1, (kp kp2) =>
						{
							kp result = kp2;
							result.o(ChatStatus.Live);
							result.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
							return result;
						});
					}
					break;
				case TwitchLineKind.Message:
				{
					QC qC = RwP.QAn;
					if ((object)qC != null)
					{
						o__dup100856(Pk, P_1, qC, true);
					}
					break;
				}
				case TwitchLineKind.Delete:
					o__dup100857(Pk, P_1, (QC qC2) => qC2.v() == ChatPlatform.Twitch && qC2.R() == RwP.R());
					break;
				case TwitchLineKind.ClearUser:
					o__dup100857(Pk, P_1, (QC qC2) => qC2.v() == ChatPlatform.Twitch && qC2.X() == RwP.R());
					break;
				case TwitchLineKind.ClearAll:
					o__dup100857(Pk, P_1, (QC qC2) => qC2.v() == ChatPlatform.Twitch);
					break;
				case TwitchLineKind.Notice:
					if (!flag)
					{
						o__dup100858(Pk, P_1, (kp kp2) =>
						{
							kp result = kp2;
							result.o(ChatStatus.Failed);
							result.v(RwP.R());
							return result;
						});
					}
					break;
				case TwitchLineKind.Reconnect:
					return flag;
				}
			}
		}
		return flag;
	}

	private static Task o__dup100851(ClientWebSocket P_0, string P_1, CancellationToken P_2)
	{
		return P_0.SendAsync(Encoding.UTF8.GetBytes(P_1 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fd()), WebSocketMessageType.Text, endOfMessage: true, P_2);
	}

	private static async Task<string?> o__dup100852(ClientWebSocket P_0, byte[] P_1, CancellationToken P_2)
	{
		using MemoryStream memoryStream = new MemoryStream();
		WebSocketReceiveResult webSocketReceiveResult;
		do
		{
			webSocketReceiveResult = await P_0.ReceiveAsync(P_1, P_2);
			if (webSocketReceiveResult.MessageType == WebSocketMessageType.Close)
			{
				return null;
			}
			memoryStream.Write(P_1, 0, webSocketReceiveResult.Count);
			if (memoryStream.Length > 262144)
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhQ());
			}
		}
		while (!webSocketReceiveResult.EndOfMessage);
		return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}

	private async Task o__dup100853(Qp P_0, int P_1, CancellationToken P_2)
	{
		int num = 0;
		int num2 = 0;
		while (!P_2.IsCancellationRequested)
		{
			int num3;
			try
			{
				bool flag = num2 >= 15;
				bool flag2 = await o__dup100854(P_0, P_1, flag ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhB()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), P_2);
				num = 0;
				num2 = ((!flag2) ? (num2 + 1) : 0);
				num3 = ((num2 > 15) ? 180 : 60);
			}
			catch (OperationCanceledException) when (P_2.IsCancellationRequested)
			{
				break;
			}
			catch (Exception ex2)
			{
				if (num++ == 0)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhX() + ex2.Message);
				}
				o__dup100858(PB, P_1, (kp kp2) =>
				{
					kp result = kp2;
					result.o(ChatStatus.Failed);
					result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcP()));
					return result;
				});
				num3 = Math.Max(10, o__dup100849(num));
			}
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(num3), P_2);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private async Task<bool> o__dup100854(Qp P_0, int P_1, string P_2, CancellationToken P_3)
	{
		string text = P_0.o();
		if (text == null)
		{
			string text2 = P_0.v();
			string text3 = ((text2 == null) ? null : (await o__dup100855(text2, P_3)));
			text = text3;
			if (text == null)
			{
				o__dup100858(PB, P_1, (kp kp2) =>
				{
					kp result = kp2;
					result.o(ChatStatus.NotLive);
					result.v(P_2);
					return result;
				});
				return false;
			}
		}
		Qg qg = Qe.o(await PW.GetStringAsync(Qe.o(text), P_3), DateTimeOffset.Now);
		if ((object)qg == null)
		{
			o__dup100858(PB, P_1, (kp kp2) =>
			{
				kp result = kp2;
				result.o(ChatStatus.NotLive);
				result.v(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vho()));
				return result;
			});
			return false;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhZ() + text);
		o__dup100858(PB, P_1, (kp kp2) =>
		{
			kp result = kp2;
			result.o(ChatStatus.Live);
			result.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			return result;
		});
		foreach (QC item in qg.E())
		{
			o__dup100856(PB, P_1, item, false);
		}
		string text4 = qg.v();
		string requestUri = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhN() + ((qg.Q().Length > 0) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhl() + Uri.EscapeDataString(qg.Q())) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		while (!P_3.IsCancellationRequested)
		{
			using StringContent content = new StringContent(Qe.o(qg.R(), text4), Encoding.UTF8, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhC());
			using HttpResponseMessage httpResponseMessage = await PW.PostAsync(requestUri, content, P_3);
			httpResponseMessage.EnsureSuccessStatusCode();
			Qa qa = Qe.v(await httpResponseMessage.Content.ReadAsStringAsync(P_3), DateTimeOffset.Now);
			foreach (QC item2 in qa.v())
			{
				o__dup100856(PB, P_1, item2, true);
			}
			if (qa.E().Count > 0)
			{
				HashSet<string> Rfv = qa.E().ToHashSet();
				o__dup100857(PB, P_1, (QC qC) => qC.v() == ChatPlatform.YouTube && Rfv.Contains(qC.R()));
			}
			if (qa.QAz == null)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhM());
				o__dup100858(PB, P_1, (kp kp2) =>
				{
					kp result = kp2;
					result.o(ChatStatus.NotLive);
					result.v(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
					return result;
				});
				return true;
			}
			text4 = qa.QAz;
			await Task.Delay(Math.Clamp(qa.Q(), 1000, 5000), P_3);
		}
		return true;
	}

	private async Task<string?> o__dup100855(string P_0, CancellationToken P_1)
	{
		using HttpResponseMessage httpResponseMessage = await PW.GetAsync(P_0, HttpCompletionOption.ResponseHeadersRead, P_1);
		httpResponseMessage.EnsureSuccessStatusCode();
		string result;
		await using (Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(P_1))
		{
			using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
			char[] array = new char[16384];
			StringBuilder stringBuilder = new StringBuilder();
			long num = 0L;
			while (true)
			{
				if (num < 4194304)
				{
					int num2 = await streamReader.ReadAsync(array.AsMemory(), P_1);
					if (num2 != 0)
					{
						num += num2;
						if (stringBuilder.Length > 512)
						{
							stringBuilder.Remove(0, stringBuilder.Length - 512);
						}
						stringBuilder.Append(array, 0, num2);
						string text = stringBuilder.ToString();
						string text2 = Qe.R(text);
						if (text2 != null)
						{
							result = text2;
							break;
						}
						if (text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhR(), StringComparison.OrdinalIgnoreCase))
						{
							result = null;
							break;
						}
						continue;
					}
				}
				result = null;
				break;
			}
		}
		return result;
	}

	private void o__dup100856(o P_0, int P_1, QC P_2, bool P_3)
	{
		lock (PE)
		{
			if (P_1 != P_0.Rwc)
			{
				return;
			}
			QM qM = PX.o__dup325(P_2, 200);
			if ((object)qM == PX)
			{
				return;
			}
			PX = qM;
		}
		Q__dup100867();
		if (!P_3)
		{
			return;
		}
		try
		{
			Pl?.Invoke(P_2);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fA() + ex.Message);
		}
	}

	private void o__dup100857(o P_0, int P_1, Func<QC, bool> P_2)
	{
		lock (PE)
		{
			if (P_1 != P_0.Rwc)
			{
				return;
			}
			QM qM = PX.o__dup326(P_2);
			if ((object)qM == PX)
			{
				return;
			}
			PX = qM;
		}
		Q__dup100867();
	}

	private void o__dup100858(o P_0, int P_1, Func<kp, kp> P_2)
	{
		lock (PE)
		{
			if (P_1 != P_0.Rwc)
			{
				return;
			}
			kp kp2 = P_2(P_0.Rwh);
			if (kp2 == P_0.Rwh)
			{
				return;
			}
			P_0.Rwh = kp2;
		}
		Q__dup100867();
	}

	private void Q__dup100867()
	{
		try
		{
			PN?.Invoke();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fO() + ex.Message);
		}
	}

	public static string o__dup100859(kp P_0)
	{
		string text = ((P_0.o() == ChatPlatform.Twitch) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.P() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.G());
		return P_0.R() switch
		{
			ChatStatus.Invalid => (P_0.o() == ChatPlatform.Twitch) ? Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fU(), P_0.v()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fH(), P_0.v()), 
			ChatStatus.Connecting => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fc(), text), 
			ChatStatus.Live => Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fh(), text), 
			ChatStatus.NotLive => (P_0.Q().Length > 0) ? (text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + P_0.Q()) : Zm.o__dup100567(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fI(), text), 
			ChatStatus.Failed => text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + P_0.Q(), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), 
		};
	}

	public void Dispose()
	{
		CancellationTokenSource[] array;
		lock (PE)
		{
			PZ = true;
			array = new CancellationTokenSource[2] { Pk.RwU, PB.RwU };
			Pk.RwU = (PB.RwU = null);
			Pk.Rwc++;
			PB.Rwc++;
		}
		CancellationTokenSource[] array2 = array;
		foreach (CancellationTokenSource obj in array2)
		{
			obj?.Cancel();
			obj?.Dispose();
		}
		PW.Dispose();
	}

	[CompilerGenerated]
	private Func<v, Task>? o__dup100860(string P_0)
	{
		string Rwb = QF.o(P_0);
		if (Rwb == null)
		{
			return null;
		}
		return (v v2) => o__dup100850(Rwb, v2.o(), v2.v__dup100868());
	}

	[CompilerGenerated]
	private Func<v, Task>? v__dup100865(string P_0)
	{
		Qp? qp = Qe.v(P_0);
		if (qp.HasValue)
		{
			Qp Rwn = qp.GetValueOrDefault();
			return (v v2) => o__dup100853(Rwn, v2.o(), v2.v__dup100868());
		}
		return null;
	}
}
public  struct kG(NetworkKind P_0, int P_1) : IEquatable<kG>
{
	[CompilerGenerated]
	private  NetworkKind vWW = P_0;

	[CompilerGenerated]
	private  int vWk = P_1;

	[SpecialName]
	[CompilerGenerated]
	public NetworkKind o()
	{
		return vWW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(NetworkKind P_0)
	{
		vWW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v()
	{
		return vWk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int P_0)
	{
		vWk = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hS());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hK());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hV());
		P_0.Append(v().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(kG P_0, kG P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(kG P_0, kG P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<NetworkKind>.Default.GetHashCode(vWW) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vWk);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is kG)
		{
			return Equals((kG)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(kG P_0)
	{
		if (EqualityComparer<NetworkKind>.Default.Equals(vWW, P_0.vWW))
		{
			return EqualityComparer<int>.Default.Equals(vWk, P_0.vWk);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out NetworkKind P_0, out int P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

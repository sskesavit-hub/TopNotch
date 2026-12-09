using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Media;
using Q;
using R;
using SkiaSharp;
using W;
using Windows.Foundation;
using Windows.Media.Control;
using Windows.Storage.Streams;
using o;

namespace k;

internal sealed class kN : IDisposable
{
	[CompilerGenerated]
	private sealed class o
	{
		public DateTimeOffset Rej;

		internal bool o__dup101233(y P_0)
		{
			return P_0.Q() > Rej;
		}
	}

	private static readonly TimeSpan zd = TimeSpan.FromMinutes(30L);

	private static readonly TimeSpan zO = TimeSpan.FromDays(7);

	private static readonly TimeSpan zH = TimeSpan.FromHours(6);

	private const int zU = 33554432;

	private readonly HttpClient zc = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15L)
	};

	private readonly Timer zh;

	private string zI = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private volatile IReadOnlyList<y> zu = Array.Empty<y>();

	private volatile string zS = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private int zK;

	private volatile int zV;

	private int zs = -1;

	private EntityTagHeaderValue? zY;

	private DateTimeOffset? zL;

	private DateTime zy;

	private DateTime zr;

	[CompilerGenerated]
	private Action? zT;

	[SpecialName]
	public IReadOnlyList<y> o__dup101226()
	{
		return zu;
	}

	[SpecialName]
	public string v()
	{
		return zS;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101227(Action? P_0)
	{
		Action action = zT;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref zT, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = zT;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref zT, value, action2);
		}
		while ((object)action != action2);
	}

	public kN()
	{
		zh = new Timer((object? P_0) =>
		{
			P_0 = R();
		}, null, -1, -1);
		zc.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wh());
	}

	public void o__dup101228(string P_0)
	{
		P_0 = P_0.Trim();
		if (!(P_0 == zI))
		{
			zI = P_0;
			zV++;
			zu = Array.Empty<y>();
			zS = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			if (P_0.Length == 0)
			{
				zh.Change(-1, -1);
				Q();
			}
			else
			{
				zh.Change(TimeSpan.Zero, zd);
			}
		}
	}

	public IReadOnlyList<y> o__dup101229(DateTimeOffset P_0, int P_1)
	{
		return zu.Where((y y2) => y2.Q() > P_0).Take(P_1).ToArray();
	}

	private static string? v(string P_0)
	{
		if (P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wI(), StringComparison.OrdinalIgnoreCase))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu() + P_0.Substring(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wI().Length);
		}
		if (P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wS(), StringComparison.OrdinalIgnoreCase))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu() + P_0.Substring(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wS().Length);
		}
		if (!P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wK(), StringComparison.OrdinalIgnoreCase) && !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu(), StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return P_0;
	}

	private async Task R()
	{
		string text = zI;
		int num = zV;
		if (text.Length == 0 || Interlocked.Exchange(ref zK, 1) == 1)
		{
			return;
		}
		try
		{
			bool flag = num != zs || DateTime.UtcNow - zr > zH;
			if (num != zs)
			{
				zY = null;
				zL = null;
				zy = default;
			}
			string text2 = v(text);
			string text3 = ((text2 == null) ? (await v(text, flag)) : (await o__dup101230(text2, flag)));
			string text4 = text3;
			if (text4 == null)
			{
				zS = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				return;
			}
			DateTimeOffset now = DateTimeOffset.Now;
			IReadOnlyList<y> readOnlyList = r.o__dup175(text4, now.AddDays(-1.0), now + zO);
			if (num != zV)
			{
				return;
			}
			zu = readOnlyList;
			zs = num;
			zr = DateTime.UtcNow;
			zS = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		catch (Exception ex)
		{
			zS = ex.Message;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcK() + ex.Message);
		}
		finally
		{
			Interlocked.Exchange(ref zK, 0);
			if (num != zV)
			{
				Task.Run((Func<Task?>)R);
			}
		}
		Q();
	}

	private async Task<string?> o__dup101230(string P_0, bool P_1)
	{
		using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, P_0);
		if (!P_1 && zY != null)
		{
			httpRequestMessage.Headers.IfNoneMatch.Add(zY);
		}
		else if (!P_1)
		{
			DateTimeOffset? dateTimeOffset = zL;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				httpRequestMessage.Headers.IfModifiedSince = valueOrDefault;
			}
		}
		using HttpResponseMessage httpResponseMessage = await zc.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead);
		if (httpResponseMessage.StatusCode == HttpStatusCode.NotModified)
		{
			return null;
		}
		httpResponseMessage.EnsureSuccessStatusCode();
		if (httpResponseMessage.Content.Headers.ContentLength > 33554432)
		{
			throw new InvalidDataException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcS());
		}
		string result;
		await using (Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync())
		{
			string text = await o__dup101231(new StreamReader(stream));
			zY = httpResponseMessage.Headers.ETag;
			zL = httpResponseMessage.Content.Headers.LastModified;
			result = text;
		}
		return result;
	}

	private async Task<string?> v(string P_0, bool P_1)
	{
		DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(P_0);
		if (!P_1 && lastWriteTimeUtc == zy)
		{
			return null;
		}
		string result;
		await using (FileStream stream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 65536, useAsync: true))
		{
			string text = await o__dup101231(new StreamReader(stream));
			zy = lastWriteTimeUtc;
			result = text;
		}
		return result;
	}

	private static async Task<string> o__dup101231(StreamReader P_0)
	{
		using (P_0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			char[] array = new char[16384];
			int num;
			while ((num = await P_0.ReadAsync(array.AsMemory())) > 0)
			{
				if (stringBuilder.Length + num > 33554432)
				{
					throw new InvalidDataException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcS());
				}
				stringBuilder.Append(array, 0, num);
			}
			return stringBuilder.ToString();
		}
	}

	private void Q()
	{
		try
		{
			zT?.Invoke();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wV() + ex.Message);
		}
	}

	public void Dispose()
	{
		zh.Dispose();
		zc.Dispose();
	}

	[CompilerGenerated]
	private void o__dup101232(object? P_0)
	{
		P_0 = R();
	}
}
public sealed class kn : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string RhM;

		[CompilerGenerated]
		private  IReadOnlyList<string> RhD;

		[CompilerGenerated]
		private Type QcN
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, IReadOnlyList<string> P_1)
		{
			RhM = P_0;
			RhD = P_1;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return RhM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101888(string P_0)
		{
			RhM = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IReadOnlyList<string> R()
		{
			return RhD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101889(IReadOnlyList<string> P_0)
		{
			RhD = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIU());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup101890(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup101890(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIc());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIh());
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
			return (EqualityComparer<Type>.Default.GetHashCode(QcN) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RhM)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(RhD);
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
				if ((object)P_0 != null && QcN == P_0.QcN && EqualityComparer<string>.Default.Equals(RhM, P_0.RhM))
				{
					return EqualityComparer<IReadOnlyList<string>>.Default.Equals(RhD, P_0.RhD);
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
			RhM = P_0.RhM;
			RhD = P_0.RhD;
		}

		[CompilerGenerated]
		public void o__dup101891(out string P_0, out IReadOnlyList<string> P_1)
		{
			P_0 = v();
			P_1 = R();
		}
	}

	private  struct v(bool P_0, Rm P_1, bool P_2, bool P_3, bool P_4) : IEquatable<v>
	{
		[CompilerGenerated]
		private  bool RhF = P_0;

		[CompilerGenerated]
		private  Rm Rhx = P_1;

		[CompilerGenerated]
		private  bool Rhp = P_2;

		[CompilerGenerated]
		private  bool Rhg = P_3;

		[CompilerGenerated]
		private  bool Rha = P_4;

		[SpecialName]
		[CompilerGenerated]
		public bool o()
		{
			return RhF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(bool P_0)
		{
			RhF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Rm v__dup101897()
		{
			return Rhx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(Rm P_0)
		{
			Rhx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool R()
		{
			return Rhp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup101898(bool P_0)
		{
			Rhp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return Rhg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(bool P_0)
		{
			Rhg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool E()
		{
			return Rha;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(bool P_0)
		{
			Rha = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vgH());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vII());
			P_0.Append(o().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UJ());
			P_0.Append(v__dup101897().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Um());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uz());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UG());
			P_0.Append(E().ToString());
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
			return (((EqualityComparer<bool>.Default.GetHashCode(RhF) * -1521134295 + EqualityComparer<Rm>.Default.GetHashCode(Rhx)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Rhp)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Rhg)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Rha);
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
			if (EqualityComparer<bool>.Default.Equals(RhF, P_0.RhF) && EqualityComparer<Rm>.Default.Equals(Rhx, P_0.Rhx) && EqualityComparer<bool>.Default.Equals(Rhp, P_0.Rhp) && EqualityComparer<bool>.Default.Equals(Rhg, P_0.Rhg))
			{
				return EqualityComparer<bool>.Default.Equals(Rha, P_0.Rha);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out bool P_0, out Rm P_1, out bool P_2, out bool P_3, out bool P_4)
		{
			P_0 = o();
			P_1 = v__dup101897();
			P_2 = R();
			P_3 = Q();
			P_4 = E();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q RhA = new Q();

		public static Func<GlobalSystemMediaTransportControlsSession, IAsyncOperation<bool>> Rhd;

		public static Func<GlobalSystemMediaTransportControlsSession, IAsyncOperation<bool>> RhO;

		public static Func<GlobalSystemMediaTransportControlsSession, IAsyncOperation<bool>> RhH;

		internal IAsyncOperation<bool> o(GlobalSystemMediaTransportControlsSession P_0)
		{
			return P_0.TryTogglePlayPauseAsync();
		}

		internal IAsyncOperation<bool> v(GlobalSystemMediaTransportControlsSession P_0)
		{
			return P_0.TrySkipNextAsync();
		}

		internal IAsyncOperation<bool> R(GlobalSystemMediaTransportControlsSession P_0)
		{
			return P_0.TrySkipPreviousAsync();
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public long RhU;

		public kn Rhc;

		internal IAsyncOperation<bool> o(GlobalSystemMediaTransportControlsSession P_0)
		{
			return P_0.TryChangePlaybackPositionAsync(RhU);
		}

		internal void o()
		{
			lock (Rhc.vQz)
			{
				Rhc.vER = null;
			}
			Rhc.X();
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public Func<GlobalSystemMediaTransportControlsSession, IAsyncOperation<bool>> Rhh;

		public GlobalSystemMediaTransportControlsSession RhI;

		public Action Rhu;

		internal async Task? o()
		{
			try
			{
				if (!(await Rhh(RhI).AsTask().WaitAsync(vEN)))
				{
					Rhu?.Invoke();
				}
			}
			catch (TimeoutException)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTZ());
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTN() + ex2.Message);
			}
		}
	}

	private readonly object vQr = new object();

	private readonly List<GlobalSystemMediaTransportControlsSession> vQT = new List<GlobalSystemMediaTransportControlsSession>();

	private GlobalSystemMediaTransportControlsSessionManager? vQq;

	private GlobalSystemMediaTransportControlsSession? vQi;

	private string vQb = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private ulong vQj;

	private int vQn;

	private SKImage? vQJ;

	private byte[]? vQm;

	private readonly object vQz = new object();

	private int vQG;

	private volatile bool vQP;

	private TimeSpan vEo;

	private GlobalSystemMediaTransportControlsSession? vEv;

	private Rz? vER;

	private static readonly TimeSpan vEQ = TimeSpan.FromSeconds(5L);

	private static readonly TimeSpan vEE = TimeSpan.FromMilliseconds(750L);

	private const int vEW = 20;

	private int vEk;

	private volatile o vEB = new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Db(), Array.Empty<string>());

	private readonly HashSet<string> vEX = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private bool vEZ;

	private static readonly TimeSpan vEN = TimeSpan.FromSeconds(3L);

	private static readonly bool vEl = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cN()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();

	private static readonly string vEC = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cl()) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private const int vEM = 512;

	[CompilerGenerated]
	private kj vED = kj.vQy;

	[CompilerGenerated]
	private Action? vEF;

	private static readonly TimeSpan vEx = TimeSpan.FromSeconds(10L);

	private const int vEp = 3;

	private static readonly TimeSpan[] vEg = new TimeSpan[2]
	{
		TimeSpan.FromSeconds(0.8),
		TimeSpan.FromSeconds(2.5)
	};

	public byte[]? QHC
	{
		get
		{
			lock (vQr)
			{
				return vQm;
			}
		}
	}

	private void o__dup101858(string P_0)
	{
		if (vEl)
		{
			Rm rm = o__dup101859().k();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 4);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cv());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
			defaultInterpolatedStringHandler.AppendFormatted(rm.v(DateTimeOffset.UtcNow).TotalSeconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EX());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cR());
			defaultInterpolatedStringHandler.AppendFormatted(rm.Q());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cQ());
			defaultInterpolatedStringHandler.AppendFormatted(rm.E());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public kj o__dup101859()
	{
		return vED;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101860(kj P_0)
	{
		vED = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101861(Action? P_0)
	{
		Action action = vEF;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vEF, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101877(Action? P_0)
	{
		Action action = vEF;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vEF, value, action2);
		}
		while ((object)action != action2);
	}

	public async Task v__dup101878()
	{
		for (int num = 1; num <= 3; num++)
		{
			if (vEZ)
			{
				break;
			}
			try
			{
				GlobalSystemMediaTransportControlsSessionManager globalSystemMediaTransportControlsSessionManager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().AsTask().WaitAsync(vEx);
				if (!vEZ)
				{
					vQq = globalSystemMediaTransportControlsSessionManager;
					globalSystemMediaTransportControlsSessionManager.CurrentSessionChanged += delegate
					{
						k();
					};
					globalSystemMediaTransportControlsSessionManager.SessionsChanged += delegate
					{
						k();
					};
					k();
				}
				break;
			}
			catch (TimeoutException) when (num < 3)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIy());
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIr() + ex2.Message);
				break;
			}
		}
	}

	public bool o__dup101862(ref int P_0, out SKImage? P_1)
	{
		lock (vQr)
		{
			P_1 = null;
			if (P_0 == vQn)
			{
				return false;
			}
			P_0 = vQn;
			P_1 = vQJ;
			vQJ = null;
			return true;
		}
	}

	public void o__dup101863(string P_0, IReadOnlyList<string> P_1)
	{
		o o2 = new o(RJ.o__dup134(P_0), P_1);
		o o3 = vEB;
		if (!(o3.v() == o2.v()) || !o3.R().SequenceEqual(o2.R(), StringComparer.OrdinalIgnoreCase))
		{
			vEB = o2;
			B();
		}
	}

	public IReadOnlyList<string> R()
	{
		lock (vEX)
		{
			return new _003C_003Ez__ReadOnlyArray<string>(vEX.ToArray());
		}
	}

	public void Q__dup101883()
	{
		o__dup101865((GlobalSystemMediaTransportControlsSession P_0) => P_0.TryTogglePlayPauseAsync());
	}

	public void E__dup101885()
	{
		o__dup101865((GlobalSystemMediaTransportControlsSession P_0) => P_0.TrySkipNextAsync());
	}

	public void W__dup101887()
	{
		o__dup101865((GlobalSystemMediaTransportControlsSession P_0) => P_0.TrySkipPreviousAsync());
	}

	public void o__dup101864(double P_0)
	{
		kj kj2 = o__dup101859();
		if (!kj2.B() || !kj2.k().W())
		{
			return;
		}
		TimeSpan timeSpan = TimeSpan.FromTicks((long)((double)kj2.k().v().Ticks * Math.Clamp(P_0, 0.0, 1.0)));
		long RhU = (vEo + timeSpan).Ticks;
		lock (vQz)
		{
			if ((object)o__dup101859() == kj2)
			{
				kj kj3 = kj2.C();
				Rm rm = kj2.k();
				rm.o(timeSpan);
				rm.o(DateTimeOffset.UtcNow);
				kj3.o(rm);
				o__dup101860(kj3);
			}
		}
		vEF?.Invoke();
		o__dup101865((GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession) => globalSystemMediaTransportControlsSession.TryChangePlaybackPositionAsync(RhU), () =>
		{
			lock (vQz)
			{
				vER = null;
			}
			X();
		});
	}

	private void o__dup101865(Func<GlobalSystemMediaTransportControlsSession, IAsyncOperation<bool>> P_0, Action? refused = null)
	{
		GlobalSystemMediaTransportControlsSession RhI = vQi;
		if ((object)RhI == null)
		{
			return;
		}
		Task.Run(async () =>
		{
			try
			{
				if (!(await P_0(RhI).AsTask().WaitAsync(vEN)))
				{
					refused?.Invoke();
				}
			}
			catch (TimeoutException)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTZ());
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTN() + ex2.Message);
			}
		});
	}

	private void k()
	{
		if (vEZ)
		{
			return;
		}
		try
		{
			lock (vQT)
			{
				if (vEZ)
				{
					return;
				}
				foreach (GlobalSystemMediaTransportControlsSession item in vQT)
				{
					o__dup101866(item);
				}
				vQT.Clear();
				IReadOnlyList<GlobalSystemMediaTransportControlsSession> readOnlyList = vQq?.GetSessions();
				if (readOnlyList != null)
				{
					foreach (GlobalSystemMediaTransportControlsSession item2 in readOnlyList)
					{
						item2.MediaPropertiesChanged += o__dup101869;
						item2.PlaybackInfoChanged += v__dup101880;
						item2.TimelinePropertiesChanged += R;
						vQT.Add(item2);
					}
				}
			}
			B();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cE() + ex.Message);
		}
	}

	private void o__dup101866(GlobalSystemMediaTransportControlsSession P_0)
	{
		P_0.MediaPropertiesChanged -= o__dup101869;
		P_0.PlaybackInfoChanged -= v__dup101880;
		P_0.TimelinePropertiesChanged -= R;
	}

	private void B()
	{
		if (vEZ)
		{
			return;
		}
		try
		{
			IReadOnlyList<GlobalSystemMediaTransportControlsSession> readOnlyList = vQq?.GetSessions();
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				Q__dup101884(null);
				return;
			}
			if (vEC.Length > 0)
			{
				Q__dup101884(o__dup101867(readOnlyList));
				return;
			}
			o o2 = vEB;
			List<GlobalSystemMediaTransportControlsSession> list = new List<GlobalSystemMediaTransportControlsSession>(readOnlyList.Count);
			foreach (GlobalSystemMediaTransportControlsSession item in readOnlyList)
			{
				string text = item.SourceAppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				if (text.Length > 0)
				{
					lock (vEX)
					{
						vEX.Add(text);
					}
				}
				if (RJ.o__dup135(o2.v(), o2.R(), text))
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				Q__dup101884(null);
				return;
			}
			foreach (GlobalSystemMediaTransportControlsSession item2 in list)
			{
				if (R(item2) == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
				{
					vQb = item2.SourceAppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				}
			}
			string text2;
			try
			{
				text2 = vQq?.GetCurrentSession()?.SourceAppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			catch
			{
				text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
			QR[] array = new QR[list.Count];
			for (int num = 0; num < list.Count; num++)
			{
				array[num] = v__dup101879(list[num]);
			}
			int num2 = QQ.o__dup392(array, text2, vQb);
			Q__dup101884((num2 >= 0) ? list[num2] : null);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cW() + ex.Message);
		}
	}

	private static GlobalSystemMediaTransportControlsSession? o__dup101867(IReadOnlyList<GlobalSystemMediaTransportControlsSession> P_0)
	{
		foreach (GlobalSystemMediaTransportControlsSession item in P_0)
		{
			try
			{
				Task<GlobalSystemMediaTransportControlsSessionMediaProperties> task = item.TryGetMediaPropertiesAsync().AsTask();
				if (task.Wait(vEN))
				{
					GlobalSystemMediaTransportControlsSessionMediaProperties result = task.Result;
					if ((object)result != null && result.Title?.Contains(vEC, StringComparison.OrdinalIgnoreCase) == true)
					{
						return item;
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ck() + ex.Message);
			}
		}
		return null;
	}

	private static QR v__dup101879(GlobalSystemMediaTransportControlsSession P_0)
	{
		try
		{
			GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = P_0.GetPlaybackInfo();
			GlobalSystemMediaTransportControlsSessionPlaybackControls controls = playbackInfo.Controls;
			return new QR(P_0.SourceAppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), o__dup101868(playbackInfo.PlaybackStatus), controls.IsPlaybackPositionEnabled, controls.IsNextEnabled, controls.IsPauseEnabled);
		}
		catch
		{
			return new QR(P_0.SourceAppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), PlaybackState.Closed, false, false, false);
		}
	}

	private static PlaybackState o__dup101868(GlobalSystemMediaTransportControlsSessionPlaybackStatus P_0)
	{
		return P_0 switch
		{
			GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing => PlaybackState.Playing, 
			GlobalSystemMediaTransportControlsSessionPlaybackStatus.Paused => PlaybackState.Paused, 
			GlobalSystemMediaTransportControlsSessionPlaybackStatus.Stopped => PlaybackState.Stopped, 
			GlobalSystemMediaTransportControlsSessionPlaybackStatus.Changing => PlaybackState.Changing, 
			GlobalSystemMediaTransportControlsSessionPlaybackStatus.Opened => PlaybackState.Opened, 
			_ => PlaybackState.Closed, 
		};
	}

	private static GlobalSystemMediaTransportControlsSessionPlaybackStatus R(GlobalSystemMediaTransportControlsSession P_0)
	{
		try
		{
			return P_0.GetPlaybackInfo().PlaybackStatus;
		}
		catch
		{
			return GlobalSystemMediaTransportControlsSessionPlaybackStatus.Closed;
		}
	}

	private void Q__dup101884(GlobalSystemMediaTransportControlsSession? P_0)
	{
		if ((object)P_0 != null && (object)P_0 == vQi && (object)P_0 == vEv)
		{
			X();
			return;
		}
		vQi = P_0;
		Z();
	}

	private void o__dup101869(GlobalSystemMediaTransportControlsSession P_0, object P_1)
	{
		if (E__dup101886(P_0))
		{
			Z();
		}
	}

	private void v__dup101880(GlobalSystemMediaTransportControlsSession P_0, object P_1)
	{
		B();
	}

	private void R(GlobalSystemMediaTransportControlsSession P_0, object P_1)
	{
		if (E__dup101886(P_0))
		{
			X();
		}
	}

	private bool E__dup101886(GlobalSystemMediaTransportControlsSession P_0)
	{
		GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession = vQi;
		if ((object)globalSystemMediaTransportControlsSession == null)
		{
			return false;
		}
		if ((object)P_0 == globalSystemMediaTransportControlsSession)
		{
			return true;
		}
		try
		{
			return string.Equals(P_0.SourceAppUserModelId, globalSystemMediaTransportControlsSession.SourceAppUserModelId, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	private void X()
	{
		if (vEZ)
		{
			return;
		}
		GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession = vQi;
		if ((object)globalSystemMediaTransportControlsSession == null)
		{
			return;
		}
		try
		{
			lock (vQz)
			{
				kj kj2 = o__dup101859();
				if (!kj2.v() || (object)globalSystemMediaTransportControlsSession != vEv)
				{
					return;
				}
				v v2 = o__dup101870(globalSystemMediaTransportControlsSession, true);
				if (kj2.k().W() && v2.v__dup101897().W() && (v2.v__dup101897().v() - kj2.k().v()).Duration() >= Rb.XZ)
				{
					Z();
				}
				kj kj3 = kj2.C();
				kj3.v(v2.o());
				kj3.o(v2.v__dup101897());
				kj3.R(v2.R());
				kj3.Q(v2.Q());
				kj3.E(v2.E());
				o__dup101860(kj3);
			}
			o__dup101858(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cB());
			vEF?.Invoke();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cX() + ex.Message);
		}
	}

	private v o__dup101870(GlobalSystemMediaTransportControlsSession P_0, bool P_1)
	{
		GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = P_0.GetPlaybackInfo();
		GlobalSystemMediaTransportControlsSessionTimelineProperties timelineProperties = P_0.GetTimelineProperties();
		bool flag = (object)playbackInfo != null && playbackInfo.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
		bool flag2 = playbackInfo?.Controls.IsPlaybackPositionEnabled ?? false;
		bool flag3 = playbackInfo?.Controls.IsNextEnabled ?? false;
		bool flag4 = playbackInfo?.Controls.IsPreviousEnabled ?? false;
		if ((object)timelineProperties == null)
		{
			vER = null;
			return new v(flag, Rm.Xu, flag2, flag3, flag4);
		}
		vEo = timelineProperties.StartTime;
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		DateTimeOffset lastUpdatedTime = timelineProperties.LastUpdatedTime;
		DateTimeOffset? dateTimeOffset = ((lastUpdatedTime.Year < 2000 || lastUpdatedTime > utcNow + TimeSpan.FromSeconds(5L)) ? ((DateTimeOffset?)null) : new DateTimeOffset?(lastUpdatedTime));
		Rz rz = new Rz(timelineProperties.Position - timelineProperties.StartTime, timelineProperties.EndTime - timelineProperties.StartTime, dateTimeOffset, flag, playbackInfo?.PlaybackRate ?? 1.0);
		Rm rm = Rm.o(o__dup101859().k(), P_1 ? vER : ((Rz?)null), rz, utcNow);
		vER = rz;
		return new v(flag, rm, flag2, flag3, flag4);
	}

	private void Z()
	{
		if (vEZ)
		{
			return;
		}
		vQP = true;
		if (Interlocked.CompareExchange(ref vQG, 1, 0) != 0)
		{
			return;
		}
		Task.Run(async () =>
		{
			try
			{
				while (vQP && !vEZ)
				{
					vQP = false;
					await N();
				}
			}
			finally
			{
				Interlocked.Exchange(ref vQG, 0);
				if (vQP && !vEZ)
				{
					Z();
				}
			}
		});
	}

	private async Task N()
	{
		_ = 1;
		try
		{
			GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession = vQi;
			if ((object)globalSystemMediaTransportControlsSession == null)
			{
				lock (vQz)
				{
					o__dup101860(kj.vQy);
					vEv = null;
				}
				o__dup101873(null, 0uL);
				vEF?.Invoke();
				return;
			}
			GlobalSystemMediaTransportControlsSessionMediaProperties globalSystemMediaTransportControlsSessionMediaProperties = await globalSystemMediaTransportControlsSession.TryGetMediaPropertiesAsync().AsTask().WaitAsync(vEN);
			int num = vQn;
			IRandomAccessStreamReference randomAccessStreamReference = globalSystemMediaTransportControlsSessionMediaProperties?.Thumbnail;
			byte[] array = ((randomAccessStreamReference == null) ? null : (await o__dup101871(randomAccessStreamReference)));
			byte[] array2 = array;
			byte[] array3 = kZ.o__dup101972(globalSystemMediaTransportControlsSession.SourceAppUserModelId, globalSystemMediaTransportControlsSessionMediaProperties?.Title, array2, Z);
			if (array3 != null)
			{
				array2 = array3;
			}
			ulong num2 = ((array2 == null) ? 0 : v__dup101881(array2));
			if (num2 != vQj)
			{
				num = o__dup101873((array2 == null) ? null : o__dup101872(array2), num2, array2);
			}
			lock (vQz)
			{
				if ((object)globalSystemMediaTransportControlsSession != vQi)
				{
					return;
				}
				bool flag = o__dup101859().v() && (object)globalSystemMediaTransportControlsSession == vEv && o__dup101859().Q() == (globalSystemMediaTransportControlsSessionMediaProperties?.Title ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) && o__dup101859().E() == (globalSystemMediaTransportControlsSessionMediaProperties?.Artist ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				if (!flag)
				{
					l();
				}
				v v2 = o__dup101870(globalSystemMediaTransportControlsSession, flag);
				o__dup101860(new kj(true, v2.o(), globalSystemMediaTransportControlsSessionMediaProperties?.Title ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), globalSystemMediaTransportControlsSessionMediaProperties?.Artist ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), globalSystemMediaTransportControlsSession.SourceAppUserModelId ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), v2.v__dup101897(), v2.R(), v2.Q(), v2.E(), num, globalSystemMediaTransportControlsSessionMediaProperties?.AlbumTitle ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				vEv = globalSystemMediaTransportControlsSession;
			}
			o__dup101858(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIV());
			Interlocked.Exchange(ref vEk, 0);
			vEF?.Invoke();
		}
		catch (TimeoutException)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIs());
			Task.Delay(vEQ).ContinueWith(delegate
			{
				Z();
			}, TaskScheduler.Default);
		}
		catch (Exception ex2)
		{
			int num3 = Interlocked.Increment(ref vEk);
			if (num3 == 1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIY());
				defaultInterpolatedStringHandler.AppendFormatted(ex2.GetType().Name);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
				defaultInterpolatedStringHandler.AppendFormatted(ex2.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
				defaultInterpolatedStringHandler.AppendFormatted(ex2.Message);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIL());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (num3 <= 20)
			{
				Task.Delay(vEE).ContinueWith(delegate
				{
					Z();
				}, TaskScheduler.Default);
			}
		}
	}

	private void l()
	{
		TimeSpan[] array = vEg;
		for (int num = 0; num < array.Length; num++)
		{
			Task.Delay(array[num]).ContinueWith(delegate
			{
				Z();
			}, TaskScheduler.Default);
		}
	}

	private static async Task<byte[]?> o__dup101871(IRandomAccessStreamReference P_0)
	{
		for (int num = 0; num < 2; num++)
		{
			try
			{
				using IRandomAccessStreamWithContentType windowsruntimeStream = await P_0.OpenReadAsync().AsTask().WaitAsync(vEN);
				using Stream stream = windowsruntimeStream.AsStreamForRead();
				using MemoryStream memoryStream = new MemoryStream();
				await stream.CopyToAsync(memoryStream).WaitAsync(vEN);
				if (memoryStream.Length == 0L)
				{
					throw new IOException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIu());
				}
				return memoryStream.ToArray();
			}
			catch (Exception ex) when (num == 0)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIK() + ex.Message);
				await Task.Delay(200);
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIS() + ex2.Message);
			}
		}
		return null;
	}

	private static SKImage? o__dup101872(byte[] P_0)
	{
		try
		{
			using SKData data = SKData.CreateCopy(P_0);
			using SKCodec sKCodec = SKCodec.Create(data);
			if (sKCodec == null)
			{
				return null;
			}
			using SKBitmap sKBitmap = ky.o(sKCodec, 512);
			return (sKBitmap == null) ? null : SKImage.FromBitmap(sKBitmap);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.cZ() + ex.Message);
			return null;
		}
	}

	private static ulong v__dup101881(byte[] P_0)
	{
		ulong num = 14695981039346656037uL;
		foreach (byte b2 in P_0)
		{
			num = (num ^ b2) * 1099511628211L;
		}
		if (num != 0L)
		{
			return num;
		}
		return 1uL;
	}

	private int o__dup101873(SKImage? P_0, ulong P_1, byte[]? P_2 = null)
	{
		lock (vQr)
		{
			vQj = P_1;
			vQm = P_2;
			vQJ?.Dispose();
			vQJ = P_0;
			return ++vQn;
		}
	}

	public void Dispose()
	{
		if (vEZ)
		{
			return;
		}
		vEZ = true;
		lock (vQT)
		{
			foreach (GlobalSystemMediaTransportControlsSession item in vQT)
			{
				o__dup101866(item);
			}
			vQT.Clear();
		}
		lock (vQr)
		{
			vQJ?.Dispose();
			vQJ = null;
		}
	}

	[CompilerGenerated]
	private void o__dup101874(GlobalSystemMediaTransportControlsSessionManager P_0, CurrentSessionChangedEventArgs P_1)
	{
		k();
	}

	[CompilerGenerated]
	private void o__dup101875(GlobalSystemMediaTransportControlsSessionManager P_0, SessionsChangedEventArgs P_1)
	{
		k();
	}

	[CompilerGenerated]
	private async Task? M()
	{
		try
		{
			while (vQP && !vEZ)
			{
				vQP = false;
				await N();
			}
		}
		finally
		{
			Interlocked.Exchange(ref vQG, 0);
			if (vQP && !vEZ)
			{
				Z();
			}
		}
	}

	[CompilerGenerated]
	private void o__dup101876(Task P_0)
	{
		Z();
	}

	[CompilerGenerated]
	private void v__dup101882(Task P_0)
	{
		Z();
	}

	[CompilerGenerated]
	private void R(Task P_0)
	{
		Z();
	}
}

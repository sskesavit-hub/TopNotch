using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Win32;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using R;
using W;
using Z;
using o;
using v;

namespace B;

internal sealed class Bt : IDisposable
{
	private sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string RVq;

		[CompilerGenerated]
		private  WasapiCapture RVi;

		[CompilerGenerated]
		private  WaveFormat RVb;

		[CompilerGenerated]
		private  Rw RVj;

		[CompilerGenerated]
		private  Rt RVn;

		[CompilerGenerated]
		private Type QcD
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public o(string P_0, WasapiCapture P_1, WaveFormat P_2, Rw P_3, Rt P_4)
		{
			RVq = P_0;
			RVi = P_1;
			RVb = P_2;
			RVj = P_3;
			RVn = P_4;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return RVq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101197(string P_0)
		{
			RVq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public WasapiCapture R()
		{
			return RVi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101198(WasapiCapture P_0)
		{
			RVi = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public WaveFormat Q()
		{
			return RVb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101199(WaveFormat P_0)
		{
			RVb = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Rw E()
		{
			return RVj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101200(Rw P_0)
		{
			RVj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Rt W()
		{
			return RVn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101201(Rt P_0)
		{
			RVn = P_0;
		}

		public void k()
		{
			try
			{
				R().StopRecording();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD() + v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuG() + ex.Message);
			}
			try
			{
				R().Dispose();
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD() + v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuP() + ex2.Message);
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSo());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup101202(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup101202(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NL());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSv());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSR());
			P_0.Append(Q());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSQ());
			P_0.Append(E());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSE());
			P_0.Append(W());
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(QcD) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RVq)) * -1521134295 + EqualityComparer<WasapiCapture>.Default.GetHashCode(RVi)) * -1521134295 + EqualityComparer<WaveFormat>.Default.GetHashCode(RVb)) * -1521134295 + EqualityComparer<Rw>.Default.GetHashCode(RVj)) * -1521134295 + EqualityComparer<Rt>.Default.GetHashCode(RVn);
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
				if ((object)P_0 != null && QcD == P_0.QcD && EqualityComparer<string>.Default.Equals(RVq, P_0.RVq) && EqualityComparer<WasapiCapture>.Default.Equals(RVi, P_0.RVi) && EqualityComparer<WaveFormat>.Default.Equals(RVb, P_0.RVb) && EqualityComparer<Rw>.Default.Equals(RVj, P_0.RVj))
				{
					return EqualityComparer<Rt>.Default.Equals(RVn, P_0.RVn);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o B()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			RVq = P_0.RVq;
			RVi = P_0.RVi;
			RVb = P_0.RVb;
			RVj = P_0.RVj;
			RVn = P_0.RVn;
		}

		[CompilerGenerated]
		public void o__dup101203(out string P_0, out WasapiCapture P_1, out WaveFormat P_2, out Rw P_3, out Rt P_4)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q();
			P_3 = E();
			P_4 = W();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RVJ = new v();

		public static Func<WasapiCapture> RVm;

		public static Func<WasapiCapture> RVz;

		internal WasapiCapture o()
		{
			return new WasapiLoopbackCapture();
		}

		internal WasapiCapture v__dup101215()
		{
			return new WasapiCapture
			{
				ShareMode = AudioClientShareMode.Shared
			};
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Bt RVG;

		public o RVP;

		public string Rso;

		internal void o(object? _, WaveInEventArgs P_1)
		{
			RVG.o__dup101133(RVP, P_1);
		}

		internal void o(object? _, StoppedEventArgs P_1)
		{
			Exception exception = P_1.Exception;
			if (exception != null)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD() + Rso + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSW() + exception.Message);
			}
		}
	}

	public const int vXj = 48000;

	public const int vXn = 2;

	private const int vXJ = 960;

	public static readonly TimeSpan vXm = TimeSpan.FromMilliseconds(20L);

	private static readonly TimeSpan vXz = TimeSpan.FromMilliseconds(200L);

	private const long vXG = 3840L;

	private readonly object vXP = new object();

	private readonly Re vZo = new Re(2, 480000);

	private readonly List<o> vZv = new List<o>();

	private TimeSpan vZR;

	private long vZQ = -1L;

	private static bool vZE;

	private static bool vZW;

	[SpecialName]
	public bool o__dup101129()
	{
		return vZv.Count > 0;
	}

	public static TimeSpan v__dup101139()
	{
		return TimeSpan.FromTicks((long)((double)Stopwatch.GetTimestamp() * (10000000.0 / (double)Stopwatch.Frequency)));
	}

	public List<string> o__dup101130(bool P_0, bool P_1)
	{
		List<string> list = new List<string>();
		vZR = v__dup101139();
		bool flag = P_0 && o__dup101132(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KX(), () => new WasapiLoopbackCapture());
		if (P_0 && !flag && !vZW)
		{
			list.Add(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KZ()));
		}
		vZW = P_0 && !flag;
		if (P_1)
		{
			o__dup101131(flag, list);
		}
		return list;
	}

	private void o__dup101131(bool P_0, List<string> P_1)
	{
		if (!R__dup101140())
		{
			if (!vZE)
			{
				P_1.Add(P_0 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kl()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KN()));
			}
			vZE = true;
		}
		else
		{
			vZE = false;
			if (!o__dup101132(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sb(), () => new WasapiCapture
			{
				ShareMode = AudioClientShareMode.Shared
			}))
			{
				P_1.Add(P_0 ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KM()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KC()));
			}
		}
	}

	private static bool R__dup101140()
	{
		using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
		return mMDeviceEnumerator.HasDefaultAudioEndpoint(DataFlow.Capture, Role.Console);
	}

	private bool o__dup101132(string P_0, Func<WasapiCapture> P_1)
	{
		o RVP = null;
		try
		{
			WasapiCapture wasapiCapture = P_1();
			WaveFormat waveFormat = wasapiCapture.WaveFormat;
			RVP = new o(P_0, wasapiCapture, waveFormat, new Rw(waveFormat.SampleRate, waveFormat.Channels, 48000), new Rt(3840L));
			vZv.Add(RVP);
			wasapiCapture.DataAvailable += (object? _, WaveInEventArgs e2) =>
			{
				o__dup101133(RVP, e2);
			};
			wasapiCapture.RecordingStopped += (object? _, StoppedEventArgs e2) =>
			{
				Exception exception = e2.Exception;
				if (exception != null)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSW() + exception.Message);
				}
			};
			wasapiCapture.StartRecording();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.SampleRate);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KF());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.Channels);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kx());
			defaultInterpolatedStringHandler.AppendFormatted(waveFormat.Encoding);
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			return true;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kp() + ex.Message);
			if ((object)RVP != null)
			{
				vZv.Remove(RVP);
				RVP.k();
			}
			return false;
		}
	}

	private void o__dup101133(o P_0, WaveInEventArgs P_1)
	{
		try
		{
			float[] array = o__dup101134(P_0.Q(), P_1.Buffer, P_1.BytesRecorded);
			int num = array.Length / P_0.Q().Channels;
			if (num <= 0)
			{
				return;
			}
			float[] array2 = P_0.E().o(array);
			int num2 = array2.Length / 2;
			if (num2 <= 0)
			{
				return;
			}
			TimeSpan timeSpan = v__dup101139() - TimeSpan.FromTicks((long)num * 10000000L / P_0.Q().SampleRate) - vZR;
			long num3 = P_0.W().o((long)Math.Round(timeSpan.TotalSeconds * 48000.0), num2);
			lock (vXP)
			{
				vZo.o(num3, array2);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD() + P_0.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kg() + ex.Message);
		}
	}

	private static float[] o__dup101134(WaveFormat P_0, byte[] P_1, int P_2)
	{
		int num = P_0.BitsPerSample / 8;
		if (num <= 0)
		{
			return Array.Empty<float>();
		}
		bool flag = P_0.Encoding == WaveFormatEncoding.IeeeFloat || (P_0 is WaveFormatExtensible waveFormatExtensible && waveFormatExtensible.SubFormat == new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ka()));
		int num2 = P_2 / num;
		float[] array = new float[num2];
		for (int num3 = 0; num3 < num2; num3++)
		{
			int num4 = num3 * num;
			array[num3] = (flag ? BitConverter.ToSingle(P_1, num4) : (num switch
			{
				3 => (float)(((P_1[num4] << 8) | (P_1[num4 + 1] << 16) | (P_1[num4 + 2] << 24)) >> 8) / 8388608f, 
				2 => (float)BitConverter.ToInt16(P_1, num4) / 32768f, 
				_ => (float)BitConverter.ToInt32(P_1, num4) / 2.1474836E+09f, 
			}));
		}
		return array;
	}

	public (TimeSpan At, byte[] Pcm)? o__dup101135(TimeSpan P_0, Func<TimeSpan?> P_1)
	{
		if (vZQ < 0)
		{
			vZQ = Math.Max(0L, o__dup101136(P_0));
		}
		TimeSpan timeSpan = o__dup101137(vZQ);
		while (true)
		{
			TimeSpan? timeSpan2 = P_1();
			if (timeSpan2.HasValue)
			{
				TimeSpan valueOrDefault = timeSpan2.GetValueOrDefault();
				if (timeSpan >= valueOrDefault)
				{
					return null;
				}
			}
			TimeSpan timeSpan3 = timeSpan + vXm + vXz - v__dup101139();
			if (timeSpan3 <= TimeSpan.Zero)
			{
				break;
			}
			Thread.Sleep((timeSpan3 < TimeSpan.FromMilliseconds(50L)) ? timeSpan3 : TimeSpan.FromMilliseconds(50L));
		}
		float[] array;
		lock (vXP)
		{
			array = vZo.o(vZQ, 960);
		}
		vZQ += 960L;
		return (timeSpan, o__dup101138(array));
	}

	private long o__dup101136(TimeSpan P_0)
	{
		return (long)Math.Round((P_0 - vZR).TotalSeconds * 48000.0);
	}

	private TimeSpan o__dup101137(long P_0)
	{
		return vZR + TimeSpan.FromTicks(P_0 * 10000000 / 48000);
	}

	private static byte[] o__dup101138(float[] P_0)
	{
		byte[] array = new byte[P_0.Length * 2];
		for (int num = 0; num < P_0.Length; num++)
		{
			short num2 = (short)Math.Clamp((int)Math.Round(P_0[num] * 32767f), -32768, 32767);
			array[num * 2] = (byte)num2;
			array[num * 2 + 1] = (byte)(num2 >> 8);
		}
		return array;
	}

	public void Dispose()
	{
		foreach (o item in vZv)
		{
			item.k();
		}
		vZv.Clear();
	}
}
internal sealed class BT : IDisposable
{
	[CompilerGenerated]
	private static class o
	{
		public static Func<string, string> Rry;
	}

	[CompilerGenerated]
	private sealed class v
	{
		public G Rrr;

		internal bool o(vC P_0)
		{
			return string.Equals(G.R(P_0.v()), Rrr.v(), StringComparison.OrdinalIgnoreCase);
		}
	}

	private static readonly TimeSpan vCq = TimeSpan.FromMinutes(2L);

	private readonly HttpClient vCi = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15L)
	};

	private readonly Timer vCb;

	private string vCj = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private IReadOnlyList<G> vCn = Array.Empty<G>();

	private readonly HashSet<G> vCJ = new HashSet<G>();

	private volatile IReadOnlyList<vC> vCm = Array.Empty<vC>();

	private volatile string vCz = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private Action? vCG;

	[CompilerGenerated]
	private Action<string>? vCP;

	private volatile bool vMo;

	private volatile bool vMv = true;

	private long vMR;

	[SpecialName]
	public IReadOnlyList<vC> o__dup101240()
	{
		return vCm;
	}

	[SpecialName]
	public string v__dup101248()
	{
		return vCz;
	}

	[SpecialName]
	public bool R()
	{
		return vCj.Length > 0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101241(Action? P_0)
	{
		Action action = vCG;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vCG, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101249(Action? P_0)
	{
		Action action = vCG;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vCG, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101242(Action<string>? value)
	{
		Action<string> action = vCP;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vCP, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101250(Action<string>? value)
	{
		Action<string> action = vCP;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vCP, value2, action2);
		}
		while ((object)action != action2);
	}

	public BT()
	{
		vCb = new Timer((object? P_0) =>
		{
			P_0 = W();
		}, null, -1, -1);
		vCi.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sv());
		SystemEvents.SessionSwitch += o__dup101244;
	}

	[SpecialName]
	private bool Q()
	{
		if (!vMo)
		{
			if (!vMv)
			{
				return vCn.Count == 0;
			}
			return false;
		}
		return true;
	}

	public void o__dup101243(bool P_0)
	{
		if (vMv != P_0)
		{
			vMv = P_0;
			if (P_0)
			{
				E();
			}
		}
	}

	private void o__dup101244(object? sender, SessionSwitchEventArgs P_1)
	{
		SessionSwitchReason reason = P_1.Reason;
		if ((reason == SessionSwitchReason.ConsoleDisconnect || reason == SessionSwitchReason.RemoteDisconnect || reason == SessionSwitchReason.SessionLock) ? true : false)
		{
			vMo = true;
			return;
		}
		reason = P_1.Reason;
		if ((reason == SessionSwitchReason.ConsoleConnect || reason == SessionSwitchReason.RemoteConnect || reason == SessionSwitchReason.SessionUnlock) ? true : false)
		{
			vMo = false;
			E();
		}
	}

	private void E()
	{
		if (Q() || vCj.Length == 0 || (double)(Environment.TickCount64 - Interlocked.Read(in vMR)) < vCq.TotalMilliseconds)
		{
			return;
		}
		try
		{
			vCb.Change(TimeSpan.Zero, vCq);
		}
		catch (ObjectDisposedException)
		{
		}
	}

	public void o__dup101245(string P_0)
	{
		var (readOnlyList, text) = G.v(P_0.Trim());
		if (text == vCj && readOnlyList.SequenceEqual(vCn))
		{
			return;
		}
		vCn = readOnlyList;
		lock (vCJ)
		{
			vCJ.Clear();
			foreach (G item in readOnlyList)
			{
				vCJ.Add(item);
			}
		}
		if (!(text == vCj))
		{
			vCj = text;
			vCm = Array.Empty<vC>();
			vCz = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			if (text.Length == 0)
			{
				vCb.Change(-1, -1);
				vCG?.Invoke();
			}
			else
			{
				vCb.Change(TimeSpan.Zero, vCq);
			}
		}
	}

	private async Task W()
	{
		string text = vCj;
		if (text.Length == 0 || Q())
		{
			return;
		}
		Interlocked.Exchange(ref vMR, Environment.TickCount64);
		vM.o o2 = vM.o__dup420(text);
		List<vC> list = new List<vC>();
		try
		{
			if (o2.o__dup425().Count > 0)
			{
				string text2 = string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP(), o2.o__dup425().Select(vM.v__dup424));
				list.AddRange(vM.o__dup421(await vCi.GetStringAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKW() + text2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKk()), o2.o__dup425()));
			}
			foreach (string item in o2.v())
			{
				vC vC2 = vM.R(await vCi.GetStringAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKB() + Uri.EscapeDataString(item) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKX()));
				if ((object)vC2 != null)
				{
					list.Add(vC2);
				}
			}
			vCz = ((list.Count == 0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKZ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException) ? true : false)
		{
			vCz = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKN();
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vKl() + ex.Message);
		}
		if (!(text != vCj))
		{
			if (list.Count > 0 || (vCz.Length > 0 && vCm.Count == 0))
			{
				vCm = list;
			}
			vCG?.Invoke();
			o__dup101246(list);
		}
	}

	private void o__dup101246(IReadOnlyList<vC> P_0)
	{
		List<string> list = new List<string>();
		lock (vCJ)
		{
			foreach (G Rrr in vCn)
			{
				vC vC2 = P_0.FirstOrDefault((vC vC3) => string.Equals(G.R(vC3.v()), Rrr.v(), StringComparison.OrdinalIgnoreCase));
				if ((object)vC2 != null)
				{
					bool flag = Rrr.o(vC2);
					if (flag && vCJ.Remove(Rrr))
					{
						list.Add(Rrr.v(vC2));
					}
					else if (!flag)
					{
						vCJ.Add(Rrr);
					}
				}
			}
		}
		foreach (string item in list)
		{
			vCP?.Invoke(item);
		}
	}

	public void Dispose()
	{
		SystemEvents.SessionSwitch -= o__dup101244;
		vCb.Dispose();
		vCi.Dispose();
	}

	[CompilerGenerated]
	private void o__dup101247(object? P_0)
	{
		P_0 = W();
	}
}

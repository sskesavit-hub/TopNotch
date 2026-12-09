using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Microsoft.Web.WebView2.Core;
using N;
using NotchPixel.Scene;
using NotchPixel.Services;
using Q;
using QRCoder;
using SkiaSharp;
using Vortice.DirectComposition;
using W;
using X;
using Z;
using k;

namespace B;

internal sealed class BN : IDisposable
{
	private sealed class o(byte[] P_0, Stream P_1) : Stream
	{
		[CompilerGenerated]
		private byte[] RKW = P_0;

		[CompilerGenerated]
		private Stream RKk = P_1;

		private int RKB;

		public override int Read(byte[] P_0, int P_1, int P_2)
		{
			if (RKB < RKW.Length)
			{
				int num = Math.Min(P_2, RKW.Length - RKB);
				Array.Copy(RKW, RKB, P_0, P_1, num);
				RKB += num;
				return num;
			}
			return RKk.Read(P_0, P_1, P_2);
		}

		public override bool CanRead => true;

		public override bool CanSeek => false;

		public override bool CanWrite => false;

		public override long Length => throw new NotSupportedException();

		public override long Position
		{
			get => throw new NotSupportedException();
			set => throw new NotSupportedException();
		}

		public override void Flush()
		{
		}

		public override long Seek(long P_0, SeekOrigin P_1)
		{
			throw new NotSupportedException();
		}

		public override void SetLength(long P_0)
		{
			throw new NotSupportedException();
		}

		public override void Write(byte[] P_0, int P_1, int P_2)
		{
			throw new NotSupportedException();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class v
	{
		public static readonly v RKX = new v();

		public static Func<BU, QJ> RKZ;

		public static Func<NetworkInterface, int> RKN;

		public static Func<GatewayIPAddressInformation, bool> RKl;

		public static Func<UnicastIPAddressInformation, bool> RKC;

		public static Func<IReadOnlyList<BU>> RKM;

		public static Func<Qm> RKD;

		internal QJ o(BU P_0)
		{
			return new QJ(P_0.R(), P_0.E() ? 0 : R__dup100698(P_0.v()), P_0.E());
		}

		internal int o(NetworkInterface P_0)
		{
			return BN.o__dup100687(P_0) ? 1 : 0;
		}

		internal bool o(GatewayIPAddressInformation P_0)
		{
			return P_0.Address.AddressFamily == AddressFamily.InterNetwork;
		}

		internal bool o(UnicastIPAddressInformation P_0)
		{
			return P_0.Address.AddressFamily == AddressFamily.InterNetwork;
		}

		internal IReadOnlyList<BU> o()
		{
			return Array.Empty<BU>();
		}

		internal Qm v__dup100725()
		{
			return Qm.CR;
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public BN RKF;

		public IPAddress RKx;

		public TcpListener RKp;

		internal Task? o()
		{
			return RKF.o__dup100676(RKp);
		}

		internal void v()
		{
			if (!Q__dup100703(RKx))
			{
				return;
			}
			lock (RKF.vkb)
			{
				if (!RKF.o__dup100668() || RKF.vkn != RKp)
				{
					return;
				}
				RKF.v__dup100689(true);
			}
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vur());
			RKF.vBB?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public TcpClient RKg;

		public BN RKa;

		internal void o()
		{
			try
			{
				RKa.o__dup100677(RKg);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuT() + ex.Message);
			}
			finally
			{
				RKg.Dispose();
				RKa.vkj.Release();
			}
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public List<string> RKe;

		internal Stream? o(string P_0)
		{
			string text = Q__dup100702(Path.Combine(k(), P_0));
			RKe.Add(text);
			return new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536);
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public IPAddress RKt;

		public Func<UnicastIPAddressInformation, bool> RKw;

		internal bool o(NetworkInterface P_0)
		{
			return P_0.GetIPProperties().UnicastAddresses.Any((UnicastIPAddressInformation unicastIPAddressInformation) => unicastIPAddressInformation.Address.Equals(RKt));
		}

		internal bool o(UnicastIPAddressInformation P_0)
		{
			return P_0.Address.Equals(RKt);
		}
	}

	private const long vkL = 4294967296L;

	private const long vky = 17179869184L;

	private const int vkr = 65536;

	private const int vkT = 6;

	private static readonly TimeSpan vkq = TimeSpan.FromMinutes(10L);

	private static readonly TimeSpan vki = TimeSpan.FromSeconds(15L);

	private readonly object vkb = new object();

	private readonly SemaphoreSlim vkj = new SemaphoreSlim(6, 6);

	private TcpListener? vkn;

	private string vkJ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private long vkm;

	private Func<IReadOnlyList<BU>> vkz = () => Array.Empty<BU>();

	private Func<Qm> vkG = () => Qm.CR;

	[CompilerGenerated]
	private bool vkP;

	[CompilerGenerated]
	private bool vBo;

	[CompilerGenerated]
	private string vBv = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private bool[][] vBR = Array.Empty<bool[]>();

	[CompilerGenerated]
	private int vBQ;

	[CompilerGenerated]
	private int vBE;

	[CompilerGenerated]
	private Action<string>? vBW;

	[CompilerGenerated]
	private Action<string>? vBk;

	[CompilerGenerated]
	private Action? vBB;

	[SpecialName]
	[CompilerGenerated]
	public bool o__dup100668()
	{
		return vkP;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100669(bool P_0)
	{
		vkP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v__dup100688()
	{
		return vBo;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup100689(bool P_0)
	{
		vBo = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R__dup100696()
	{
		return vBv;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100670(string P_0)
	{
		vBv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool[][] Q__dup100700()
	{
		return vBR;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100671(bool[][] P_0)
	{
		vBR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int E__dup100704()
	{
		return vBQ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100672(int P_0)
	{
		vBQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int W__dup100706()
	{
		return vBE;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v__dup100690(int P_0)
	{
		vBE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100673(Action<string>? value)
	{
		Action<string> action = vBW;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vBW, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100691(Action<string>? value)
	{
		Action<string> action = vBW;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vBW, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup100697(Action<string>? value)
	{
		Action<string> action = vBk;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vBk, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q__dup100701(Action<string>? value)
	{
		Action<string> action = vBk;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vBk, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100674(Action? P_0)
	{
		Action action = vBB;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vBB, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100692(Action? P_0)
	{
		Action action = vBB;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vBB, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public static string k()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ua(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW());
	}

	public bool o__dup100675(Func<IReadOnlyList<BU>> P_0, Func<Qm> P_1)
	{
		lock (vkb)
		{
			if (o__dup100668())
			{
				return true;
			}
			IPAddress RKx = Z();
			if (RKx == null)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ue());
				return false;
			}
			try
			{
				TcpListener RKp = new TcpListener(IPAddress.Any, 0);
				RKp.Start(8);
				vkn = RKp;
				vkz = P_0;
				vkG = P_1;
				vkJ = Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
				int port = ((IPEndPoint)RKp.LocalEndpoint).Port;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wK());
				defaultInterpolatedStringHandler.AppendFormatted(RKx);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
				defaultInterpolatedStringHandler.AppendFormatted(port);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ut());
				defaultInterpolatedStringHandler.AppendFormatted(vkJ);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew());
				o__dup100670(defaultInterpolatedStringHandler.ToStringAndClear());
				o__dup100671(E__dup100705(R__dup100696()));
				int num;
				v__dup100690(num = 0);
				o__dup100672(num);
				vkm = 0L;
				o__dup100669(true);
				v__dup100689(false);
				Task.Run(() => o__dup100676(RKp));
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uw() + R__dup100696());
				Task.Run(() =>
				{
					if (Q__dup100703(RKx))
					{
						lock (vkb)
						{
							if (!o__dup100668() || vkn != RKp)
							{
								return;
							}
							v__dup100689(true);
						}
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vur());
						vBB?.Invoke();
					}
				});
				return true;
			}
			catch (SocketException ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uf() + ex.Message);
				return false;
			}
		}
	}

	public void B()
	{
		lock (vkb)
		{
			if (o__dup100668())
			{
				o__dup100669(false);
				o__dup100670(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				o__dup100671(Array.Empty<bool[]>());
				vkJ = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				try
				{
					vkn?.Stop();
				}
				catch (SocketException)
				{
				}
				vkn = null;
			}
		}
	}

	private async Task o__dup100676(TcpListener P_0)
	{
		while (true)
		{
			TcpClient RKg;
			try
			{
				RKg = await P_0.AcceptTcpClientAsync();
			}
			catch (Exception ex) when ((ex is SocketException || ex is ObjectDisposedException || ex is InvalidOperationException) ? true : false)
			{
				break;
			}
			if (!vkj.Wait(0))
			{
				RKg.Dispose();
				continue;
			}
			Task.Run(() =>
			{
				try
				{
					o__dup100677(RKg);
				}
				catch (Exception ex2)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuT() + ex2.Message);
				}
				finally
				{
					RKg.Dispose();
					vkj.Release();
				}
			});
		}
	}

	private void o__dup100677(TcpClient P_0)
	{
		P_0.SendTimeout = (int)vkq.TotalMilliseconds;
		using NetworkStream networkStream = P_0.GetStream();
		networkStream.ReadTimeout = (int)vki.TotalMilliseconds;
		QS qS = o__dup100683(networkStream, out byte[] array);
		if ((object)qS == null)
		{
			o__dup100684(networkStream, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uA());
			return;
		}
		networkStream.ReadTimeout = (int)vkq.TotalMilliseconds;
		if (!o__dup100678(qS.R(), out string text))
		{
			o__dup100684(networkStream, 404, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ud());
			return;
		}
		o o2 = new o(array, networkStream);
		(string, string) tuple = (qS.v(), text);
		var (text2, _) = tuple;
		if (!(text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uO()))
		{
			if (text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uH())
			{
				string item = tuple.Item2;
				if (item == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uc())
				{
					o__dup100681(networkStream, qS, o2);
					return;
				}
				if (item == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uh())
				{
					v__dup100694(networkStream, qS, o2);
					return;
				}
			}
		}
		else
		{
			string item = tuple.Item2;
			if (item == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())
			{
				o__dup100685(networkStream, v__dup100693(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
				return;
			}
			if (text.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uI(), StringComparison.Ordinal) && int.TryParse(text.Substring(2), out var result))
			{
				o__dup100680(networkStream, result, qS.v() == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uu());
				return;
			}
			if (item == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uU())
			{
				o__dup100679(networkStream);
				return;
			}
		}
		o__dup100684(networkStream, 404, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ud());
	}

	private bool o__dup100678(string P_0, out string P_1)
	{
		P_1 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		string text = vkJ;
		if (text.Length == 0 || !P_0.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ut(), StringComparison.Ordinal))
		{
			return false;
		}
		int num = P_0.IndexOf('/', 3);
		if (num < 0)
		{
			return false;
		}
		byte[] bytes = Encoding.ASCII.GetBytes(P_0.Substring(3, num - 3));
		byte[] bytes2 = Encoding.ASCII.GetBytes(text);
		if (bytes.Length != bytes2.Length || !CryptographicOperations.FixedTimeEquals(bytes, bytes2))
		{
			return false;
		}
		P_1 = P_0.Substring(num + 1);
		return true;
	}

	private string v__dup100693(string P_0 = "")
	{
		Qm extras;
		try
		{
			extras = vkG();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uS() + ex.Message);
			extras = Qm.CR;
		}
		return Qz.o__dup656(X(), P_0, extras);
	}

	private void o__dup100679(Stream P_0)
	{
		Qm qm;
		try
		{
			qm = vkG();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uS() + ex.Message);
			qm = Qm.CR;
		}
		P_0.Write(QK.o(200, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uK(), Encoding.UTF8.GetBytes(Qz.o__dup661(qm.QdB)), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
	}

	private IReadOnlyList<QJ> X()
	{
		return (from P_0 in vkz()
			select new QJ(P_0.R(), P_0.E() ? 0 : R__dup100698(P_0.v()), P_0.E())).ToArray();
	}

	private static long R__dup100698(string P_0)
	{
		try
		{
			return new FileInfo(P_0).Length;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return 0L;
		}
	}

	private void o__dup100680(NetworkStream P_0, int P_1, bool P_2)
	{
		IReadOnlyList<BU> readOnlyList = vkz();
		if (P_1 < 0 || P_1 >= readOnlyList.Count || readOnlyList[P_1].E())
		{
			o__dup100684(P_0, 404, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uV());
			return;
		}
		BU bU = readOnlyList[P_1];
		FileStream fileStream;
		try
		{
			fileStream = new FileStream(bU.v(), FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			o__dup100684(P_0, 404, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.us());
			return;
		}
		using (fileStream)
		{
			string value = Uri.EscapeDataString(bU.R());
			Encoding aSCII = Encoding.ASCII;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(173, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uY());
			defaultInterpolatedStringHandler.AppendFormatted(fileStream.Length);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fd());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uL());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uy());
			byte[] bytes = aSCII.GetBytes(defaultInterpolatedStringHandler.ToStringAndClear());
			P_0.Write(bytes);
			if (!P_2)
			{
				fileStream.CopyTo(P_0);
			}
		}
		lock (vkb)
		{
			int num = E__dup100704();
			o__dup100672(num + 1);
		}
		vBB?.Invoke();
	}

	private void o__dup100681(NetworkStream P_0, QS P_1, Stream P_2)
	{
		string text = P_1.B();
		if (text == null)
		{
			o__dup100684(P_0, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ur());
			return;
		}
		long num = Math.Min(4294967296L, 17179869184L - Interlocked.Read(in vkm));
		if (num <= 0 || P_1.W() > num + 65536)
		{
			o__dup100684(P_0, 413, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uT());
			return;
		}
		Directory.CreateDirectory(k());
		List<string> RKe = new List<string>();
		try
		{
			QV.o__dup543(P_2, text, (string path) =>
			{
				string text3 = Q__dup100702(Path.Combine(k(), path));
				RKe.Add(text3);
				return new FileStream(text3, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536);
			}, num);
		}
		catch (InvalidDataException ex)
		{
			o__dup100682(RKe);
			o__dup100684(P_0, ex.Message.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uq()) ? 413 : 400, ex.Message);
			return;
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is SocketException || ex2 is ObjectDisposedException || ex2 is UnauthorizedAccessException) ? true : false)
		{
			o__dup100682(RKe);
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ui() + ex2.Message);
			return;
		}
		Interlocked.Add(ref vkm, Math.Max(0L, P_1.W()));
		lock (vkb)
		{
			v__dup100690(W__dup100706() + RKe.Count);
		}
		foreach (string item in RKe)
		{
			vBW?.Invoke(item);
		}
		vBB?.Invoke();
		string text2;
		if (RKe.Count != 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ub());
			defaultInterpolatedStringHandler.AppendFormatted(RKe.Count);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uj());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.un();
		}
		o__dup100685(P_0, v__dup100693(text2));
	}

	private static void o__dup100682(IEnumerable<string> P_0)
	{
		foreach (string item in P_0)
		{
			try
			{
				File.Delete(item);
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uJ() + ex.Message);
			}
		}
	}

	private void v__dup100694(NetworkStream P_0, QS P_1, Stream P_2)
	{
		if (P_1.W() <= 0 || P_1.W() > 65536)
		{
			o__dup100684(P_0, 413, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.um());
			return;
		}
		byte[] array = new byte[P_1.W()];
		int i;
		int num;
		for (i = 0; i < array.Length; i += num)
		{
			num = P_2.Read(array, i, array.Length - i);
			if (num <= 0)
			{
				break;
			}
		}
		string text = (QK.v(Encoding.UTF8.GetString(array, 0, i)).TryGetValue(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uh(), out string value) ? value.Trim() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		if (text.Length == 0)
		{
			o__dup100685(P_0, v__dup100693(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			return;
		}
		vBk?.Invoke(text);
		o__dup100685(P_0, v__dup100693(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uz()));
	}

	private static string Q__dup100702(string P_0)
	{
		if (!File.Exists(P_0))
		{
			return P_0;
		}
		string directoryName = Path.GetDirectoryName(P_0);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(P_0);
		string extension = Path.GetExtension(P_0);
		int num = 2;
		string text;
		while (true)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendFormatted(fileNameWithoutExtension);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			defaultInterpolatedStringHandler.AppendFormatted(extension);
			text = Path.Combine(directoryName, defaultInterpolatedStringHandler.ToStringAndClear());
			if (!File.Exists(text))
			{
				break;
			}
			num++;
		}
		return text;
	}

	private static QS? o__dup100683(NetworkStream P_0, out byte[] P_1)
	{
		byte[] array = new byte[16384];
		int num = 0;
		P_1 = Array.Empty<byte>();
		while (num < array.Length)
		{
			int num2 = P_0.Read(array, num, array.Length - num);
			if (num2 <= 0)
			{
				return null;
			}
			num += num2;
			int num3 = ((ReadOnlySpan<byte>)array.AsSpan(0, num)).IndexOf((ReadOnlySpan<byte>)QK.NG);
			if (num3 >= 0)
			{
				int num4 = num3 + QK.NG.Length;
				P_1 = array[num4..num];
				return QK.o(Encoding.UTF8.GetString(array, 0, num3));
			}
		}
		return null;
	}

	private static void o__dup100684(Stream P_0, int P_1, string P_2)
	{
		P_0.Write(QK.o(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uG(), Encoding.UTF8.GetBytes(P_2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw()), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
	}

	private static void o__dup100685(Stream P_0, string P_1)
	{
		P_0.Write(QK.o(200, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.uP(), Encoding.UTF8.GetBytes(P_1), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
	}

	internal static IPAddress? Z()
	{
		try
		{
			using Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
			socket.Connect(new IPEndPoint(IPAddress.Parse(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.So()), 9));
			if (socket.LocalEndPoint is IPEndPoint iPEndPoint && o__dup100686(iPEndPoint.Address) && R__dup100699(iPEndPoint.Address))
			{
				return iPEndPoint.Address;
			}
		}
		catch (SocketException)
		{
		}
		try
		{
			foreach (NetworkInterface item in from P_0 in NetworkInterface.GetAllNetworkInterfaces()
				orderby o__dup100687(P_0) ? 1 : 0
				select P_0)
			{
				if (item.OperationalStatus != OperationalStatus.Up)
				{
					continue;
				}
				NetworkInterfaceType networkInterfaceType = item.NetworkInterfaceType;
				if ((networkInterfaceType == NetworkInterfaceType.Loopback || networkInterfaceType == NetworkInterfaceType.Tunnel) ? true : false)
				{
					continue;
				}
				IPInterfaceProperties iPProperties = item.GetIPProperties();
				if (iPProperties.GatewayAddresses.Any((GatewayIPAddressInformation P_0) => P_0.Address.AddressFamily == AddressFamily.InterNetwork))
				{
					UnicastIPAddressInformation unicastIPAddressInformation = iPProperties.UnicastAddresses.FirstOrDefault((UnicastIPAddressInformation P_0) => P_0.Address.AddressFamily == AddressFamily.InterNetwork);
					if (unicastIPAddressInformation != null)
					{
						return unicastIPAddressInformation.Address;
					}
				}
			}
		}
		catch (NetworkInformationException ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sv() + ex2.Message);
		}
		return null;
	}

	private static bool o__dup100686(IPAddress P_0)
	{
		byte[] addressBytes = P_0.GetAddressBytes();
		if (addressBytes[0] != 10 && (addressBytes[0] != 172 || addressBytes[1] < 16 || addressBytes[1] > 31) && (addressBytes[0] != 192 || addressBytes[1] != 168))
		{
			if (addressBytes[0] == 169)
			{
				return addressBytes[1] == 254;
			}
			return false;
		}
		return true;
	}

	private static bool o__dup100687(NetworkInterface P_0)
	{
		string text = (P_0.Description + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + P_0.Name).ToLowerInvariant();
		if (!text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SR()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SQ()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SE()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SW()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sk()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SB()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SX()) && !text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SZ()))
		{
			return text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SN());
		}
		return true;
	}

	private static NetworkInterface? v__dup100695(IPAddress P_0)
	{
		try
		{
			return NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault((NetworkInterface networkInterface) => networkInterface.GetIPProperties().UnicastAddresses.Any((UnicastIPAddressInformation unicastIPAddressInformation) => unicastIPAddressInformation.Address.Equals(P_0)));
		}
		catch (NetworkInformationException)
		{
			return null;
		}
	}

	private static bool R__dup100699(IPAddress P_0)
	{
		NetworkInterface networkInterface = v__dup100695(P_0);
		if (networkInterface != null)
		{
			return !o__dup100687(networkInterface);
		}
		return false;
	}

	internal static bool Q__dup100703(IPAddress P_0)
	{
		try
		{
			int? num = v__dup100695(P_0)?.GetIPProperties().GetIPv4Properties()?.Index;
			if (!num.HasValue)
			{
				return false;
			}
			using ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sl(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SC());
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				using (item)
				{
					if (Convert.ToInt32(item[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SM()]) == num && Convert.ToInt32(item[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SD()]) == 0)
					{
						return true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.SF() + ex.Message);
		}
		return false;
	}

	public static Xf N()
	{
		return new Xf(true, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sx(), E__dup100705(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Sx()), 0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	internal static bool[][] E__dup100705(string P_0)
	{
		using QRCodeGenerator qRCodeGenerator = new QRCodeGenerator();
		using QRCodeData qRCodeData = qRCodeGenerator.CreateQrCode(P_0, QRCodeGenerator.ECCLevel.L);
		int count = qRCodeData.ModuleMatrix.Count;
		bool[][] array = new bool[count][];
		for (int i = 0; i < count; i++)
		{
			array[i] = new bool[count];
			for (int j = 0; j < count; j++)
			{
				array[i][j] = qRCodeData.ModuleMatrix[i][j];
			}
		}
		return array;
	}

	public void Dispose()
	{
		B();
		vkj.Dispose();
	}
}
internal sealed class Bn
{
	private enum Part
	{
		None,
		Grip,
		Back,
		Address,
		Video,
		Pin,
		Hide,
		Stop,
		Page,
		Extensions,
		PinnedExtension
	}

	private  struct v(SKRect P_0, SKRect P_1, SKRect P_2, SKRect P_3, SKRect P_4, SKRect P_5, SKRect P_6, SKRect P_7, float P_8, float P_9, float P_10, float P_11, SKRect P_12, SKRect[] P_13) : IEquatable<v>
	{
		[CompilerGenerated]
		private  SKRect RqF = P_0;

		[CompilerGenerated]
		private  SKRect Rqx = P_1;

		[CompilerGenerated]
		private  SKRect Rqp = P_2;

		[CompilerGenerated]
		private  SKRect Rqg = P_3;

		[CompilerGenerated]
		private  SKRect Rqa = P_4;

		[CompilerGenerated]
		private  SKRect Rqe = P_5;

		[CompilerGenerated]
		private  SKRect Rqt = P_6;

		[CompilerGenerated]
		private  SKRect Rqw = P_7;

		[CompilerGenerated]
		private  float Rqf = P_8;

		[CompilerGenerated]
		private  float RqA = P_9;

		[CompilerGenerated]
		private  float Rqd = P_10;

		[CompilerGenerated]
		private  float RqO = P_11;

		[CompilerGenerated]
		private  SKRect RqH = P_12;

		[CompilerGenerated]
		private  SKRect[] RqU = P_13;

		[SpecialName]
		[CompilerGenerated]
		public SKRect o()
		{
			return RqF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKRect P_0)
		{
			RqF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect v__dup101212()
		{
			return Rqx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup101213(SKRect P_0)
		{
			Rqx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect R()
		{
			return Rqp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(SKRect P_0)
		{
			Rqp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect Q()
		{
			return Rqg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(SKRect P_0)
		{
			Rqg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect E()
		{
			return Rqa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void E(SKRect P_0)
		{
			Rqa = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect W()
		{
			return Rqe;
		}

		[SpecialName]
		[CompilerGenerated]
		public void W(SKRect P_0)
		{
			Rqe = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect k()
		{
			return Rqt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void k(SKRect P_0)
		{
			Rqt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect B()
		{
			return Rqw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void B(SKRect P_0)
		{
			Rqw = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float X()
		{
			return Rqf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(float P_0)
		{
			Rqf = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float Z()
		{
			return RqA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v__dup101214(float P_0)
		{
			RqA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float N()
		{
			return Rqd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void R(float P_0)
		{
			Rqd = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float l()
		{
			return RqO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(float P_0)
		{
			RqO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect C()
		{
			return RqH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void X(SKRect P_0)
		{
			RqH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SKRect[] M()
		{
			return RqU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(SKRect[] P_0)
		{
			RqU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVX());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVZ());
			P_0.Append(o().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVN());
			P_0.Append(v__dup101212().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVl());
			P_0.Append(R().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVC());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVM());
			P_0.Append(E().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVD());
			P_0.Append(W().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVF());
			P_0.Append(k().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVx());
			P_0.Append(B().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVp());
			P_0.Append(X().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVg());
			P_0.Append(Z().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVa());
			P_0.Append(N().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBJ());
			P_0.Append(l().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVe());
			P_0.Append(C().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVt());
			P_0.Append(M());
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
			return ((((((((((((EqualityComparer<SKRect>.Default.GetHashCode(RqF) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqx)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqp)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqg)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqa)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqe)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqt)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(Rqw)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rqf)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RqA)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(Rqd)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(RqO)) * -1521134295 + EqualityComparer<SKRect>.Default.GetHashCode(RqH)) * -1521134295 + EqualityComparer<SKRect[]>.Default.GetHashCode(RqU);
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
			if (EqualityComparer<SKRect>.Default.Equals(RqF, P_0.RqF) && EqualityComparer<SKRect>.Default.Equals(Rqx, P_0.Rqx) && EqualityComparer<SKRect>.Default.Equals(Rqp, P_0.Rqp) && EqualityComparer<SKRect>.Default.Equals(Rqg, P_0.Rqg) && EqualityComparer<SKRect>.Default.Equals(Rqa, P_0.Rqa) && EqualityComparer<SKRect>.Default.Equals(Rqe, P_0.Rqe) && EqualityComparer<SKRect>.Default.Equals(Rqt, P_0.Rqt) && EqualityComparer<SKRect>.Default.Equals(Rqw, P_0.Rqw) && EqualityComparer<float>.Default.Equals(Rqf, P_0.Rqf) && EqualityComparer<float>.Default.Equals(RqA, P_0.RqA) && EqualityComparer<float>.Default.Equals(Rqd, P_0.Rqd) && EqualityComparer<float>.Default.Equals(RqO, P_0.RqO) && EqualityComparer<SKRect>.Default.Equals(RqH, P_0.RqH))
			{
				return EqualityComparer<SKRect[]>.Default.Equals(RqU, P_0.RqU);
			}
			return false;
		}

		[CompilerGenerated]
		public void o(out SKRect P_0, out SKRect P_1, out SKRect P_2, out SKRect P_3, out SKRect P_4, out SKRect P_5, out SKRect P_6, out SKRect P_7, out float P_8, out float P_9, out float P_10, out float P_11, out SKRect P_12, out SKRect[] P_13)
		{
			P_0 = o();
			P_1 = v__dup101212();
			P_2 = R();
			P_3 = Q();
			P_4 = E();
			P_5 = W();
			P_6 = k();
			P_7 = B();
			P_8 = X();
			P_9 = Z();
			P_10 = N();
			P_11 = l();
			P_12 = C();
			P_13 = M();
		}
	}

	private sealed class R : IEquatable<R>
	{
		[CompilerGenerated]
		private  QE Rqc;

		[CompilerGenerated]
		private  string Rqh;

		[CompilerGenerated]
		private readonly string? RqI;

		[CompilerGenerated]
		private readonly string? Rqu;

		[CompilerGenerated]
		private readonly SKImage? RqS;

		[CompilerGenerated]
		private  string RqK;

		[CompilerGenerated]
		private Type Qcx
		{
			[CompilerGenerated]
			get
			{
				return typeof(R);
			}
		}

		public string? Qcp
		{
			[CompilerGenerated]
			get
			{
				return RqI;
			}
			[CompilerGenerated]
			init
			{
				RqI = value;
			}
		}

		public string? Qcg
		{
			[CompilerGenerated]
			get
			{
				return Rqu;
			}
			[CompilerGenerated]
			init
			{
				Rqu = value;
			}
		}

		public SKImage? Qca
		{
			[CompilerGenerated]
			get
			{
				return RqS;
			}
			[CompilerGenerated]
			init
			{
				RqS = value;
			}
		}

		public R(QE P_0, string P_1, string? Popup, string? Options, SKImage? Icon, string P_5)
		{
			Rqc = P_0;
			Rqh = P_1;
			RqI = Popup;
			Rqu = Options;
			RqS = Icon;
			RqK = P_5;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public QE v()
		{
			return Rqc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(QE P_0)
		{
			Rqc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string R__dup101272()
		{
			return Rqh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(string P_0)
		{
			Rqh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string k()
		{
			return RqK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q(string P_0)
		{
			RqK = P_0;
		}

		public string E(string P_0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVw() + R__dup101272() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew() + P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVf());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVA());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVd());
			P_0.Append((object?)R__dup101272());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVO());
			P_0.Append((object?)Qcp);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVH());
			P_0.Append((object?)Qcg);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nr());
			P_0.Append(Qca);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVU());
			P_0.Append((object?)k());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(R? P_0, R? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(R? P_0, R? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(Qcx) * -1521134295 + EqualityComparer<QE>.Default.GetHashCode(Rqc)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Rqh)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RqI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Rqu)) * -1521134295 + EqualityComparer<SKImage>.Default.GetHashCode(RqS)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RqK);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as R);
		}

		[CompilerGenerated]
		public bool Equals(R? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qcx == P_0.Qcx && EqualityComparer<QE>.Default.Equals(Rqc, P_0.Rqc) && EqualityComparer<string>.Default.Equals(Rqh, P_0.Rqh) && EqualityComparer<string>.Default.Equals(RqI, P_0.RqI) && EqualityComparer<string>.Default.Equals(Rqu, P_0.Rqu) && EqualityComparer<SKImage>.Default.Equals(RqS, P_0.RqS))
				{
					return EqualityComparer<string>.Default.Equals(RqK, P_0.RqK);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public R B()
		{
			return new R(this);
		}

		[CompilerGenerated]
		private R(R P_0)
		{
			Rqc = P_0.Rqc;
			Rqh = P_0.Rqh;
			RqI = P_0.RqI;
			Rqu = P_0.Rqu;
			RqS = P_0.RqS;
			RqK = P_0.RqK;
		}

		[CompilerGenerated]
		public void o(out QE P_0, out string P_1, out string? Popup, out string? Options, out SKImage? Icon, out string P_5)
		{
			P_0 = v();
			P_1 = R__dup101272();
			Popup = Qcp;
			Options = Qcg;
			Icon = Qca;
			P_5 = k();
		}
	}

	private sealed class Q : IEquatable<Q>
	{
		[CompilerGenerated]
		private  CoreWebView2CompositionController RqV;

		[CompilerGenerated]
		private  IDCompositionVisual2 Rqs;

		[CompilerGenerated]
		private  object RqY;

		[CompilerGenerated]
		private readonly CoreWebView2 RqL;

		[CompilerGenerated]
		private Type Qce
		{
			[CompilerGenerated]
			get
			{
				return typeof(Q);
			}
		}

		public Q(CoreWebView2CompositionController P_0, IDCompositionVisual2 P_1, object P_2)
		{
			RqV = P_0;
			Rqs = P_1;
			RqY = P_2;
			RqL = P_0.CoreWebView2;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public CoreWebView2CompositionController v()
		{
			return RqV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(CoreWebView2CompositionController P_0)
		{
			RqV = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public IDCompositionVisual2 R()
		{
			return Rqs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(IDCompositionVisual2 P_0)
		{
			Rqs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public object Q__dup101273()
		{
			return RqY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o(object P_0)
		{
			RqY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public CoreWebView2 E()
		{
			return RqL;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVc());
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
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVh());
			P_0.Append(v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVI());
			P_0.Append(R());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVu());
			P_0.Append(Q__dup101273());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVS());
			P_0.Append(E());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Q? P_0, Q? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Q? P_0, Q? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(Qce) * -1521134295 + EqualityComparer<CoreWebView2CompositionController>.Default.GetHashCode(RqV)) * -1521134295 + EqualityComparer<IDCompositionVisual2>.Default.GetHashCode(Rqs)) * -1521134295 + EqualityComparer<object>.Default.GetHashCode(RqY)) * -1521134295 + EqualityComparer<CoreWebView2>.Default.GetHashCode(RqL);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Q);
		}

		[CompilerGenerated]
		public bool Equals(Q? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && Qce == P_0.Qce && EqualityComparer<CoreWebView2CompositionController>.Default.Equals(RqV, P_0.RqV) && EqualityComparer<IDCompositionVisual2>.Default.Equals(Rqs, P_0.Rqs) && EqualityComparer<object>.Default.Equals(RqY, P_0.RqY))
				{
					return EqualityComparer<CoreWebView2>.Default.Equals(RqL, P_0.RqL);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Q W()
		{
			return new Q(this);
		}

		[CompilerGenerated]
		private Q(Q P_0)
		{
			RqV = P_0.RqV;
			Rqs = P_0.Rqs;
			RqY = P_0.RqY;
			RqL = P_0.RqL;
		}

		[CompilerGenerated]
		public void o(out CoreWebView2CompositionController P_0, out IDCompositionVisual2 P_1, out object P_2)
		{
			P_0 = v();
			P_1 = R();
			P_2 = Q__dup101273();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class E
	{
		public static readonly E Rqy = new E();

		public static Action Rqr;

		public static Func<CoreWebView2BrowserExtension, string> RqT;

		public static Func<string, bool> Rqq;

		public static Func<Zu, Zc> Rqi;

		public static Func<R, bool> Rqb;

		public static Func<QE, bool> Rqj;

		internal void o()
		{
		}

		internal string o(CoreWebView2BrowserExtension P_0)
		{
			return P_0.Id;
		}

		internal bool o(string P_0)
		{
			return P_0 != null;
		}

		internal Zc o(Zu P_0)
		{
			return P_0.vrz;
		}

		internal bool o(R P_0)
		{
			if (P_0.v().W())
			{
				return P_0.v().E();
			}
			return false;
		}

		internal bool o(QE P_0)
		{
			if (P_0.W())
			{
				return P_0.E();
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public Bn Rqn;

		public bool RqJ;

		public double Rqm;

		internal void o()
		{
			Rqn.vFg = RqJ;
			Rqn.vFa = Rqm;
			Rqn.a__dup101195();
			Rqn.E__dup101178();
		}
	}

	[CompilerGenerated]
	private sealed class k
	{
		public Bn Rqz;

		public BJ RqG;

		public Zc RqP;

		internal void o()
		{
			try
			{
				Rqz.H();
				bool flag = Rqz.vDm == RqG.v();
				Rqz.vDm = RqG.v();
				Rqz.vDz = RqG;
				Rqz.vFZ = RqP;
				Rqz.v__dup101156(RqP);
				bool vFE = Rqz.vFE;
				bool flag2 = !Rqz.vDK.E() && !vFE;
				if (flag2)
				{
					Action Rio = null;
					Rio = () =>
					{
						if ((object)Rqz.vFQ == Rio)
						{
							Rqz.vFQ = null;
						}
						if (Rqz.vFR && Rqz.vDK != null)
						{
							Rqz.vDK.o(true, !Rqz.vFE);
							if (!Rqz.vFE)
							{
								if (Rqz.vDm == vDU.v())
								{
									Rqz.o(true);
								}
								else
								{
									Rqz.N__dup101187();
								}
							}
							Rqz.E__dup101178();
						}
					};
					Rqz.vFQ = Rio;
					XV.o__dup102407(Rqz.w(), Rqz.f(), Rio);
				}
				else
				{
					Rqz.vDK.o(true, !vFE);
				}
				if (Rqz.vDs != null)
				{
					Rqz.vDs.IsVisible = true;
				}
				if ((object)Rqz.vxQ != null)
				{
					Rqz.vxQ.v().IsVisible = true;
				}
				Rqz.vFR = true;
				Rqz.a__dup101195();
				if (Rqz.vDs == null)
				{
					if (Rqz.vDi == null)
					{
						Rqz.vDi = Rqz.o(RqG.Q());
					}
				}
				else if (!flag)
				{
					Rqz.vQ();
					Rqz.vDY.Navigate(RqG.Q());
				}
				if (!vFE && !flag2)
				{
					if (RqG.v() == vDU.v())
					{
						Rqz.o(true);
					}
					else
					{
						Rqz.N__dup101187();
					}
				}
				Rqz.E__dup101178();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVK() + ex.Message);
				Rqz.vFR = false;
			}
			Rqz.vFC?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class B
	{
		public Action Rio;

		public k Riv;

		internal void o()
		{
			if ((object)Riv.Rqz.vFQ == Rio)
			{
				Riv.Rqz.vFQ = null;
			}
			if (!Riv.Rqz.vFR || Riv.Rqz.vDK == null)
			{
				return;
			}
			Riv.Rqz.vDK.o(true, !Riv.Rqz.vFE);
			if (!Riv.Rqz.vFE)
			{
				if (Riv.Rqz.vDm == vDU.v())
				{
					Riv.Rqz.o(true);
				}
				else
				{
					Riv.Rqz.N__dup101187();
				}
			}
			Riv.Rqz.E__dup101178();
		}
	}

	[CompilerGenerated]
	private sealed class X
	{
		public Bn RiR;

		public BJ RiQ;

		public Zc RiE;

		public int RiW;

		public Action Rik;

		internal void o(object? P_0)
		{
			Nl.o__dup100519(() =>
			{
				RiR.o(RiQ, RiE, 1.0);
				if (!RiR.vFR)
				{
					RiR.o(RiQ, RiE, RiW + 1);
				}
			});
		}

		internal void o()
		{
			RiR.o(RiQ, RiE, 1.0);
			if (!RiR.vFR)
			{
				RiR.o(RiQ, RiE, RiW + 1);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Z
	{
		public int RiB;

		public CoreWebView2 RiX;

		public Bn RiZ;

		internal void o(object? _, CoreWebView2ProcessFailedEventArgs P_1)
		{
			RiZ.o(P_1, RiB);
		}

		internal void o(object? _, CoreWebView2SourceChangedEventArgs P_1)
		{
			RiZ.vDq = RiX.Source.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVV(), StringComparison.OrdinalIgnoreCase);
			RiZ.vFl = (Uri.TryCreate(RiX.Source, UriKind.Absolute, out Uri result) ? result.Host : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			if (!RiZ.vDl && (object)RiZ.vxQ == null)
			{
				RiZ.vDN = (RiZ.vDq ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lw()) : RiX.Source);
				RiZ.E__dup101178();
			}
		}

		internal void o(object? _, object P_1)
		{
			RiZ.vFX = RiX.ContainsFullScreenElement;
		}

		internal void o(object? sender, CoreWebView2NavigationCompletedEventArgs P_1)
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			RiX.NavigationCompleted -= o;
			if (RiB == RiZ.vDb)
			{
				RiZ.v__dup101154(RiX);
			}
		}
	}

	[CompilerGenerated]
	private sealed class N
	{
		public int RiN;

		public Bn Ril;

		internal void o()
		{
			if (RiN == Ril.vDb)
			{
				Ril.d();
			}
		}
	}

	[CompilerGenerated]
	private sealed class l
	{
		public Dictionary<string, string> RiC;

		public IReadOnlyList<QE> RiM;

		public Func<string, bool> RiD;

		internal string o(QE P_0)
		{
			return RiC.GetValueOrDefault(P_0.Q());
		}

		internal bool o(string P_0)
		{
			return RiM.All((QE qE) => qE.Q() != P_0);
		}
	}

	[CompilerGenerated]
	private sealed class C
	{
		public string RiF;

		internal bool o(QE P_0)
		{
			return P_0.Q() != RiF;
		}
	}

	[CompilerGenerated]
	private sealed class M
	{
		public Zc Rix;

		internal long o(Zu P_0)
		{
			return Bn.o(P_0.vrz, Rix);
		}
	}

	[CompilerGenerated]
	private sealed class D
	{
		public Zc Rip;

		internal bool o(Zu P_0)
		{
			if (Rip.vrd >= P_0.vrz.vrd - 40 && Rip.vrd < P_0.vrz.vrH - 40 && Rip.vrO >= P_0.vrz.vrO - 10)
			{
				return Rip.vrO < P_0.vrz.vrU - 80;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class F
	{
		public Zc Rig;

		internal bool o(Zu P_0)
		{
			if (P_0.vrm.vrd <= Rig.vrd)
			{
				return Rig.vrd < P_0.vrm.vrH;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class x
	{
		public string Ria;

		public R Rie;

		internal bool o(R P_0)
		{
			return P_0.R__dup101272() == Ria;
		}

		internal QE o(QE P_0)
		{
			if (!(P_0.Q() == Rie.v().Q()))
			{
				return P_0;
			}
			QE qE = P_0.k();
			qE.o(!P_0.E());
			return qE;
		}

		internal QE v(QE P_0)
		{
			if (!(P_0.Q() == Rie.v().Q()))
			{
				return P_0;
			}
			QE qE = P_0.k();
			qE.v(!P_0.W());
			return qE;
		}
	}

	[CompilerGenerated]
	private sealed class p
	{
		public object Rit;

		public Bn Riw;

		internal void o()
		{
			Rit = Riw.P();
		}
	}

	[CompilerGenerated]
	private sealed class g
	{
		public Bn Rif;

		public Q RiA;

		public CoreWebView2 Rid;

		public Action RiO;

		internal void o(object? _, object P_1)
		{
			Rif.l__dup101188();
		}

		internal void v(object? _, object P_1)
		{
			Nl.o__dup100519(() =>
			{
				if ((object)Rif.vxQ == RiA)
				{
					Rif.vQ();
				}
			});
		}

		internal void o()
		{
			if ((object)Rif.vxQ == RiA)
			{
				Rif.vQ();
			}
		}

		internal void o(object? _, CoreWebView2SourceChangedEventArgs P_1)
		{
			if (!Rif.vDl && (object)Rif.vxQ == RiA)
			{
				Rif.vDN = Rid.Source;
				Rif.E__dup101178();
			}
		}

		internal void R(object? _, object P_1)
		{
			Rif.E__dup101178();
		}
	}

	[CompilerGenerated]
	private sealed class a
	{
		public int RiH;

		public Bn RiU;

		public Action Ric;

		internal void o(object? P_0)
		{
			Nl.o__dup100519(() =>
			{
				if (RiH == RiU.vDb && RiU.vFR)
				{
					RiU.E__dup101178();
				}
			});
		}

		internal void o()
		{
			if (RiH == RiU.vDb && RiU.vFR)
			{
				RiU.E__dup101178();
			}
		}
	}

	[CompilerGenerated]
	private sealed class e
	{
		public Bn Rih;

		public int RiI;

		internal void o()
		{
			Rih.vDK.R(RiI);
		}
	}

	private const float vMG = 44f;

	private const float vMP = 8f;

	private const float vDo = 30f;

	private const float vDv = 8f;

	private int vDR = -1;

	private SKFont? vDQ;

	private SKTypeface? vDE;

	private Xo vDW = new Xo();

	private float vDk;

	private readonly SKPaint vDB = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint vDX = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint vDZ = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke,
		StrokeCap = SKStrokeCap.Round,
		StrokeJoin = SKStrokeJoin.Round
	};

	private string vDN = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private bool vDl;

	private bool vDC;

	private long vDM;

	private Part vDD;

	private bool vDF;

	private const int vDx = 4;

	private int vDp;

	private bool vDg;

	private const int vDa = 40;

	private const int vDe = 500;

	private int vDt;

	private Timer? vDw;

	private static readonly SKColor vDf = XE.veu;

	private static readonly SKColor vDA = XE.veS;

	private static readonly SKColor vDd = new SKColor(232, 59, 48);

	private const string vDO = "(()=>{const e=document.activeElement;if(!e)return false;if(e.isContentEditable)return true;const t=e.tagName;return t==='INPUT'||t==='TEXTAREA'||t==='SELECT'||t==='IFRAME';})()";

	public static readonly IReadOnlyList<BJ> vDH = new _003C_003Ez__ReadOnlyArray<BJ>(new BJ[3]
	{
		new BJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
		new BJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lh(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.G(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()),
		new BJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lu(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LK(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o())
	});

	public static readonly BJ vDU = new BJ(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ls(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());

	private const string vDc = "player.notchpixel";

	private const int vDh = 440;

	private const int vDI = 640;

	private const int vDu = 320;

	private const int vDS = 200;

	private Zo? vDK;

	private XS? vDV;

	private CoreWebView2CompositionController? vDs;

	private CoreWebView2? vDY;

	private IDCompositionVisual2? vDL;

	private IDCompositionVisual2? vDy;

	private object? vDr;

	private bool vDT;

	private bool vDq;

	private Task? vDi;

	private int vDb;

	private bool vDj;

	private bool vDn;

	private bool vDJ;

	private string vDm = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private BJ? vDz;

	private Timer? vDG;

	private const int vDP = 12;

	private const int vFo = 500;

	private const uint vFv = 2000u;

	private volatile bool vFR;

	private Action? vFQ;

	private volatile bool vFE;

	private bool vFW;

	private Zc? vFk;

	private bool vFB;

	private bool vFX;

	private Zc vFZ;

	private (int W, int H)? vFN;

	private volatile string vFl = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private Action? vFC;

	[CompilerGenerated]
	private Action<string, string, string>? vFM;

	[CompilerGenerated]
	private Func<string, bool>? vFD;

	private XH vFF = XH.o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ds(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DY());

	private double vFx = 36.0;

	private readonly Xr vFp = new Xr();

	private bool vFg;

	private double vFa = 24.0;

	private volatile bool vFe;

	private int vFt;

	private int vFw;

	private IReadOnlyList<QE> vFf = Array.Empty<QE>();

	private bool vFA;

	private bool vFd;

	private const int vFO = 3;

	private CoreWebView2Environment? vFH;

	private IReadOnlyList<R> vFU = Array.Empty<R>();

	private CoreWebView2CompositionController? vFc;

	private IDCompositionVisual2? vFh;

	private IDCompositionVisual2? vFI;

	private object? vFu;

	private bool vFS;

	private bool vFK;

	private SKRect vFV;

	private string? vFs;

	private SKRect vFY;

	[CompilerGenerated]
	private Action<IReadOnlyList<QE>>? vFL;

	[CompilerGenerated]
	private Action? vFy;

	private Task<CoreWebView2CompositionController?>? vFr;

	private int vFT;

	private const int vFq = 800;

	private const int vFi = 600;

	private const string vFb = "(()=>{const b=document.body;if(!b)return JSON.stringify([0,0]);let r=0,d=0;for(const e of b.querySelectorAll('*')){const x=e.getBoundingClientRect();if(x.width>0&&x.height>0){r=Math.max(r,x.right);d=Math.max(d,x.bottom);}}const s=getComputedStyle(b);r+=parseFloat(s.marginRight||0)+parseFloat(s.paddingRight||0);d+=parseFloat(s.marginBottom||0)+parseFloat(s.paddingBottom||0);return JSON.stringify([Math.ceil(r),Math.ceil(d)]);})()";

	private const string vFj = "<svg width=15 height=15 viewBox='0 0 24 24' fill=none stroke=currentColor stroke-width=1.75 stroke-linecap=round stroke-linejoin=round><path d='M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z'/><circle cx=12 cy=12 r=3/></svg>";

	private const string vFn = "--autoplay-policy=no-user-gesture-required --disable-accelerated-video-decode --disable-direct-composition-video-overlays --disable-features=CalculateNativeWinOcclusion";

	private const string vFJ = "(function(){if(!/(^|\\.)youtube(-nocookie)?\\.com$/.test(location.hostname))return;var heavy=/vp0?9|av01/i;if(window.MediaSource){var mt=MediaSource.isTypeSupported.bind(MediaSource);MediaSource.isTypeSupported=function(t){return heavy.test(t)?false:mt(t);};}var cp=HTMLMediaElement.prototype.canPlayType;HTMLMediaElement.prototype.canPlayType=function(t){return heavy.test(t)?'':cp.call(this,t);};if(navigator.mediaCapabilities){var dc=navigator.mediaCapabilities.decodingInfo.bind(navigator.mediaCapabilities);navigator.mediaCapabilities.decodingInfo=function(c){var t=c&&c.video&&c.video.contentType||'';return heavy.test(t)?Promise.resolve({supported:false,smooth:false,powerEfficient:false}):dc(c);};}})();";

	private const int vFm = 15000;

	private const double vFz = 0.05;

	private const int vFG = 60;

	private const string vFP = "(function(){var v=[...document.querySelectorAll('video')].sort((a,b)=>b.clientWidth*b.clientHeight-a.clientWidth*a.clientHeight)[0];if(!v||v.paused||!v.getVideoPlaybackQuality)return null;var q=v.getVideoPlaybackQuality();return {total:q.totalVideoFrames,dropped:q.droppedVideoFrames,w:v.videoWidth,h:v.videoHeight};})()";

	private Timer? vxo;

	private long vxv = -1L;

	private long vxR;

	private Q? vxQ;

	public Func<string, bool>? QHu
	{
		[CompilerGenerated]
		get
		{
			return vFD;
		}
		[CompilerGenerated]
		set
		{
			vFD = value;
		}
	}

	private CoreWebView2CompositionController? QHS => vxQ?.v() ?? vDs;

	private CoreWebView2? QHK => vxQ?.E() ?? vDY;

	private void o()
	{
		vDW.Dispose();
		vDW = new Xo();
		vDQ?.Dispose();
		vDQ = null;
		if (vDE != null && vDE != BG.o(SKFontStyleWeight.Normal))
		{
			vDE.Dispose();
		}
		vDE = null;
		vDk = 0f;
	}

	[SpecialName]
	private bool v__dup101147()
	{
		if (vDM > 0)
		{
			return true;
		}
		if (vDq)
		{
			return false;
		}
		string text = QHK?.Source;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		try
		{
			Func<string, bool>? func = QHu;
			return func == null || !func(text);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sf() + ex.Message);
			return true;
		}
	}

	[SpecialName]
	private string R__dup101165()
	{
		if (vDM <= 0)
		{
			return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sA());
		}
		return Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sd());
	}

	private v Q__dup101174()
	{
		float num = (float)Y();
		o(num);
		float num2 = vDK?.v() ?? 0;
		float num3 = vDK?.R() ?? 0;
		float num4 = 44f * num;
		float num5 = 8f * num;
		float num6 = 30f * num;
		float num7 = 4f * num;
		float num8 = (num4 - num6) / 2f;
		float num9 = 10f * num;
		SKRect sKRect = SKRect.Create(num9, num8, 14f * num, num6);
		num9 = sKRect.Right + num7;
		SKRect sKRect2 = SKRect.Create(num9, num8, num6, num6);
		num9 = sKRect2.Right + num7;
		SKRect sKRect3 = SKRect.Create(num2 - 10f * num - num6, num8, num6, num6);
		SKRect sKRect4 = SKRect.Create(sKRect3.Left - num7 - num6, num8, num6, num6);
		SKRect sKRect5 = SKRect.Empty;
		float left = sKRect4.Left;
		if (v__dup101147())
		{
			float num10 = 10f * num + 14f * num + 5f * num + vDW.o(R__dup101165(), vDQ) + 12f * num;
			sKRect5 = SKRect.Create(sKRect4.Left - num7 - num10, num8, num10, num6);
			left = sKRect5.Left;
		}
		SKRect sKRect6 = SKRect.Create(left - num7 - num6, num8, num6, num6);
		SKRect sKRect7 = SKRect.Empty;
		SKRect[] array = Array.Empty<SKRect>();
		float left2 = sKRect6.Left;
		if (y())
		{
			sKRect7 = SKRect.Create(sKRect6.Left - num7 - num6, num8, num6, num6);
			left2 = sKRect7.Left;
			int count = r().Count;
			array = new SKRect[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = SKRect.Create(left2 - num7 - num6, num8, num6, num6);
				left2 = array[i].Left;
			}
		}
		float num11 = 26f * num;
		SKRect sKRect8 = new SKRect(num9, (num4 - num11) / 2f, Math.Max(num9 + 20f * num, left2 - num7), (num4 + num11) / 2f);
		SKRect sKRect9 = new SKRect(num5, num4, Math.Max(num5 + 1f, num2 - num5), Math.Max(num4 + 1f, num3 - num5));
		float num12 = (float)vFx * num;
		return new v(sKRect, sKRect2, sKRect8, sKRect6, sKRect5, sKRect4, sKRect3, sKRect9, num12, Math.Max(4f * num, num12 - num5), 6f * num, num, sKRect7, array);
	}

	private void o(float P_0)
	{
		if (vDQ == null || !(Math.Abs(vDk - P_0) < 0.01f))
		{
			o();
			vDk = P_0;
			vDE = BG.v(SKFontStyleWeight.Normal) ?? SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sO(), SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright) ?? SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr());
			vDQ = new SKFont(vDE, 12f * P_0)
			{
				Subpixel = true,
				Edging = SKFontEdging.SubpixelAntialias
			};
		}
	}

	private void E__dup101178()
	{
		if (vDV == null || vDK == null || vDK.v() <= 0 || vDK.R() <= 0 || !vFR || vDg || vDJ)
		{
			return;
		}
		if (vFg)
		{
			a__dup101195();
		}
		vDg = true;
		try
		{
			vDV.v(o);
			vDp = 0;
			vDt = 0;
		}
		catch (TimeoutException ex) when (!vDV.t())
		{
			if (vDt++ == 0)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sH() + ex.Message);
			}
			if (vDt >= 40)
			{
				vDt = 0;
				d();
			}
			else
			{
				W__dup101182();
			}
		}
		catch (Exception ex2)
		{
			if (vDp == 0)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sU() + ex2.Message);
			}
			if (vDV.t() || ex2 is TimeoutException || ++vDp >= 4)
			{
				d();
			}
		}
		finally
		{
			vDg = false;
		}
	}

	private void W__dup101182()
	{
		vDw?.Dispose();
		int RiH = vDb;
		vDw = new Timer(delegate
		{
			Nl.o__dup100519(() =>
			{
				if (RiH == vDb && vFR)
				{
					E__dup101178();
				}
			});
		}, null, 500, -1);
	}

	private void o(SKCanvas P_0)
	{
		v v2 = Q__dup101174();
		o(v2.l());
		P_0.Clear(SKColors.Transparent);
		SKColor color = vFF.R().WithAlpha(byte.MaxValue);
		SKRect sKRect = new SKRect(0f, 0f, vDK.v(), vDK.R());
		using (Xh xh = (vFg ? vFp.v__dup102075() : default(Xh)))
		{
			if (!XC.v(P_0, sKRect, v2.X(), v2.l(), xh.o(), vFF.R(), vFp.Q()))
			{
				vDB.Color = color;
				P_0.DrawRoundRect(new SKRoundRect(sKRect, v2.X()), vDB);
			}
		}
		vDZ.Color = vDf.WithAlpha(26);
		vDZ.StrokeWidth = 1f;
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(new SKRect(0f, 0f, vDK.v(), vDK.R()), -0.5f, -0.5f), v2.X()), vDZ);
		vDB.Color = color;
		SKRoundRect sKRoundRect = new SKRoundRect();
		SKRect rect = v2.B();
		InlineArray4<SKPoint> buffer = default;
		NC.v__dup100016<InlineArray4<SKPoint>, SKPoint>(ref buffer, 0) = new SKPoint(v2.N(), v2.N());
		NC.v__dup100016<InlineArray4<SKPoint>, SKPoint>(ref buffer, 1) = new SKPoint(v2.N(), v2.N());
		NC.v__dup100016<InlineArray4<SKPoint>, SKPoint>(ref buffer, 2) = new SKPoint(v2.Z(), v2.Z());
		NC.v__dup100016<InlineArray4<SKPoint>, SKPoint>(ref buffer, 3) = new SKPoint(v2.Z(), v2.Z());
		sKRoundRect.SetRectRadii(rect, NC.o__dup100015<InlineArray4<SKPoint>, SKPoint>(in buffer, 4));
		P_0.DrawRoundRect(sKRoundRect, vDB);
		o(P_0, v2);
		o(P_0, v2.v__dup101212(), Part.Back, v2);
		o(P_0, v2.Q(), Part.Video, v2);
		if (!v2.E().IsEmpty)
		{
			o(P_0, v2.E(), Part.Pin, v2);
		}
		if (!v2.C().IsEmpty)
		{
			o(P_0, v2.C(), Part.Extensions, v2);
		}
		v__dup101148(P_0, v2);
		o(P_0, v2.W(), Part.Hide, v2);
		o(P_0, v2.k(), Part.Stop, v2);
		R__dup101166(P_0, v2);
	}

	private void o(SKCanvas P_0, v P_1)
	{
		vDB.Color = vDf.WithAlpha((byte)((vDD == Part.Grip) ? 208u : 128u));
		float radius = 1.1f * P_1.l();
		float num = 4f * P_1.l();
		for (int i = 0; i < 2; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				P_0.DrawCircle(P_1.o().MidX + ((i == 0) ? ((0f - num) / 2f) : (num / 2f)), P_1.o().MidY + (float)j * num, radius, vDB);
			}
		}
	}

	private void o(SKCanvas P_0, SKRect P_1, Part P_2, v P_3)
	{
		if (P_2 == Part.Pin)
		{
			o(P_0, P_1, P_3);
			return;
		}
		bool flag = (P_2 == Part.Video && vDq) || (P_2 == Part.Extensions && vFS && vFs == null);
		bool flag2 = vDD == P_2;
		if ((P_2 == Part.Stop) & flag2)
		{
			vDB.Color = vDd;
			P_0.DrawOval(P_1, vDB);
			XM.o__dup101902(P_0, LucideIcon.X, P_1.MidX, P_1.MidY, 15f * P_3.l(), SKColors.White);
			return;
		}
		if (flag | flag2)
		{
			SKPaint sKPaint = vDB;
			SKColor color;
			if (flag)
			{
				color = (flag2 ? new SKColor(220, 217, 210) : vDf);
			}
			else
			{
				color = vDf.WithAlpha(20);
			}
			sKPaint.Color = color;
			P_0.DrawRoundRect(new SKRoundRect(P_1, P_1.Height / 2f), vDB);
		}
		if (!flag)
		{
			vDZ.Color = vDf.WithAlpha(46);
			vDZ.StrokeWidth = 1f;
			P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.5f, -0.5f), P_1.Height / 2f), vDZ);
		}
		XM.o__dup101902(P_0, P_2 switch
		{
			Part.Back => LucideIcon.ArrowLeft, 
			Part.Video => LucideIcon.PictureInPicture, 
			Part.Pin => (vDM > 0) ? LucideIcon.Check : LucideIcon.Plus, 
			Part.Hide => LucideIcon.Minus, 
			Part.Extensions => LucideIcon.Puzzle, 
			_ => LucideIcon.X, 
		}, P_1.MidX, P_1.MidY, 15f * P_3.l(), flag ? vDA : vDf.WithAlpha(216));
	}

	private void v__dup101148(SKCanvas P_0, v P_1)
	{
		IReadOnlyList<R> readOnlyList = r();
		for (int i = 0; i < P_1.M().Length && i < readOnlyList.Count; i++)
		{
			SKRect rect = P_1.M()[i];
			bool flag = vFS && vFs == readOnlyList[i].R__dup101272();
			if (vDD == Part.PinnedExtension && vDR == i)
			{
				vDB.Color = vDf.WithAlpha(20);
				P_0.DrawOval(rect, vDB);
			}
			vDZ.Color = vDf.WithAlpha((byte)(flag ? 192 : 46));
			vDZ.StrokeWidth = 1f;
			P_0.DrawOval(SKRect.Inflate(rect, -0.5f, -0.5f), vDZ);
			float num = 16f * P_1.l();
			SKRect dest = SKRect.Create(rect.MidX - num / 2f, rect.MidY - num / 2f, num, num);
			SKImage sKImage = readOnlyList[i].Qca;
			if (sKImage != null)
			{
				P_0.DrawImage(sKImage, dest, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
			}
			else
			{
				XM.o__dup101902(P_0, LucideIcon.Puzzle, rect.MidX, rect.MidY, 15f * P_1.l(), vDf.WithAlpha(216));
			}
		}
	}

	private void o(SKCanvas P_0, SKRect P_1, v P_2)
	{
		float num = P_2.l();
		if (vDD == Part.Pin)
		{
			vDB.Color = vDf.WithAlpha(20);
			P_0.DrawRoundRect(new SKRoundRect(P_1, P_1.Height / 2f), vDB);
		}
		vDZ.Color = vDf.WithAlpha(46);
		vDZ.StrokeWidth = 1f;
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1, -0.5f, -0.5f), P_1.Height / 2f), vDZ);
		float num2 = P_1.Left + 10f * num + 7f * num;
		XM.o__dup101902(P_0, (vDM > 0) ? LucideIcon.Check : LucideIcon.Plus, num2, P_1.MidY, 14f * num, vDf.WithAlpha(216));
		vDX.Color = vDf.WithAlpha(230);
		vDW.o(P_0, R__dup101165(), num2 + 7f * num + 5f * num, P_1.MidY + 4.2f * num, SKTextAlign.Left, vDQ, vDX);
	}

	private void R__dup101166(SKCanvas P_0, v P_1)
	{
		vDB.Color = vDf.WithAlpha((byte)(vDl ? 20u : ((vDD == Part.Address) ? 16u : 10u)));
		P_0.DrawRoundRect(new SKRoundRect(P_1.R(), P_1.R().Height / 2f), vDB);
		vDZ.Color = vDf.WithAlpha((byte)(vDl ? 77u : 38u));
		vDZ.StrokeWidth = 1f;
		P_0.DrawRoundRect(new SKRoundRect(SKRect.Inflate(P_1.R(), -0.5f, -0.5f), P_1.R().Height / 2f), vDZ);
		float num = 10f * P_1.l();
		string text = vDN;
		float num2 = P_1.R().MidY + 4f * P_1.l();
		P_0.Save();
		P_0.ClipRect(new SKRect(P_1.R().Left + num * 0.6f, P_1.R().Top, P_1.R().Right - num * 0.6f, P_1.R().Bottom));
		float num3 = vDW.o(text, vDQ);
		float num4 = P_1.R().Width - num * 2f;
		float num5 = ((vDl && num3 > num4) ? (P_1.R().Right - num - num3) : (P_1.R().Left + num));
		if (vDC && vDl)
		{
			vDB.Color = vFF.E().WithAlpha(102);
			P_0.DrawRect(new SKRect(num5, P_1.R().Top + 4f * P_1.l(), num5 + num3, P_1.R().Bottom - 4f * P_1.l()), vDB);
		}
		vDX.Color = vDf.WithAlpha(240);
		vDW.o(P_0, text, num5, num2, SKTextAlign.Left, vDQ, vDX);
		if (vDl && !vDC)
		{
			vDB.Color = vDf.WithAlpha(224);
			P_0.DrawRect(new SKRect(num5 + num3 + 1f, P_1.R().Top + 5f * P_1.l(), num5 + num3 + 1f + P_1.l(), P_1.R().Bottom - 5f * P_1.l()), vDB);
		}
		P_0.Restore();
	}

	private Part o(ZU P_0)
	{
		v v2 = Q__dup101174();
		SKPoint pt = new SKPoint(P_0.vrf, P_0.vrA);
		if (v2.o().Contains(pt))
		{
			return Part.Grip;
		}
		if (v2.v__dup101212().Contains(pt))
		{
			return Part.Back;
		}
		if (v2.Q().Contains(pt))
		{
			return Part.Video;
		}
		if (!v2.E().IsEmpty && v2.E().Contains(pt))
		{
			return Part.Pin;
		}
		if (!v2.C().IsEmpty && v2.C().Contains(pt))
		{
			return Part.Extensions;
		}
		for (int i = 0; i < v2.M().Length; i++)
		{
			if (v2.M()[i].Contains(pt))
			{
				vDR = i;
				return Part.PinnedExtension;
			}
		}
		if (v2.W().Contains(pt))
		{
			return Part.Hide;
		}
		if (v2.k().Contains(pt))
		{
			return Part.Stop;
		}
		if (v2.R().Contains(pt))
		{
			return Part.Address;
		}
		if (v2.B().Contains(pt))
		{
			return Part.Page;
		}
		return Part.None;
	}

	private void o(ZU P_0, uint P_1)
	{
		if (vFK || E__dup101180(P_0))
		{
			if (vDD != Part.None)
			{
				vDD = Part.None;
				E__dup101178();
			}
			v__dup101160(CoreWebView2MouseEventKind.Move, P_1, 0u, P_0);
			return;
		}
		Part part = ((R__dup101167(P_0) == 0) ? o(P_0) : Part.None);
		if (part != vDD)
		{
			vDD = part;
			E__dup101178();
		}
		if (part == Part.Page || vDF)
		{
			o(CoreWebView2MouseEventKind.Move, P_1, 0u, P_0);
		}
	}

	private void k__dup101183()
	{
		if (vDD != Part.None)
		{
			vDD = Part.None;
			E__dup101178();
		}
		o(CoreWebView2MouseEventKind.Leave, 0u, 0u, default);
		if (vFS)
		{
			v__dup101160(CoreWebView2MouseEventKind.Leave, 0u, 0u, default);
		}
	}

	private void o(ZU P_0, bool P_1)
	{
		if (vDK == null)
		{
			return;
		}
		if (P_1)
		{
			int RiI = R__dup101167(P_0);
			if (RiI != 0)
			{
				if (B__dup101184())
				{
					vFW = true;
					o(() =>
					{
						vDK.R(RiI);
					});
				}
				return;
			}
			Part part = o(P_0);
			if (o(P_0, part))
			{
				return;
			}
			bool flag = ((part == Part.Address || part == Part.Page) ? true : false);
			if (!flag && vDl)
			{
				vDl = false;
				vDC = false;
			}
			switch (part)
			{
			case Part.None:
			case Part.Grip:
				if (B__dup101184())
				{
					vFW = true;
					o(vDK.X);
				}
				break;
			case Part.Back:
				vE();
				break;
			case Part.Video:
				u();
				break;
			case Part.Pin:
				V();
				break;
			case Part.Extensions:
				o(Q__dup101174().C());
				break;
			case Part.PinnedExtension:
			{
				v v2 = Q__dup101174();
				IReadOnlyList<R> readOnlyList = r();
				if (vDR >= 0 && vDR < readOnlyList.Count && vDR < v2.M().Length)
				{
					o(readOnlyList[vDR], v2.M()[vDR]);
				}
				break;
			}
			case Part.Hide:
				e__dup101196();
				break;
			case Part.Stop:
				t();
				break;
			case Part.Address:
				o(true);
				break;
			case Part.Page:
				if (vDl)
				{
					vDl = false;
					vDC = false;
					E__dup101178();
				}
				if (!vDK.k() && ZV.k__dup100993() != vDK.o())
				{
					vDK.B();
				}
				N__dup101187();
				vDF = true;
				ZV.W__dup100989(vDK.o());
				o(CoreWebView2MouseEventKind.LeftButtonDown, 1u, 0u, P_0);
				break;
			}
		}
		else if (vFK)
		{
			vFK = false;
			ZV.R__dup100978();
			v__dup101160(CoreWebView2MouseEventKind.LeftButtonUp, 0u, 0u, P_0);
		}
		else if (vDF)
		{
			vDF = false;
			ZV.R__dup100978();
			o(CoreWebView2MouseEventKind.LeftButtonUp, 0u, 0u, P_0);
			Z__dup101186();
		}
	}

	private void o(Action P_0)
	{
		vDj = true;
		vFt = 0;
		vFw = 0;
		try
		{
			P_0();
		}
		finally
		{
			vDj = false;
			if (vFp.R())
			{
				vFp.o__dup102077(false);
				a__dup101195();
			}
		}
		Q__dup101176(false);
		L();
		vDK?.R(vFE);
		if (vDK != null)
		{
			vDK.v(vFe);
		}
		if (vDJ)
		{
			vDJ = false;
			vDn = false;
			d();
		}
		else if (vDn)
		{
			vDn = false;
			O();
			p__dup101194();
		}
	}

	[SpecialName]
	private static bool B__dup101184()
	{
		return (ZV.v__dup100967(1) & 0x8000) != 0;
	}

	private void v__dup101149(ZU P_0)
	{
		if (R__dup101167(P_0) == 0)
		{
			switch (o(P_0))
			{
			case Part.None:
			case Part.Grip:
				vFW = false;
				vFB = true;
				v__dup101156(vFZ);
				Q__dup101176(false);
				E__dup101178();
				break;
			case Part.Page:
				o(CoreWebView2MouseEventKind.LeftButtonDoubleClick, 1u, 0u, P_0);
				break;
			}
		}
	}

	private void o(ZU P_0, int P_1)
	{
		if (E__dup101180(P_0))
		{
			v__dup101160(CoreWebView2MouseEventKind.Wheel, 0u, (uint)P_1, P_0);
		}
		else if (o(P_0) == Part.Page)
		{
			o(CoreWebView2MouseEventKind.Wheel, 0u, (uint)P_1, P_0);
		}
	}

	private void o(CoreWebView2MouseEventKind P_0, uint P_1, uint P_2, ZU P_3)
	{
		CoreWebView2CompositionController coreWebView2CompositionController = QHS;
		if (coreWebView2CompositionController == null || !vDT)
		{
			return;
		}
		try
		{
			SKRect sKRect = Q__dup101174().B();
			System.Drawing.Point point = ((P_0 == CoreWebView2MouseEventKind.Leave) ? System.Drawing.Point.Empty : new System.Drawing.Point((int)Math.Round((float)P_3.vrf - sKRect.Left), (int)Math.Round((float)P_3.vrA - sKRect.Top)));
			coreWebView2CompositionController.SendMouseInput(P_0, (CoreWebView2MouseEventVirtualKeys)P_1, P_2, point);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sc() + ex.Message);
		}
	}

	private void o(int P_0)
	{
		bool flag = (ZV.v__dup100967(17) & 0x8000) != 0;
		if (!vDl)
		{
			if (P_0 == 27)
			{
				if (vFX)
				{
					s();
				}
				else
				{
					e__dup101196();
				}
			}
			return;
		}
		switch (P_0)
		{
		case 27:
			vDl = false;
			vDC = false;
			N__dup101187();
			E__dup101178();
			break;
		case 13:
			I();
			break;
		case 8:
			if (vDC)
			{
				vDN = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				vDC = false;
			}
			else if (vDN.Length > 0)
			{
				string text = vDN;
				vDN = text.Substring(0, text.Length - 1);
			}
			E__dup101178();
			break;
		case 65:
			if (flag)
			{
				vDC = true;
				E__dup101178();
			}
			break;
		case 86:
			if (flag)
			{
				X__dup101185();
			}
			break;
		}
	}

	private void X__dup101185()
	{
		try
		{
			string text = (Clipboard.ContainsText() ? Clipboard.GetText() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			if (text.Length != 0)
			{
				vDN = (vDC ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : vDN) + text.Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.At(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Replace(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Trim();
				vDC = false;
				E__dup101178();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sh() + ex.Message);
		}
	}

	private void o(char P_0)
	{
		if (vDl && !char.IsControl(P_0))
		{
			if (vDC)
			{
				vDN = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				vDC = false;
			}
			vDN += P_0;
			E__dup101178();
		}
	}

	private void o(bool P_0)
	{
		if (vDK != null)
		{
			if (vDq)
			{
				vDN = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				P_0 = false;
			}
			vDl = true;
			vDC = P_0;
			if (vDK.k())
			{
				vDK.B();
			}
			ZV.R__dup100974(vDK.o());
			E__dup101178();
		}
	}

	private async Task Z__dup101186()
	{
		CoreWebView2 coreWebView = QHK;
		if (coreWebView == null || vDK == null)
		{
			return;
		}
		try
		{
			if (!(await coreWebView.ExecuteScriptAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsM()) != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsD()) && vDK != null)
			{
				if (ZV.k__dup100993() != vDK.o())
				{
					vDK.B();
				}
				ZV.R__dup100974(vDK.o());
				N__dup101187();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsF() + ex.Message);
		}
	}

	private void N__dup101187()
	{
		try
		{
			QHS?.MoveFocus(CoreWebView2MoveFocusReason.Programmatic);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sI() + ex.Message);
		}
	}

	private int R__dup101167(ZU P_0)
	{
		if (vDK == null)
		{
			return 0;
		}
		double num = 8.0 * Y();
		bool flag = (double)P_0.vrf < num;
		bool flag2 = (double)P_0.vrf >= (double)vDK.v() - num;
		bool flag3 = (double)P_0.vrA < num;
		bool flag4 = (double)P_0.vrA >= (double)vDK.R() - num;
		if (flag3)
		{
			if (!flag)
			{
				if (flag2)
				{
					return 14;
				}
				return 12;
			}
			return 13;
		}
		if (flag4)
		{
			if (!flag)
			{
				if (flag2)
				{
					return 17;
				}
				return 15;
			}
			return 16;
		}
		if (!flag)
		{
			if (flag2)
			{
				return 11;
			}
			return 0;
		}
		return 10;
	}

	private static nint o(CoreWebView2CompositionController? P_0)
	{
		if (P_0 == null)
		{
			return 0;
		}
		try
		{
			return P_0.Cursor;
		}
		catch (Exception ex) when ((ex is InvalidOperationException || ex is COMException) ? true : false)
		{
			return 0;
		}
	}

	private nint Q__dup101175(ZU P_0)
	{
		if (E__dup101180(P_0))
		{
			return o(vFc);
		}
		int num;
		switch (R__dup101167(P_0))
		{
		case 10:
		case 11:
			num = 32644;
			goto IL_00a2;
		case 12:
		case 15:
			num = 32645;
			goto IL_00a2;
		case 13:
		case 17:
			num = 32642;
			goto IL_00a2;
		default:
			num = 32643;
			goto IL_00a2;
		case 0:
			{
				return o(P_0) switch
				{
					Part.Page => o(QHS), 
					Part.Address => ZV.o__dup100911((nint)0, (nint)32513), 
					Part.Grip => ZV.o__dup100911((nint)0, (nint)32646), 
					Part.None => 0, 
					_ => ZV.o__dup100911((nint)0, (nint)32649), 
				};
			}
			IL_00a2:
			return ZV.o__dup100911((nint)0, (nint)num);
		}
	}

	private void l__dup101188()
	{
		if (vDK == null)
		{
			return;
		}
		CoreWebView2CompositionController coreWebView2CompositionController = QHS;
		if (coreWebView2CompositionController == null)
		{
			return;
		}
		if (E__dup101180(vDK.W()))
		{
			nint num = o(vFc);
			if (num != 0)
			{
				ZV.v__dup100962(num);
			}
		}
		else if (o(vDK.W()) == Part.Page)
		{
			nint num2 = o(coreWebView2CompositionController);
			if (num2 != 0)
			{
				ZV.v__dup100962(num2);
			}
		}
	}

	private static string C__dup101189()
	{
		string text = Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.su());
		Directory.CreateDirectory(text);
		string path = Path.Combine(text, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sS());
		try
		{
			if (!File.Exists(path) || File.ReadAllText(path) != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sK())
			{
				File.WriteAllText(path, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sK());
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sV() + ex.Message);
		}
		return text;
	}

	[SpecialName]
	public bool M__dup101190()
	{
		return vFR;
	}

	[SpecialName]
	public string D__dup101191()
	{
		return vDm;
	}

	[SpecialName]
	public bool F__dup101192()
	{
		return vDs != null;
	}

	[SpecialName]
	public string x__dup101193()
	{
		return vFl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101150(Action? P_0)
	{
		Action action = vFC;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vFC, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup101168(Action? P_0)
	{
		Action action = vFC;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vFC, value, action2);
		}
		while ((object)action != action2);
	}

	private void p__dup101194()
	{
		vFC?.Invoke();
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<string, string, string>? value)
	{
		Action<string, string, string> action = vFM;
		Action<string, string, string> action2;
		do
		{
			action2 = action;
			Action<string, string, string> value2 = (Action<string, string, string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vFM, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101151(Action<string, string, string>? value)
	{
		Action<string, string, string> action = vFM;
		Action<string, string, string> action2;
		do
		{
			action2 = action;
			Action<string, string, string> value2 = (Action<string, string, string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vFM, value2, action2);
		}
		while ((object)action != action2);
	}

	public void o(bool P_0, double P_1)
	{
		Nl.o__dup100519(() =>
		{
			vFg = P_0;
			vFa = P_1;
			a__dup101195();
			E__dup101178();
		});
	}

	private void a__dup101195()
	{
		vFp.o__dup102078(vDK?.o() ?? 0, vFg && vFR && vDK != null, vFa, () =>
		{
			Nl.o__dup100519(() =>
			{
				if (vFR)
				{
					E__dup101178();
				}
			});
		});
	}

	public void o(XH P_0, double P_1)
	{
		vFF = P_0;
		vFx = P_1;
		Nl.o__dup100519(() =>
		{
			h();
			E__dup101178();
		});
	}

	public void o(BJ P_0, Zc P_1, double P_2)
	{
		Nl.o__dup100519(() =>
		{
			try
			{
				H();
				bool flag = vDm == P_0.v();
				vDm = P_0.v();
				vDz = P_0;
				vFZ = P_1;
				v__dup101156(P_1);
				bool flag2 = vFE;
				bool flag3 = !vDK.E() && !flag2;
				if (flag3)
				{
					Action Rio = null;
					Rio = () =>
					{
						if ((object)vFQ == Rio)
						{
							vFQ = null;
						}
						if (vFR && vDK != null)
						{
							vDK.o(true, !vFE);
							if (!vFE)
							{
								if (vDm == vDU.v())
								{
									o(true);
								}
								else
								{
									N__dup101187();
								}
							}
							E__dup101178();
						}
					};
					vFQ = Rio;
					XV.o__dup102407(w(), f(), Rio);
				}
				else
				{
					vDK.o(true, !flag2);
				}
				if (vDs != null)
				{
					vDs.IsVisible = true;
				}
				if ((object)vxQ != null)
				{
					vxQ.v().IsVisible = true;
				}
				vFR = true;
				a__dup101195();
				if (vDs == null)
				{
					if (vDi == null)
					{
						vDi = o(P_0.Q());
					}
				}
				else if (!flag)
				{
					vQ();
					vDY.Navigate(P_0.Q());
				}
				if (!flag2 && !flag3)
				{
					if (P_0.v() == vDU.v())
					{
						o(true);
					}
					else
					{
						N__dup101187();
					}
				}
				E__dup101178();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVK() + ex.Message);
				vFR = false;
			}
			vFC?.Invoke();
		});
	}

	public void v__dup101152(bool P_0)
	{
		if (vFE == P_0)
		{
			return;
		}
		vFE = P_0;
		Nl.o__dup100519(() =>
		{
			if (!vDj)
			{
				vDK?.R(vFE);
			}
		});
	}

	public void R__dup101169(bool P_0)
	{
		if (vFe == P_0)
		{
			return;
		}
		vFe = P_0;
		Nl.o__dup100519(() =>
		{
			if (vDK != null && !vDj)
			{
				vDK.v(vFe);
			}
		});
	}

	public void e__dup101196()
	{
		Nl.o__dup100519(() =>
		{
			if (vDs != null)
			{
				vDs.IsVisible = false;
			}
			if ((object)vxQ != null)
			{
				vxQ.v().IsVisible = false;
			}
			A();
			vDK?.o(false);
			vFR = false;
			a__dup101195();
			vDl = false;
			vFC?.Invoke();
		});
	}

	public void t()
	{
		Nl.o__dup100519(() =>
		{
			if (!vDj)
			{
				A();
			}
			vDK?.o(false);
			vFR = false;
			vDl = false;
			if (vDj)
			{
				vDn = true;
			}
			else
			{
				O();
				vFC?.Invoke();
			}
		});
	}

	private Zc w()
	{
		if (vDK == null || !ZV.o__dup100941(vDK.o(), out Zc result))
		{
			return default;
		}
		return result;
	}

	[SpecialName]
	private float f()
	{
		return (float)(vFx * Y());
	}

	private void A()
	{
		Zo zo = vDK;
		if (zo != null && zo.E() && !vFE)
		{
			XV.o__dup102409(w(), f());
		}
		else if (vFR)
		{
			Action action = vFQ;
			if (action != null)
			{
				XV.o__dup102408(action);
			}
		}
		vFQ = null;
	}

	public void v__dup101153(BJ P_0, Zc P_1, double P_2)
	{
		if (vFR && vDm == P_0.v())
		{
			e__dup101196();
		}
		else
		{
			o(P_0, P_1, P_2);
		}
	}

	private void d()
	{
		if (vDj)
		{
			vDJ = true;
			if (vDK != null)
			{
				ZV.v__dup100961(vDK.o(), 31u, 0, 0);
			}
			return;
		}
		BJ bJ = vDz;
		Zc zc = vFZ;
		bool flag = vFR;
		vFR = false;
		O();
		p__dup101194();
		if (flag && (object)bJ != null)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ss());
			o(bJ, zc, 1);
		}
	}

	private void o(BJ P_0, Zc P_1, int P_2)
	{
		if (P_2 > 12)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sY());
			return;
		}
		vDG?.Dispose();
		vDG = new Timer(delegate
		{
			Nl.o__dup100519(() =>
			{
				o(P_0, P_1, 1.0);
				if (!vFR)
				{
					o(P_0, P_1, P_2 + 1);
				}
			});
		}, null, 500, -1);
	}

	private void O()
	{
		L();
		G();
		vDb++;
		vDi = null;
		vQ();
		try
		{
			if (vDs != null)
			{
				vDs.RootVisualTarget = null;
				vDs.Close();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sL() + ex.Message);
		}
		vDs = null;
		vDY = null;
		vDT = false;
		if (vDr != null)
		{
			try
			{
				Marshal.ReleaseComObject(vDr);
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sy() + ex2.Message);
			}
			vDr = null;
		}
		try
		{
			if ((object)vDL != null && vDV != null)
			{
				if ((object)vDy != null)
				{
					vDL.RemoveVisual(vDy);
				}
				vDV.g().RemoveVisual(vDL);
				vDV.a();
			}
		}
		catch (Exception ex3)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sr() + ex3.Message);
		}
		vDy?.Dispose();
		vDy = null;
		vDL?.Dispose();
		vDL = null;
		vFp.o__dup102078(0, false, 0.0, () =>
		{
		});
		J();
		vDV?.Dispose();
		vDV = null;
		vDK?.Dispose();
		vDK = null;
		o();
	}

	private void H()
	{
		if (vDK != null)
		{
			return;
		}
		Zo zo = new Zo();
		zo.v(vFe);
		Zo zo2 = zo;
		zo2.o(0, 0, 440, 640);
		double num = (double)zo2.Q() / 96.0;
		zo2.vKY = new ZU
		{
			vrf = (int)(320.0 * num),
			vrA = (int)(200.0 * num)
		};
		zo2.o((Action?)E__dup101178);
		zo2.o((Action<int, int>?)o);
		zo2.o((Action<ZU, uint>?)o);
		zo2.R(() =>
		{
			if (vFg)
			{
				vFp.o__dup102077(vDj);
				a__dup101195();
				E__dup101178();
			}
		});
		zo2.o((Action<ZU, bool>?)o);
		zo2.o((Action<ZU, int>?)o);
		zo2.o((Action<ZU>?)v__dup101149);
		zo2.E(k__dup101183);
		zo2.o((Action<int>?)o);
		zo2.o((Action<char>?)o);
		zo2.k(e__dup101196);
		zo2.vKK = Q__dup101175;
		zo2.R(vFE);
		vDK = zo2;
		try
		{
			XS xS = new XS();
			xS.o__dup102364(2000u);
			vDV = xS;
			vDV.o__dup102354(zo2.o(), zo2.v(), zo2.R());
		}
		catch (Exception)
		{
			vDV?.Dispose();
			vDV = null;
			vDK = null;
			zo2.Dispose();
			throw;
		}
	}

	private async Task o(string P_0)
	{
		_ = 2;
		try
		{
			Z CS_0024_003C_003E8__locals41 = new Z();
			CS_0024_003C_003E8__locals41.RiZ = this;
			string environmentVariable = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVr());
			string userDataFolder = ((environmentVariable != null && environmentVariable.Length > 0) ? environmentVariable : Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVT()));
			CS_0024_003C_003E8__locals41.RiB = vDb;
			CoreWebView2Environment coreWebView2Environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder, new CoreWebView2EnvironmentOptions
			{
				Language = Zm.o__dup100563().v(),
				AdditionalBrowserArguments = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVq(),
				AreBrowserExtensionsEnabled = true
			});
			if (vDK == null || CS_0024_003C_003E8__locals41.RiB != vDb)
			{
				return;
			}
			vFH = coreWebView2Environment;
			CoreWebView2CompositionController coreWebView2CompositionController = await coreWebView2Environment.CreateCoreWebView2CompositionControllerAsync(vDK.o());
			if (vDK == null || CS_0024_003C_003E8__locals41.RiB != vDb)
			{
				coreWebView2CompositionController.Close();
				return;
			}
			vDs = coreWebView2CompositionController;
			vDY = coreWebView2CompositionController.CoreWebView2;
			coreWebView2CompositionController.ShouldDetectMonitorScaleChanges = false;
			coreWebView2CompositionController.RasterizationScale = Y();
			coreWebView2CompositionController.CursorChanged += delegate
			{
				l__dup101188();
			};
			U();
			CS_0024_003C_003E8__locals41.RiX = vDY;
			CS_0024_003C_003E8__locals41.RiX.Settings.AreDefaultContextMenusEnabled = false;
			CS_0024_003C_003E8__locals41.RiX.Settings.IsStatusBarEnabled = false;
			CS_0024_003C_003E8__locals41.RiX.Settings.AreDevToolsEnabled = false;
			CS_0024_003C_003E8__locals41.RiX.Settings.IsZoomControlEnabled = false;
			CS_0024_003C_003E8__locals41.RiX.Settings.IsGeneralAutofillEnabled = true;
			CS_0024_003C_003E8__locals41.RiX.Settings.IsPasswordAutosaveEnabled = true;
			CS_0024_003C_003E8__locals41.RiX.ProcessFailed += (object? _, CoreWebView2ProcessFailedEventArgs e2) =>
			{
				CS_0024_003C_003E8__locals41.RiZ.o(e2, CS_0024_003C_003E8__locals41.RiB);
			};
			CS_0024_003C_003E8__locals41.RiX.NewWindowRequested += o;
			CS_0024_003C_003E8__locals41.RiX.SetVirtualHostNameToFolderMapping(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVV(), C__dup101189(), CoreWebView2HostResourceAccessKind.Allow);
			CS_0024_003C_003E8__locals41.RiX.SourceChanged += delegate
			{
				CS_0024_003C_003E8__locals41.RiZ.vDq = CS_0024_003C_003E8__locals41.RiX.Source.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVV(), StringComparison.OrdinalIgnoreCase);
				CS_0024_003C_003E8__locals41.RiZ.vFl = (Uri.TryCreate(CS_0024_003C_003E8__locals41.RiX.Source, UriKind.Absolute, out Uri result) ? result.Host : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				if (!CS_0024_003C_003E8__locals41.RiZ.vDl && (object)CS_0024_003C_003E8__locals41.RiZ.vxQ == null)
				{
					CS_0024_003C_003E8__locals41.RiZ.vDN = (CS_0024_003C_003E8__locals41.RiZ.vDq ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lw()) : CS_0024_003C_003E8__locals41.RiX.Source);
					CS_0024_003C_003E8__locals41.RiZ.E__dup101178();
				}
			};
			CS_0024_003C_003E8__locals41.RiX.DocumentTitleChanged += delegate
			{
				E__dup101178();
			};
			coreWebView2CompositionController.AcceleratorKeyPressed += o;
			CS_0024_003C_003E8__locals41.RiX.ContainsFullScreenElementChanged += delegate
			{
				CS_0024_003C_003E8__locals41.RiZ.vFX = CS_0024_003C_003E8__locals41.RiX.ContainsFullScreenElement;
			};
			h();
			AdBlocker.Attach(CS_0024_003C_003E8__locals41.RiX);
			await CS_0024_003C_003E8__locals41.RiX.AddScriptToExecuteOnDocumentCreatedAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVi());
			if (vDK == null || CS_0024_003C_003E8__locals41.RiB != vDb)
			{
				return;
			}
			z();
			CS_0024_003C_003E8__locals41.RiX.Navigate(P_0);
			CS_0024_003C_003E8__locals41.RiX.NavigationCompleted += delegate
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				CS_0024_003C_003E8__locals41.RiX.NavigationCompleted -= CS_0024_003C_003E8__locals41.o;
				if (CS_0024_003C_003E8__locals41.RiB == CS_0024_003C_003E8__locals41.RiZ.vDb)
				{
					CS_0024_003C_003E8__locals41.RiZ.v__dup101154(CS_0024_003C_003E8__locals41.RiX);
				}
			};
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVb() + ex.Message);
			vDN = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVj());
			E__dup101178();
		}
		finally
		{
			vDi = null;
		}
	}

	private void o(CoreWebView2ProcessFailedEventArgs P_0, int P_1)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sT());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.ProcessFailedKind);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.Reason);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sq());
		defaultInterpolatedStringHandler.AppendFormatted(P_0.ExitCode);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
		WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		if (P_0.ProcessFailedKind != CoreWebView2ProcessFailedKind.BrowserProcessExited)
		{
			return;
		}
		Nl.o__dup100519(() =>
		{
			if (P_1 == vDb)
			{
				d();
			}
		});
	}

	private void U()
	{
		if (vDs == null || vDV == null || vDT)
		{
			return;
		}
		try
		{
			vDL = vDV.p().CreateVisual();
			vDy = vDV.p().CreateVisual();
			vDL.SetBorderMode(BorderMode.Soft).CheckError();
			vDy.SetBorderMode(BorderMode.Soft).CheckError();
			vDL.AddVisual(vDy, true, null).CheckError();
			vDV.g().AddVisual(vDL, true, null).CheckError();
			vDr = Marshal.GetObjectForIUnknown(vDy.NativePointer);
			vDs.RootVisualTarget = vDr;
			vDs.IsVisible = true;
			vDT = true;
			Q__dup101176(false);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.si() + ex.Message);
		}
	}

	[DllImport("dwmapi.dll", EntryPoint = "DwmFlush")]
	private static extern int c();

	private void Q__dup101176(bool P_0 = false)
	{
		if (vDs == null || vDV == null || (object)vDL == null || vDK == null)
		{
			return;
		}
		v v2 = Q__dup101174();
		int num = Math.Max(1, (int)Math.Round(v2.B().Width));
		int num2 = Math.Max(1, (int)Math.Round(v2.B().Height));
		int num3 = (P_0 ? Math.Max(num, vFt) : num);
		int num4 = (P_0 ? Math.Max(num2, vFw) : num2);
		if (!P_0)
		{
			vFt = 0;
			vFw = 0;
		}
		else
		{
			int num5 = num3;
			int num6 = num4;
			vFt = num5;
			vFw = num6;
		}
		try
		{
			vDL.SetOffsetX(v2.B().Left).CheckError();
			vDL.SetOffsetY(v2.B().Top).CheckError();
			IDCompositionRectangleClip iDCompositionRectangleClip = vDV.p().CreateRectangleClip();
			iDCompositionRectangleClip.SetLeft(0f).CheckError();
			iDCompositionRectangleClip.SetTop(0f).CheckError();
			iDCompositionRectangleClip.SetRight(num).CheckError();
			iDCompositionRectangleClip.SetBottom(num2).CheckError();
			iDCompositionRectangleClip.SetTopLeftRadiusX(v2.N()).CheckError();
			iDCompositionRectangleClip.SetTopLeftRadiusY(v2.N()).CheckError();
			iDCompositionRectangleClip.SetTopRightRadiusX(v2.N()).CheckError();
			iDCompositionRectangleClip.SetTopRightRadiusY(v2.N()).CheckError();
			iDCompositionRectangleClip.SetBottomLeftRadiusX(v2.Z()).CheckError();
			iDCompositionRectangleClip.SetBottomLeftRadiusY(v2.Z()).CheckError();
			iDCompositionRectangleClip.SetBottomRightRadiusX(v2.Z()).CheckError();
			iDCompositionRectangleClip.SetBottomRightRadiusY(v2.Z()).CheckError();
			vDL.SetClip(iDCompositionRectangleClip).CheckError();
			iDCompositionRectangleClip.Dispose();
			vDV.a();
			vDs.RasterizationScale = Y();
			vDs.Bounds = new Rectangle(0, 0, num3, num4);
			CoreWebView2CompositionController coreWebView2CompositionController = vxQ?.v();
			if (coreWebView2CompositionController != null)
			{
				coreWebView2CompositionController.RasterizationScale = Y();
				coreWebView2CompositionController.Bounds = vDs.Bounds;
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sb() + ex.Message);
		}
	}

	private void h()
	{
		if (vDs == null)
		{
			return;
		}
		SKColor sKColor = vFF.R();
		try
		{
			vDs.DefaultBackgroundColor = Color.FromArgb(255, sKColor.Red, sKColor.Green, sKColor.Blue);
			CoreWebView2CompositionController coreWebView2CompositionController = vxQ?.v();
			if (coreWebView2CompositionController != null)
			{
				coreWebView2CompositionController.DefaultBackgroundColor = vDs.DefaultBackgroundColor;
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sj() + ex.Message);
		}
	}

	private void o(int P_0, int P_1)
	{
		try
		{
			n();
			vDV?.o__dup102367(P_0, P_1);
			E__dup101178();
			Q__dup101176(vDj);
			if (vDj)
			{
				c();
			}
			vFW = true;
			L();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sn() + ex.Message);
		}
	}

	private void I()
	{
		string text = vDN.Trim();
		CoreWebView2 coreWebView = QHK;
		if (coreWebView != null && text.Length != 0)
		{
			string uri;
			if (text.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sJ()))
			{
				uri = text;
			}
			else
			{
				uri = ((text.Contains('.') && !text.Contains(' ')) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu() + text) : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sm() + Uri.EscapeDataString(text)));
			}
			coreWebView.Navigate(uri);
			vDl = false;
			N__dup101187();
			E__dup101178();
		}
	}

	private async Task u()
	{
		CoreWebView2 coreWebView = vDY;
		if (coreWebView == null || vDK == null)
		{
			return;
		}
		try
		{
			Uri uri = new Uri(coreWebView.Source);
			string text = uri.Host.ToLowerInvariant();
			bool flag = text.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsx());
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			int value = await o(coreWebView);
			if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVV())
			{
				string value2 = nameValueCollection[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsp()] ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsg());
				defaultInterpolatedStringHandler.AppendFormatted(value2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsa());
				defaultInterpolatedStringHandler.AppendFormatted(nameValueCollection[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eu()] ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Tn());
				coreWebView.Navigate(defaultInterpolatedStringHandler.ToStringAndClear());
				(int, int)? tuple = vFN;
				if (tuple.HasValue)
				{
					(int, int) valueOrDefault = tuple.GetValueOrDefault();
					v__dup101155(valueOrDefault.Item1, valueOrDefault.Item2);
					vFN = null;
				}
				return;
			}
			string text2;
			if (flag)
			{
				if (uri.AbsolutePath == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vse())
				{
					text2 = nameValueCollection[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsp()];
				}
				else
				{
					text2 = (uri.AbsolutePath.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vst()) ? uri.AbsolutePath.Substring(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vst().Length) : null);
				}
			}
			else
			{
				text2 = null;
			}
			if (text2 != null && text2.Length > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(25, 3);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wu());
				defaultInterpolatedStringHandler2.AppendFormatted(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVV());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsw());
				defaultInterpolatedStringHandler2.AppendFormatted(Uri.EscapeDataString(text2));
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsa());
				defaultInterpolatedStringHandler2.AppendFormatted(value);
				coreWebView.Navigate(defaultInterpolatedStringHandler2.ToStringAndClear());
				vFN.GetValueOrDefault();
				if (!vFN.HasValue)
				{
					(int, int) value3 = (vDK.v(), vDK.R());
					vFN = value3;
				}
				int num = (int)Math.Round(480.0 * Y());
				v__dup101155(num, (int)Math.Round((double)num * 9.0 / 16.0 + 52.0 * Y()));
			}
			else if ((await coreWebView.ExecuteScriptAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsf())).Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg()))
			{
				vDN = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsA());
				E__dup101178();
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsd() + ex.Message);
		}
	}

	private static async Task<int> o(CoreWebView2 P_0)
	{
		try
		{
			int result;
			return int.TryParse(await P_0.ExecuteScriptAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVY()), out result) ? Math.Max(0, result) : 0;
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public void o(IReadOnlyList<QE> P_0)
	{
		vFf = P_0;
		Nl.o__dup100519(() =>
		{
			CoreWebView2 coreWebView = vDY;
			if (coreWebView != null)
			{
				v__dup101154(coreWebView);
			}
		});
	}

	[SpecialName]
	private static string S()
	{
		return Path.Combine(kI.o__dup101051(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sz());
	}

	private async Task v__dup101154(CoreWebView2 P_0)
	{
		if (vFA)
		{
			vFd = true;
			return;
		}
		vFA = true;
		try
		{
			do
			{
				vFd = false;
				await R__dup101170(P_0);
			}
			while (vFd && P_0 == vDY);
		}
		finally
		{
			vFA = false;
		}
	}

	private async Task R__dup101170(CoreWebView2 P_0)
	{
		_ = 6;
		try
		{
			IReadOnlyList<QE> RiM = vFf;
			Dictionary<string, string> RiC = K();
			if (RiM.Count == 0 && RiC.Count == 0)
			{
				return;
			}
			IReadOnlyList<CoreWebView2BrowserExtension> readOnlyList;
			try
			{
				readOnlyList = await P_0.Profile.GetBrowserExtensionsAsync();
			}
			catch (COMException ex)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(57, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsW());
				defaultInterpolatedStringHandler.AppendFormatted(ex.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsk());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				readOnlyList = Array.Empty<CoreWebView2BrowserExtension>();
			}
			Dictionary<string, CoreWebView2BrowserExtension> dictionary = readOnlyList.ToDictionary((CoreWebView2BrowserExtension coreWebView2BrowserExtension) => coreWebView2BrowserExtension.Id);
			HashSet<string> hashSet = (from qE in RiM
				select RiC.GetValueOrDefault(qE.Q()) into text
				where text != null
				select text).ToHashSet();
			HashSet<string> hashSet2 = RiC.Values.ToHashSet();
			foreach (CoreWebView2BrowserExtension item in readOnlyList)
			{
				if (hashSet2.Contains(item.Id) && !hashSet.Contains(item.Id))
				{
					await item.RemoveAsync();
				}
			}
			foreach (QE item2 in RiM)
			{
				ShimChange shimChange = kI.R(item2.Q());
				if (shimChange != ShimChange.None && RiC.TryGetValue(item2.Q(), out string value) && dictionary.TryGetValue(value, out var value2))
				{
					if (shimChange == ShimChange.Manifest)
					{
						dictionary.Remove(value);
						await value2.RemoveAsync();
					}
					else if (value2.IsEnabled)
					{
						await value2.EnableAsync(IsEnabled: false);
						await value2.EnableAsync(IsEnabled: true);
					}
				}
				if (!RiC.TryGetValue(item2.Q(), out string value3) || !dictionary.TryGetValue(value3, out var value4))
				{
					if (!Directory.Exists(item2.Q()))
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YW() + item2.R() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsB());
						continue;
					}
					try
					{
						value4 = await P_0.Profile.AddBrowserExtensionAsync(item2.Q());
					}
					catch (COMException ex2)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(36, 3);
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YW());
						defaultInterpolatedStringHandler2.AppendFormatted(item2.R());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsX());
						defaultInterpolatedStringHandler2.AppendFormatted(ex2.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
						defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsZ());
						defaultInterpolatedStringHandler2.AppendFormatted(item2.Q());
						WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
						continue;
					}
					RiC[item2.Q()] = value4.Id;
					o(RiC);
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsN() + value4.Name);
				}
				if (value4.IsEnabled != item2.E())
				{
					await value4.EnableAsync(item2.E());
				}
				value2 = null;
			}
			foreach (string item3 in RiC.Keys.Where((string text) => RiM.All((QE qE) => qE.Q() != text)).ToList())
			{
				RiC.Remove(item3);
			}
			o(RiC);
			v__dup101158(RiC);
		}
		catch (Exception ex3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(28, 4);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsl());
			defaultInterpolatedStringHandler3.AppendFormatted(ex3.GetType().Name);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
			defaultInterpolatedStringHandler3.AppendFormatted(ex3.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
			defaultInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsC());
			defaultInterpolatedStringHandler3.AppendFormatted(CoreWebView2Environment.GetAvailableBrowserVersionString());
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			WA.o__dup100001(defaultInterpolatedStringHandler3.ToStringAndClear());
		}
	}

	private static Dictionary<string, string> K()
	{
		try
		{
			return File.Exists(S()) ? (JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(S())) ?? new Dictionary<string, string>()) : new Dictionary<string, string>();
		}
		catch (Exception ex) when ((ex is IOException || ex is JsonException) ? true : false)
		{
			return new Dictionary<string, string>();
		}
	}

	private static void o(Dictionary<string, string> P_0)
	{
		try
		{
			Directory.CreateDirectory(kI.o__dup101051());
			File.WriteAllText(S(), JsonSerializer.Serialize(P_0));
		}
		catch (IOException ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sG() + ex.Message);
		}
	}

	private async Task V()
	{
		CoreWebView2 coreWebView = QHK;
		if (coreWebView == null)
		{
			return;
		}
		try
		{
			string source = coreWebView.Source;
			string text = coreWebView.DocumentTitle;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = new Uri(source).Host;
			}
			int num = text.LastIndexOf(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVJ(), StringComparison.Ordinal);
			if (num > 0 && text.Length - num < 24)
			{
				text = text.Substring(num + 3);
			}
			if (text.Length > 24)
			{
				text = text.Substring(0, 24).TrimEnd();
			}
			string text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			try
			{
				using Stream stream = await coreWebView.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png);
				if (stream != null && stream.Length > 0)
				{
					string text3 = Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kj());
					Directory.CreateDirectory(text3);
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
					defaultInterpolatedStringHandler.AppendFormatted(new Uri(source).Host);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ji());
					defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Km());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AC());
					text2 = Path.Combine(text3, defaultInterpolatedStringHandler.ToStringAndClear());
					using FileStream destination = File.Create(text2);
					await stream.CopyToAsync(destination);
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVm() + ex.Message);
			}
			vFM?.Invoke(text, source, text2);
			vDM = Environment.TickCount64;
			E__dup101178();
			Task.Delay(1500).ContinueWith(delegate
			{
				Nl.o__dup100519(() =>
				{
					vDM = 0L;
					E__dup101178();
				});
			});
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVz() + ex2.Message);
		}
	}

	private void s()
	{
		try
		{
			vDY?.ExecuteScriptAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sP());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yo() + ex.Message);
		}
	}

	[SpecialName]
	private double Y()
	{
		return (double)(vDK?.Q() ?? 96) / 96.0;
	}

	private void v__dup101155(int P_0, int P_1)
	{
		if (vDK != null)
		{
			ZV.o__dup100941(vDK.o(), out Zc zc);
			vDK.v(zc.vrd, zc.vrO, Math.Max(320, P_0), Math.Max(200, P_1));
		}
	}

	private void L()
	{
		if (vDK == null || !vFW)
		{
			return;
		}
		ZV.o__dup100941(vDK.o(), out Zc Rix);
		if (Rix.o() <= 0 || Rix.v() <= 0)
		{
			return;
		}
		Zc zc = (from P_0 in ZV.E__dup100987()
			orderby o(P_0.vrz, Rix) descending
			select P_0.vrz).FirstOrDefault();
		if (zc.vrH > zc.vrd)
		{
			int num = (int)Math.Round(44.0 * Y());
			int num2 = Math.Clamp(Rix.vrd, zc.vrd - Rix.o() / 3, zc.vrH - Rix.o() / 3);
			int num3 = Math.Clamp(Rix.vrO, zc.vrO, zc.vrU - num);
			if (num2 != Rix.vrd || num3 != Rix.vrO)
			{
				vDK.v(num2, num3, Rix.o(), Rix.v());
				Rix = new Zc
				{
					vrd = num2,
					vrO = num3,
					vrH = num2 + Rix.o(),
					vrU = num3 + Rix.v()
				};
			}
		}
		vFk = Rix;
	}

	private static long o(Zc P_0, Zc P_1)
	{
		int num = Math.Max(0, Math.Min(P_0.vrH, P_1.vrH) - Math.Max(P_0.vrd, P_1.vrd));
		int num2 = Math.Max(0, Math.Min(P_0.vrU, P_1.vrU) - Math.Max(P_0.vrO, P_1.vrO));
		return (long)num * (long)num2;
	}

	private static bool o(Zc P_0)
	{
		return ZV.E__dup100987().Any((Zu zu) => P_0.vrd >= zu.vrz.vrd - 40 && P_0.vrd < zu.vrz.vrH - 40 && P_0.vrO >= zu.vrz.vrO - 10 && P_0.vrO < zu.vrz.vrU - 80);
	}

	private void v__dup101156(Zc P_0)
	{
		if (vDK == null)
		{
			return;
		}
		if (!vFB && vFW)
		{
			Zc? zc = vFk;
			if (zc.HasValue)
			{
				Zc valueOrDefault = zc.GetValueOrDefault();
				if (o(valueOrDefault))
				{
					vDK.v(valueOrDefault.vrd, valueOrDefault.vrO, valueOrDefault.o(), valueOrDefault.v());
					return;
				}
			}
		}
		vFB = false;
		double num = Y();
		double num2 = 440.0 * num;
		double val = 640.0 * num;
		Zc zc2 = ZV.E__dup100987().FirstOrDefault((Zu zu) => zu.vrm.vrd <= P_0.vrd && P_0.vrd < zu.vrm.vrH).vrz;
		if (zc2.vrH <= zc2.vrd)
		{
			zc2 = new Zc
			{
				vrd = 0,
				vrO = 0,
				vrH = P_0.vrH + 2000,
				vrU = P_0.vrU + 2000
			};
		}
		double value = (double)P_0.vrd + (double)(P_0.vrH - P_0.vrd) / 2.0 - num2 / 2.0;
		double num3 = (double)P_0.vrU + 6.0 * num;
		value = Math.Clamp(value, zc2.vrd, Math.Max(zc2.vrd, (double)zc2.vrH - num2));
		val = Math.Min(val, Math.Max(200.0 * num, (double)zc2.vrU - num3));
		vDK.v((int)Math.Round(value), (int)Math.Round(num3), (int)Math.Round(num2), (int)Math.Round(val));
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action<IReadOnlyList<QE>>? value)
	{
		Action<IReadOnlyList<QE>> action = vFL;
		Action<IReadOnlyList<QE>> action2;
		do
		{
			action2 = action;
			Action<IReadOnlyList<QE>> value2 = (Action<IReadOnlyList<QE>>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vFL, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101157(Action<IReadOnlyList<QE>>? value)
	{
		Action<IReadOnlyList<QE>> action = vFL;
		Action<IReadOnlyList<QE>> action2;
		do
		{
			action2 = action;
			Action<IReadOnlyList<QE>> value2 = (Action<IReadOnlyList<QE>>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vFL, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q__dup101177(Action? P_0)
	{
		Action action = vFy;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vFy, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void E__dup101179(Action? P_0)
	{
		Action action = vFy;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vFy, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	private bool y()
	{
		return vFf.Count > 0;
	}

	[SpecialName]
	private IReadOnlyList<R> r()
	{
		List<R> list = new List<R>();
		list.AddRange(vFU.Where((R P_0) => P_0.v().W() && P_0.v().E()).Take(3));
		return new _003C_003Ez__ReadOnlyList<R>(list);
	}

	private void v__dup101158(Dictionary<string, string> P_0)
	{
		foreach (R item in vFU)
		{
			item.Qca?.Dispose();
		}
		List<R> list = new List<R>();
		foreach (QE item2 in vFf)
		{
			if (!P_0.TryGetValue(item2.Q(), out string value))
			{
				continue;
			}
			try
			{
				string text = File.ReadAllText(Path.Combine(item2.Q(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OQ()));
				SKImage icon = null;
				string text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				string text3 = QB.o__dup99(text, 32);
				if (text3 != null && File.Exists(Path.Combine(item2.Q(), text3)))
				{
					byte[] array = File.ReadAllBytes(Path.Combine(item2.Q(), text3));
					icon = SKImage.FromEncodedData(array);
					string text4 = (text3.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yv(), StringComparison.OrdinalIgnoreCase) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YR() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AB());
					text2 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YQ() + text4 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YE() + Convert.ToBase64String(array);
				}
				list.Add(new R(item2, value, QB.o__dup98(text), QB.v__dup102(text), icon, text2));
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YW() + item2.R() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			}
		}
		vFU = list;
		if (vFS && vFs == null)
		{
			b();
		}
		E__dup101178();
	}

	private Task<CoreWebView2CompositionController?> T()
	{
		if (vFc != null)
		{
			return Task.FromResult(vFc);
		}
		if (vFr != null && vFT == vDb)
		{
			return vFr;
		}
		vFT = vDb;
		Task<CoreWebView2CompositionController> task = q();
		vFr = (task.IsCompleted ? null : task);
		return task;
	}

	private async Task<CoreWebView2CompositionController?> q()
	{
		int num = vDb;
		try
		{
			return await i();
		}
		finally
		{
			if (num == vFT)
			{
				vFr = null;
			}
		}
	}

	private async Task<CoreWebView2CompositionController?> i()
	{
		if (vFH == null || vDK == null || vDV == null)
		{
			return null;
		}
		try
		{
			int num = vDb;
			CoreWebView2CompositionController coreWebView2CompositionController = await vFH.CreateCoreWebView2CompositionControllerAsync(vDK.o());
			if (vDK == null || vDV == null || num != vDb)
			{
				coreWebView2CompositionController.Close();
				return null;
			}
			vFh = vDV.p().CreateVisual();
			vFI = vDV.p().CreateVisual();
			vFh.SetBorderMode(BorderMode.Soft).CheckError();
			vFh.AddVisual(vFI, true, null).CheckError();
			vDV.g().AddVisual(vFh, false, null).CheckError();
			vFu = Marshal.GetObjectForIUnknown(vFI.NativePointer);
			coreWebView2CompositionController.RootVisualTarget = vFu;
			coreWebView2CompositionController.ShouldDetectMonitorScaleChanges = false;
			coreWebView2CompositionController.RasterizationScale = Y();
			coreWebView2CompositionController.DefaultBackgroundColor = Color.FromArgb(255, vFF.R().Red, vFF.R().Green, vFF.R().Blue);
			CoreWebView2 coreWebView = coreWebView2CompositionController.CoreWebView2;
			coreWebView.Settings.AreDefaultContextMenusEnabled = false;
			coreWebView.Settings.IsStatusBarEnabled = false;
			coreWebView.Settings.IsZoomControlEnabled = false;
			coreWebView.WebMessageReceived += (object? _, CoreWebView2WebMessageReceivedEventArgs P_1) =>
			{
				v__dup101161(P_1.TryGetWebMessageAsString());
			};
			coreWebView.NewWindowRequested += o;
			coreWebView.NavigationCompleted += delegate
			{
				if (vFs != null)
				{
					j();
				}
			};
			coreWebView2CompositionController.CursorChanged += delegate
			{
				l__dup101188();
			};
			coreWebView2CompositionController.AcceleratorKeyPressed += (object? _, CoreWebView2AcceleratorKeyPressedEventArgs P_1) =>
			{
				CoreWebView2KeyEventKind keyEventKind = P_1.KeyEventKind;
				bool flag = ((keyEventKind == CoreWebView2KeyEventKind.KeyDown || keyEventKind == CoreWebView2KeyEventKind.SystemKeyDown) ? true : false);
				if (flag && P_1.VirtualKey == 27)
				{
					P_1.Handled = true;
					n();
				}
			};
			AdBlocker.Attach(coreWebView);
			vFc = coreWebView2CompositionController;
			return coreWebView2CompositionController;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YN() + ex.Message);
			return null;
		}
	}

	private void o(SKRect P_0)
	{
		if (vFS && vFs == null)
		{
			n();
			return;
		}
		vFY = P_0;
		b();
	}

	private void o(R P_0, SKRect P_1)
	{
		string text = P_0.Qcp;
		if (text != null)
		{
			if (vFS && vFs == P_0.R__dup101272())
			{
				n();
				return;
			}
			vFY = P_1;
			o(P_0, text);
			return;
		}
		string text2 = P_0.Qcg;
		if (text2 != null)
		{
			n();
			vDY?.Navigate(P_0.E(text2));
		}
	}

	private async Task b()
	{
		CoreWebView2CompositionController coreWebView2CompositionController = await T();
		if (coreWebView2CompositionController != null)
		{
			vFs = null;
			coreWebView2CompositionController.ZoomFactor = 1.0;
			int num = Math.Max(1, vFU.Count);
			R__dup101171(280, 46 + num * 44 + 44);
			coreWebView2CompositionController.CoreWebView2.NavigateToString(m());
			v__dup101159(coreWebView2CompositionController);
		}
	}

	private async Task o(R P_0, string P_1)
	{
		CoreWebView2CompositionController coreWebView2CompositionController = await T();
		if (coreWebView2CompositionController != null)
		{
			vFs = P_0.R__dup101272();
			coreWebView2CompositionController.ZoomFactor = 1.0;
			R__dup101171(800, 600);
			coreWebView2CompositionController.CoreWebView2.Navigate(P_0.E(P_1));
			v__dup101159(coreWebView2CompositionController);
		}
	}

	private void v__dup101159(CoreWebView2CompositionController P_0)
	{
		P_0.IsVisible = true;
		vFS = true;
		try
		{
			P_0.MoveFocus(CoreWebView2MoveFocusReason.Programmatic);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yk() + ex.Message);
		}
		E__dup101178();
	}

	private async Task j()
	{
		string text = vFs;
		int[] array = new int[2] { 350, 900 };
		for (int i = 0; i < array.Length; i++)
		{
			await Task.Delay(array[i]);
			if (vFc == null || !vFS || vFs != text)
			{
				break;
			}
			try
			{
				string text2 = JsonSerializer.Deserialize<string>(await vFc.CoreWebView2.ExecuteScriptAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVL()));
				int[] array2 = ((text2 != null) ? JsonSerializer.Deserialize<int[]>(text2) : null);
				if (array2 == null || array2.Length != 2)
				{
					continue;
				}
				int num = array2[0];
				int num2 = array2[1];
				if (num >= 60 && num2 >= 40)
				{
					double num3 = Math.Clamp((Q__dup101174().B().Width - 8f * (float)Y()) / (float)Y() / (float)Math.Min(num, 800), 0.6, 1.0);
					if (Math.Abs(vFc.ZoomFactor - num3) > 0.01)
					{
						vFc.ZoomFactor = num3;
					}
					R__dup101171((int)Math.Ceiling((double)Math.Clamp(num, 160, 800) * num3), (int)Math.Ceiling((double)Math.Clamp(num2, 60, 600) * num3));
				}
			}
			catch (Exception ex) when ((ex is JsonException || ex is InvalidOperationException || ex is COMException) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVy() + ex.Message);
				break;
			}
		}
	}

	private void R__dup101171(int P_0, int P_1)
	{
		if (vFc == null || (object)vFh == null || vDV == null || vDK == null)
		{
			return;
		}
		float num = (float)Y();
		SKRect sKRect = Q__dup101174().B();
		float num2 = MathF.Min((float)P_0 * num, sKRect.Width - 8f * num);
		float num3 = MathF.Min((float)P_1 * num, sKRect.Height - 8f * num);
		float num4 = MathF.Min(vFY.Right + 4f * num, sKRect.Right - 4f * num);
		float num5 = MathF.Max(sKRect.Left + 4f * num, num4 - num2);
		vFV = SKRect.Create(MathF.Round(num5), MathF.Round(sKRect.Top + 4f * num), MathF.Round(num2), MathF.Round(num3));
		try
		{
			vFc.Bounds = new Rectangle(0, 0, (int)vFV.Width, (int)vFV.Height);
			vFh.SetOffsetX(vFV.Left).CheckError();
			vFh.SetOffsetY(vFV.Top).CheckError();
			IDCompositionRectangleClip iDCompositionRectangleClip = vDV.p().CreateRectangleClip();
			float num6 = 12f * num;
			iDCompositionRectangleClip.SetLeft(0f).CheckError();
			iDCompositionRectangleClip.SetTop(0f).CheckError();
			iDCompositionRectangleClip.SetRight(vFV.Width).CheckError();
			iDCompositionRectangleClip.SetBottom(vFV.Height).CheckError();
			iDCompositionRectangleClip.SetTopLeftRadiusX(num6).CheckError();
			iDCompositionRectangleClip.SetTopLeftRadiusY(num6).CheckError();
			iDCompositionRectangleClip.SetTopRightRadiusX(num6).CheckError();
			iDCompositionRectangleClip.SetTopRightRadiusY(num6).CheckError();
			iDCompositionRectangleClip.SetBottomLeftRadiusX(num6).CheckError();
			iDCompositionRectangleClip.SetBottomLeftRadiusY(num6).CheckError();
			iDCompositionRectangleClip.SetBottomRightRadiusX(num6).CheckError();
			iDCompositionRectangleClip.SetBottomRightRadiusY(num6).CheckError();
			vFh.SetClip(iDCompositionRectangleClip).CheckError();
			iDCompositionRectangleClip.Dispose();
			vDV.a();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YB() + ex.Message);
		}
	}

	private void n()
	{
		if (!vFS)
		{
			return;
		}
		vFS = false;
		vFK = false;
		vFs = null;
		try
		{
			if (vFc != null)
			{
				vFc.IsVisible = false;
				vFc.CoreWebView2.Navigate(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YX());
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YZ() + ex.Message);
		}
		E__dup101178();
	}

	private void J()
	{
		vFS = false;
		try
		{
			vFc?.Close();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YN() + ex.Message);
		}
		vFc = null;
		if (vFu != null)
		{
			try
			{
				Marshal.ReleaseComObject(vFu);
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YN() + ex2.Message);
			}
			vFu = null;
		}
		vFI?.Dispose();
		vFI = null;
		vFh?.Dispose();
		vFh = null;
		vFH = null;
	}

	private bool E__dup101180(ZU P_0)
	{
		if (vFS)
		{
			return vFV.Contains(P_0.vrf, P_0.vrA);
		}
		return false;
	}

	private void v__dup101160(CoreWebView2MouseEventKind P_0, uint P_1, uint P_2, ZU P_3)
	{
		if (vFc == null)
		{
			return;
		}
		try
		{
			System.Drawing.Point point = ((P_0 == CoreWebView2MouseEventKind.Leave) ? System.Drawing.Point.Empty : new System.Drawing.Point((int)Math.Round((float)P_3.vrf - vFV.Left), (int)Math.Round((float)P_3.vrA - vFV.Top)));
			vFc.SendMouseInput(P_0, (CoreWebView2MouseEventVirtualKeys)P_1, P_2, point);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yl() + ex.Message);
		}
	}

	private bool o(ZU P_0, Part P_1)
	{
		if (!vFS)
		{
			return false;
		}
		if (E__dup101180(P_0))
		{
			try
			{
				vFc?.MoveFocus(CoreWebView2MoveFocusReason.Programmatic);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yk() + ex.Message);
			}
			vFK = true;
			ZV.W__dup100989(vDK.o());
			v__dup101160(CoreWebView2MouseEventKind.LeftButtonDown, 1u, 0u, P_0);
			return true;
		}
		if ((uint)(P_1 - 9) > 1u)
		{
			n();
		}
		return false;
	}

	private void v__dup101161(string? P_0)
	{
		if (P_0 == null)
		{
			return;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			string? text = jsonDocument.RootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YC()).GetString();
			string Ria = (jsonDocument.RootElement.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YM(), out var value) ? value.GetString() : null);
			R Rie = vFU.FirstOrDefault((R r) => r.R__dup101272() == Ria);
			string text2 = text;
			if (!(text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YD()))
			{
				if (!(text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YF()))
				{
					if (!(text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hL()))
					{
						if (!(text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yx()))
						{
							if (text2 == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yp())
							{
								n();
								vFy?.Invoke();
							}
						}
						else
						{
							if ((object)Rie == null)
							{
								return;
							}
							int num = Enumerable.Count(vFf, (QE qE) => qE.W() && qE.E());
							if (!Rie.v().W() && num >= 3)
							{
								return;
							}
							o((QE qE) =>
							{
								if (qE.Q() == Rie.v().Q())
								{
									QE qE2 = qE.k();
									qE2.v(!qE.W());
									return qE2;
								}
								return qE;
							});
						}
					}
					else
					{
						if ((object)Rie == null)
						{
							return;
						}
						o((QE qE) =>
						{
							if (qE.Q() == Rie.v().Q())
							{
								QE qE2 = qE.k();
								qE2.o(!qE.E());
								return qE2;
							}
							return qE;
						});
					}
				}
				else
				{
					string text3 = Rie?.Qcg;
					if (text3 != null)
					{
						n();
						vDY?.Navigate(Rie.E(text3));
					}
				}
			}
			else if ((object)Rie != null)
			{
				o(Rie, vFY);
			}
		}
		catch (Exception ex) when ((ex is JsonException || ex is KeyNotFoundException || ex is InvalidOperationException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yg() + ex.Message);
		}
	}

	private void o(Func<QE, QE> P_0)
	{
		QE[] obj = (QE[])(vFf = vFf.Select(P_0).ToArray());
		vFL?.Invoke(obj);
		CoreWebView2 coreWebView = vDY;
		if (coreWebView != null)
		{
			v__dup101154(coreWebView);
		}
	}

	private string m()
	{
		string value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ya();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.BL());
		defaultInterpolatedStringHandler.AppendFormatted(vFF.R().Red, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
		defaultInterpolatedStringHandler.AppendFormatted(vFF.R().Green, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
		defaultInterpolatedStringHandler.AppendFormatted(vFF.R().Blue, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.By());
		string value2 = defaultInterpolatedStringHandler.ToStringAndClear();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ye());
		stringBuilder.Append(o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yw(), 400)).Append(o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yf(), 500)).Append(o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YA(), 600));
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(1481, 8, stringBuilder2);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yd());
		handler.AppendFormatted(value2);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YO());
		handler.AppendFormatted(value);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YH());
		handler.AppendFormatted(value);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YU());
		handler.AppendFormatted(value);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yc());
		handler.AppendFormatted(value);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yh());
		handler.AppendFormatted(value);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YI());
		handler.AppendFormatted(value2);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yu());
		handler.AppendFormatted(value);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YS());
		stringBuilder3.Append(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YK());
		handler.AppendFormatted(R__dup101172(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zs())));
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YV());
		stringBuilder4.Append(ref handler);
		if (vFU.Count == 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ys());
			handler.AppendFormatted(R__dup101172(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YY())));
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YL());
			stringBuilder5.Append(ref handler);
		}
		foreach (R item in vFU)
		{
			string value3 = R__dup101172(item.R__dup101272());
			string value4 = ((item.k().Length > 0) ? (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yr() + item.k() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YT()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yy());
			string text;
			if (item.Qcp != null)
			{
				text = Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xe());
			}
			else
			{
				text = ((item.Qcg != null) ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yq()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(76, 5, stringBuilder2);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yi());
			handler.AppendFormatted(item.v().E() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yb());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yj());
			handler.AppendFormatted(R__dup101172(text));
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yn());
			handler.AppendFormatted(value3);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YJ());
			handler.AppendFormatted(value4);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ym());
			handler.AppendFormatted(R__dup101172(item.v().R()));
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yz());
			stringBuilder6.Append(ref handler);
			if (item.Qcg != null)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(90, 3, stringBuilder2);
				handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YG());
				handler.AppendFormatted(R__dup101172(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yq())));
				handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YP());
				handler.AppendFormatted(value3);
				handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YJ());
				handler.AppendFormatted(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lo());
				handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lv());
				stringBuilder7.Append(ref handler);
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(88, 4, stringBuilder2);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LR());
			handler.AppendFormatted(item.v().W() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LQ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yj());
			handler.AppendFormatted(R__dup101172(item.v().W() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LW()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LE())));
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lk());
			handler.AppendFormatted(value3);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YJ());
			handler.AppendFormatted(E__dup101181(item.v().W()));
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lv());
			stringBuilder8.Append(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(102, 3, stringBuilder2);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LB());
			handler.AppendFormatted(item.v().E() ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LQ() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Yj());
			handler.AppendFormatted(R__dup101172(item.v().E() ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LZ()) : Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LX())));
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LN());
			handler.AppendFormatted(value3);
			handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ll());
			stringBuilder9.Append(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 1, stringBuilder2);
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LC());
		handler.AppendFormatted(R__dup101172(Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LM())));
		handler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.YL());
		stringBuilder10.Append(ref handler);
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LD());
		return stringBuilder.ToString();
	}

	private static string o(string P_0, string P_1, int P_2)
	{
		string path = Path.Combine(BG.QHL, P_1);
		if (!File.Exists(path))
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(68, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LF());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lx());
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lp());
		defaultInterpolatedStringHandler.AppendFormatted(Convert.ToBase64String(File.ReadAllBytes(path)));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lg());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static string R__dup101172(string P_0)
	{
		return WebUtility.HtmlEncode(P_0);
	}

	private static string E__dup101181(bool P_0)
	{
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.La() + (P_0 ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Le() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lt();
	}

	private void z()
	{
		vxo?.Dispose();
		vxv = -1L;
		vxo = new Timer((object? P_0) =>
		{
			Nl.o__dup100519(() =>
			{
				P_0 = P();
			});
		}, null, 15000, 15000);
	}

	private void G()
	{
		vxo?.Dispose();
		vxo = null;
	}

	private async Task P()
	{
		CoreWebView2 coreWebView = vDY;
		if (coreWebView == null || !vFR)
		{
			vxv = -1L;
			return;
		}
		try
		{
			string text = await coreWebView.ExecuteScriptAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVG());
			if (string.IsNullOrEmpty(text) || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVP())
			{
				vxv = -1L;
				return;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			JsonElement rootElement = jsonDocument.RootElement;
			long @int = rootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vso()).GetInt64();
			long int2 = rootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsv()).GetInt64();
			if (vxv >= 0 && @int >= vxv)
			{
				long num = @int - vxv;
				long num2 = int2 - vxR;
				if (num >= 60 && (double)num2 >= (double)num * 0.05)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string format = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsR();
					InlineArray8<object> buffer = default;
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 0) = num2;
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 1) = num;
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 2) = 15;
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 3) = rootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsQ()).GetInt32();
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 4) = rootElement.GetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.jK()).GetInt32();
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 5) = vFl;
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 6) = vDK?.v() ?? 0;
					NC.v__dup100016<InlineArray8<object>, object>(ref buffer, 7) = vDK?.R() ?? 0;
					WA.o__dup100001(string.Format(invariantCulture, format, NC.o__dup100015<InlineArray8<object>, object>(in buffer, 8)));
				}
			}
			vxv = @int;
			vxR = int2;
		}
		catch (Exception ex)
		{
			vxv = -1L;
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vsE() + ex.Message);
		}
	}

	private async void o(object? sender, CoreWebView2NewWindowRequestedEventArgs P_1)
	{
		Q q = vxQ;
		string uri = P_1.Uri;
		CoreWebView2Deferral coreWebView2Deferral = null;
		try
		{
			coreWebView2Deferral = P_1.GetDeferral();
			P_1.Handled = true;
			Q q2 = await vR();
			if ((object)q2 != null)
			{
				P_1.NewWindow = q2.E();
			}
			else
			{
				vDY?.Navigate(uri);
			}
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVn() + ex.Message);
		}
		try
		{
			coreWebView2Deferral?.Complete();
			if ((object)q != null && (object)q != vxQ)
			{
				v__dup101162(q);
			}
			if (sender is CoreWebView2 coreWebView && coreWebView == vFc?.CoreWebView2)
			{
				n();
			}
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVn() + ex2.Message);
		}
	}

	private async Task<Q?> vR()
	{
		if (vFH == null || vDK == null || vDV == null || (object)vDL == null || (object)vDy == null)
		{
			return null;
		}
		int num = vDb;
		CoreWebView2CompositionController coreWebView2CompositionController = await vFH.CreateCoreWebView2CompositionControllerAsync(vDK.o());
		if (vDK == null || vDV == null || (object)vDL == null || (object)vDy == null || num != vDb)
		{
			coreWebView2CompositionController.Close();
			return null;
		}
		IDCompositionVisual2 iDCompositionVisual = null;
		object obj = null;
		try
		{
			iDCompositionVisual = vDV.p().CreateVisual();
			iDCompositionVisual.SetBorderMode(BorderMode.Soft).CheckError();
			vDL.AddVisual(iDCompositionVisual, true, vDy).CheckError();
			obj = (coreWebView2CompositionController.RootVisualTarget = Marshal.GetObjectForIUnknown(iDCompositionVisual.NativePointer));
			Q q = new Q(coreWebView2CompositionController, iDCompositionVisual, obj);
			o(q);
			vxQ = q;
			coreWebView2CompositionController.IsVisible = vFR;
			Q__dup101176(false);
			if (vFR)
			{
				N__dup101187();
			}
			E__dup101178();
			return q;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vVs() + ex.Message);
			if ((object)iDCompositionVisual != null && obj != null)
			{
				v__dup101162(new Q(coreWebView2CompositionController, iDCompositionVisual, obj));
			}
			else
			{
				try
				{
					coreWebView2CompositionController.Close();
				}
				catch (Exception ex2)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LA() + ex2.Message);
				}
				if ((object)iDCompositionVisual != null)
				{
					try
					{
						vDL?.RemoveVisual(iDCompositionVisual);
					}
					catch (Exception ex3)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LO() + ex3.Message);
					}
					iDCompositionVisual.Dispose();
				}
			}
			return null;
		}
	}

	private void o(Q P_0)
	{
		CoreWebView2CompositionController coreWebView2CompositionController = P_0.v();
		coreWebView2CompositionController.ShouldDetectMonitorScaleChanges = false;
		coreWebView2CompositionController.RasterizationScale = Y();
		SKColor sKColor = vFF.R();
		coreWebView2CompositionController.DefaultBackgroundColor = Color.FromArgb(255, sKColor.Red, sKColor.Green, sKColor.Blue);
		coreWebView2CompositionController.CursorChanged += delegate
		{
			l__dup101188();
		};
		coreWebView2CompositionController.AcceleratorKeyPressed += o;
		CoreWebView2 Rid = P_0.E();
		Rid.Settings.AreDefaultContextMenusEnabled = false;
		Rid.Settings.IsStatusBarEnabled = false;
		Rid.Settings.AreDevToolsEnabled = false;
		Rid.Settings.IsZoomControlEnabled = false;
		Rid.Settings.IsGeneralAutofillEnabled = true;
		Rid.Settings.IsPasswordAutosaveEnabled = true;
		Rid.NewWindowRequested += o;
		AdBlocker.Attach(Rid);
		Rid.WindowCloseRequested += delegate
		{
			Nl.o__dup100519(() =>
			{
				if ((object)vxQ == P_0)
				{
					vQ();
				}
			});
		};
		Rid.SourceChanged += delegate
		{
			if (!vDl && (object)vxQ == P_0)
			{
				vDN = Rid.Source;
				E__dup101178();
			}
		};
		Rid.DocumentTitleChanged += delegate
		{
			E__dup101178();
		};
	}

	private void vQ()
	{
		Q q = vxQ;
		if ((object)q != null)
		{
			vxQ = null;
			v__dup101162(q);
			if (!vDl && vDY != null)
			{
				vDN = (vDq ? Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lw()) : vDY.Source);
			}
			if (vFR)
			{
				N__dup101187();
			}
			E__dup101178();
		}
	}

	private void v__dup101162(Q P_0)
	{
		try
		{
			P_0.v().RootVisualTarget = null;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Lf() + ex.Message);
		}
		try
		{
			P_0.v().Close();
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LA() + ex2.Message);
		}
		try
		{
			Marshal.ReleaseComObject(P_0.Q__dup101273());
		}
		catch (Exception ex3)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ld() + ex3.Message);
		}
		try
		{
			vDL?.RemoveVisual(P_0.R());
			vDV?.a();
		}
		catch (Exception ex4)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.LO() + ex4.Message);
		}
		P_0.R().Dispose();
	}

	private void vE()
	{
		CoreWebView2 coreWebView = QHK;
		if (coreWebView != null && coreWebView.CanGoBack)
		{
			coreWebView.GoBack();
		}
		else if ((object)vxQ != null)
		{
			vQ();
		}
	}

	private void o(object? sender, CoreWebView2AcceleratorKeyPressedEventArgs P_1)
	{
		CoreWebView2KeyEventKind keyEventKind = P_1.KeyEventKind;
		bool flag = ((keyEventKind == CoreWebView2KeyEventKind.KeyDown || keyEventKind == CoreWebView2KeyEventKind.SystemKeyDown) ? true : false);
		if (flag && P_1.VirtualKey == 27)
		{
			P_1.Handled = true;
			if (vFX)
			{
				s();
			}
			else
			{
				e__dup101196();
			}
		}
	}

	[CompilerGenerated]
	private void vW()
	{
		Nl.o__dup100519(() =>
		{
			if (vFR)
			{
				E__dup101178();
			}
		});
	}

	[CompilerGenerated]
	private void vk()
	{
		if (vFR)
		{
			E__dup101178();
		}
	}

	[CompilerGenerated]
	private void vB()
	{
		h();
		E__dup101178();
	}

	[CompilerGenerated]
	private void vX()
	{
		if (!vDj)
		{
			vDK?.R(vFE);
		}
	}

	[CompilerGenerated]
	private void vZ()
	{
		if (vDK != null && !vDj)
		{
			vDK.v(vFe);
		}
	}

	[CompilerGenerated]
	private void vN()
	{
		if (vDs != null)
		{
			vDs.IsVisible = false;
		}
		if ((object)vxQ != null)
		{
			vxQ.v().IsVisible = false;
		}
		A();
		vDK?.o(false);
		vFR = false;
		a__dup101195();
		vDl = false;
		vFC?.Invoke();
	}

	[CompilerGenerated]
	private void vl()
	{
		if (!vDj)
		{
			A();
		}
		vDK?.o(false);
		vFR = false;
		vDl = false;
		if (vDj)
		{
			vDn = true;
			return;
		}
		O();
		vFC?.Invoke();
	}

	[CompilerGenerated]
	private void vC()
	{
		if (vFg)
		{
			vFp.o__dup102077(vDj);
			a__dup101195();
			E__dup101178();
		}
	}

	[CompilerGenerated]
	private void o(object? _, object P_1)
	{
		l__dup101188();
	}

	[CompilerGenerated]
	private void v__dup101163(object? _, object P_1)
	{
		E__dup101178();
	}

	[CompilerGenerated]
	private void vM()
	{
		CoreWebView2 coreWebView = vDY;
		if (coreWebView != null)
		{
			v__dup101154(coreWebView);
		}
	}

	[CompilerGenerated]
	private void o(Task P_0)
	{
		Nl.o__dup100519(() =>
		{
			vDM = 0L;
			E__dup101178();
		});
	}

	[CompilerGenerated]
	private void vD()
	{
		vDM = 0L;
		E__dup101178();
	}

	[CompilerGenerated]
	private void o(object? _, CoreWebView2WebMessageReceivedEventArgs P_1)
	{
		v__dup101161(P_1.TryGetWebMessageAsString());
	}

	[CompilerGenerated]
	private void o(object? _, CoreWebView2NavigationCompletedEventArgs P_1)
	{
		if (vFs != null)
		{
			j();
		}
	}

	[CompilerGenerated]
	private void R__dup101173(object? _, object P_1)
	{
		l__dup101188();
	}

	[CompilerGenerated]
	private void v__dup101164(object? _, CoreWebView2AcceleratorKeyPressedEventArgs P_1)
	{
		CoreWebView2KeyEventKind keyEventKind = P_1.KeyEventKind;
		bool flag = ((keyEventKind == CoreWebView2KeyEventKind.KeyDown || keyEventKind == CoreWebView2KeyEventKind.SystemKeyDown) ? true : false);
		if (flag && P_1.VirtualKey == 27)
		{
			P_1.Handled = true;
			n();
		}
	}

	[CompilerGenerated]
	private void o(object? P_0)
	{
		Nl.o__dup100519(() =>
		{
			P_0 = P();
		});
	}
}

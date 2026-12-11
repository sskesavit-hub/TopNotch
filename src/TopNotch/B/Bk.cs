using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using E;
using NotchPixel.Core.Agents;
using Q;
using W;
using X;
using k;

namespace B;

internal sealed class Bk : IDisposable
{
	[CompilerGenerated]
	private sealed class o
	{
		public Bk RuU;

		public HttpListener Ruc;

		internal Task? o__dup100560()
		{
			return RuU.o__dup100541(Ruc);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public HttpListenerContext Ruh;

		public Bk RuI;

		internal void o()
		{
			try
			{
				RuI.o__dup100542(Ruh);
			}
			finally
			{
				RuI.vkE.Release();
			}
		}
	}

	public const int vWP = 47823;

	private const long vko = 4096L;

	private const long vkv = 4194304L;

	private readonly ConcurrentDictionary<int, int?> vkR = new ConcurrentDictionary<int, int?>();

	private const int vkQ = 4;

	private readonly SemaphoreSlim vkE = new SemaphoreSlim(4, 4);

	private HttpListener? vkW;

	private int vkk;

	[CompilerGenerated]
	private Action<Qb>? vkB;

	[CompilerGenerated]
	private Action<Ev>? vkX;

	[CompilerGenerated]
	private Action<string>? vkZ;

	[CompilerGenerated]
	private Action<string>? vkN;

	[CompilerGenerated]
	private Action<AgentKind, string, int?>? vkl;

	[CompilerGenerated]
	private Action<string, string, IReadOnlyDictionary<string, string>, int?>? vkC;

	[CompilerGenerated]
	private Func<string, bool>? vkM;

	[CompilerGenerated]
	private bool vkD = true;

	[CompilerGenerated]
	private bool vkF;

	private const int vkx = 65536;

	private const int vkp = 8192;

	public Func<string, bool>? QHa
	{
		[CompilerGenerated]
		get
		{
			return vkM;
		}
		[CompilerGenerated]
		set
		{
			vkM = value;
		}
	}

	private static ReadOnlySpan<byte> QHe => "\ufeff"u8;

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100534(Action<Qb>? value)
	{
		Action<Qb> action = vkB;
		Action<Qb> action2;
		do
		{
			action2 = action;
			Action<Qb> value2 = (Action<Qb>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vkB, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100553(Action<Qb>? value)
	{
		Action<Qb> action = vkB;
		Action<Qb> action2;
		do
		{
			action2 = action;
			Action<Qb> value2 = (Action<Qb>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vkB, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100535(Action<Ev>? value)
	{
		Action<Ev> action = vkX;
		Action<Ev> action2;
		do
		{
			action2 = action;
			Action<Ev> value2 = (Action<Ev>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vkX, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100554(Action<Ev>? value)
	{
		Action<Ev> action = vkX;
		Action<Ev> action2;
		do
		{
			action2 = action;
			Action<Ev> value2 = (Action<Ev>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vkX, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100536(Action<string>? value)
	{
		Action<string> action = vkZ;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vkZ, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100555(Action<string>? value)
	{
		Action<string> action = vkZ;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vkZ, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action<string>? value)
	{
		Action<string> action = vkN;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vkN, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action<string>? value)
	{
		Action<string> action = vkN;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vkN, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100537(Action<AgentKind, string, int?>? value)
	{
		Action<AgentKind, string, int?> action = vkl;
		Action<AgentKind, string, int?> action2;
		do
		{
			action2 = action;
			Action<AgentKind, string, int?> value2 = (Action<AgentKind, string, int?>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vkl, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100556(Action<AgentKind, string, int?>? value)
	{
		Action<AgentKind, string, int?> action = vkl;
		Action<AgentKind, string, int?> action2;
		do
		{
			action2 = action;
			Action<AgentKind, string, int?> value2 = (Action<AgentKind, string, int?>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vkl, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100538(Action<string, string, IReadOnlyDictionary<string, string>, int?>? value)
	{
		Action<string, string, IReadOnlyDictionary<string, string>, int?> action = vkC;
		Action<string, string, IReadOnlyDictionary<string, string>, int?> action2;
		do
		{
			action2 = action;
			Action<string, string, IReadOnlyDictionary<string, string>, int?> value2 = (Action<string, string, IReadOnlyDictionary<string, string>, int?>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vkC, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100557(Action<string, string, IReadOnlyDictionary<string, string>, int?>? value)
	{
		Action<string, string, IReadOnlyDictionary<string, string>, int?> action = vkC;
		Action<string, string, IReadOnlyDictionary<string, string>, int?> action2;
		do
		{
			action2 = action;
			Action<string, string, IReadOnlyDictionary<string, string>, int?> value2 = (Action<string, string, IReadOnlyDictionary<string, string>, int?>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vkC, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool v__dup100558()
	{
		return vkD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100539(bool P_0)
	{
		vkD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vkF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100559(bool P_0)
	{
		vkF = P_0;
	}

	[SpecialName]
	public bool Q()
	{
		return vkW?.IsListening ?? false;
	}

	public void o__dup100540(int P_0 = 47823)
	{
		if (vkW != null && vkk == P_0)
		{
			return;
		}
		E();
		vkk = P_0;
		HttpListener Ruc = new HttpListener();
		try
		{
			HttpListenerPrefixCollection prefixes = Ruc.Prefixes;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IR());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ew());
			prefixes.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			Ruc.Start();
			vkW = Ruc;
			Task.Run(() => o__dup100541(Ruc));
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(43, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IF());
			defaultInterpolatedStringHandler2.AppendFormatted(P_0);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ix());
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
		}
		catch (Exception ex) when ((ex is HttpListenerException || ex is ArgumentException || ex is InvalidOperationException) ? true : false)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(38, 2);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ip());
			defaultInterpolatedStringHandler3.AppendFormatted(P_0);
			defaultInterpolatedStringHandler3.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler3.AppendFormatted(ex.Message);
			WA.o__dup100001(defaultInterpolatedStringHandler3.ToStringAndClear());
			try
			{
				Ruc.Close();
			}
			catch (ObjectDisposedException)
			{
			}
		}
	}

	public void E()
	{
		HttpListener httpListener = Interlocked.Exchange(ref vkW, null);
		if (httpListener == null)
		{
			return;
		}
		try
		{
			httpListener.Stop();
			httpListener.Close();
		}
		catch (ObjectDisposedException)
		{
		}
	}

	private async Task o__dup100541(HttpListener P_0)
	{
		while (P_0.IsListening)
		{
			HttpListenerContext Ruh;
			try
			{
				Ruh = await P_0.GetContextAsync();
			}
			catch (HttpListenerException)
			{
				break;
			}
			catch (ObjectDisposedException)
			{
				break;
			}
			if (!vkE.Wait(0))
			{
				try
				{
					o__dup100552(Ruh.Response, 429, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vuk());
				}
				catch (Exception)
				{
				}
				continue;
			}
			Task.Run(() =>
			{
				try
				{
					o__dup100542(Ruh);
				}
				finally
				{
					vkE.Release();
				}
			});
		}
	}

	private void o__dup100542(HttpListenerContext P_0)
	{
		HttpListenerRequest request = P_0.Request;
		HttpListenerResponse response = P_0.Response;
		try
		{
			if (request.Headers[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ig()] != null || request.Headers[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ia()] != null)
			{
				o__dup100552(response, 403, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ie());
				return;
			}
			string text = request.Url?.AbsolutePath;
			if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.It())
			{
				o__dup100543(request, response);
				return;
			}
			bool flag = !v__dup100558();
			if (!flag)
			{
				bool flag2 = ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ix() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iw() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.If() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IA()) ? true : false);
				flag = !flag2;
			}
			if (flag)
			{
				o__dup100552(response, 404, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Id());
				return;
			}
			string text2 = null;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			if (request.HasEntityBody)
			{
				string? contentType = request.ContentType;
				if (contentType != null && contentType.Contains(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IO(), StringComparison.OrdinalIgnoreCase))
				{
					if (request.ContentLength64 < 0 || request.ContentLength64 > 4096)
					{
						o__dup100552(response, 413, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IH());
						return;
					}
					using (StreamReader streamReader = new StreamReader(request.InputStream, request.ContentEncoding))
					{
						char[] array = new char[4096];
						int length = streamReader.ReadBlock(array, 0, array.Length);
						text2 = new string(array, 0, length);
					}
					goto IL_02dc;
				}
			}
			string[] allKeys = request.QueryString.AllKeys;
			foreach (string text3 in allKeys)
			{
				if (text3 != null)
				{
					dictionary[text3] = request.QueryString[text3] ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				}
			}
			goto IL_02dc;
			IL_02dc:
			if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IA())
			{
				string valueOrDefault = dictionary.GetValueOrDefault(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				if (valueOrDefault.Length == 0)
				{
					o__dup100552(response, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ic());
					return;
				}
				vkN?.Invoke(valueOrDefault);
			}
			else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.If())
			{
				string text4 = ((text2 == null) ? dictionary.GetValueOrDefault(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ih(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : o__dup100544(text2));
				if (text4.Length == 0 || !Path.IsPathFullyQualified(text4) || (!File.Exists(text4) && !Directory.Exists(text4)))
				{
					o__dup100552(response, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.II());
					return;
				}
				vkZ?.Invoke(Path.GetFullPath(text4));
			}
			else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iw())
			{
				Ev ev = ((text2 == null) ? Ev.o__dup567(dictionary) : Ev.E(text2));
				if ((object)ev == null)
				{
					o__dup100552(response, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iu());
					return;
				}
				vkX?.Invoke(ev);
			}
			else
			{
				Qb qb = ((text2 == null) ? Qb.o__dup266(dictionary) : Qb.R(text2));
				if ((object)qb == null)
				{
					o__dup100552(response, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IS());
					return;
				}
				vkB?.Invoke(qb);
			}
			o__dup100552(response, 200, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IK());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IV() + ex.Message);
			try
			{
				o__dup100552(response, 500, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Is());
			}
			catch (Exception)
			{
			}
		}
	}

	private void o__dup100543(HttpListenerRequest P_0, HttpListenerResponse P_1)
	{
		if (!R())
		{
			o__dup100551(P_1);
			return;
		}
		string text = P_0.QueryString[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IY()]?.ToLowerInvariant();
		AgentKind? agentKind;
		if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IL())
		{
			agentKind = AgentKind.Claude;
		}
		else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iy())
		{
			agentKind = AgentKind.Codex;
		}
		else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tt())
		{
			agentKind = AgentKind.Hermes;
		}
		else if (text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tf())
		{
			agentKind = AgentKind.Antigravity;
		}
		else
		{
			agentKind = ((!(text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ir())) ? ((AgentKind?)null) : new AgentKind?(AgentKind.Custom));
		}
		AgentKind? agentKind2 = agentKind;
		if (!agentKind2.HasValue)
		{
			o__dup100552(P_1, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IT());
			return;
		}
		string text2 = P_0.QueryString[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Iq()] ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		if (agentKind2 == AgentKind.Custom && !EP.o__dup591(text2))
		{
			o__dup100552(P_1, 400, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ii());
			return;
		}
		if (P_0.ContentLength64 > 4194304)
		{
			o__dup100551(P_1);
			return;
		}
		string text3 = o__dup100545(P_0);
		if (text3 == null)
		{
			o__dup100551(P_1);
			return;
		}
		if (text3.Length == 0)
		{
			text3 = P_0.QueryString[A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IO()] ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		int? value = null;
		int? num = XJ.o(P_0.RemoteEndPoint, vkk);
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (!vkR.TryGetValue(valueOrDefault, out value))
			{
				value = XJ.o(valueOrDefault);
				if (vkR.Count > 64)
				{
					vkR.Clear();
				}
				vkR[valueOrDefault] = value;
			}
		}
		if (Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Zp()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP())
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ib());
			defaultInterpolatedStringHandler.AppendFormatted(P_0.RemoteEndPoint);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ij());
			defaultInterpolatedStringHandler.AppendFormatted(XJ.o(P_0.RemoteEndPoint, vkk)?.ToString() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.In());
			defaultInterpolatedStringHandler.AppendFormatted(value?.ToString() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (agentKind2 == AgentKind.Custom)
		{
			Func<string, bool>? func = QHa;
			o__dup100551(P_1, (func != null && func(text2.Trim())) ? 202 : 204);
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			string[] allKeys = P_0.QueryString.AllKeys;
			foreach (string text4 in allKeys)
			{
				if (text4 != null)
				{
					dictionary[text4] = P_0.QueryString[text4] ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
				}
			}
			vkC?.Invoke(text2.Trim(), text3, dictionary, value);
		}
		else
		{
			o__dup100551(P_1);
			vkl?.Invoke(agentKind2.Value, text3, value);
		}
	}

	private static string o__dup100544(string P_0)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
		JsonElement value;
		return (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ih(), out value) && value.ValueKind == JsonValueKind.String) ? (value.GetString() ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()) : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
	}

	private static string? o__dup100545(HttpListenerRequest P_0)
	{
		byte[] array = ArrayPool<byte>.Shared.Rent(65536);
		try
		{
			byte[] array2 = array;
			int num = 0;
			Stream inputStream = P_0.InputStream;
			while (true)
			{
				if (num == array2.Length)
				{
					byte[] array3 = new byte[(int)Math.Min(4194305L, (long)num * 4L)];
					array2.AsSpan(0, num).CopyTo(array3);
					array2 = array3;
				}
				int num2 = inputStream.Read(array2, num, array2.Length - num);
				if (num2 <= 0)
				{
					break;
				}
				num += num2;
				if ((long)num > 4194304L)
				{
					return null;
				}
			}
			int num3 = (((ReadOnlySpan<byte>)array2.AsSpan(0, num)).StartsWith(QHe) ? QHe.Length : 0);
			Memory<byte> memory = array2.AsMemory(num3, num - num3);
			if (memory.Length <= 65536)
			{
				return Encoding.UTF8.GetString(memory.Span);
			}
			return o__dup100546(memory) ?? Encoding.UTF8.GetString(memory.Span);
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}

	private static string? o__dup100546(ReadOnlyMemory<byte> P_0)
	{
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
			ArrayBufferWriter<byte> arrayBufferWriter = new ArrayBufferWriter<byte>(65536);
			using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(arrayBufferWriter))
			{
				o__dup100547(jsonDocument.RootElement, utf8JsonWriter);
			}
			return Encoding.UTF8.GetString(arrayBufferWriter.WrittenSpan);
		}
		catch (Exception ex) when ((ex is JsonException || ex is InvalidOperationException || ex is ArgumentException) ? true : false)
		{
			return null;
		}
	}

	private static void o__dup100547(JsonElement P_0, Utf8JsonWriter P_1)
	{
		switch (P_0.ValueKind)
		{
		case JsonValueKind.Object:
			P_1.WriteStartObject();
			foreach (JsonProperty item in P_0.EnumerateObject())
			{
				P_1.WritePropertyName(item.Name);
				o__dup100547(item.Value, P_1);
			}
			P_1.WriteEndObject();
			break;
		case JsonValueKind.Array:
			P_1.WriteStartArray();
			foreach (JsonElement item2 in P_0.EnumerateArray())
			{
				o__dup100547(item2, P_1);
			}
			P_1.WriteEndArray();
			break;
		case JsonValueKind.String:
		{
			ReadOnlySpan<byte> rawUtf8Value = JsonMarshal.GetRawUtf8Value(P_0);
			if (rawUtf8Value.Length <= 8194)
			{
				P_1.WriteRawValue(rawUtf8Value, skipInputValidation: true);
				break;
			}
			ReadOnlySpan<byte> readOnlySpan = rawUtf8Value.Slice(1, rawUtf8Value.Length - 1 - 1);
			int num = o__dup100548(readOnlySpan, 8192);
			byte[] array = new byte[num + 2];
			array[0] = (array[^1] = 34);
			readOnlySpan.Slice(0, num).CopyTo(array.AsSpan(1));
			P_1.WriteRawValue(array);
			break;
		}
		default:
			P_0.WriteTo(P_1);
			break;
		}
	}

	private static int o__dup100548(ReadOnlySpan<byte> P_0, int P_1)
	{
		int num = Math.Min(P_0.Length, P_1);
		while (num > 0 && num < P_0.Length && (P_0[num] & 0xC0) == 128)
		{
			num--;
		}
		for (int i = 1; i <= 6 && num - i >= 0; i++)
		{
			int num2 = num - i;
			if (P_0[num2] != 92)
			{
				continue;
			}
			int j;
			for (j = 1; num2 - j >= 0 && P_0[num2 - j] == 92; j++)
			{
			}
			if (j % 2 == 1)
			{
				bool flag = num2 + 1 < num && P_0[num2 + 1] == 117;
				if (num2 + (flag ? 6 : 2) > num)
				{
					num = num2;
				}
				else if (flag && i == 6 && o__dup100549(P_0.Slice(num2 + 2, 2)))
				{
					num = num2;
				}
			}
			break;
		}
		return num;
	}

	private static bool o__dup100549(ReadOnlySpan<byte> P_0)
	{
		byte b = P_0[0];
		bool flag = ((b == 68 || b == 100) ? true : false);
		bool flag2 = flag;
		if (flag2)
		{
			byte b2 = P_0[1];
			bool flag3 = (((uint)(b2 - 56) <= 1u || (uint)(b2 - 65) <= 1u || (uint)(b2 - 97) <= 1u) ? true : false);
			flag2 = flag3;
		}
		return flag2;
	}

	private static string? o__dup100550(Stream P_0, long P_1)
	{
		using StreamReader streamReader = new StreamReader(P_0, Encoding.UTF8);
		StringBuilder stringBuilder = new StringBuilder();
		char[] array = new char[16384];
		int num;
		while ((num = streamReader.Read(array, 0, array.Length)) > 0)
		{
			if (stringBuilder.Length + num > P_1)
			{
				return null;
			}
			stringBuilder.Append(array, 0, num);
		}
		return stringBuilder.ToString();
	}

	private static void o__dup100551(HttpListenerResponse P_0, int P_1 = 204)
	{
		P_0.StatusCode = P_1;
		P_0.ContentLength64 = 0L;
		P_0.Close();
	}

	private static void o__dup100552(HttpListenerResponse P_0, int P_1, string P_2)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(P_2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aw());
		P_0.StatusCode = P_1;
		P_0.ContentType = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IJ();
		P_0.ContentLength64 = bytes.Length;
		P_0.OutputStream.Write(bytes);
		P_0.Close();
	}

	public void Dispose()
	{
		E();
	}
}
internal static class BK
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RyH = new o();

		public static Func<FileInfo, DateTime> RyU;

		internal DateTime o__dup100609(FileInfo P_0)
		{
			return P_0.CreationTime;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public uint Ryc;

		public DateTime Ryh;

		public Action<string> RyI;

		internal async Task? o()
		{
			_ = 1;
			try
			{
				DateTime dateTime = DateTime.UtcNow + vlC;
				while (DateTime.UtcNow < dateTime)
				{
					await Task.Delay(250);
					if (BK.o__dup100594() == Ryc)
					{
						continue;
					}
					if (BK.o__dup100595(8u))
					{
						await Task.Delay(1500);
						string text = BK.o__dup100598(Ryh);
						if (text != null)
						{
							RyI(text);
						}
					}
					break;
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTg() + ex.Message);
			}
			finally
			{
				Interlocked.Exchange(ref vlM, 0);
			}
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public DateTime Ryu;

		internal bool o(FileInfo P_0)
		{
			if (P_0.CreationTime >= Ryu.AddSeconds(-1.0) && !P_0.Name.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSr(), StringComparison.OrdinalIgnoreCase))
			{
				return QZ.o__dup604(P_0.Name, false).HasValue;
			}
			return false;
		}
	}

	private const uint vll = 8u;

	private static readonly TimeSpan vlC = TimeSpan.FromSeconds(60L);

	private static int vlM;

	[DllImport("user32.dll", EntryPoint = "GetClipboardSequenceNumber")]
	private static extern uint o__dup100594();

	[DllImport("user32.dll", EntryPoint = "IsClipboardFormatAvailable")]
	private static extern bool o__dup100595(uint P_0);

	[DllImport("user32.dll", EntryPoint = "OpenClipboard", SetLastError = true)]
	private static extern bool o__dup100596(nint P_0);

	[DllImport("user32.dll", EntryPoint = "CloseClipboard")]
	private static extern bool v__dup100601();

	[DllImport("user32.dll", EntryPoint = "GetClipboardData")]
	private static extern nint v__dup100602(uint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GlobalLock")]
	private static extern nint v__dup100603(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GlobalUnlock")]
	private static extern bool R__dup100605(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "GlobalSize")]
	private static extern nuint Q(nint P_0);

	public static void o__dup100597(Action<string> P_0)
	{
		if (Interlocked.Exchange(ref vlM, 1) == 1)
		{
			return;
		}
		uint Ryc = o__dup100594();
		DateTime Ryh = DateTime.Now;
		Task.Run(async () =>
		{
			_ = 1;
			try
			{
				DateTime dateTime = DateTime.UtcNow + vlC;
				while (DateTime.UtcNow < dateTime)
				{
					await Task.Delay(250);
					if (o__dup100594() != Ryc)
					{
						if (o__dup100595(8u))
						{
							await Task.Delay(1500);
							string text = o__dup100598(Ryh);
							if (text != null)
							{
								P_0(text);
							}
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vTg() + ex.Message);
			}
			finally
			{
				Interlocked.Exchange(ref vlM, 0);
			}
		});
	}

	private static string? o__dup100598(DateTime P_0)
	{
		Directory.CreateDirectory(kD.o__dup100235());
		string text = o__dup100599(kD.o__dup100235(), QZ.o__dup605(DateTime.Now));
		string text2 = v__dup100604(P_0);
		if (text2 != null)
		{
			File.Move(text2, Path.ChangeExtension(text, Path.GetExtension(text2)));
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Vv() + Path.GetFileName(text));
			return Path.ChangeExtension(text, Path.GetExtension(text2));
		}
		byte[] array = R__dup100606();
		if (array == null)
		{
			return null;
		}
		string text3 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VR();
		using (MemoryStream stream = new MemoryStream(o__dup100600(array)))
		{
			using Bitmap bitmap = new Bitmap(stream);
			bitmap.Save(text3, ImageFormat.Png);
		}
		File.Move(text3, text);
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.VQ() + Path.GetFileName(text));
		return text;
	}

	private static string? v__dup100604(DateTime P_0)
	{
		try
		{
			return (from fileInfo in new DirectoryInfo(kD.o__dup100235()).EnumerateFiles()
				where fileInfo.CreationTime >= P_0.AddSeconds(-1.0) && !fileInfo.Name.StartsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSr(), StringComparison.OrdinalIgnoreCase) && QZ.o__dup604(fileInfo.Name, false).HasValue
				orderby fileInfo.CreationTime descending
				select fileInfo).FirstOrDefault()?.FullName;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			return null;
		}
	}

	private static string o__dup100599(string P_0, string P_1)
	{
		string text = Path.Combine(P_0, P_1);
		int num = 2;
		while (File.Exists(text))
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 3);
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileNameWithoutExtension(P_1));
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetExtension(P_1));
			text = Path.Combine(P_0, defaultInterpolatedStringHandler.ToStringAndClear());
			num++;
		}
		return text;
	}

	private static byte[]? R__dup100606()
	{
		for (int i = 0; i < 5; i++)
		{
			if (o__dup100596((nint)0))
			{
				break;
			}
			if (i == 4)
			{
				return null;
			}
			Thread.Sleep(60);
		}
		try
		{
			nint num = v__dup100602(8u);
			if (num == 0)
			{
				return null;
			}
			nint num2 = v__dup100603(num);
			if (num2 == 0)
			{
				return null;
			}
			try
			{
				int num3 = (int)Q(num);
				if (num3 < 40)
				{
					return null;
				}
				byte[] array = new byte[num3];
				Marshal.Copy(num2, array, 0, num3);
				return array;
			}
			finally
			{
				R__dup100605(num);
			}
		}
		finally
		{
			v__dup100601();
		}
	}

	private static byte[] o__dup100600(byte[] P_0)
	{
		int num = BitConverter.ToInt32(P_0, 0);
		ushort num2 = BitConverter.ToUInt16(P_0, 14);
		int num3 = BitConverter.ToInt32(P_0, 16);
		int num4 = BitConverter.ToInt32(P_0, 32);
		int num5 = ((num == 40) ? (num3 switch
		{
			3 => 12, 
			6 => 16, 
			_ => 0, 
		}) : 0);
		int num6 = num5;
		int num7 = ((num2 <= 8) ? (((num4 > 0) ? num4 : (1 << (int)num2)) * 4) : 0);
		byte[] array = new byte[14 + P_0.Length];
		array[0] = 66;
		array[1] = 77;
		BitConverter.GetBytes(array.Length).CopyTo(array, 2);
		BitConverter.GetBytes(14 + num + num6 + num7).CopyTo(array, 10);
		P_0.CopyTo(array, 14);
		return array;
	}
}

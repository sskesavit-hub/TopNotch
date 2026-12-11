using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using N;
using W;
using o;
using v;

namespace B;

internal sealed class BC : IDisposable
{
	public const string vBd = "1.1.1.1";

	private static readonly TimeSpan vBO = TimeSpan.FromSeconds(2L);

	private const int vBH = 1500;

	private readonly Timer vBU;

	private readonly Ping vBc = new Ping();

	private volatile string vBh = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DG();

	private volatile m vBI = m.RR;

	private int vBu;

	private bool vBS;

	[CompilerGenerated]
	private Action? vBK;

	public BC()
	{
		vBU = new Timer((object? P_0) =>
		{
			P_0 = Q();
		}, null, -1, -1);
	}

	[SpecialName]
	public m o()
	{
		return vBI;
	}

	[SpecialName]
	public string v()
	{
		return vBh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(Action? P_0)
	{
		Action action = vBK;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vBK, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = vBK;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vBK, value, action2);
		}
		while ((object)action != action2);
	}

	public void o(string? P_0)
	{
		string text = (string.IsNullOrWhiteSpace(P_0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.DG() : P_0.Trim());
		if (!(text == vBh))
		{
			vBh = text;
			vBI = m.RR;
		}
	}

	[SpecialName]
	public bool R()
	{
		return vBS;
	}

	[SpecialName]
	public void o(bool P_0)
	{
		if (vBS != P_0)
		{
			vBS = P_0;
			vBU.Change(P_0 ? TimeSpan.Zero : Timeout.InfiniteTimeSpan, P_0 ? vBO : Timeout.InfiniteTimeSpan);
		}
	}

	private async Task Q()
	{
		if (Interlocked.Exchange(ref vBu, 1) == 1)
		{
			return;
		}
		string text = vBh;
		double? num = null;
		try
		{
			PingReply pingReply = await vBc.SendPingAsync(text, 1500);
			if (pingReply.Status == IPStatus.Success)
			{
				num = pingReply.RoundtripTime;
			}
		}
		catch (Exception ex) when ((ex is PingException || ex is InvalidOperationException || ex is ArgumentException) ? true : false)
		{
		}
		finally
		{
			Interlocked.Exchange(ref vBu, 0);
		}
		if (!(text != vBh))
		{
			vBI = vBI.o__dup139(num);
			vBK?.Invoke();
		}
	}

	public void Dispose()
	{
		vBU.Dispose();
		vBc.Dispose();
	}

	[CompilerGenerated]
	private void o(object? P_0)
	{
		P_0 = Q();
	}
}
internal sealed class Bc : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RYF = new o();

		public static Func<BU, string> RYx;

		internal string o__dup100036(BU P_0)
		{
			return P_0.v();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public IReadOnlySet<string> RYp;

		internal bool o(BU P_0)
		{
			return !RYp.Contains(P_0.v());
		}
	}

	public const int vNZ = 12;

	private volatile BU[] vNN = Array.Empty<BU>();

	private Nx? vNl;

	[CompilerGenerated]
	private bool vNC;

	[CompilerGenerated]
	private bool vNM = true;

	[CompilerGenerated]
	private Action? vND;

	[CompilerGenerated]
	private Action<IReadOnlyList<BU>>? vNF;

	[CompilerGenerated]
	private Action<int>? vNx;

	[CompilerGenerated]
	private Action<bool>? vNp;

	public IReadOnlyList<BU> QHU => vNN;

	[SpecialName]
	[CompilerGenerated]
	public bool v__dup100019()
	{
		return vNC;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100027(bool P_0)
	{
		vNC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool R()
	{
		return vNM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100020(bool P_0)
	{
		vNM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100028(Action? P_0)
	{
		Action action = vND;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vND, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100021(Action? P_0)
	{
		Action action = vND;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vND, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100029(Action<IReadOnlyList<BU>>? value)
	{
		Action<IReadOnlyList<BU>> action = vNF;
		Action<IReadOnlyList<BU>> action2;
		do
		{
			action2 = action;
			Action<IReadOnlyList<BU>> value2 = (Action<IReadOnlyList<BU>>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vNF, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100022(Action<IReadOnlyList<BU>>? value)
	{
		Action<IReadOnlyList<BU>> action = vNF;
		Action<IReadOnlyList<BU>> action2;
		do
		{
			action2 = action;
			Action<IReadOnlyList<BU>> value2 = (Action<IReadOnlyList<BU>>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vNF, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100030(Action<int>? P_0)
	{
		Action<int> action = vNx;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vNx, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100023(Action<int>? P_0)
	{
		Action<int> action = vNx;
		Action<int> action2;
		do
		{
			action2 = action;
			Action<int> value = (Action<int>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vNx, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100031(Action<bool>? P_0)
	{
		Action<bool> action = vNp;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vNp, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100024(Action<bool>? P_0)
	{
		Action<bool> action = vNp;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vNp, value, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup100032(nint P_0)
	{
		vNl = new Nx(P_0);
		vNl.o__dup100658((bool flag) =>
		{
			if (R())
			{
				o__dup100027(flag);
				vNp?.Invoke(flag);
			}
		});
		vNl.o__dup100659((IReadOnlyList<string> readOnlyList) =>
		{
			if (R())
			{
				o__dup100033(readOnlyList);
			}
		});
	}

	public void o__dup100033(IReadOnlyList<string> P_0)
	{
		List<BU> list = new List<BU>();
		foreach (string item in P_0)
		{
			if (!string.IsNullOrWhiteSpace(item))
			{
				bool flag = Directory.Exists(item);
				if (flag || File.Exists(item))
				{
					string fileName = Path.GetFileName(item.TrimEnd(new char[2] { '\\', '/' }));
					string text = (flag ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : Path.GetExtension(fileName).TrimStart('.').ToUpperInvariant());
					list.Add(new BU(item, fileName, text, flag));
				}
			}
		}
		vR.o<BU> o2 = vR.o__dup554(vNN, list, (BU bU) => bU.v(), 12);
		vNN = o2.v().ToArray();
		vND?.Invoke();
		if (o2.R().Count > 0)
		{
			vNF?.Invoke(o2.R());
		}
		if (o2.Q() > 0)
		{
			vNx?.Invoke(o2.Q());
		}
	}

	public void o__dup100034(int P_0)
	{
		BU[] array = vNN;
		if (P_0 >= 0 && P_0 < array.Length)
		{
			BU[] subArray = array[..P_0];
			BU[] subArray2 = array[(P_0 + 1)..];
			int num = 0;
			BU[] array2 = new BU[subArray.Length + subArray2.Length];
			ReadOnlySpan<BU> readOnlySpan = new ReadOnlySpan<BU>(subArray);
			readOnlySpan.CopyTo(new Span<BU>(array2).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			ReadOnlySpan<BU> readOnlySpan2 = new ReadOnlySpan<BU>(subArray2);
			readOnlySpan2.CopyTo(new Span<BU>(array2).Slice(num, readOnlySpan2.Length));
			num += readOnlySpan2.Length;
			vNN = array2;
			vND?.Invoke();
		}
	}

	public void Q()
	{
		if (vNN.Length != 0)
		{
			vNN = Array.Empty<BU>();
			vND?.Invoke();
		}
	}

	public void o__dup100035(IReadOnlySet<string> P_0)
	{
		BU[] array = vNN;
		BU[] array2 = array.Where((BU bU) => !P_0.Contains(bU.v())).ToArray();
		if (array2.Length != array.Length)
		{
			vNN = array2;
			vND?.Invoke();
		}
	}

	public static void v__dup100025(IReadOnlyList<string> P_0)
	{
		if (P_0.Count != 0)
		{
			Nx.o__dup100664(P_0);
		}
	}

	public void v__dup100026(int P_0)
	{
		BU[] array = vNN;
		if (P_0 < 0 || P_0 >= array.Length)
		{
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo(array[P_0].v())
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ki() + ex.Message);
		}
	}

	public void Dispose()
	{
		vNl?.Dispose();
	}

	[CompilerGenerated]
	private void R(bool P_0)
	{
		if (R())
		{
			o__dup100027(P_0);
			vNp?.Invoke(P_0);
		}
	}

	[CompilerGenerated]
	private void R(IReadOnlyList<string> P_0)
	{
		if (R())
		{
			o__dup100033(P_0);
		}
	}
}

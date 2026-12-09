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
using v;

namespace B;

internal sealed class BI : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RYL = new o();

		public static Func<va, Uri> RYy;

		public static Func<va, Uri> RYr;

		internal Uri o__dup100378(va P_0)
		{
			return P_0.v();
		}

		internal Uri v(va P_0)
		{
			return P_0.v();
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public IReadOnlyList<va> RYT;

		internal va o(Uri P_0)
		{
			return RYT.FirstOrDefault((va va2) => va2.v() == P_0) ?? new va(P_0, Array.Empty<vg>());
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public Uri RYq;

		internal bool o(va P_0)
		{
			return P_0.v() == RYq;
		}
	}

	[CompilerGenerated]
	private sealed class Q
	{
		public IReadOnlyList<va> RYi;

		public vg[] RYb;

		internal va o(va P_0)
		{
			int num = RYi.Select((va va2) => va2.v()).ToList().IndexOf(P_0.v());
			if (num < 0)
			{
				return P_0;
			}
			return P_0.o__dup17(RYb[num]);
		}
	}

	private static readonly TimeSpan vNA = TimeSpan.FromMinutes(1L);

	private readonly HttpClient vNd = new HttpClient(new SocketsHttpHandler
	{
		AllowAutoRedirect = true,
		MaxAutomaticRedirections = 5
	})
	{
		Timeout = TimeSpan.FromSeconds(10L)
	};

	private readonly Timer vNO;

	private volatile IReadOnlyList<va> vNH = Array.Empty<va>();

	private int vNU;

	private bool vNc;

	[CompilerGenerated]
	private Action? vNh;

	public BI()
	{
		vNO = new Timer((object? P_0) =>
		{
			P_0 = R__dup100377();
		}, null, -1, -1);
		vNd.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wh());
	}

	[SpecialName]
	public IReadOnlyList<va> o__dup100368()
	{
		return vNH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100369(Action? P_0)
	{
		Action action = vNh;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vNh, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100375(Action? P_0)
	{
		Action action = vNh;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vNh, value, action2);
		}
		while ((object)action != action2);
	}

	public void o__dup100370(IReadOnlyList<Uri> P_0)
	{
		IReadOnlyList<va> RYT = vNH;
		if (RYT.Select((va va2) => va2.v()).SequenceEqual(P_0))
		{
			return;
		}
		List<va> list = new List<va>();
		list.AddRange(P_0.Select((Uri uri) => RYT.FirstOrDefault((va va2) => va2.v() == uri) ?? new va(uri, Array.Empty<vg>())));
		vNH = new _003C_003Ez__ReadOnlyList<va>(list);
		if (vNc)
		{
			vNO.Change(TimeSpan.Zero, vNA);
		}
		vNh?.Invoke();
	}

	[SpecialName]
	public bool v__dup100376()
	{
		return vNc;
	}

	[SpecialName]
	public void o__dup100371(bool P_0)
	{
		if (vNc != P_0)
		{
			vNc = P_0;
			vNO.Change(P_0 ? TimeSpan.Zero : Timeout.InfiniteTimeSpan, P_0 ? vNA : Timeout.InfiniteTimeSpan);
		}
	}

	private async Task R__dup100377()
	{
		if (Interlocked.Exchange(ref vNU, 1) == 1)
		{
			return;
		}
		try
		{
			IReadOnlyList<va> RYi = vNH;
			vg[] RYb = await Task.WhenAll(RYi.Select((va P_0) => o__dup100372(P_0.v())));
			BI bI = this;
			List<va> list = new List<va>();
			list.AddRange(vNH.Select((va P_0) =>
			{
				int num = RYi.Select((va va2) => va2.v()).ToList().IndexOf(P_0.v());
				return (num < 0) ? P_0 : P_0.o__dup17(RYb[num]);
			}));
			bI.vNH = new _003C_003Ez__ReadOnlyList<va>(list);
			vNh?.Invoke();
		}
		finally
		{
			Interlocked.Exchange(ref vNU, 0);
		}
	}

	private async Task<vg> o__dup100372(Uri P_0)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			using HttpResponseMessage httpResponseMessage = await vNd.SendAsync(new HttpRequestMessage(HttpMethod.Head, P_0), HttpCompletionOption.ResponseHeadersRead);
			HttpResponseMessage httpResponseMessage2 = httpResponseMessage;
			HttpResponseMessage httpResponseMessage3 = null;
			int statusCode = (int)httpResponseMessage.StatusCode;
			if ((statusCode == 405 || statusCode == 501) ? true : false)
			{
				httpResponseMessage2 = (httpResponseMessage3 = await vNd.SendAsync(new HttpRequestMessage(HttpMethod.Get, P_0), HttpCompletionOption.ResponseHeadersRead));
			}
			using (httpResponseMessage3)
			{
				int statusCode2 = (int)httpResponseMessage2.StatusCode;
				return new vg(statusCode2 < 400, statusCode2, stopwatch.Elapsed.TotalMilliseconds, DateTimeOffset.Now);
			}
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException || ex is InvalidOperationException) ? true : false)
		{
			return new vg(false, null, null, DateTimeOffset.Now);
		}
	}

	public void Dispose()
	{
		vNO.Dispose();
		vNd.Dispose();
	}

	[CompilerGenerated]
	private void o__dup100373(object? P_0)
	{
		P_0 = R__dup100377();
	}

	[CompilerGenerated]
	private Task<vg> o__dup100374(va P_0)
	{
		return o__dup100372(P_0.v());
	}
}
public sealed class Bi : IEquatable<Bi>
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RTl = new o();

		public static Func<string, bool> RTC;

		internal bool o__dup100427(string P_0)
		{
			return P_0.Length > 0;
		}
	}

	[CompilerGenerated]
	private  string vMM;

	[CompilerGenerated]
	private  string vMD;

	[CompilerGenerated]
	private  string vMF;

	[CompilerGenerated]
	private  double vMx;

	[CompilerGenerated]
	private  double vMp;

	[CompilerGenerated]
	private Type QHh
	{
		[CompilerGenerated]
		get
		{
			return typeof(Bi);
		}
	}

	public Bi(string P_0, string P_1, string P_2, double P_3, double P_4)
	{
		vMM = P_0;
		vMD = P_1;
		vMF = P_2;
		vMx = P_3;
		vMp = P_4;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vMM;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100423(string P_0)
	{
		vMM = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vMD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vMD = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vMF;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vMF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double E()
	{
		return vMx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100424(double P_0)
	{
		vMx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double W()
	{
		return vMp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(double P_0)
	{
		vMp = P_0;
	}

	[SpecialName]
	public string k()
	{
		return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), new string[3]
		{
			v(),
			R(),
			Q()
		}.Where((string P_0) => P_0.Length > 0).Distinct());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sR());
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
		if (o__dup100425(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool o__dup100425(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NL());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sQ());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sE());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sW());
		P_0.Append(E().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.sk());
		P_0.Append(W().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.es());
		P_0.Append((object?)k());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Bi? P_0, Bi? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Bi? P_0, Bi? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(QHh) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vMM)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vMD)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vMF)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vMx)) * -1521134295 + EqualityComparer<double>.Default.GetHashCode(vMp);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Bi);
	}

	[CompilerGenerated]
	public bool Equals(Bi? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHh == P_0.QHh && EqualityComparer<string>.Default.Equals(vMM, P_0.vMM) && EqualityComparer<string>.Default.Equals(vMD, P_0.vMD) && EqualityComparer<string>.Default.Equals(vMF, P_0.vMF) && EqualityComparer<double>.Default.Equals(vMx, P_0.vMx))
			{
				return EqualityComparer<double>.Default.Equals(vMp, P_0.vMp);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Bi B()
	{
		return new Bi(this);
	}

	[CompilerGenerated]
	private Bi(Bi P_0)
	{
		vMM = P_0.vMM;
		vMD = P_0.vMD;
		vMF = P_0.vMF;
		vMx = P_0.vMx;
		vMp = P_0.vMp;
	}

	[CompilerGenerated]
	public void o__dup100426(out string P_0, out string P_1, out string P_2, out double P_3, out double P_4)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
	}
}

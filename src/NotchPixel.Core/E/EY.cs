using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;
using NotchPixel.Core.Agents;
using Q;

namespace E;

public sealed class EY(EO P_0, X509Certificate2 P_1, Action<string>? log = null, int P_3 = 32) : IDisposable
{
	[CompilerGenerated]
	private sealed class o
	{
		public EY AZ;

		public TcpListener AN;

		internal Task? o__dup701()
		{
			return AZ.o__dup694(AN, AZ.xA.Token);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public EY Al;

		public CancellationToken AC;
	}

	[CompilerGenerated]
	private sealed class R
	{
		public TcpClient AM;

		public v AD;

		internal async Task? o()
		{
			try
			{
				await AD.Al.o__dup695(AM, AD.AC);
			}
			catch (Exception ex) when ((ex is IOException || ex is SocketException || ex is OperationCanceledException || ex is ObjectDisposedException || ex is AuthenticationException) ? true : false)
			{
			}
			catch (Exception ex2)
			{
				AD.Al.xF?.Invoke(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.JR() + ex2.Message);
			}
			finally
			{
				AM.Dispose();
				AD.Al.xw.Release();
			}
		}
	}

	[CompilerGenerated]
	private EO xM = P_0;

	[CompilerGenerated]
	private X509Certificate2 xD = P_1;

	[CompilerGenerated]
	private Action<string>? xF = log;

	private static readonly TimeSpan xx = TimeSpan.FromSeconds(10L);

	private static readonly TimeSpan xp = TimeSpan.FromSeconds(30L);

	private static readonly TimeSpan xg = TimeSpan.FromSeconds(1L);

	private const int xa = 16384;

	private const int xe = 1048576;

	private readonly object xt = new object();

	private readonly SemaphoreSlim xw = new SemaphoreSlim(P_3, P_3);

	private TcpListener? xf;

	private CancellationTokenSource? xA;

	[CompilerGenerated]
	private int xd;

	[SpecialName]
	[CompilerGenerated]
	public int o__dup691()
	{
		return xd;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup692(int P_0)
	{
		xd = P_0;
	}

	public void o__dup693(IPAddress P_0, int P_1)
	{
		lock (xt)
		{
			if (xf == null)
			{
				TcpListener AN = new TcpListener(P_0, P_1)
				{
					ExclusiveAddressUse = true
				};
				AN.Start(16);
				o__dup692(((IPEndPoint)AN.LocalEndpoint).Port);
				xf = AN;
				xA = new CancellationTokenSource();
				Task.Run(() => o__dup694(AN, xA.Token));
			}
		}
	}

	public void v__dup699()
	{
		lock (xt)
		{
			if (xf == null)
			{
				return;
			}
			xf.Stop();
			xf = null;
			xA?.Cancel();
			xA?.Dispose();
			xA = null;
		}
		xM.v();
	}

	private async Task o__dup694(TcpListener P_0, CancellationToken P_1)
	{
		while (!P_1.IsCancellationRequested)
		{
			TcpClient AM;
			try
			{
				AM = await P_0.AcceptTcpClientAsync(P_1);
			}
			catch (Exception ex) when ((ex is SocketException || ex is ObjectDisposedException || ex is OperationCanceledException || ex is InvalidOperationException) ? true : false)
			{
				break;
			}
			if (!xw.Wait(0))
			{
				xF?.Invoke(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jD());
				AM.Dispose();
				continue;
			}
			Task.Run(async () =>
			{
				try
				{
					await o__dup695(AM, P_1);
				}
				catch (Exception ex2) when ((ex2 is IOException || ex2 is SocketException || ex2 is OperationCanceledException || ex2 is ObjectDisposedException || ex2 is AuthenticationException) ? true : false)
				{
				}
				catch (Exception ex3)
				{
					xF?.Invoke(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.JR() + ex3.Message);
				}
				finally
				{
					AM.Dispose();
					xw.Release();
				}
			}, CancellationToken.None);
		}
	}

	private async Task o__dup695(TcpClient P_0, CancellationToken P_1)
	{
		P_0.NoDelay = true;
		string text = (P_0.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString() ?? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		await using SslStream sslStream = new SslStream(P_0.GetStream(), leaveInnerStreamOpen: false);
		using (CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1))
		{
			cancellationTokenSource.CancelAfter(xx);
			await sslStream.AuthenticateAsServerAsync(new SslServerAuthenticationOptions
			{
				ServerCertificate = xD
			}, cancellationTokenSource.Token);
		}
		byte[] array = new byte[16384];
		int num = 0;
		while (!P_1.IsCancellationRequested)
		{
			using (CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1))
			{
				cancellationTokenSource.CancelAfter(xp);
				int num2 = -1;
				while (true)
				{
					if (num2 < 0)
					{
						num2 = ((ReadOnlySpan<byte>)array.AsSpan(0, num)).IndexOf((ReadOnlySpan<byte>)QK.NG);
						if (num2 < 0)
						{
							if (num == array.Length)
							{
								await o__dup698(sslStream, v__dup700(400), false, P_1);
								break;
							}
							int num3 = await sslStream.ReadAsync(array.AsMemory(num), cancellationTokenSource.Token);
							if (num3 == 0)
							{
								break;
							}
							num += num3;
							continue;
						}
					}
					QS qS = QK.o(Encoding.UTF8.GetString(array, 0, num2));
					int num4 = num2 + QK.NG.Length;
					if ((object)qS == null || qS.W() < 0)
					{
						await o__dup698(sslStream, v__dup700(400), false, P_1);
						break;
					}
					if (qS.W() > 4096)
					{
						await o__dup698(sslStream, v__dup700(413), false, P_1);
						await o__dup696(sslStream, P_1);
						break;
					}
					byte[] array2 = new byte[qS.W()];
					int num5 = Math.Min(num - num4, array2.Length);
					array.AsSpan(num4, num5).CopyTo(array2);
					while (true)
					{
						if (num5 < array2.Length)
						{
							int num6 = await sslStream.ReadAsync(array2.AsMemory(num5), cancellationTokenSource.Token);
							if (num6 == 0)
							{
								goto end_IL_04a3;
							}
							num5 += num6;
							continue;
						}
						int num7 = num4 + array2.Length;
						int num8 = Math.Max(0, num - num7);
						array.AsSpan(num7, num8).CopyTo(array);
						num = num8;
						Ed ed = xM.o__dup491(new EA(qS.v(), qS.R(), o__dup697(qS, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jF()), qS.k(), o__dup697(qS, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jx()), array2, text, o__dup697(qS, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jp())));
						bool flag = !o__dup697(qS, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jg()).Equals(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.VT(), StringComparison.OrdinalIgnoreCase);
						await o__dup698(sslStream, ed, flag, P_1);
						if (!flag)
						{
							goto end_IL_04a3;
						}
						break;
					}
					goto IL_0b1a;
					continue;
					end_IL_04a3:
					break;
				}
			}
			break;
			IL_0b1a:;
		}
	}

	private static async Task o__dup696(Stream P_0, CancellationToken P_1)
	{
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(P_1);
		cancellationTokenSource.CancelAfter(xg);
		byte[] array = new byte[16384];
		int num = 1048576;
		try
		{
			while (num > 0)
			{
				int num2 = await P_0.ReadAsync(array, cancellationTokenSource.Token);
				if (num2 == 0)
				{
					break;
				}
				num -= num2;
			}
		}
		catch (Exception ex) when ((ex is OperationCanceledException || ex is IOException) ? true : false)
		{
		}
	}

	private static string o__dup697(QS P_0, string P_1)
	{
		return P_0.E().GetValueOrDefault(P_1, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ());
	}

	private static Ed v__dup700(int P_0)
	{
		return new Ed(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sG(), Encoding.UTF8.GetBytes(QK.o(P_0) + AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sP()), AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Sn());
	}

	private static async Task o__dup698(Stream P_0, Ed P_1, bool P_2, CancellationToken P_3)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 7);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HC());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.v());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw());
		defaultInterpolatedStringHandler.AppendFormatted(QK.o(P_1.v()));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HM());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.R());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HD());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.Q().Length);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.ja());
		defaultInterpolatedStringHandler.AppendFormatted(P_1.E());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB());
		defaultInterpolatedStringHandler.AppendFormatted(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.je());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jt());
		defaultInterpolatedStringHandler.AppendFormatted(P_2 ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jw() : AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.VT());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.jf());
		string s = defaultInterpolatedStringHandler.ToStringAndClear();
		await P_0.WriteAsync(Encoding.ASCII.GetBytes(s), P_3);
		if (P_1.Q().Length != 0)
		{
			await P_0.WriteAsync(P_1.Q(), P_3);
		}
		await P_0.FlushAsync(P_3);
	}

	public void Dispose()
	{
		v__dup699();
		xw.Dispose();
	}
}
public sealed class Ey : IEquatable<Ey>
{
	[CompilerGenerated]
	private  AgentKind xK;

	[CompilerGenerated]
	private  string xV;

	[CompilerGenerated]
	private  string xs;

	[CompilerGenerated]
	private  AgentState xY;

	[CompilerGenerated]
	private  string xL;

	[CompilerGenerated]
	private  DateTimeOffset xy;

	[CompilerGenerated]
	private  DateTimeOffset xr;

	[CompilerGenerated]
	private  int? xT;

	[CompilerGenerated]
	private  string xq;

	[CompilerGenerated]
	private  string xi;

	[CompilerGenerated]
	private Type Qdg
	{
		[CompilerGenerated]
		get
		{
			return typeof(Ey);
		}
	}

	public Ey(AgentKind P_0, string P_1, string P_2, AgentState P_3, string P_4, DateTimeOffset P_5, DateTimeOffset P_6, int? P_7, string P_8 = "", string P_9 = "")
	{
		xK = P_0;
		xV = P_1;
		xs = P_2;
		xY = P_3;
		xL = P_4;
		xy = P_5;
		xr = P_6;
		xT = P_7;
		xq = P_8;
		xi = P_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public AgentKind v()
	{
		return xK;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(AgentKind P_0)
	{
		xK = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return xV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		xV = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return xs;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		xs = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public AgentState E()
	{
		return xY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(AgentState P_0)
	{
		xY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string W()
	{
		return xL;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		xL = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset k()
	{
		return xy;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DateTimeOffset P_0)
	{
		xy = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset B()
	{
		return xr;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(DateTimeOffset P_0)
	{
		xr = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? X()
	{
		return xT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(int? P_0)
	{
		xT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Z()
	{
		return xq;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(string P_0)
	{
		xq = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string N()
	{
		return xi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void E(string P_0)
	{
		xi = P_0;
	}

	[SpecialName]
	public string l()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(v());
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.RV());
		defaultInterpolatedStringHandler.AppendFormatted(R());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[SpecialName]
	public string C()
	{
		string text = Q().TrimEnd(new char[2] { '\\', '/' });
		int num = text.LastIndexOfAny(new char[2] { '\\', '/' });
		if (num < 0)
		{
			return text;
		}
		return text.Substring(num + 1);
	}

	[SpecialName]
	public int M()
	{
		return E() switch
		{
			AgentState.Waiting => 0, 
			AgentState.Error => 1, 
			AgentState.Working => 2, 
			AgentState.Done => 3, 
			AgentState.Unknown => 4, 
			_ => 5, 
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YW());
		stringBuilder.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.j());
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
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yv());
		P_0.Append(v().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YR());
		P_0.Append((object?)R());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wL());
		P_0.Append((object?)Q());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wI());
		P_0.Append(E().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.dT());
		P_0.Append((object?)W());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Oj());
		P_0.Append(k().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Yk());
		P_0.Append(B().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YQ());
		P_0.Append(X().ToString());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YE());
		P_0.Append((object?)Z());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.sZ());
		P_0.Append((object?)N());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YB());
		P_0.Append((object?)l());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YX());
		P_0.Append((object?)C());
		P_0.Append(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.YZ());
		P_0.Append(M().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Ey? P_0, Ey? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Ey? P_0, Ey? P_1)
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
		return (((((((((EqualityComparer<Type>.Default.GetHashCode(Qdg) * -1521134295 + EqualityComparer<AgentKind>.Default.GetHashCode(xK)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xV)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xs)) * -1521134295 + EqualityComparer<AgentState>.Default.GetHashCode(xY)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xL)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(xy)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(xr)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(xT)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xq)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xi);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as Ey);
	}

	[CompilerGenerated]
	public bool Equals(Ey? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Qdg == P_0.Qdg && EqualityComparer<AgentKind>.Default.Equals(xK, P_0.xK) && EqualityComparer<string>.Default.Equals(xV, P_0.xV) && EqualityComparer<string>.Default.Equals(xs, P_0.xs) && EqualityComparer<AgentState>.Default.Equals(xY, P_0.xY) && EqualityComparer<string>.Default.Equals(xL, P_0.xL) && EqualityComparer<DateTimeOffset>.Default.Equals(xy, P_0.xy) && EqualityComparer<DateTimeOffset>.Default.Equals(xr, P_0.xr) && EqualityComparer<int?>.Default.Equals(xT, P_0.xT) && EqualityComparer<string>.Default.Equals(xq, P_0.xq))
			{
				return EqualityComparer<string>.Default.Equals(xi, P_0.xi);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public Ey D()
	{
		return new Ey(this);
	}

	[CompilerGenerated]
	private Ey(Ey P_0)
	{
		xK = P_0.xK;
		xV = P_0.xV;
		xs = P_0.xs;
		xY = P_0.xY;
		xL = P_0.xL;
		xy = P_0.xy;
		xr = P_0.xr;
		xT = P_0.xT;
		xq = P_0.xq;
		xi = P_0.xi;
	}

	[CompilerGenerated]
	public void o(out AgentKind P_0, out string P_1, out string P_2, out AgentState P_3, out string P_4, out DateTimeOffset P_5, out DateTimeOffset P_6, out int? P_7, out string P_8, out string P_9)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
		P_4 = W();
		P_5 = k();
		P_6 = B();
		P_7 = X();
		P_8 = Z();
		P_9 = N();
	}
}

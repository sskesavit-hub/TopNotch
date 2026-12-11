using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Q;
using SkiaSharp;
using W;
using Z;

namespace B;

public sealed class BU : IEquatable<BU>
{
	[CompilerGenerated]
	private  string vNW;

	[CompilerGenerated]
	private  string vNk;

	[CompilerGenerated]
	private  string vNB;

	[CompilerGenerated]
	private  bool vNX;

	[CompilerGenerated]
	private Type QHH
	{
		[CompilerGenerated]
		get
		{
			return typeof(BU);
		}
	}

	public BU(string P_0, string P_1, string P_2, bool P_3)
	{
		vNW = P_0;
		vNk = P_1;
		vNB = P_2;
		vNX = P_3;
		
	}

	[SpecialName]
	[CompilerGenerated]
	public string v()
	{
		return vNW;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(string P_0)
	{
		vNW = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vNk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(string P_0)
	{
		vNk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string Q()
	{
		return vNB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(string P_0)
	{
		vNB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vNX;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(bool P_0)
	{
		vNX = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kr());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Nq());
		P_0.Append((object?)v());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ni());
		P_0.Append((object?)R());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KT());
		P_0.Append((object?)Q());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kq());
		P_0.Append(E().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BU? P_0, BU? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BU? P_0, BU? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(QHH) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vNW)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vNk)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(vNB)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vNX);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BU);
	}

	[CompilerGenerated]
	public bool Equals(BU? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && QHH == P_0.QHH && EqualityComparer<string>.Default.Equals(vNW, P_0.vNW) && EqualityComparer<string>.Default.Equals(vNk, P_0.vNk) && EqualityComparer<string>.Default.Equals(vNB, P_0.vNB))
			{
				return EqualityComparer<bool>.Default.Equals(vNX, P_0.vNX);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public BU W()
	{
		return new BU(this);
	}

	[CompilerGenerated]
	private BU(BU P_0)
	{
		vNW = P_0.vNW;
		vNk = P_0.vNk;
		vNB = P_0.vNB;
		vNX = P_0.vNX;
	}

	[CompilerGenerated]
	public void o(out string P_0, out string P_1, out string P_2, out bool P_3)
	{
		P_0 = v();
		P_1 = R();
		P_2 = Q();
		P_3 = E();
	}
}
internal static class Bu
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RLW = new o();

		public static Func<QG.o, int> RLk;

		public static Func<QG.o, Uri> RLB;

		internal int o__dup101146(QG.o P_0)
		{
			return P_0.Q();
		}

		internal Uri v(QG.o P_0)
		{
			return P_0.v();
		}
	}

	private const int vNI = 800000;

	private const int vNu = 2000000;

	private const int vNS = 6;

	private const int vNK = 96;

	private const int vNV = 128;

	public const int vNs = 48;

	private static readonly HttpClient vNY = v();

	[SpecialName]
	public static string o__dup101141()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kj());
	}

	private static HttpClient v()
	{
		HttpClient httpClient = new HttpClient(new SocketsHttpHandler
		{
			AutomaticDecompression = DecompressionMethods.All,
			ConnectTimeout = TimeSpan.FromSeconds(5L),
			UseCookies = false
		});
		httpClient.Timeout = TimeSpan.FromSeconds(8L);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kn());
		return httpClient;
	}

	public static async Task<string?> o__dup101142(string P_0, int P_1, CancellationToken P_2 = default(CancellationToken))
	{
		bool flag = !Uri.TryCreate(P_0, UriKind.Absolute, out Uri result);
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSK() || scheme == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSV()) ? true : false);
			flag = !flag2;
		}
		if (flag)
		{
			return null;
		}
		List<QG.o> list = new List<QG.o>();
		try
		{
			using HttpResponseMessage httpResponseMessage = await vNY.GetAsync(result, HttpCompletionOption.ResponseHeadersRead, P_2);
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				Uri uri = httpResponseMessage.RequestMessage?.RequestUri ?? result;
				string text = await o__dup101145(httpResponseMessage, 800000, P_2);
				list.AddRange(QG.o__dup337(text, uri));
				Uri uri2 = QG.v__dup343(text, uri);
				flag = (object)uri2 != null;
				string text2 = default;
				if (flag)
				{
					text2 = await o__dup101143(uri2, P_2);
					flag = text2 != null;
				}
				if (flag)
				{
					list.AddRange(QG.R(text2, uri2));
				}
				result = uri;
			}
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException || ex is IOException) ? true : false)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 2);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSs());
			defaultInterpolatedStringHandler.AppendFormatted(result.Host);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSY());
			defaultInterpolatedStringHandler.AppendFormatted(ex.Message);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		list.AddRange(QG.o__dup338(result));
		SKBitmap sKBitmap = null;
		try
		{
			foreach (QG.o item in list.OrderByDescending((QG.o o2) => o2.Q()).DistinctBy((QG.o o2) => o2.v()).Take(6))
			{
				SKBitmap sKBitmap2 = await v(item.v(), P_2);
				if (sKBitmap2 != null)
				{
					if (sKBitmap == null || Math.Min(sKBitmap2.Width, sKBitmap2.Height) > Math.Min(sKBitmap.Width, sKBitmap.Height))
					{
						sKBitmap?.Dispose();
						sKBitmap = sKBitmap2;
					}
					else
					{
						sKBitmap2.Dispose();
					}
					if (Math.Min(sKBitmap.Width, sKBitmap.Height) >= 96)
					{
						break;
					}
				}
			}
			if (sKBitmap == null || Math.Min(sKBitmap.Width, sKBitmap.Height) <= P_1)
			{
				return null;
			}
			return o__dup101144(sKBitmap, result.Host);
		}
		finally
		{
			sKBitmap?.Dispose();
		}
	}

	private static async Task<string?> o__dup101143(Uri P_0, CancellationToken P_1)
	{
		_ = 1;
		try
		{
			using HttpResponseMessage httpResponseMessage = await vNY.GetAsync(P_0, HttpCompletionOption.ResponseHeadersRead, P_1);
			return (!httpResponseMessage.IsSuccessStatusCode) ? null : (await o__dup101145(httpResponseMessage, 800000, P_1));
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException || ex is IOException) ? true : false)
		{
			return null;
		}
	}

	private static async Task<SKBitmap?> v(Uri P_0, CancellationToken P_1)
	{
		_ = 1;
		try
		{
			using HttpResponseMessage httpResponseMessage = await vNY.GetAsync(P_0, HttpCompletionOption.ResponseHeadersRead, P_1);
			if (!httpResponseMessage.IsSuccessStatusCode || httpResponseMessage.Content.Headers.ContentLength > 2000000)
			{
				return null;
			}
			byte[] array = await v(httpResponseMessage, 2000000, P_1);
			if (array.Length == 0)
			{
				return null;
			}
			SKBitmap sKBitmap = SKBitmap.Decode(array);
			if (sKBitmap == null || sKBitmap.Width < 8 || sKBitmap.Height < 8)
			{
				sKBitmap?.Dispose();
				return null;
			}
			return sKBitmap;
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException || ex is IOException) ? true : false)
		{
			return null;
		}
	}

	private static string? o__dup101144(SKBitmap P_0, string P_1)
	{
		try
		{
			float num = MathF.Min(1f, 128f / (float)Math.Max(P_0.Width, P_0.Height));
			using SKBitmap sKBitmap = ((num < 1f) ? P_0.Resize(new SKImageInfo((int)MathF.Round((float)P_0.Width * num), (int)MathF.Round((float)P_0.Height * num)), new SKSamplingOptions(SKCubicResampler.Mitchell)) : P_0.Copy());
			if (sKBitmap == null)
			{
				return null;
			}
			using SKImage sKImage = SKImage.FromBitmap(sKBitmap);
			using SKData sKData = sKImage.Encode(SKEncodedImageFormat.Png, 100);
			Directory.CreateDirectory(o__dup101141());
			string path = o__dup101141();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KJ());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Km());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AC());
			string text = Path.Combine(path, defaultInterpolatedStringHandler.ToStringAndClear());
			using FileStream target = File.Create(text);
			sKData.SaveTo(target);
			return text;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kz() + ex.Message);
			return null;
		}
	}

	private static async Task<string> o__dup101145(HttpResponseMessage P_0, int P_1, CancellationToken P_2)
	{
		byte[] bytes = await v(P_0, P_1, P_2);
		return Encoding.UTF8.GetString(bytes);
	}

	private static async Task<byte[]> v(HttpResponseMessage P_0, int P_1, CancellationToken P_2)
	{
		byte[] result;
		await using (Stream stream = await P_0.Content.ReadAsStreamAsync(P_2))
		{
			using MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[16384];
			int count = default;
			while (true)
			{
				bool flag = memoryStream.Length < P_1;
				if (flag)
				{
					int num;
					count = (num = await stream.ReadAsync(array.AsMemory(0, (int)Math.Min(array.Length, P_1 - memoryStream.Length)), P_2));
					flag = num > 0;
				}
				if (!flag)
				{
					break;
				}
				memoryStream.Write(array, 0, count);
			}
			result = memoryStream.ToArray();
		}
		return result;
	}
}

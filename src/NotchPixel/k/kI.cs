using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Core.Media;
using NotchPixel.Services;
using Q;
using R;
using W;
using Z;

namespace k;

internal static class kI
{
	[CompilerGenerated]
	private sealed class o
	{
		public string ROq;

		public string ROi;

		internal string? o__dup101056(string P_0)
		{
			string path = Path.Combine(ROq, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhc(), ROi, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhh());
			if (!File.Exists(path))
			{
				return null;
			}
			return QB.o__dup101(File.ReadAllText(path), P_0);
		}
	}

	private const long vvw = 67108864L;

	private const long vvf = 268435456L;

	private static readonly HttpClient vvA = v();

	[SpecialName]
	public static string o__dup101051()
	{
		return Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ov());
	}

	private static HttpClient v()
	{
		HttpClient httpClient = new HttpClient();
		httpClient.Timeout = TimeSpan.FromSeconds(60L);
		httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OR());
		return httpClient;
	}

	public static async Task<(QE? Extension, string Message)> o__dup101052(string P_0)
	{
		string text = QW.o(P_0);
		if (text == null)
		{
			return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhI());
		}
		try
		{
			using HttpResponseMessage httpResponseMessage = await vvA.GetAsync(QW.o(text, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhu()), HttpCompletionOption.ResponseHeadersRead);
			if (!httpResponseMessage.IsSuccessStatusCode)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(45, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhS());
				defaultInterpolatedStringHandler.AppendFormatted((int)httpResponseMessage.StatusCode);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lU());
				return (Extension: null, Message: defaultInterpolatedStringHandler.ToStringAndClear());
			}
			if (httpResponseMessage.Content.Headers.ContentLength > 67108864)
			{
				return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhK());
			}
			byte[] array = await o__dup101053(httpResponseMessage, 67108864L);
			if (array == null)
			{
				return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhK());
			}
			int num = Qk.o(array);
			if (num < 0)
			{
				return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhV());
			}
			string text2 = Path.Combine(o__dup101051(), text);
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
			Directory.CreateDirectory(text2);
			using (ZipArchive zipArchive = new ZipArchive(new MemoryStream(array, num, array.Length - num), ZipArchiveMode.Read))
			{
				o__dup101055(zipArchive, text2);
			}
			string path = Path.Combine(text2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhs());
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
			string text3 = Q(text2);
			if (text3 == null)
			{
				Directory.Delete(text2, recursive: true);
				return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhY());
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 2);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhL());
			defaultInterpolatedStringHandler2.AppendFormatted(text3);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
			defaultInterpolatedStringHandler2.AppendFormatted(text);
			defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
			WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			return (Extension: new QE(text, text3, text2), Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException || ex is IOException || ex is InvalidDataException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhy() + ex.Message);
			return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhr() + ex.Message);
		}
	}

	private static async Task<byte[]?> o__dup101053(HttpResponseMessage P_0, long P_1)
	{
		byte[] result;
		await using (Stream stream = await P_0.Content.ReadAsStreamAsync())
		{
			using MemoryStream memoryStream = new MemoryStream();
			byte[] array = new byte[81920];
			while (true)
			{
				int num;
				if ((num = await stream.ReadAsync(array)) > 0)
				{
					if (memoryStream.Length + num > P_1)
					{
						result = null;
						break;
					}
					memoryStream.Write(array, 0, num);
					continue;
				}
				result = memoryStream.ToArray();
				break;
			}
		}
		return result;
	}

	public static (QE? Extension, string Message) v(string P_0)
	{
		if (File.Exists(Path.Combine(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OQ())))
		{
			string text = Q(P_0);
			if (text != null)
			{
				return (Extension: new QE(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OW() + Path.GetFileName(P_0.TrimEnd(new char[2] { '\\', '/' })).ToLowerInvariant(), text, P_0), Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			}
		}
		return (Extension: null, Message: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OE());
	}

	public static void o__dup101054(QE P_0)
	{
		try
		{
			string fullPath = Path.GetFullPath(P_0.Q());
			if (fullPath.StartsWith(Path.GetFullPath(o__dup101051()) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && Directory.Exists(fullPath))
			{
				Directory.Delete(fullPath, recursive: true);
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ok() + ex.Message);
		}
	}

	public static ShimChange R(string P_0)
	{
		ShimChange shimChange = ShimChange.None;
		try
		{
			if (!Path.GetFullPath(P_0).StartsWith(Path.GetFullPath(o__dup101051()) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
			{
				return ShimChange.None;
			}
			string path = Path.Combine(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OQ());
			if (!File.Exists(path))
			{
				return ShimChange.None;
			}
			string path2 = Path.Combine(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OB());
			if (!File.Exists(path2) || File.ReadAllText(path2) != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OX())
			{
				File.WriteAllText(path2, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OX());
				shimChange = ShimChange.Files;
			}
			string text = QA.o__dup53(File.ReadAllText(path), out string text2, out string text3, out bool flag);
			if (text != null)
			{
				if (text2 != null && text3 != null)
				{
					string fullPath = Path.GetFullPath(Path.Combine(P_0, text3.Replace('/', Path.DirectorySeparatorChar)));
					if (!fullPath.StartsWith(Path.GetFullPath(P_0) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
					{
						return shimChange;
					}
					File.WriteAllText(fullPath, QA.o__dup54(text2, flag));
				}
				File.WriteAllText(path, text);
				shimChange = ShimChange.Manifest;
			}
			foreach (string item in Directory.EnumerateFiles(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OZ(), SearchOption.AllDirectories))
			{
				string text4 = QA.o__dup55(File.ReadAllText(item));
				if (text4 != null)
				{
					File.WriteAllText(item, text4);
					if (shimChange == ShimChange.None)
					{
						shimChange = ShimChange.Files;
					}
				}
			}
			if (shimChange != ShimChange.None)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ON());
				defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileName(P_0));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo());
				defaultInterpolatedStringHandler.AppendFormatted(shimChange);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			return shimChange;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ol() + ex.Message);
			return shimChange;
		}
	}

	private static void o__dup101055(ZipArchive P_0, string P_1)
	{
		string value = Path.GetFullPath(P_1) + Path.DirectorySeparatorChar;
		long num = 0L;
		foreach (ZipArchiveEntry entry in P_0.Entries)
		{
			string fullPath = Path.GetFullPath(Path.Combine(P_1, entry.FullName));
			if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidDataException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OC());
			}
			if (entry.FullName.EndsWith('/') || entry.FullName.EndsWith('\\'))
			{
				Directory.CreateDirectory(fullPath);
				continue;
			}
			num += entry.Length;
			if (num > 268435456)
			{
				throw new InvalidDataException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OM());
			}
			Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
			entry.ExtractToFile(fullPath, overwrite: true);
		}
	}

	private static string? Q(string P_0)
	{
		string path = Path.Combine(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OQ());
		if (!File.Exists(path))
		{
			return null;
		}
		string text = File.ReadAllText(path);
		string ROi = QB.R__dup103(text);
		return QB.o__dup97(text, (string text2) =>
		{
			string path2 = Path.Combine(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhc(), ROi, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhh());
			return (!File.Exists(path2)) ? null : QB.o__dup101(File.ReadAllText(path2), text2);
		});
	}
}
internal sealed class ki : IDisposable
{
	public sealed class o : IEquatable<o>
	{
		[CompilerGenerated]
		private  string RUU;

		[CompilerGenerated]
		private readonly Ri? RUc;

		[CompilerGenerated]
		private  bool RUh;

		[CompilerGenerated]
		private  bool RUI;

		[CompilerGenerated]
		private Type QcX
		{
			[CompilerGenerated]
			get
			{
				return typeof(o);
			}
		}

		public Ri? QcZ
		{
			[CompilerGenerated]
			get
			{
				return RUc;
			}
			[CompilerGenerated]
			init
			{
				RUc = value;
			}
		}

		public o(string P_0, Ri? Sheet, bool P_2, bool P_3 = false)
		{
			RUU = P_0;
			RUc = Sheet;
			RUh = P_2;
			RUI = P_3;
			
		}

		[SpecialName]
		[CompilerGenerated]
		public string v()
		{
			return RUU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101080(string P_0)
		{
			RUU = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Q()
		{
			return RUh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void o__dup101081(bool P_0)
		{
			RUh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool E()
		{
			return RUI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v(bool P_0)
		{
			RUI = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIl());
			stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.NI());
			if (o__dup101082(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool o__dup101082(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ly());
			P_0.Append((object?)v());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIC());
			P_0.Append(QcZ);
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Gp());
			P_0.Append(Q().ToString());
			P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIM());
			P_0.Append(E().ToString());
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
			return (((EqualityComparer<Type>.Default.GetHashCode(QcX) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(RUU)) * -1521134295 + EqualityComparer<Ri>.Default.GetHashCode(RUc)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RUh)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RUI);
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
				if ((object)P_0 != null && QcX == P_0.QcX && EqualityComparer<string>.Default.Equals(RUU, P_0.RUU) && EqualityComparer<Ri>.Default.Equals(RUc, P_0.RUc) && EqualityComparer<bool>.Default.Equals(RUh, P_0.RUh))
				{
					return EqualityComparer<bool>.Default.Equals(RUI, P_0.RUI);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public o W()
		{
			return new o(this);
		}

		[CompilerGenerated]
		private o(o P_0)
		{
			RUU = P_0.RUU;
			RUc = P_0.RUc;
			RUh = P_0.RUh;
			RUI = P_0.RUI;
		}

		[CompilerGenerated]
		public void o__dup101083(out string P_0, out Ri? Sheet, out bool P_2, out bool P_3)
		{
			P_0 = v();
			Sheet = QcZ;
			P_2 = Q();
			P_3 = E();
		}
	}

	private sealed class v
	{
		public readonly Dictionary<string, string?> RUu = new Dictionary<string, string>();

		public int RUS;
	}

	private static readonly TimeSpan vQl = TimeSpan.FromSeconds(1.5);

	private static readonly TimeSpan vQC = TimeSpan.FromSeconds(30L);

	private static readonly TimeSpan vQM = TimeSpan.FromMinutes(2L);

	private const int vQD = 60;

	private const string vQF = "https://lrclib.net/api/";

	private readonly HttpClient vQx = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(15L)
	};

	private readonly object vQp = new object();

	private readonly Dictionary<string, Ri> vQg = new Dictionary<string, Ri>();

	private readonly LinkedList<string> vQa = new LinkedList<string>();

	private CancellationTokenSource? vQe;

	private DateTimeOffset vQt = DateTimeOffset.MinValue;

	private bool vQw;

	private string vQf = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private volatile o vQA = new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, false);

	[CompilerGenerated]
	private Action? vQd;

	[SpecialName]
	public o o__dup101060()
	{
		return vQA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101061(Action? P_0)
	{
		Action action = vQd;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vQd, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101070(Action? P_0)
	{
		Action action = vQd;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vQd, value, action2);
		}
		while ((object)action != action2);
	}

	public ki()
	{
		string text = typeof(ki).Assembly.GetName().Version?.ToString(3) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UN();
		vQx.DefaultRequestHeaders.UserAgent.ParseAdd(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ul() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UC());
	}

	public void o__dup101062(bool P_0)
	{
		lock (vQp)
		{
			if (vQw == P_0)
			{
				return;
			}
			vQw = P_0;
			if (P_0)
			{
				return;
			}
			v__dup101071();
			vQf = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			vQA = new o(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o(), null, false);
		}
		vQd?.Invoke();
	}

	public void o__dup101063(string P_0, string P_1, string P_2, string P_3, TimeSpan P_4)
	{
		CancellationTokenSource cancellationTokenSource = null;
		lock (vQp)
		{
			if (!vQw || P_0 == vQf)
			{
				return;
			}
			vQf = P_0;
			v__dup101071();
			if (vQg.TryGetValue(P_0, out Ri value))
			{
				vQA = new o(P_0, value, false);
			}
			else
			{
				bool flag = vQA.v() == P_0 && vQA.E();
				vQA = new o(P_0, null, true, flag);
				cancellationTokenSource = (vQe = new CancellationTokenSource());
			}
		}
		vQd?.Invoke();
		if (cancellationTokenSource != null)
		{
			o__dup101064(P_0, P_1, P_2, P_3, P_4, cancellationTokenSource);
		}
	}

	private void v__dup101071()
	{
		try
		{
			vQe?.Cancel();
		}
		catch (ObjectDisposedException)
		{
		}
		vQe = null;
	}

	private async Task o__dup101064(string P_0, string P_1, string P_2, string P_3, TimeSpan P_4, CancellationTokenSource P_5)
	{
		try
		{
			await o__dup101065(P_0, P_1, P_2, P_3, P_4, P_5.Token);
		}
		finally
		{
			lock (vQp)
			{
				if (vQe == P_5)
				{
					vQe = null;
				}
			}
			P_5.Dispose();
		}
	}

	private async Task o__dup101065(string P_0, string P_1, string P_2, string P_3, TimeSpan P_4, CancellationToken P_5)
	{
		Ri ri = null;
		bool flag = false;
		try
		{
			await Task.Delay(vQl, P_5);
			bool flag2;
			lock (vQp)
			{
				flag2 = DateTimeOffset.UtcNow < vQt;
			}
			if (flag2)
			{
				flag = true;
			}
			else
			{
				v v2 = new v();
				(Ri, string) tuple = await o__dup101066(v2, P_1, P_2, P_3, P_4, P_5);
				ri = tuple.Item1;
				string item = tuple.Item2;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vID());
				string value;
				if ((object)ri != null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 2);
					defaultInterpolatedStringHandler2.AppendFormatted(ri.v().Count);
					defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIF());
					defaultInterpolatedStringHandler2.AppendFormatted(item);
					value = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				else
				{
					value = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIx();
				}
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIp());
				defaultInterpolatedStringHandler.AppendFormatted(v2.RUS);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIg());
				defaultInterpolatedStringHandler.AppendFormatted(P_4.TotalSeconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch (OperationCanceledException) when (P_5.IsCancellationRequested)
		{
			return;
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vID() + ex2.Message);
			flag = true;
			lock (vQp)
			{
				if (vQt < DateTimeOffset.UtcNow + vQC)
				{
					vQt = DateTimeOffset.UtcNow + vQC;
				}
			}
		}
		lock (vQp)
		{
			if (vQf != P_0 || vQA.v() != P_0 || !vQA.Q())
			{
				return;
			}
			if ((object)ri != null)
			{
				o__dup101069(P_0, ri);
			}
			vQA = new o(P_0, ri, false, flag);
			if (flag)
			{
				vQf = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			}
		}
		vQd?.Invoke();
	}

	private async Task<(Ri? Sheet, string Form)> o__dup101066(v P_0, string P_1, string P_2, string P_3, TimeSpan P_4, CancellationToken P_5)
	{
		foreach (Rj item in Rb.o__dup69(P_1, P_2, P_3))
		{
			Ri ri = ((item.v() != LyricsQueryKind.Get) ? (await v__dup101072(P_0, item, P_4, P_5)) : (await o__dup101067(P_0, item, P_4, P_5)));
			Ri ri2 = ri;
			if ((object)ri2 != null)
			{
				return (Sheet: ri2, Form: item.W());
			}
		}
		return (Sheet: null, Form: A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
	}

	private async Task<Ri?> o__dup101067(v P_0, Rj P_1, TimeSpan P_2, CancellationToken P_3)
	{
		string text = await o__dup101068(P_0, P_1.o(P_2), P_3);
		if (text != null)
		{
			Ri ri = Rb.v__dup71(text);
			if ((object)ri != null && Rb.R(ri, P_2))
			{
				if (!Rb.v__dup72(ri, P_2))
				{
					return ri;
				}
				ki ki2 = this;
				Rj rj = P_1.Z();
				rj.o(LyricsQueryKind.Search);
				rj.R(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
				Ri ri2 = await ki2.v__dup101072(P_0, rj, P_2, P_3);
				return ((object)ri2 != null && Rb.o__dup65(ri2, P_2) < Rb.o__dup65(ri, P_2)) ? ri2 : ri;
			}
		}
		return null;
	}

	private async Task<Ri?> v__dup101072(v P_0, Rj P_1, TimeSpan P_2, CancellationToken P_3)
	{
		string text = await o__dup101068(P_0, P_1.o(P_2), P_3);
		return (text == null) ? null : Rb.o__dup66(text, P_2, P_1.k());
	}

	private async Task<string?> o__dup101068(v P_0, string P_1, CancellationToken P_2)
	{
		if (P_0.RUu.TryGetValue(P_1, out string value))
		{
			return value;
		}
		string text = await v__dup101073(P_0, P_1, P_2);
		P_0.RUu[P_1] = text;
		return text;
	}

	private async Task<string?> v__dup101073(v P_0, string P_1, CancellationToken P_2)
	{
		P_0.RUS++;
		HttpResponseMessage httpResponseMessage = await vQx.GetAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIa() + P_1, P_2);
		if (httpResponseMessage.StatusCode == HttpStatusCode.ServiceUnavailable)
		{
			httpResponseMessage.Dispose();
			await Task.Delay(TimeSpan.FromSeconds(1.5), P_2);
			P_0.RUS++;
			httpResponseMessage = await vQx.GetAsync(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIa() + P_1, P_2);
		}
		using (httpResponseMessage)
		{
			if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound)
			{
				return null;
			}
			int statusCode = (int)httpResponseMessage.StatusCode;
			if (statusCode >= 400 && statusCode < 500 && httpResponseMessage.StatusCode != HttpStatusCode.TooManyRequests)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIe());
				defaultInterpolatedStringHandler.AppendFormatted(P_1.Substring(0, P_1.IndexOf('?')));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIt());
				defaultInterpolatedStringHandler.AppendFormatted((int)httpResponseMessage.StatusCode);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				return null;
			}
			if (httpResponseMessage.StatusCode == HttpStatusCode.TooManyRequests || httpResponseMessage.StatusCode >= HttpStatusCode.InternalServerError)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(Math.Clamp(((httpResponseMessage.StatusCode != HttpStatusCode.TooManyRequests) ? vQC : (httpResponseMessage.Headers.RetryAfter?.Delta ?? vQM)).TotalSeconds, 10.0, 600.0));
				lock (vQp)
				{
					vQt = DateTimeOffset.UtcNow + timeSpan;
				}
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(36, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIw());
				defaultInterpolatedStringHandler2.AppendFormatted((int)httpResponseMessage.StatusCode);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vIf());
				defaultInterpolatedStringHandler2.AppendFormatted(timeSpan.TotalSeconds, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
				throw new HttpRequestException(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			httpResponseMessage.EnsureSuccessStatusCode();
			return await httpResponseMessage.Content.ReadAsStringAsync(P_2);
		}
	}

	private void o__dup101069(string P_0, Ri P_1)
	{
		if (vQg.ContainsKey(P_0))
		{
			vQa.Remove(P_0);
		}
		vQg[P_0] = P_1;
		vQa.AddFirst(P_0);
		while (vQa.Count > 60)
		{
			vQg.Remove(vQa.Last.Value);
			vQa.RemoveLast();
		}
	}

	public void Dispose()
	{
		lock (vQp)
		{
			v__dup101071();
		}
		vQx.Dispose();
	}
}

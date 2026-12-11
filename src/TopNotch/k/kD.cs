using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NotchPixel.Core.Integrations;
using Q;
using SkiaSharp;
using W;
using Z;

namespace k;

internal sealed class kD : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RtG = new o();

		public static Func<IReadOnlyList<QX>, IEnumerable<QX>> RtP;

		public static Func<KeyValuePair<string, (SKImage Image, DateTime Written)>, bool> Rwo;

		public static Func<FileInfo, (string FullName, DateTime LastWriteTime)> Rwv;

		internal IEnumerable<QX> o__dup100242(IReadOnlyList<QX> P_0)
		{
			return P_0;
		}

		internal bool o__dup100243(KeyValuePair<string, (SKImage Image, DateTime Written)> t)
		{
			return t.Value.Image != null;
		}

		internal (string FullName, DateTime LastWriteTime) o__dup100244(FileInfo P_0)
		{
			return (FullName: P_0.FullName, LastWriteTime: P_0.LastWriteTime);
		}
	}

	private const int GB = 60;

	private const int GX = 360;

	private const int GZ = 202;

	private const int GN = 400;

	private const int Gl = 24;

	private const long GC = 2000L;

	private readonly object GM = new object();

	private readonly Dictionary<string, (SKImage? Image, DateTime Written)> GD = new Dictionary<string, (SKImage, DateTime)>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<string, long> GF = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

	private readonly List<SKImage> Gx = new List<SKImage>();

	private readonly Queue<string> Gp = new Queue<string>();

	private readonly HashSet<string> Gg = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<FileSystemWatcher> Ga = new List<FileSystemWatcher>();

	private IReadOnlyDictionary<CaptureKind, IReadOnlyList<QX>> Ge = new Dictionary<CaptureKind, IReadOnlyList<QX>>();

	private Dictionary<string, DateTime> Gt = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);

	private Thread? Gw;

	private Timer? Gf;

	private bool GA;

	[CompilerGenerated]
	private Action? Gd;

	[CompilerGenerated]
	private Action? GO;

	private const long GH = 60000L;

	private const long GU = 5000L;

	private long Gc;

	[SpecialName]
	public static string o__dup100235()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wJ());
	}

	[SpecialName]
	public static string v()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RW());
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100236(Action? P_0)
	{
		Action action = Gd;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Gd, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v(Action? P_0)
	{
		Action action = Gd;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Gd, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(Action? P_0)
	{
		Action action = GO;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref GO, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(Action? P_0)
	{
		Action action = GO;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref GO, value, action2);
		}
		while ((object)action != action2);
	}

	public void R()
	{
		E();
		string[] array = new string[2]
		{
			o__dup100235(),
			v()
		};
		foreach (string text in array)
		{
			try
			{
				Directory.CreateDirectory(text);
				FileSystemWatcher fileSystemWatcher = new FileSystemWatcher(text)
				{
					IncludeSubdirectories = false,
					NotifyFilter = (NotifyFilters.FileName | NotifyFilters.LastWrite)
				};
				fileSystemWatcher.Created += delegate
				{
					Q();
				};
				fileSystemWatcher.Deleted += delegate
				{
					Q();
				};
				fileSystemWatcher.Renamed += delegate
				{
					Q();
				};
				fileSystemWatcher.Changed += delegate
				{
					Q();
				};
				fileSystemWatcher.EnableRaisingEvents = true;
				Ga.Add(fileSystemWatcher);
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException) ? true : false)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wm() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			}
		}
	}

	public IReadOnlyList<QX> o__dup100237(CaptureKind P_0)
	{
		lock (GM)
		{
			return Ge.GetValueOrDefault(P_0) ?? Array.Empty<QX>();
		}
	}

	public SKImage? o__dup100238(string P_0)
	{
		lock (GM)
		{
			if (GA)
			{
				return null;
			}
			if (GD.TryGetValue(P_0, out (SKImage, DateTime) value))
			{
				if (value.Item1 != null)
				{
					GF[P_0] = Environment.TickCount64;
				}
				return value.Item1;
			}
			if (Gg.Add(P_0))
			{
				Gp.Enqueue(P_0);
			}
			if (Gw == null)
			{
				Gw = new Thread(B)
				{
					IsBackground = true,
					Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wz(),
					Priority = ThreadPriority.BelowNormal
				};
				Gw.SetApartmentState(ApartmentState.STA);
				Gw.Start();
			}
			else
			{
				Monitor.PulseAll(GM);
			}
			return null;
		}
	}

	private void Q()
	{
		lock (GM)
		{
			if (GA)
			{
				return;
			}
			if (Gf == null)
			{
				Gf = new Timer(delegate
				{
					E();
				}, null, 400, -1);
			}
			else
			{
				Gf.Change(400, -1);
			}
		}
	}

	private void E()
	{
		try
		{
			W();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wG() + ex.Message);
		}
	}

	private void W()
	{
		List<(string, DateTime)> files = v(o__dup100235());
		List<(string, DateTime)> files2 = v(v());
		Dictionary<CaptureKind, IReadOnlyList<QX>> dictionary = new Dictionary<CaptureKind, IReadOnlyList<QX>>
		{
			[CaptureKind.Screenshot] = QZ.o__dup606(CaptureKind.Screenshot, files, 60),
			[CaptureKind.Snip] = QZ.o__dup606(CaptureKind.Snip, files, 60),
			[CaptureKind.Recording] = QZ.o__dup606(CaptureKind.Recording, files2, 60)
		};
		Dictionary<string, DateTime> dictionary2 = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
		foreach (QX item in dictionary.Values.SelectMany((IReadOnlyList<QX> P_0) => P_0))
		{
			dictionary2.TryAdd(item.v(), item.Q());
		}
		bool flag;
		lock (GM)
		{
			if (GA)
			{
				return;
			}
			flag = !dictionary2.Keys.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(Gt.Keys);
			Ge = dictionary;
			Gt = dictionary2;
			foreach (var (text2, tuple2) in GD.ToList())
			{
				if (!dictionary2.TryGetValue(text2, out var value) || !(value == tuple2.Item2) || tuple2.Item1 == null)
				{
					var (sKImage, _) = tuple2;
					if (sKImage != null)
					{
						Gx.Add(sKImage);
					}
					GD.Remove(text2);
					GF.Remove(text2);
					Gg.Remove(text2);
				}
			}
		}
		if (flag)
		{
			GO?.Invoke();
		}
		Gd?.Invoke();
	}

	private void k()
	{
		int num = Enumerable.Count(GD, (KeyValuePair<string, (SKImage Image, DateTime Written)> t) => t.Value.Image != null);
		long tickCount = Environment.TickCount64;
		while (num > 24)
		{
			string text = null;
			long num2 = long.MaxValue;
			foreach (KeyValuePair<string, (SKImage, DateTime)> item in GD)
			{
				item.Deconstruct(out var key, out var value);
				string text2 = key;
				if (value.Item1 != null)
				{
					long valueOrDefault = GF.GetValueOrDefault(text2);
					if (valueOrDefault < num2)
					{
						text = text2;
						num2 = valueOrDefault;
					}
				}
			}
			if (text == null || tickCount - num2 < 2000)
			{
				break;
			}
			Gx.Add(GD[text].Image);
			GD.Remove(text);
			GF.Remove(text);
			Gg.Remove(text);
			num--;
		}
	}

	private static List<(string Path, DateTime Written)> v(string P_0)
	{
		try
		{
			if (!Directory.Exists(P_0))
			{
				return new List<(string, DateTime)>();
			}
			return (from fileInfo in new DirectoryInfo(P_0).EnumerateFiles()
				select (FullName: fileInfo.FullName, LastWriteTime: fileInfo.LastWriteTime)).ToList();
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wP() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return new List<(string, DateTime)>();
		}
	}

	private void B()
	{
		while (true)
		{
			string text;
			DateTime valueOrDefault;
			lock (GM)
			{
				while (Gp.Count == 0 && !GA)
				{
					Monitor.Wait(GM);
				}
				if (GA)
				{
					break;
				}
				text = Gp.Dequeue();
				valueOrDefault = Gt.GetValueOrDefault(text);
			}
			SKImage sKImage = null;
			try
			{
				sKImage = Bh.o__dup100415(text, 360, 202);
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fo() + ex.Message);
			}
			lock (GM)
			{
				if (GA)
				{
					sKImage?.Dispose();
					break;
				}
				if (GD.TryGetValue(text, out (SKImage, DateTime) value) && value.Item1 != null)
				{
					Gx.Add(value.Item1);
				}
				GD[text] = (sKImage, valueOrDefault);
				if (sKImage != null)
				{
					GF[text] = Environment.TickCount64;
					k();
				}
			}
			try
			{
				Gd?.Invoke();
			}
			catch (Exception ex2)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fv() + ex2.Message);
			}
		}
	}

	public void X()
	{
		lock (GM)
		{
			long tickCount = Environment.TickCount64;
			if (GF.Count > 0 && tickCount - Gc >= 5000)
			{
				Gc = tickCount;
				foreach (var (text2, num2) in GF.ToList())
				{
					if (tickCount - num2 >= 60000)
					{
						if (GD.Remove(text2, out (SKImage, DateTime) value) && value.Item1 != null)
						{
							Gx.Add(value.Item1);
						}
						GF.Remove(text2);
						Gg.Remove(text2);
					}
				}
			}
			foreach (SKImage item in Gx)
			{
				item.Dispose();
			}
			Gx.Clear();
		}
	}

	public void Dispose()
	{
		lock (GM)
		{
			GA = true;
			Gf?.Dispose();
			Gf = null;
			Monitor.PulseAll(GM);
			foreach (var value in GD.Values)
			{
				value.Image?.Dispose();
			}
			foreach (SKImage item in Gx)
			{
				item.Dispose();
			}
			GD.Clear();
			GF.Clear();
			Gx.Clear();
		}
		foreach (FileSystemWatcher item2 in Ga)
		{
			item2.Dispose();
		}
	}

	[CompilerGenerated]
	private void o__dup100239(object P_0, FileSystemEventArgs P_1)
	{
		Q();
	}

	[CompilerGenerated]
	private void v(object P_0, FileSystemEventArgs P_1)
	{
		Q();
	}

	[CompilerGenerated]
	private void o__dup100240(object P_0, RenamedEventArgs P_1)
	{
		Q();
	}

	[CompilerGenerated]
	private void R(object P_0, FileSystemEventArgs P_1)
	{
		Q();
	}

	[CompilerGenerated]
	private void o__dup100241(object? P_0)
	{
		E();
	}
}
internal static class kd
{
	private struct o
	{
		[StructLayout(LayoutKind.Sequential, Size = 120)]
		[CompilerGenerated]
		[UnsafeValueType]
		public struct o__dup100276
		{
			public ulong QwD;
		}

		public uint Rdn;

		public uint RdJ;

		public unsafe kd.o* Rdm;

		public nint Rdz;

		public uint RdG;

		public unsafe fixed ulong RdP[15];
	}

	private struct v
	{
		public unsafe o* ROo;

		public nint ROv;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4)]
	private struct R
	{
		public uint ROR;

		public unsafe v* ROQ;

		public int ROE;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q ROW = new Q();

		public static Func<FileInfo, DateTime> ROk;

		public static Action<Task> ROB;

		internal DateTime o(FileInfo P_0)
		{
			return P_0.CreationTimeUtc;
		}

		internal void o(Task P_0)
		{
			if (NativeLibrary.TryLoad(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhp(), out var handle) && NativeLibrary.TryGetExport(handle, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhg(), out var address))
			{
				kd.o__dup100356((nint)0, (nuint)0u, address, (nint)16, 0u, out uint _);
			}
		}
	}

	private const int voe = 3;

	private const int vot = 0;

	private const uint vow = 4u;

	private const uint vof = 2u;

	private const uint voA = 4196u;

	private static nint vod;

	private static int voO;

	private static nint voH;

	public static string QHW => Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Au());

	public unsafe static void v__dup100350()
	{
		try
		{
			if (NativeLibrary.TryLoad(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AS(), out var handle))
			{
				NativeLibrary.TryGetExport(handle, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AK(), out voH);
			}
			vod = v__dup100352((nint)(delegate* unmanaged<v*, int>)(&o__dup100353));
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AV() + ex.Message);
		}
	}

	[UnmanagedCallersOnly]
	private unsafe static int o__dup100353(v* P_0)
	{
		if (Interlocked.Exchange(ref voO, 1) == 0)
		{
			try
			{
				o* rOo = P_0->ROo;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 3);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.As());
				defaultInterpolatedStringHandler.AppendFormatted(o__dup100355((int)rOo->Rdn));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AY());
				defaultInterpolatedStringHandler.AppendFormatted(o__dup100354(rOo->Rdz));
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AL());
				defaultInterpolatedStringHandler.AppendFormatted(Q__dup100360());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				string text = v__dup100351(P_0);
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.As() + ((text == null) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ar() : (A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ay() + text)));
			}
			catch
			{
			}
		}
		if (vod == 0)
		{
			return 0;
		}
		return ((delegate* unmanaged<v*, int>)vod)(P_0);
	}

	private unsafe static string o__dup100354(nint P_0)
	{
		if (!o__dup100357(6u, P_0, out var num) || num == 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AT());
			defaultInterpolatedStringHandler.AppendFormatted(P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		char* ptr = stackalloc char[260];
		uint num2 = o__dup100358(num, ptr, 260u);
		string value = ((num2 == 0) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.X() : Path.GetFileName(new string(ptr, 0, (int)num2)));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler2.AppendFormatted(value);
		defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aq());
		defaultInterpolatedStringHandler2.AppendFormatted(P_0 - num, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
		return defaultInterpolatedStringHandler2.ToStringAndClear();
	}

	private unsafe static string? v__dup100351(v* P_0)
	{
		if (voH == 0)
		{
			return null;
		}
		try
		{
			Directory.CreateDirectory(QHW);
			foreach (FileInfo item in (from fileInfo in new DirectoryInfo(QHW).GetFiles(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ai())
				orderby fileInfo.CreationTimeUtc descending
				select fileInfo).Skip(2))
			{
				item.Delete();
			}
			string path = QHW;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ab());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Aj());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.An());
			string text = Path.Combine(path, defaultInterpolatedStringHandler.ToStringAndClear());
			using FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			R r = new R
			{
				ROR = Q__dup100360(),
				ROQ = P_0,
				ROE = 0
			};
			return (((delegate* unmanaged<nint, uint, nint, uint, R*, nint, nint, int>)voH)(E(), (uint)Environment.ProcessId, fileStream.SafeFileHandle.DangerousGetHandle(), 4196u, &r, 0, 0) != 0) ? text : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static void R__dup100359()
	{
		if (Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AJ()) != A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP())
		{
			return;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Am());
		Task.Delay(TimeSpan.FromSeconds(10L)).ContinueWith(delegate
		{
			if (NativeLibrary.TryLoad(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhp(), out var handle) && NativeLibrary.TryGetExport(handle, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhg(), out var address))
			{
				o__dup100356(0, 0u, address, 16, 0u, out var _);
			}
		}, TaskScheduler.Default);
	}

	public static string o__dup100355(int P_0)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AT());
		defaultInterpolatedStringHandler.AppendFormatted((uint)P_0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		string text2 = (uint)P_0 switch
		{
			0u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AG(), 
			1u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.AP(), 
			uint.MaxValue => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.@do(), 
			3221225477u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dv(), 
			3221226505u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dR(), 
			3221226356u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dQ(), 
			3221225725u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dE(), 
			3221226525u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dW(), 
			3221227010u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dk(), 
			3762504530u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dB(), 
			2148734499u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dX(), 
			2148734214u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dZ(), 
			3221225786u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dN(), 
			1073807364u => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dl(), 
			_ => A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dC(), 
		};
		return text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo() + text2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq();
	}

	[DllImport("kernel32.dll", EntryPoint = "SetUnhandledExceptionFilter")]
	private static extern nint v__dup100352(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "CreateThread")]
	private static extern nint o__dup100356(nint P_0, nuint P_1, nint P_2, nint P_3, uint P_4, out uint P_5);

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadId")]
	private static extern uint Q__dup100360();

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
	private static extern nint E();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleHandleExW")]
	private static extern bool o__dup100357(uint P_0, nint P_1, out nint P_2);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetModuleFileNameW")]
	private unsafe static extern uint o__dup100358(nint P_0, char* P_1, uint P_2);
}

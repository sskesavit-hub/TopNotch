using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Services;
using W;
using WinRT;
using Windows.Devices.Enumeration;
using Windows.Foundation;
using Windows.Graphics.Imaging;
using Windows.Media.Capture;
using Windows.Media.Capture.Frames;
using Windows.Media.MediaProperties;
using Z;

namespace k;

internal sealed class kC : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RtS = new o();

		public static Func<MediaFrameSource, bool> RtK;

		public static Func<MediaFrameSource, bool> RtV;

		internal bool o__dup100085(MediaFrameSource P_0)
		{
			return P_0.Info.MediaStreamType == MediaStreamType.VideoPreview;
		}

		internal bool v(MediaFrameSource P_0)
		{
			return P_0.Info.MediaStreamType == MediaStreamType.VideoRecord;
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public MediaFrameReader Rts;

		public MediaCapture RtY;

		internal async Task? o()
		{
			try
			{
				if ((object)Rts != null)
				{
					await Rts.StopAsync();
					Rts.Dispose();
				}
				RtY?.Dispose();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrj() + ex.Message);
			}
		}
	}

	private readonly object zJ = new object();

	private MediaCapture? zm;

	private MediaFrameReader? zz;

	private kl? zG;

	private long zP;

	private bool Go;

	private bool Gv;

	[CompilerGenerated]
	private CameraState GR;

	private readonly byte[]?[] GQ = new byte[4][];

	private int GE;

	[CompilerGenerated]
	private Action? GW;

	private int Gk;

	[SpecialName]
	[CompilerGenerated]
	public CameraState o__dup100075()
	{
		return GR;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100076(CameraState P_0)
	{
		GR = P_0;
	}

	[SpecialName]
	public kl? v__dup100083()
	{
		return Volatile.Read(in zG);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100077(Action? P_0)
	{
		Action action = GW;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref GW, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100084(Action? P_0)
	{
		Action action = GW;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref GW, value, action2);
		}
		while ((object)action != action2);
	}

	public void R()
	{
		int gk;
		lock (zJ)
		{
			bool flag = Gv;
			CameraState cameraState;
			if (!flag)
			{
				cameraState = o__dup100075();
				bool flag2 = (uint)(cameraState - 1) <= 1u;
				flag = flag2;
			}
			if (flag)
			{
				return;
			}
			cameraState = o__dup100075();
			if ((uint)(cameraState - 3) <= 2u)
			{
				return;
			}
			o__dup100076(CameraState.Starting);
			if (Go)
			{
				return;
			}
			Go = true;
			gk = Gk;
		}
		o__dup100078(gk);
	}

	private async Task o__dup100078(int P_0)
	{
		_ = 5;
		try
		{
			DeviceInformationCollection deviceInformationCollection = await DeviceInformation.FindAllAsync(DeviceClass.VideoCapture);
			if (deviceInformationCollection.Count == 0)
			{
				o__dup100079(P_0, CameraState.NoCamera, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcV());
				return;
			}
			MediaCapture mediaCapture = new MediaCapture();
			await mediaCapture.InitializeAsync(new MediaCaptureInitializationSettings
			{
				VideoDeviceId = deviceInformationCollection[0].Id,
				StreamingCaptureMode = StreamingCaptureMode.Video,
				MemoryPreference = MediaCaptureMemoryPreference.Cpu,
				SharingMode = MediaCaptureSharingMode.ExclusiveControl
			});
			MediaFrameSource mediaFrameSource = mediaCapture.FrameSources.Values.FirstOrDefault((MediaFrameSource mediaFrameSource2) => mediaFrameSource2.Info.MediaStreamType == MediaStreamType.VideoPreview) ?? mediaCapture.FrameSources.Values.FirstOrDefault((MediaFrameSource mediaFrameSource2) => mediaFrameSource2.Info.MediaStreamType == MediaStreamType.VideoRecord);
			if ((object)mediaFrameSource == null)
			{
				mediaCapture.Dispose();
				o__dup100079(P_0, CameraState.Failed, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcs());
				return;
			}
			MediaFrameReader mediaFrameReader = await mediaCapture.CreateFrameReaderAsync(mediaFrameSource, MediaEncodingSubtypes.Bgra8);
			mediaFrameReader.FrameArrived += o__dup100080;
			MediaFrameReaderStartStatus mediaFrameReaderStartStatus = await mediaFrameReader.StartAsync();
			if (mediaFrameReaderStartStatus != MediaFrameReaderStartStatus.Success)
			{
				mediaFrameReader.FrameArrived -= o__dup100080;
				mediaFrameReader.Dispose();
				mediaCapture.Dispose();
				kC kC2 = this;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcY());
				defaultInterpolatedStringHandler.AppendFormatted(mediaFrameReaderStartStatus);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Eq());
				kC2.o__dup100079(P_0, CameraState.Failed, defaultInterpolatedStringHandler.ToStringAndClear());
				return;
			}
			bool flag;
			bool flag2;
			int gk;
			lock (zJ)
			{
				flag = Gv || P_0 != Gk;
				if (!flag)
				{
					zm = mediaCapture;
					zz = mediaFrameReader;
					Go = false;
					o__dup100076(CameraState.Running);
				}
				flag2 = (Go = flag && !Gv && o__dup100075() == CameraState.Starting);
				gk = Gk;
			}
			if (flag)
			{
				mediaFrameReader.FrameArrived -= o__dup100080;
				try
				{
					await mediaFrameReader.StopAsync();
				}
				finally
				{
					mediaFrameReader.Dispose();
					mediaCapture.Dispose();
				}
				if (flag2)
				{
					await o__dup100078(gk);
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			o__dup100079(P_0, CameraState.Denied, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vcL());
		}
		catch (Exception ex2)
		{
			o__dup100079(P_0, CameraState.Failed, ex2.Message);
		}
	}

	private void o__dup100079(int P_0, CameraState P_1, string P_2)
	{
		bool flag;
		int gk;
		lock (zJ)
		{
			if (P_0 != Gk && !Gv)
			{
				flag = (Go = !Gv && o__dup100075() == CameraState.Starting);
			}
			else
			{
				Go = false;
				o__dup100076(P_1);
				flag = false;
			}
			gk = Gk;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wq() + P_2);
		if (flag)
		{
			o__dup100078(gk);
		}
		else
		{
			GW?.Invoke();
		}
	}

	private void o__dup100080(MediaFrameReader P_0, MediaFrameArrivedEventArgs P_1)
	{
		try
		{
			using MediaFrameReference mediaFrameReference = P_0.TryAcquireLatestFrame();
			SoftwareBitmap softwareBitmap = mediaFrameReference?.VideoMediaFrame?.SoftwareBitmap;
			if ((object)softwareBitmap == null)
			{
				return;
			}
			using SoftwareBitmap softwareBitmap2 = ((softwareBitmap.BitmapPixelFormat == BitmapPixelFormat.Bgra8) ? null : SoftwareBitmap.Convert(softwareBitmap, BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore));
			SoftwareBitmap softwareBitmap3 = softwareBitmap2 ?? softwareBitmap;
			o__dup100081(softwareBitmap3);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wi() + ex.Message);
		}
	}

	private unsafe void o__dup100081(SoftwareBitmap P_0)
	{
		using BitmapBuffer bitmapBuffer = P_0.LockBuffer(BitmapBufferAccessMode.Read);
		using IMemoryBufferReference value = bitmapBuffer.CreateReference();
		value.As<kM>().o(out var ptr, out var num);
		BitmapPlaneDescription planeDescription = bitmapBuffer.GetPlaneDescription(0);
		int num2 = planeDescription.Height * planeDescription.Stride;
		int gE = GE;
		GE = (gE + 1) % GQ.Length;
		byte[] array = GQ[gE];
		byte[] array2 = ((array != null && array.Length == num2) ? array : (GQ[gE] = new byte[num2]));
		Marshal.Copy((nint)(ptr + planeDescription.StartIndex), array2, 0, Math.Min(array2.Length, (int)num - planeDescription.StartIndex));
		long num3 = Interlocked.Increment(ref zP);
		Volatile.Write(ref zG, new kl(array2, planeDescription.Width, planeDescription.Height, planeDescription.Stride, num3));
		if (num3 == 1)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(41, 4);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wb());
			defaultInterpolatedStringHandler.AppendFormatted(planeDescription.Width);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
			defaultInterpolatedStringHandler.AppendFormatted(planeDescription.Height);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wj());
			defaultInterpolatedStringHandler.AppendFormatted(planeDescription.Stride);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wn());
			defaultInterpolatedStringHandler.AppendFormatted(o__dup100082(array2), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		GW?.Invoke();
	}

	private static double o__dup100082(byte[] P_0)
	{
		long num = 0L;
		int num2 = 0;
		for (int i = 0; i + 2 < P_0.Length; i += 256)
		{
			num += (P_0[i] + P_0[i + 1] + P_0[i + 2]) / 3;
			num2++;
		}
		if (num2 != 0)
		{
			return (double)num / (double)num2;
		}
		return 0.0;
	}

	public void Q()
	{
		MediaFrameReader Rts;
		MediaCapture RtY;
		lock (zJ)
		{
			if (o__dup100075() == CameraState.Off && (object)zz == null && (object)zm == null)
			{
				return;
			}
			Rts = zz;
			RtY = zm;
			zz = null;
			zm = null;
			Gk++;
			CameraState cameraState = o__dup100075();
			if ((uint)(cameraState - 1) <= 1u)
			{
				o__dup100076(CameraState.Off);
			}
		}
		if ((object)Rts != null)
		{
			Rts.FrameArrived -= o__dup100080;
		}
		Volatile.Write(ref zG, null);
		Array.Clear(GQ);
		Task.Run(async () =>
		{
			try
			{
				if ((object)Rts != null)
				{
					await Rts.StopAsync();
					Rts.Dispose();
				}
				RtY?.Dispose();
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vrj() + ex.Message);
			}
		});
	}

	public void E()
	{
		lock (zJ)
		{
			CameraState cameraState = o__dup100075();
			if ((uint)(cameraState - 3) <= 2u)
			{
				o__dup100076(CameraState.Off);
			}
		}
	}

	public void Dispose()
	{
		Gv = true;
		Q();
	}
}
internal sealed class kc : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o ROh = new o();

		public static ErrorEventHandler ROI;

		internal void o__dup100180(object P_0, ErrorEventArgs P_1)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhH() + P_1.GetException().Message);
		}
	}

	[CompilerGenerated]
	private sealed class v
	{
		public string ROu;

		public kc ROS;

		internal List<WE> o()
		{
			return kc.o__dup100175(ROu);
		}

		internal void o(Task<List<WE>?> _)
		{
			ROS.vvX?.Invoke();
		}
	}

	private const double voz = 0.9;

	private const double voG = 30.0;

	private readonly Wk voP = new Wk();

	private readonly Stopwatch vvo = Stopwatch.StartNew();

	private FileSystemWatcher? vvv;

	private string? vvR;

	private volatile bool vvQ;

	private volatile bool vvE;

	private double vvW = -10.0;

	private Task<List<WE>?>? vvk;

	private double vvB;

	[CompilerGenerated]
	private Action? vvX;

	[CompilerGenerated]
	private Action<string>? vvZ;

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100170(Action? P_0)
	{
		Action action = vvX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vvX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100176(Action? P_0)
	{
		Action action = vvX;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vvX, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup100171(Action<string>? value)
	{
		Action<string> action = vvZ;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vvZ, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup100177(Action<string>? value)
	{
		Action<string> action = vvZ;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vvZ, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	public IReadOnlyList<WW> o__dup100172()
	{
		return voP.o__dup162();
	}

	[SpecialName]
	public bool v__dup100178()
	{
		return voP.v__dup166();
	}

	[SpecialName]
	public bool R()
	{
		if (!vvQ && !voP.v__dup166())
		{
			return vvk != null;
		}
		return true;
	}

	public void Q()
	{
		vvR = Zl.o();
		if (vvR == null || !Directory.Exists(vvR))
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dm());
			return;
		}
		try
		{
			vvv = new FileSystemWatcher(vvR)
			{
				NotifyFilter = (NotifyFilters.FileName | NotifyFilters.Size),
				IncludeSubdirectories = false
			};
			vvv.Created += o__dup100173;
			vvv.Deleted += o__dup100173;
			vvv.Renamed += o__dup100173;
			vvv.Changed += v__dup100179;
			vvv.Error += (object P_0, ErrorEventArgs P_1) =>
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vhH() + P_1.GetException().Message);
			};
			vvv.EnableRaisingEvents = true;
			vvQ = true;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dz() + ex.Message);
		}
	}

	private void o__dup100173(object P_0, FileSystemEventArgs P_1)
	{
		if (Wk.v__dup167(P_1.FullPath) || o__dup100174(P_1))
		{
			vvQ = true;
			vvX?.Invoke();
		}
	}

	private void v__dup100179(object P_0, FileSystemEventArgs P_1)
	{
		if (vvE && !vvQ && Wk.v__dup167(P_1.FullPath))
		{
			vvQ = true;
		}
	}

	private static bool o__dup100174(FileSystemEventArgs P_0)
	{
		if (P_0 is RenamedEventArgs e)
		{
			return Wk.v__dup167(e.OldFullPath);
		}
		return false;
	}

	public void E()
	{
		if (vvR == null)
		{
			return;
		}
		Task<List<WE>> task = vvk;
		if (task != null && task.IsCompleted)
		{
			vvk = null;
			List<WE> result = task.Result;
			if (result != null)
			{
				foreach (string item in voP.o__dup163(result, vvB))
				{
					vvZ?.Invoke(item);
				}
			}
			vvE = voP.R__dup168();
		}
		if (vvk != null)
		{
			return;
		}
		double totalSeconds = vvo.Elapsed.TotalSeconds;
		bool flag = voP.R__dup168() && totalSeconds - vvW >= 30.0;
		if (((vvQ || voP.v__dup166()) | flag) && !(totalSeconds - vvW < 0.9))
		{
			vvW = totalSeconds;
			vvQ = false;
			vvB = totalSeconds;
			string ROu = vvR;
			vvk = Task.Run(() => o__dup100175(ROu));
			vvk.ContinueWith((Task<List<WE>?> _) =>
			{
				vvX?.Invoke();
			}, TaskScheduler.Default);
		}
	}

	private static List<WE>? o__dup100175(string P_0)
	{
		List<WE> list = new List<WE>();
		try
		{
			foreach (string item in Directory.EnumerateFiles(P_0))
			{
				if (Wk.v__dup167(item))
				{
					try
					{
						list.Add(new WE(item, new FileInfo(item).Length));
					}
					catch (IOException)
					{
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
			return list;
		}
		catch (Exception ex3)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dG() + ex3.Message);
			return null;
		}
	}

	public void Dispose()
	{
		try
		{
			if (vvv != null)
			{
				vvv.EnableRaisingEvents = false;
				vvv.Dispose();
			}
		}
		catch
		{
		}
		vvv = null;
	}
}

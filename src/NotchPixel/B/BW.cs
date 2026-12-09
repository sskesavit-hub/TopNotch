using System;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using W;
using WinRT;
using Windows.Graphics;
using Windows.Graphics.Capture;
using Windows.Graphics.DirectX;
using Windows.Graphics.DirectX.Direct3D11;
using Windows.Media.Core;
using Windows.Media.MediaProperties;
using Windows.Media.Transcoding;
using Windows.Storage;
using Windows.Storage.Streams;
using Z;

namespace B;

internal static class BW
{
	public static bool o(string P_0, string P_1, int P_2 = 47823)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 3);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IR());
		defaultInterpolatedStringHandler.AppendFormatted(P_2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IQ());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IE());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_1));
		return o(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static bool o(string P_0, string P_1, string P_2, string P_3, string P_4, int P_5 = 47823)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(55, 6);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IR());
		defaultInterpolatedStringHandler.AppendFormatted(P_5);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IW());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ik());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_1));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IB());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_2));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IX());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_3));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IZ());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_4));
		return o(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static bool o(string P_0, int P_1 = 47823)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IR());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IN());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(Path.GetFullPath(P_0)));
		return o(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static bool v(string P_0, int P_1 = 47823)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IR());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Il());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_0));
		return o(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	public static bool R(string P_0, int P_1 = 47823)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(35, 2);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IR());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IW());
		defaultInterpolatedStringHandler.AppendFormatted(Uri.EscapeDataString(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IC());
		return o(defaultInterpolatedStringHandler.ToStringAndClear());
	}

	private static bool o(string P_0)
	{
		try
		{
			using HttpClient httpClient = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(3L)
			};
			using HttpResponseMessage httpResponseMessage = httpClient.GetAsync(P_0).GetAwaiter().GetResult();
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				return true;
			}
			TextWriter error = Console.Error;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.IM());
			defaultInterpolatedStringHandler.AppendFormatted((int)httpResponseMessage.StatusCode);
			error.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			return false;
		}
		catch (Exception ex) when ((ex is HttpRequestException || ex is TaskCanceledException) ? true : false)
		{
			Console.Error.WriteLine(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ID());
			return false;
		}
	}
}
internal sealed class Bw : IDisposable
{
	[ComImport]
	[Guid("3628E81B-3CAC-4C60-B7F4-23CE0E0C3356")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface o
	{
		nint o(nint P_0, ref Guid P_1);

		nint v(nint P_0, ref Guid P_1);
	}

	[CompilerGenerated]
	private sealed class v
	{
		public MediaStreamSourceSampleRequest Rsv;

		public bool RsR;

		public Bw RsQ;

		public MediaStreamSourceSampleRequestDeferral RsE;

		internal void o()
		{
			try
			{
				Rsv.Sample = (RsR ? RsQ.C() : RsQ.Z());
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSk() + ex.Message);
				Rsv.Sample = null;
			}
			finally
			{
				RsE.Complete();
			}
		}
	}

	private const uint vZk = 4000000u;

	private const uint vZB = 40000000u;

	private const uint vZX = 30u;

	private readonly Func<double> vZZ;

	private readonly object vZN = new object();

	private readonly ManualResetEventSlim vZl = new ManualResetEventSlim(initialState: false);

	private readonly ManualResetEventSlim vZC = new ManualResetEventSlim(initialState: false);

	private ID3D11Device? vZM;

	private IDirect3DDevice? vZD;

	private Direct3D11CaptureFramePool? vZF;

	private GraphicsCaptureSession? vZx;

	private Direct3D11CaptureFrame? vZp;

	private MediaStreamSource? vZg;

	private Task? vZa;

	private volatile bool vZe;

	private Bt? vZt;

	private long vZw;

	private long vZf;

	[CompilerGenerated]
	private double vZA;

	[CompilerGenerated]
	private string vZd = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private Action<string, string?>? vZO;

	[CompilerGenerated]
	private Action? vZH;

	[CompilerGenerated]
	private Action<string>? vZU;

	[CompilerGenerated]
	private bool vZc = true;

	[CompilerGenerated]
	private bool vZh = true;

	private static bool? vZI;

	private static long vZu;

	public Bw(Func<double> P_0)
	{
		vZZ = P_0;
	}

	[SpecialName]
	public bool o__dup101829()
	{
		return vZe;
	}

	[SpecialName]
	[CompilerGenerated]
	public double v__dup101842()
	{
		return vZA;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101830(double P_0)
	{
		vZA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string R()
	{
		return vZd;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup101831(string P_0)
	{
		vZd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101832(Action<string, string?>? value)
	{
		Action<string, string> action = vZO;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vZO, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101843(Action<string, string?>? value)
	{
		Action<string, string> action = vZO;
		Action<string, string> action2;
		do
		{
			action2 = action;
			Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vZO, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101833(Action? P_0)
	{
		Action action = vZH;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vZH, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101844(Action? P_0)
	{
		Action action = vZH;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vZH, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101834(Action<string>? value)
	{
		Action<string> action = vZU;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref vZU, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101845(Action<string>? value)
	{
		Action<string> action = vZU;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref vZU, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Q()
	{
		return vZc;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101835(bool P_0)
	{
		vZc = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vZh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101846(bool P_0)
	{
		vZh = P_0;
	}

	[SpecialName]
	public static bool W()
	{
		bool? flag = vZI;
		if (flag.HasValue)
		{
			return flag == true;
		}
		if (Environment.TickCount64 < vZu)
		{
			return false;
		}
		try
		{
			flag = (vZI = GraphicsCaptureSession.IsSupported());
			return flag.Value;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ke() + ex.Message);
			vZu = Environment.TickCount64 + 30000;
			return false;
		}
	}

	public bool o__dup101836(string P_0, out string P_1)
	{
		P_1 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		lock (vZN)
		{
			if (vZe)
			{
				P_1 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kt();
				return false;
			}
			if (!W())
			{
				P_1 = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kw();
				return false;
			}
			try
			{
				Directory.CreateDirectory(P_0);
			}
			catch (Exception ex)
			{
				P_1 = ex.Message;
				return false;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kf());
			defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KA());
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UM());
			o__dup101831(Path.Combine(P_0, defaultInterpolatedStringHandler.ToStringAndClear()));
			vZC.Reset();
			vZl.Reset();
			vZe = true;
			o__dup101830(vZZ());
		}
		vZa = Task.Run((Func<Task?>)X);
		vZH?.Invoke();
		return true;
	}

	public void k()
	{
		if (vZe)
		{
			B();
		}
	}

	private void B()
	{
		Volatile.Write(ref vZf, Bt.v__dup101139().Ticks);
		vZC.Set();
	}

	private async Task X()
	{
		string arg = null;
		try
		{
			GraphicsCaptureItem graphicsCaptureItem = F();
			SizeInt32 size = graphicsCaptureItem.Size;
			D();
			vZF = Direct3D11CaptureFramePool.CreateFreeThreaded(vZD, DirectXPixelFormat.B8G8R8A8UIntNormalized, 2, size);
			vZF.FrameArrived += o__dup101839;
			vZx = vZF.CreateCaptureSession(graphicsCaptureItem);
			vZx.StartCapture();
			uint width = (uint)size.Width;
			uint height = (uint)size.Height;
			uint num = width & 0xFFFFFFFEu;
			uint num2 = height & 0xFFFFFFFEu;
			MediaEncodingProfile mediaEncodingProfile = MediaEncodingProfile.CreateMp4(VideoEncodingQuality.HD1080p);
			mediaEncodingProfile.Video.Width = num;
			mediaEncodingProfile.Video.Height = num2;
			mediaEncodingProfile.Video.Bitrate = Math.Clamp(num * num2 * 4, 4000000u, 40000000u);
			mediaEncodingProfile.Video.FrameRate.Numerator = 30u;
			mediaEncodingProfile.Video.FrameRate.Denominator = 1u;
			VideoStreamDescriptor descriptor = new VideoStreamDescriptor(VideoEncodingProperties.CreateUncompressed(MediaEncodingSubtypes.Bgra8, width, height));
			if (l())
			{
				AudioEncodingProperties encodingProperties = AudioEncodingProperties.CreatePcm(48000u, 2u, 16u);
				mediaEncodingProfile.Audio = AudioEncodingProperties.CreateAac(48000u, 2u, 192000u);
				vZg = new MediaStreamSource(descriptor, new AudioStreamDescriptor(encodingProperties))
				{
					BufferTime = TimeSpan.Zero
				};
			}
			else
			{
				mediaEncodingProfile.Audio = null;
				vZg = new MediaStreamSource(descriptor)
				{
					BufferTime = TimeSpan.Zero
				};
			}
			vZg.Starting += o__dup101837;
			vZg.SampleRequested += o__dup101838;
			StorageFile storageFile = await (await StorageFolder.GetFolderFromPathAsync(Path.GetDirectoryName(R()))).CreateFileAsync(Path.GetFileName(R()), CreationCollisionOption.GenerateUniqueName);
			o__dup101831(storageFile.Path);
			using IRandomAccessStream destination = await storageFile.OpenAsync(FileAccessMode.ReadWrite);
			PrepareTranscodeResult prepareTranscodeResult = await new MediaTranscoder
			{
				HardwareAccelerationEnabled = true
			}.PrepareMediaStreamSourceTranscodeAsync(vZg, destination, mediaEncodingProfile);
			if (!prepareTranscodeResult.CanTranscode)
			{
				throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSB() + prepareTranscodeResult.FailureReason);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KD());
			defaultInterpolatedStringHandler.AppendFormatted(width);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
			defaultInterpolatedStringHandler.AppendFormatted(height);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XE());
			defaultInterpolatedStringHandler.AppendFormatted(R());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			await prepareTranscodeResult.TranscodeAsync();
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSX() + R());
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSZ() + ex.Message);
			arg = ex.Message;
		}
		finally
		{
			B();
			lock (vZN)
			{
				x();
				vZe = false;
			}
			vZH?.Invoke();
			vZO?.Invoke(R(), arg);
		}
	}

	private void o__dup101837(MediaStreamSource P_0, MediaStreamSourceStartingEventArgs P_1)
	{
		TimeSpan timeSpan = N()?.SystemRelativeTime ?? Bt.v__dup101139();
		Volatile.Write(ref vZw, timeSpan.Ticks);
		P_1.Request.SetActualStartPosition(TimeSpan.Zero);
	}

	private void o__dup101838(MediaStreamSource P_0, MediaStreamSourceSampleRequestedEventArgs P_1)
	{
		MediaStreamSourceSampleRequest Rsv = P_1.Request;
		MediaStreamSourceSampleRequestDeferral RsE = Rsv.GetDeferral();
		bool RsR = Rsv.StreamDescriptor is AudioStreamDescriptor;
		Task.Run(() =>
		{
			try
			{
				Rsv.Sample = (RsR ? C() : Z());
			}
			catch (Exception ex)
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSk() + ex.Message);
				Rsv.Sample = null;
			}
			finally
			{
				RsE.Complete();
			}
		});
	}

	private MediaStreamSample? Z()
	{
		Direct3D11CaptureFrame direct3D11CaptureFrame = (vZC.IsSet ? null : N());
		if ((object)direct3D11CaptureFrame == null)
		{
			return null;
		}
		TimeSpan timeSpan = direct3D11CaptureFrame.SystemRelativeTime - TimeSpan.FromTicks(Volatile.Read(in vZw));
		return MediaStreamSample.CreateFromDirect3D11Surface(direct3D11CaptureFrame.Surface, (timeSpan > TimeSpan.Zero) ? timeSpan : TimeSpan.Zero);
	}

	private Direct3D11CaptureFrame? N()
	{
		Direct3D11CaptureFrame direct3D11CaptureFrame;
		while (true)
		{
			Direct3D11CaptureFramePool direct3D11CaptureFramePool = vZF;
			if ((object)direct3D11CaptureFramePool == null || vZC.IsSet)
			{
				return null;
			}
			vZp?.Dispose();
			vZp = null;
			vZl.Reset();
			direct3D11CaptureFrame = direct3D11CaptureFramePool.TryGetNextFrame();
			if ((object)direct3D11CaptureFrame != null)
			{
				break;
			}
			WaitHandle.WaitAny(new WaitHandle[2] { vZl.WaitHandle, vZC.WaitHandle });
		}
		vZp = direct3D11CaptureFrame;
		return direct3D11CaptureFrame;
	}

	private void o__dup101839(Direct3D11CaptureFramePool P_0, object P_1)
	{
		vZl.Set();
	}

	private bool l()
	{
		if (!Q() && !E())
		{
			return false;
		}
		Bt bt = (vZt = new Bt());
		foreach (string item in bt.o__dup101130(E(), Q()))
		{
			vZU?.Invoke(item);
		}
		return bt.o__dup101129();
	}

	private MediaStreamSample? C()
	{
		Bt bt = vZt;
		if (bt == null)
		{
			return null;
		}
		TimeSpan timeSpan = TimeSpan.FromTicks(Volatile.Read(in vZw));
		(TimeSpan, byte[])? tuple = bt.o__dup101135(timeSpan, M);
		if (tuple.HasValue)
		{
			(TimeSpan, byte[]) valueOrDefault = tuple.GetValueOrDefault();
			MediaStreamSample mediaStreamSample = MediaStreamSample.CreateFromBuffer(valueOrDefault.Item2.AsBuffer(), valueOrDefault.Item1 - timeSpan);
			mediaStreamSample.Duration = Bt.vXm;
			return mediaStreamSample;
		}
		return null;
	}

	private TimeSpan? M()
	{
		if (!vZC.IsSet)
		{
			return null;
		}
		return TimeSpan.FromTicks(Volatile.Read(in vZf));
	}

	private void D()
	{
		D3D11.D3D11CreateDevice(null, DriverType.Hardware, DeviceCreationFlags.BgraSupport, new FeatureLevel[2]
		{
			FeatureLevel.Level_11_1,
			FeatureLevel.Level_11_0
		}, out ID3D11Device device).CheckError();
		vZM = device ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kd());
		using IDXGIDevice iDXGIDevice = vZM.QueryInterface<IDXGIDevice>();
		Marshal.ThrowExceptionForHR(o__dup101840(iDXGIDevice.NativePointer, out var num));
		try
		{
			vZD = MarshalInterface<IDirect3DDevice>.FromAbi(num);
		}
		finally
		{
			Marshal.Release(num);
		}
	}

	private static GraphicsCaptureItem F()
	{
		nint num = o__dup101841(new ZU
		{
			vrf = 0,
			vrA = 0
		}, 1u);
		o o2 = GraphicsCaptureItem.As<o>();
		Guid guid = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KO());
		nint num2 = o2.v(num, ref guid);
		try
		{
			return MarshalInterface<GraphicsCaptureItem>.FromAbi(num2);
		}
		finally
		{
			Marshal.Release(num2);
		}
	}

	private void x()
	{
		vZt?.Dispose();
		vZt = null;
		try
		{
			vZx?.Dispose();
		}
		catch (Exception)
		{
		}
		vZx = null;
		Direct3D11CaptureFramePool direct3D11CaptureFramePool = vZF;
		if ((object)direct3D11CaptureFramePool != null)
		{
			try
			{
				direct3D11CaptureFramePool.FrameArrived -= o__dup101839;
				direct3D11CaptureFramePool.Dispose();
			}
			catch (Exception)
			{
			}
		}
		vZF = null;
		vZp?.Dispose();
		vZp = null;
		MediaStreamSource mediaStreamSource = vZg;
		if ((object)mediaStreamSource != null)
		{
			mediaStreamSource.Starting -= o__dup101837;
			mediaStreamSource.SampleRequested -= o__dup101838;
		}
		vZg = null;
		vZD = null;
		vZM?.Dispose();
		vZM = null;
	}

	public void Dispose()
	{
		B();
		try
		{
			vZa?.Wait(TimeSpan.FromSeconds(5L));
		}
		catch (AggregateException)
		{
		}
	}

	[DllImport("d3d11.dll", EntryPoint = "CreateDirect3D11DeviceFromDXGIDevice", ExactSpelling = true)]
	private static extern int o__dup101840(nint P_0, out nint P_1);

	[DllImport("user32.dll", EntryPoint = "MonitorFromPoint")]
	private static extern nint o__dup101841(ZU P_0, uint P_1);
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using R;
using SharpGen.Runtime;
using SkiaSharp;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D12;
using Vortice.Direct3D12.Debug;
using Vortice.DirectComposition;
using W;
using Z;

namespace X;

public sealed class XS : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o Rmr = new o();

		public static Predicate<IDXGIAdapter1?> RmT;

		public static Func<IDXGIAdapter1, string> Rmq;

		internal bool o__dup102368(IDXGIAdapter1? P_0)
		{
			return XS.v(P_0);
		}

		internal string v(IDXGIAdapter1 P_0)
		{
			return P_0.Description1.Description.Trim();
		}
	}

	private const int vhU = 2;

	private const long vhc = 16777216L;

	private static readonly Format vhh = Format.B8G8R8A8_UNorm;

	private IDXGIFactory4 vhI;

	private IDXGIAdapter1 vhu;

	private ID3D12Device2 vhS;

	private ID3D12CommandQueue vhK;

	private ID3D12Fence vhV;

	private readonly AutoResetEvent vhs = new AutoResetEvent(initialState: false);

	private ulong vhY;

	private readonly ulong[] vhL = new ulong[2];

	private ID3D12CommandAllocator[] vhy;

	private ID3D12GraphicsCommandList vhr;

	private IDXGISwapChain1 vhT;

	private IDXGISwapChain2 vhq;

	private IDXGISwapChain3 vhi;

	private nint vhb;

	private readonly ID3D12Resource?[] vhj = new ID3D12Resource[2];

	private IDCompositionDesktopDevice vhn;

	private IDCompositionTarget vhJ;

	private IDCompositionVisual2 vhm;

	private GRVorticeD3DBackendContext vhz;

	private GRContext vhG;

	private readonly GRVorticeD3DTextureResourceInfo?[] vhP = new GRVorticeD3DTextureResourceInfo[2];

	private readonly GRBackendRenderTarget?[] vIo = new GRBackendRenderTarget[2];

	private readonly SKSurface?[] vIv = new SKSurface[2];

	private readonly SKSurface?[] vIR = new SKSurface[2];

	private readonly SKPixelGeometry[] vIQ = new SKPixelGeometry[2];

	[CompilerGenerated]
	private bool vIE;

	private ID3D12InfoQueue? vIW;

	private bool vIk;

	private bool vIB;

	private nint vIX;

	private bool vIZ;

	private static readonly List<object> vIN = new List<object>();

	private const uint vIl = 3000u;

	[CompilerGenerated]
	private double vIC;

	[CompilerGenerated]
	private double vIM;

	[CompilerGenerated]
	private double vID;

	[CompilerGenerated]
	private double vIF;

	[CompilerGenerated]
	private double vIx;

	[CompilerGenerated]
	private int vIp;

	[CompilerGenerated]
	private int vIg;

	[CompilerGenerated]
	private string vIa = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.dC();

	[CompilerGenerated]
	private bool vIe;

	private static readonly string vIt = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXq()) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	private static volatile bool vIw;

	private static readonly HashSet<string> vIf = new HashSet<string>();

	private string vIA = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();

	[CompilerGenerated]
	private int vId;

	[CompilerGenerated]
	private  uint vIO = uint.MaxValue;

	[CompilerGenerated]
	private  bool vIH;

	[CompilerGenerated]
	private int vIU = 1;

	private const uint vIc = 100u;

	private const uint vIh = 34u;

	[CompilerGenerated]
	private  bool vII;

	[CompilerGenerated]
	private bool vIu;

	private const uint vIS = 250u;

	private bool vIK;

	[SpecialName]
	[CompilerGenerated]
	public bool o__dup102349()
	{
		return vIE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup102350(bool P_0)
	{
		vIE = P_0;
	}

	private void v()
	{
		ObjectDisposedException.ThrowIf(vIk, this);
		if (!vIZ)
		{
			throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXZ());
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public double R()
	{
		return vIC;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102351(double P_0)
	{
		vIC = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double Q()
	{
		return vIM;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(double P_0)
	{
		vIM = P_0;
	}

	[SpecialName]
	public double E()
	{
		return k() + R() + Q() + W();
	}

	[SpecialName]
	[CompilerGenerated]
	public double W()
	{
		return vID;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(double P_0)
	{
		vID = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double k()
	{
		return vIF;
	}

	[SpecialName]
	[CompilerGenerated]
	private void Q(double P_0)
	{
		vIF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public double B()
	{
		return vIx;
	}

	[SpecialName]
	[CompilerGenerated]
	private void E(double P_0)
	{
		vIx = P_0;
	}

	[SpecialName]
	public string X()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(43, 5);
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXN());
		defaultInterpolatedStringHandler.AppendFormatted(B(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXl());
		defaultInterpolatedStringHandler.AppendFormatted(k(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXC());
		defaultInterpolatedStringHandler.AppendFormatted(R(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXM());
		defaultInterpolatedStringHandler.AppendFormatted(Q(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXD());
		defaultInterpolatedStringHandler.AppendFormatted(W(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	[SpecialName]
	[CompilerGenerated]
	public int Z()
	{
		return vIp;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102352(int P_0)
	{
		vIp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int N()
	{
		return vIg;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(int P_0)
	{
		vIg = P_0;
	}

	[SpecialName]
	public nint l()
	{
		return vhb;
	}

	[SpecialName]
	[CompilerGenerated]
	public string C()
	{
		return vIa;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102353(string P_0)
	{
		vIa = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool M()
	{
		return vIe;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(bool P_0)
	{
		vIe = P_0;
	}

	public void o__dup102354(nint P_0, int P_1, int P_2)
	{
		ObjectDisposedException.ThrowIf(vIk, this);
		try
		{
			while (true)
			{
				try
				{
					v(P_0, P_1, P_2);
				}
				catch (Exception ex) when (!M() && !vIw && RX.o(ex.HResult) && v(vIA))
				{
					S();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 2);
					defaultInterpolatedStringHandler.AppendFormatted(C());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXF());
					defaultInterpolatedStringHandler.AppendFormatted(ex.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXx());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
					continue;
				}
				break;
			}
			if (!M())
			{
				vIw = true;
			}
			vIZ = true;
		}
		catch (Exception ex2)
		{
			S();
			if (ex2 is XK)
			{
				throw;
			}
			throw new XK(ex2.Message, ex2);
		}
	}

	private static bool v(string P_0)
	{
		if (P_0.Length == 0)
		{
			return false;
		}
		lock (vIf)
		{
			return vIf.Add(P_0);
		}
	}

	private static bool R(string P_0)
	{
		lock (vIf)
		{
			return vIf.Contains(P_0);
		}
	}

	private static string o__dup102355(IDXGIAdapter1 P_0)
	{
		AdapterDescription1 description = P_0.Description1;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 5);
		defaultInterpolatedStringHandler.AppendFormatted(description.VendorId, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
		defaultInterpolatedStringHandler.AppendFormatted(description.DeviceId, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
		defaultInterpolatedStringHandler.AppendFormatted(description.SubsystemId, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
		defaultInterpolatedStringHandler.AppendFormatted(description.Revision, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.XB());
		defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
		defaultInterpolatedStringHandler.AppendFormatted(description.Description);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private void v(nint P_0, int P_1, int P_2)
	{
		vIX = P_0;
		o__dup102352(Math.Max(1, P_1));
		v(Math.Max(1, P_2));
		vIA = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		vhI = DXGI.CreateDXGIFactory2<IDXGIFactory4>(debug: false);
		vhu = o__dup102356(vhI, out var flag);
		v(flag);
		o__dup102353(vhu.Description1.Description);
		if (!flag)
		{
			vIA = o__dup102355(vhu);
		}
		if (vIt == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXp() && !flag)
		{
			throw new NotSupportedException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXg())
			{
				HResult = -2005270524
			};
		}
		vhS = D3D12.D3D12CreateDevice<ID3D12Device2>(vhu, FeatureLevel.Level_11_0);
		vhK = vhS.CreateCommandQueue(CommandListType.Direct, CommandQueuePriority.Normal);
		vIW = vhS.QueryInterfaceOrNull<ID3D12InfoQueue>();
		vhV = vhS.CreateFence(0uL);
		vhy = new ID3D12CommandAllocator[2];
		for (int i = 0; i < 2; i++)
		{
			vhy[i] = vhS.CreateCommandAllocator(CommandListType.Direct);
		}
		vhr = vhS.CreateCommandList<ID3D12GraphicsCommandList>(CommandListType.Direct, vhy[0]);
		vhr.Close();
		D();
		o__dup102362(P_0);
		e();
	}

	private static IDXGIAdapter1 o__dup102356(IDXGIFactory4 P_0, out bool P_1)
	{
		if (vIt == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.eg())
		{
			throw new XK(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXa());
		}
		List<IDXGIAdapter1> list = o__dup102357(P_0);
		try
		{
			bool flag = vIt == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXe();
			RB[] array = new RB[list.Count];
			bool flag2 = false;
			for (int i = 0; i < array.Length; i++)
			{
				bool flag3 = v(list[i]);
				array[i] = new RB(flag3, !flag3 && !flag && !R(o__dup102355(list[i])));
				flag2 |= array[i].v();
			}
			if (!flag2 && !vIw)
			{
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].o())
					{
						int num = j;
						RB rB = array[j];
						rB.v(R(list[j]));
						array[num] = rB;
					}
				}
			}
			int num2 = RX.o(array, !vIw);
			if (num2 == -1)
			{
				throw new XK(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXt() + o__dup102358(list) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lU());
			}
			P_1 = array[num2].o();
			IDXGIAdapter1 result = list[num2];
			list[num2] = null;
			return result;
		}
		finally
		{
			foreach (IDXGIAdapter1 item in list)
			{
				item?.Dispose();
			}
		}
	}

	private static List<IDXGIAdapter1?> o__dup102357(IDXGIFactory4 P_0)
	{
		List<IDXGIAdapter1> list = new List<IDXGIAdapter1>();
		IDXGIFactory6 iDXGIFactory = P_0.QueryInterfaceOrNull<IDXGIFactory6>();
		if ((object)iDXGIFactory != null)
		{
			using (iDXGIFactory)
			{
				IDXGIAdapter1 adapter;
				for (uint num = 0u; iDXGIFactory.EnumAdapterByGpuPreference<IDXGIAdapter1>(num, GpuPreference.MinimumPower, out adapter).Success; num++)
				{
					if ((object)adapter != null)
					{
						list.Add(adapter);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			IDXGIAdapter1 adapterOut;
			for (uint num2 = 0u; P_0.EnumAdapters1(num2, out adapterOut).Success; num2++)
			{
				if ((object)adapterOut != null)
				{
					list.Add(adapterOut);
				}
			}
		}
		if (!list.Exists((IDXGIAdapter1? iDXGIAdapter) => v(iDXGIAdapter)) && P_0.EnumWarpAdapter<IDXGIAdapter1>(out IDXGIAdapter1 adapter2).Success && (object)adapter2 != null)
		{
			list.Add(adapter2);
		}
		return list;
	}

	private static bool v(IDXGIAdapter1 P_0)
	{
		return (P_0.Description1.Flags & AdapterFlags.Software) != 0;
	}

	private static bool R(IDXGIAdapter1 P_0)
	{
		try
		{
			return D3D12.IsSupported(P_0);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static string o__dup102358(List<IDXGIAdapter1?> adapters)
	{
		if (adapters.Count != 0)
		{
			return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C(), adapters.Select((IDXGIAdapter1 P_0) => P_0.Description1.Description.Trim()));
		}
		return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXw();
	}

	private void D()
	{
		SwapChainDescription1 desc = new SwapChainDescription1
		{
			Width = (uint)Z(),
			Height = (uint)N(),
			Format = vhh,
			Stereo = false,
			SampleDescription = new SampleDescription(1u, 0u),
			BufferUsage = Usage.RenderTargetOutput,
			BufferCount = 2u,
			Scaling = Scaling.Stretch,
			SwapEffect = SwapEffect.FlipSequential,
			AlphaMode = AlphaMode.Premultiplied,
			Flags = SwapChainFlags.FrameLatencyWaitableObject
		};
		vhT = vhI.CreateSwapChainForComposition(vhK, desc);
		vhq = vhT.QueryInterface<IDXGISwapChain2>();
		vhi = vhT.QueryInterface<IDXGISwapChain3>();
		vhq.MaximumFrameLatency = 1u;
		vhb = vhq.FrameLatencyWaitableObject;
		F();
	}

	private void F()
	{
		for (int i = 0; i < 2; i++)
		{
			vhj[i] = vhT.GetBuffer<ID3D12Resource>((uint)i);
		}
	}

	private void x()
	{
		for (int i = 0; i < 2; i++)
		{
			vIv[i]?.Dispose();
			vIv[i] = null;
			vIR[i]?.Dispose();
			vIR[i] = null;
			vIo[i]?.Dispose();
			vIo[i] = null;
			vhP[i]?.Dispose();
			vhP[i] = null;
			vhj[i]?.Dispose();
			vhj[i] = null;
		}
	}

	private SKSurface o__dup102359(int P_0, ID3D12Resource P_1)
	{
		SKPixelGeometry sKPixelGeometry = (o__dup102349() ? XL.o() : SKPixelGeometry.Unknown);
		if (sKPixelGeometry == SKPixelGeometry.Unknown)
		{
			SKSurface[] array = vIv;
			return array[P_0] ?? (array[P_0] = o__dup102360(v(P_0, P_1), SKPixelGeometry.Unknown));
		}
		SKSurface sKSurface = vIR[P_0];
		if (sKSurface != null && vIQ[P_0] == sKPixelGeometry)
		{
			return sKSurface;
		}
		vIR[P_0]?.Dispose();
		vIR[P_0] = o__dup102360(v(P_0, P_1), sKPixelGeometry);
		vIQ[P_0] = sKPixelGeometry;
		return vIR[P_0];
	}

	private GRBackendRenderTarget v(int P_0, ID3D12Resource P_1)
	{
		GRBackendRenderTarget gRBackendRenderTarget = vIo[P_0];
		if (gRBackendRenderTarget != null)
		{
			return gRBackendRenderTarget;
		}
		GRVorticeD3DTextureResourceInfo gRVorticeD3DTextureResourceInfo = new GRVorticeD3DTextureResourceInfo
		{
			Resource = P_1,
			ResourceState = ResourceStates.RenderTarget,
			Format = vhh,
			LevelCount = 1u,
			SampleCount = 1u
		};
		vhP[P_0] = gRVorticeD3DTextureResourceInfo;
		return vIo[P_0] = new GRBackendRenderTarget(Z(), N(), gRVorticeD3DTextureResourceInfo);
	}

	private SKSurface o__dup102360(GRBackendRenderTarget P_0, SKPixelGeometry P_1)
	{
		return SKSurface.Create(vhG, P_0, GRSurfaceOrigin.TopLeft, SKColorType.Bgra8888, new SKSurfaceProperties(P_1)) ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXf());
	}

	private void o__dup102361(int P_0, ID3D12Resource P_1, ResourceStates P_2, ResourceStates P_3)
	{
		vhr.Reset(vhy[P_0]);
		vhr.ResourceBarrierTransition(P_1, P_2, P_3);
		vhr.Close();
		vhK.ExecuteCommandList(vhr);
	}

	[SpecialName]
	public IDCompositionDesktopDevice p()
	{
		v();
		return vhn;
	}

	[SpecialName]
	public IDCompositionVisual2 g()
	{
		v();
		return vhm;
	}

	public void a()
	{
		v();
		vhn.Commit().CheckError();
	}

	private void o__dup102362(nint P_0)
	{
		Marshal.ThrowExceptionForHR(ZV.o__dup100927(0, typeof(IDCompositionDesktopDevice).GUID, out var nativePtr));
		vhn = new IDCompositionDesktopDevice(nativePtr);
		vhn.CreateTargetForHwnd(P_0, true, out vhJ).CheckError();
		vhm = vhn.CreateVisual();
		vhm.SetContent(vhT).CheckError();
		vhJ.SetRoot(vhm).CheckError();
		vhn.Commit().CheckError();
	}

	private void e()
	{
		vhz = new GRVorticeD3DBackendContext
		{
			Adapter = vhu,
			Device = vhS,
			Queue = vhK
		};
		vhG = GRContext.CreateDirect3D(vhz) ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXA());
		vhG.SetResourceCacheLimit(16777216L);
	}

	[SpecialName]
	public bool t()
	{
		if (!vIZ)
		{
			return true;
		}
		try
		{
			return vhS.DeviceRemovedReason.Failure;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public void w()
	{
		if (!vIZ)
		{
			return;
		}
		using ID3D12Device5 iD3D12Device = vhS.QueryInterfaceOrNull<ID3D12Device5>();
		if ((object)iD3D12Device == null)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXd());
			return;
		}
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXO());
		iD3D12Device.RemoveDevice();
	}

	public void f()
	{
		ObjectDisposedException.ThrowIf(vIk, this);
		nint num = vIX;
		int num2 = Z();
		int num3 = N();
		S();
		vIB = false;
		o__dup102354(num, num2, num3);
		int num4 = A();
		R(num4 + 1);
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXH());
	}

	[SpecialName]
	[CompilerGenerated]
	public int A()
	{
		return vId;
	}

	[SpecialName]
	[CompilerGenerated]
	private void R(int P_0)
	{
		vId = P_0;
	}

	public void o__dup102363(Action<SKCanvas> P_0)
	{
		ObjectDisposedException.ThrowIf(vIk, this);
		if (vIB || t())
		{
			return;
		}
		ID3D12Resource iD3D12Resource = vhj[0];
		if ((object)iD3D12Resource == null)
		{
			return;
		}
		using ID3D12Resource resource = vhS.CreateCommittedResource<ID3D12Resource>(new HeapProperties(HeapType.Default), HeapFlags.None, iD3D12Resource.Description, ResourceStates.RenderTarget);
		using GRVorticeD3DTextureResourceInfo d3dTextureInfo = new GRVorticeD3DTextureResourceInfo
		{
			Resource = resource,
			ResourceState = ResourceStates.RenderTarget,
			Format = vhh,
			LevelCount = 1u,
			SampleCount = 1u
		};
		using GRBackendRenderTarget renderTarget = new GRBackendRenderTarget(Z(), N(), d3dTextureInfo);
		using SKSurface sKSurface = SKSurface.Create(vhG, renderTarget, GRSurfaceOrigin.TopLeft, SKColorType.Bgra8888, new SKSurfaceProperties(XL.o()));
		if (sKSurface != null)
		{
			sKSurface.Canvas.Clear(SKColors.Transparent);
			P_0(sKSurface.Canvas);
			vhG.Flush();
			vhG.Submit(synchronous: true);
		}
	}

	public void v(Action<SKCanvas> P_0)
	{
		v();
		if (vIB)
		{
			d();
		}
		try
		{
			R(P_0);
		}
		catch (TimeoutException)
		{
			throw;
		}
		catch (Exception)
		{
			vIB = true;
			if (t())
			{
				WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXU() + (vIZ ? vhS.DeviceRemovedReason.ToString() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXc()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lU());
			}
			throw;
		}
	}

	private void d()
	{
		Result deviceRemovedReason = vhS.DeviceRemovedReason;
		if (deviceRemovedReason.Failure)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXh());
			defaultInterpolatedStringHandler.AppendFormatted(deviceRemovedReason);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lU());
			throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		if (!v(3000u))
		{
			throw new TimeoutException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXI());
		}
		try
		{
			vhr.Dispose();
			vhr = null;
			for (int i = 0; i < 2; i++)
			{
				vhy[i].Dispose();
				vhy[i] = null;
				vhy[i] = vhS.CreateCommandAllocator(CommandListType.Direct);
			}
			vhr = vhS.CreateCommandList<ID3D12GraphicsCommandList>(CommandListType.Direct, vhy[0]);
			vhr.Close();
		}
		catch (Exception)
		{
			S();
			throw;
		}
		vIB = false;
		Array.Clear(vhL);
		WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXu());
	}

	private void R(Action<SKCanvas> P_0)
	{
		E(false);
		if (c())
		{
			int currentBackBufferIndex = (int)vhi.CurrentBackBufferIndex;
			if (vhL[currentBackBufferIndex] != 0L && vhV.CompletedValue < vhL[currentBackBufferIndex])
			{
				E(true);
				double num;
				R(num = 0.0);
				double num2;
				v(num2 = num);
				double num3;
				o__dup102351(num3 = num2);
				double num4;
				Q(num4 = num3);
				E(num4);
				return;
			}
		}
		long timestamp = Stopwatch.GetTimestamp();
		if (H() && vhb != 0)
		{
			ZV.o__dup100906(vhb, c() ? 34u : 100u);
		}
		int currentBackBufferIndex2 = (int)vhi.CurrentBackBufferIndex;
		long timestamp2 = Stopwatch.GetTimestamp();
		E((double)(timestamp2 - timestamp) * 1000.0 / (double)Stopwatch.Frequency);
		o__dup102365(vhL[currentBackBufferIndex2]);
		long timestamp3 = Stopwatch.GetTimestamp();
		ID3D12Resource iD3D12Resource = vhj[currentBackBufferIndex2] ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXS());
		vhy[currentBackBufferIndex2].Reset();
		o__dup102361(currentBackBufferIndex2, iD3D12Resource, ResourceStates.Common, ResourceStates.RenderTarget);
		SKCanvas canvas = o__dup102359(currentBackBufferIndex2, iD3D12Resource).Canvas;
		canvas.Clear(SKColors.Transparent);
		P_0(canvas);
		long timestamp4 = Stopwatch.GetTimestamp();
		vhG.Flush();
		vhG.Submit();
		long timestamp5 = Stopwatch.GetTimestamp();
		o__dup102361(currentBackBufferIndex2, iD3D12Resource, ResourceStates.RenderTarget, ResourceStates.Common);
		vhT.Present((uint)Math.Clamp(U(), 1, 4), PresentFlags.None).CheckError();
		vhL[currentBackBufferIndex2] = ++vhY;
		vhK.Signal(vhV, vhY).CheckError();
		long timestamp6 = Stopwatch.GetTimestamp();
		double num5 = 1000.0 / (double)Stopwatch.Frequency;
		Q((double)(timestamp3 - timestamp2) * num5);
		o__dup102351((double)(timestamp4 - timestamp3) * num5);
		v((double)(timestamp5 - timestamp4) * num5);
		R((double)(timestamp6 - timestamp5) * num5);
	}

	[SpecialName]
	[CompilerGenerated]
	public uint O()
	{
		return vIO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup102364(uint P_0)
	{
		vIO = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool H()
	{
		return vIH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R(bool P_0)
	{
		vIH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int U()
	{
		return vIU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(int P_0)
	{
		vIU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool c()
	{
		return vII;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Q(bool P_0)
	{
		vII = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool h()
	{
		return vIu;
	}

	[SpecialName]
	[CompilerGenerated]
	private void E(bool P_0)
	{
		vIu = P_0;
	}

	private void o__dup102365(ulong P_0)
	{
		if (!o__dup102366(P_0, O()))
		{
			throw new TimeoutException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXK() + O() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXV());
		}
	}

	private bool o__dup102366(ulong P_0, uint P_1)
	{
		if (P_0 == 0L || vhV.CompletedValue >= P_0)
		{
			return true;
		}
		vhV.SetEventOnCompletion(P_0, vhs).CheckError();
		nint num = vhs.SafeWaitHandle.DangerousGetHandle();
		long num2 = ((P_1 == uint.MaxValue) ? long.MaxValue : (Environment.TickCount64 + P_1));
		while (vhV.CompletedValue < P_0)
		{
			if (num2 == long.MaxValue)
			{
				ZV.o__dup100906(num, 250u);
				continue;
			}
			long num3 = num2 - Environment.TickCount64;
			if (num3 <= 0)
			{
				return false;
			}
			ZV.o__dup100906(num, (uint)num3);
		}
		return true;
	}

	private void I()
	{
		ulong num = ++vhY;
		vhK.Signal(vhV, num);
		o__dup102365(num);
	}

	private bool v(uint P_0)
	{
		if ((object)vhK == null || (object)vhV == null)
		{
			return true;
		}
		ulong num = ++vhY;
		vhK.Signal(vhV, num);
		return o__dup102366(num, P_0);
	}

	public void o__dup102367(int P_0, int P_1)
	{
		P_0 = Math.Max(1, P_0);
		P_1 = Math.Max(1, P_1);
		if (P_0 == Z() && P_1 == N())
		{
			return;
		}
		ObjectDisposedException.ThrowIf(vIk, this);
		if (!vIZ)
		{
			o__dup102352(P_0);
			v(P_1);
			return;
		}
		vhG.Flush();
		vhG.Submit(synchronous: true);
		I();
		o__dup102352(P_0);
		v(P_1);
		try
		{
			v(P_0, P_1);
		}
		catch (Exception)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXs());
			S();
			throw;
		}
	}

	private void v(int P_0, int P_1)
	{
		x();
		Array.Clear(vhL);
		vhG.PurgeResources();
		Result value = vhT.ResizeBuffers(2u, (uint)P_0, (uint)P_1, vhh, SwapChainFlags.FrameLatencyWaitableObject);
		if (value.Failure)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(50, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXY());
			defaultInterpolatedStringHandler.AppendFormatted(value);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXL());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			if (vhb != 0)
			{
				ZV.k__dup100992(vhb);
			}
			vhb = 0;
			vhi.Dispose();
			vhi = null;
			vhq.Dispose();
			vhq = null;
			vhT.Dispose();
			vhT = null;
			D();
			vhm.SetContent(vhT).CheckError();
			vhn.Commit().CheckError();
		}
		else
		{
			F();
		}
	}

	public IReadOnlyList<string> u()
	{
		if ((object)vIW == null)
		{
			return Array.Empty<string>();
		}
		List<string> list = new List<string>();
		ulong numStoredMessages = vIW.NumStoredMessages;
		for (ulong num = 0uL; num < numStoredMessages; num++)
		{
			Message message = vIW.GetMessage(num);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 3);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXy());
			defaultInterpolatedStringHandler.AppendFormatted(message.Severity);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXr());
			defaultInterpolatedStringHandler.AppendFormatted(message.Id);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg());
			defaultInterpolatedStringHandler.AppendFormatted(message.Description);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		vIW.ClearStoredMessages();
		return list;
	}

	public void Dispose()
	{
		if (!vIk)
		{
			vIk = true;
			S();
			if (!vIK)
			{
				vhs.Dispose();
			}
		}
	}

	private void S()
	{
		vIZ = false;
		bool flag;
		try
		{
			flag = v(3000u);
		}
		catch (Exception)
		{
			flag = true;
		}
		bool flag2;
		try
		{
			flag2 = (object)vhS == null || vhS.DeviceRemovedReason.Failure;
		}
		catch (Exception)
		{
			flag2 = true;
		}
		vhm?.Dispose();
		vhm = null;
		vhJ?.Dispose();
		vhJ = null;
		vhn?.Dispose();
		vhn = null;
		if (vhb != 0)
		{
			ZV.k__dup100992(vhb);
		}
		vhb = 0;
		if (flag | flag2)
		{
			K();
		}
		else
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXT());
			V();
		}
		vhz = null;
		vhG = null;
		vhr = null;
		vhy = null;
		vhV = null;
		vIW = null;
		vhK = null;
		vhS = null;
		vhu = null;
		vhI = null;
		vhT = null;
		vhq = null;
		vhi = null;
		Array.Clear(vhL);
		vhY = 0uL;
	}

	private void K()
	{
		vhG?.Dispose();
		vhz?.Dispose();
		x();
		vhi?.Dispose();
		vhq?.Dispose();
		vhT?.Dispose();
		vhr?.Dispose();
		if (vhy != null)
		{
			ID3D12CommandAllocator[] array = vhy;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]?.Dispose();
			}
		}
		vhV?.Dispose();
		vIW?.Dispose();
		vhK?.Dispose();
		vhS?.Dispose();
		vhu?.Dispose();
		vhI?.Dispose();
	}

	private void V()
	{
		vIK = true;
		List<object> list = new List<object>
		{
			vhG, vhz, vhi, vhq, vhT, vhr, vhV, vIW, vhK, vhS,
			vhu, vhI
		};
		if (vhy != null)
		{
			list.AddRange(vhy);
		}
		for (int i = 0; i < 2; i++)
		{
			list.Add(vIv[i]);
			list.Add(vIR[i]);
			list.Add(vIo[i]);
			list.Add(vhP[i]);
			list.Add(vhj[i]);
			vIv[i] = null;
			vIR[i] = null;
			vIo[i] = null;
			vhP[i] = null;
			vhj[i] = null;
		}
		lock (vIN)
		{
			vIN.AddRange(list.OfType<object>());
		}
	}
}
internal sealed class Xs : IDisposable
{
	private sealed class o(nint P_0, nint P_1, nint P_2, int P_3, int P_4)
	{
		[CompilerGenerated]
		private readonly nint Rzw = P_0;

		[CompilerGenerated]
		private readonly nint Rzf = P_1;

		[CompilerGenerated]
		private readonly nint RzA = P_2;

		[CompilerGenerated]
		private readonly int Rzd = P_3;

		[CompilerGenerated]
		private readonly int RzO = P_4;

		[SpecialName]
		[CompilerGenerated]
		public nint o__dup102457()
		{
			return Rzw;
		}

		[SpecialName]
		[CompilerGenerated]
		public nint v()
		{
			return Rzf;
		}

		[SpecialName]
		[CompilerGenerated]
		public nint R()
		{
			return RzA;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Q()
		{
			return Rzd;
		}

		[SpecialName]
		[CompilerGenerated]
		public int E()
		{
			return RzO;
		}
	}

	private struct v
	{
		public uint RzH;

		public int RzU;

		public int Rzc;

		public ushort Rzh;

		public ushort RzI;

		public uint Rzu;

		public uint RzS;

		public int RzK;

		public int RzV;

		public uint Rzs;

		public uint RzY;
	}

	private delegate bool R(nint P_0, nint P_1);

	[Serializable]
	[CompilerGenerated]
	private sealed class Q
	{
		public static readonly Q RzL = new Q();

		public static Func<(nint Hwnd, Zc Rect), string> Rzy;

		public static Func<(o Frame, Zc Rect), int> Rzr;

		public static Func<(o Frame, Zc Rect), int> RzT;

		public static Func<(o Frame, Zc Rect), int> Rzq;

		public static Func<(o Frame, Zc Rect), int> Rzi;

		internal string o((nint Hwnd, Zc Rect) w)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 6);
			defaultInterpolatedStringHandler.AppendFormatted(w.Hwnd);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrd);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrO);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrH);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrU);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(Xs.o__dup102436(w.Hwnd));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		internal int o((o Frame, Zc Rect) r)
		{
			return r.Rect.vrd;
		}

		internal int v((o Frame, Zc Rect) r)
		{
			return r.Rect.vrO;
		}

		internal int R((o Frame, Zc Rect) r)
		{
			return r.Rect.vrH;
		}

		internal int Q__dup102458((o Frame, Zc Rect) r)
		{
			return r.Rect.vrU;
		}
	}

	[CompilerGenerated]
	private sealed class E
	{
		public uint Rzb;

		public List<(nint, Zc)> Rzj;

		internal bool o(nint P_0, nint P_1)
		{
			if (R__dup102453(P_0) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZq() && Xs.o__dup102440(P_0, (nint)0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYs(), (string?)null) == 0)
			{
				Xs.o__dup102431(P_0, Rzb, Rzj);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class W
	{
		public nint Rzn;

		public uint RzJ;

		public List<(nint, Zc)> Rzm;

		internal bool o(nint P_0, nint P_1)
		{
			if (Q__dup102454(P_0) != Rzn || !E__dup102455(P_0))
			{
				return true;
			}
			string text = R__dup102453(P_0);
			if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYs() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZq()) ? true : false)
			{
				return true;
			}
			Xs.o__dup102445(P_0, out uint num);
			if (num == RzJ || !Xs.o__dup102444(P_0, out Zc item))
			{
				return true;
			}
			if (item.o() >= 400 && item.v() >= 400)
			{
				Rzm.Add((P_0, item));
			}
			return true;
		}
	}

	public const float vIj = 0.5f;

	private const uint vIn = 2u;

	private const int vIJ = 400;

	private const float vIm = 0.01f;

	private readonly Dictionary<nint, o> vIz = new Dictionary<nint, o>();

	public static IReadOnlyList<(nint Hwnd, Zc Rect)> o__dup102430()
	{
		List<(nint, Zc)> Rzj = new List<(nint, Zc)>();
		uint Rzb = (uint)Environment.ProcessId;
		nint num = o__dup102439(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXb(), null);
		if (num != 0)
		{
			o__dup102431(num, Rzb, Rzj);
		}
		o__dup102441((nint P_0, nint P_1) =>
		{
			if (R__dup102453(P_0) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZq() && o__dup102440(P_0, 0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYs(), null) == 0)
			{
				o__dup102431(P_0, Rzb, Rzj);
			}
			return true;
		}, 0);
		return Rzj;
	}

	private static void o__dup102431(nint P_0, uint P_1, List<(nint, Zc)> found)
	{
		o__dup102442(P_0, (nint num, nint num3) =>
		{
			if (Q__dup102454(num) != P_0 || !E__dup102455(num))
			{
				return true;
			}
			string text = R__dup102453(num);
			if ((text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYs() || text == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZq()) ? true : false)
			{
				return true;
			}
			o__dup102445(num, out uint num2);
			if (num2 == P_1 || !o__dup102444(num, out Zc item))
			{
				return true;
			}
			if (item.o() >= 400 && item.v() >= 400)
			{
				found.Add((num, item));
			}
			return true;
		}, 0);
	}

	public Xc? o__dup102432(IReadOnlyList<(nint Hwnd, Zc Rect)> windows, Xc? P_1, float P_2, float P_3 = 1f)
	{
		List<(o, Zc)> list = new List<(o, Zc)>();
		foreach (var window in windows)
		{
			nint item = window.Hwnd;
			Zc item2 = window.Rect;
			o o2 = o__dup102438(item, item2.o(), item2.v());
			if (o2 != null)
			{
				nint num = v__dup102452(o2.o__dup102457(), o2.v());
				bool flag = o__dup102446(item, o2.o__dup102457(), 2u);
				v__dup102452(o2.o__dup102457(), num);
				if (flag && XI.v.v__dup101210(o2.R(), o2.Q() * 4, o2.Q(), o2.E()) > 0.01f)
				{
					list.Add((o2, item2));
				}
			}
		}
		if (list.Count != 0)
		{
			return o__dup102437(list, P_1, P_2, 0.5f * Math.Clamp(P_3, 0.05f, 1f));
		}
		return null;
	}

	public Dictionary<string, Xc>? o__dup102433(IReadOnlyList<(nint Hwnd, Zc Rect)> windows, Xc? still, IReadOnlyDictionary<string, Zc> P_2, float P_3, float P_4, ref ulong P_5)
	{
		List<(o, Zc)> list = new List<(o, Zc)>();
		ulong num = 1469598103934665603uL;
		foreach (var window in windows)
		{
			nint item = window.Hwnd;
			Zc item2 = window.Rect;
			o o2 = o__dup102438(item, item2.o(), item2.v());
			if (o2 != null)
			{
				nint num2 = v__dup102452(o2.o__dup102457(), o2.v());
				bool flag = o__dup102446(item, o2.o__dup102457(), 2u);
				v__dup102452(o2.o__dup102457(), num2);
				if (flag)
				{
					num = (num ^ XI.v.o(o2.R(), o2.Q() * 4, o2.Q(), o2.E())) * 1099511628211L;
					list.Add((o2, item2));
				}
			}
		}
		if (list.Count == 0 || num == P_5)
		{
			return null;
		}
		P_5 = num;
		Dictionary<string, Xc> dictionary = new Dictionary<string, Xc>(P_2.Count, StringComparer.Ordinal);
		foreach (var (key, zc2) in P_2)
		{
			Xc xc = o__dup102434(list, still, zc2, P_3, P_4);
			if ((object)xc != null)
			{
				dictionary[key] = xc;
			}
		}
		return dictionary;
	}

	private static Xc? o__dup102434(List<(o Frame, Zc Rect)> read, Xc? P_1, Zc P_2, float P_3, float P_4)
	{
		if (P_2.o() < 2 || P_2.v() < 2)
		{
			return null;
		}
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(P_2.o(), P_2.v(), SKColorType.Bgra8888, SKAlphaType.Premul));
		if (sKSurface == null)
		{
			return null;
		}
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Black);
		SKSamplingOptions sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None);
		if ((object)P_1 != null)
		{
			canvas.DrawImage(P_1.v(), SKRect.Create(P_1.R().X - P_2.vrd, P_1.R().Y - P_2.vrO, (float)P_1.v().Width / P_1.E(), (float)P_1.v().Height / P_1.E()), sampling);
		}
		foreach (var (o2, zc) in read)
		{
			using SKImage image = SKImage.FromPixels(new SKImageInfo(o2.Q(), o2.E(), SKColorType.Bgra8888, SKAlphaType.Opaque), o2.R(), o2.Q() * 4);
			canvas.DrawImage(image, zc.vrd - P_2.vrd, zc.vrO - P_2.vrO);
		}
		using SKImage sKImage = sKSurface.Snapshot();
		float num;
		using (SKPixmap sKPixmap = sKSurface.PeekPixels())
		{
			num = ((sKPixmap == null) ? 0.5f : XI.v.v__dup101210(sKPixmap.GetPixels(), sKPixmap.RowBytes, sKPixmap.Width, sKPixmap.Height));
		}
		return new Xc(XI.v.o(sKImage, P_3, Math.Clamp(P_4, 0.05f, 1f)), new SKPointI(P_2.vrd, P_2.vrO), num, XI.v.v__dup101211(sKImage, Math.Clamp(P_4, 0.05f, 1f)));
	}

	public static string o__dup102435(IReadOnlyList<(nint Hwnd, Zc Rect)> windows)
	{
		return string.Join(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXj(), windows.Select(((nint Hwnd, Zc Rect) w) =>
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 6);
			defaultInterpolatedStringHandler.AppendFormatted(w.Hwnd);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrd);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrO);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrH);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
			defaultInterpolatedStringHandler.AppendFormatted(w.Rect.vrU);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aK());
			defaultInterpolatedStringHandler.AppendFormatted(o__dup102436(w.Hwnd));
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}));
	}

	private static string o__dup102436(nint P_0)
	{
		char[] array = new char[256];
		int num = v__dup102451(P_0, array, array.Length);
		if (num <= 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return new string(array, 0, num);
	}

	private static Xc? o__dup102437(List<(o Frame, Zc Rect)> read, Xc? P_1, float P_2, float P_3)
	{
		int num = read.Min(((o Frame, Zc Rect) r) => r.Rect.vrd);
		int num2 = read.Min(((o Frame, Zc Rect) r) => r.Rect.vrO);
		int num3 = read.Max(((o Frame, Zc Rect) r) => r.Rect.vrH);
		int num4 = read.Max(((o Frame, Zc Rect) r) => r.Rect.vrU);
		if ((object)P_1 != null)
		{
			num = Math.Min(num, P_1.R().X);
			num2 = Math.Min(num2, P_1.R().Y);
			num3 = Math.Max(num3, P_1.R().X + (int)((float)P_1.v().Width / P_1.E()));
			num4 = Math.Max(num4, P_1.R().Y + (int)((float)P_1.v().Height / P_1.E()));
		}
		SKImageInfo info = new SKImageInfo(Math.Max(1, (int)((float)(num3 - num) * P_3)), Math.Max(1, (int)((float)(num4 - num2) * P_3)), SKColorType.Bgra8888, SKAlphaType.Premul);
		using SKSurface sKSurface = SKSurface.Create(info);
		if (sKSurface == null)
		{
			return null;
		}
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Black);
		SKSamplingOptions sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None);
		if ((object)P_1 != null)
		{
			canvas.DrawImage(P_1.v(), SKRect.Create((float)(P_1.R().X - num) * P_3, (float)(P_1.R().Y - num2) * P_3, (float)P_1.v().Width / P_1.E() * P_3, (float)P_1.v().Height / P_1.E() * P_3), sampling);
		}
		foreach (var (o2, zc) in read)
		{
			using SKImage image = SKImage.FromPixels(new SKImageInfo(o2.Q(), o2.E(), SKColorType.Bgra8888, SKAlphaType.Opaque), o2.R(), o2.Q() * 4);
			canvas.DrawImage(image, SKRect.Create((float)(zc.vrd - num) * P_3, (float)(zc.vrO - num2) * P_3, (float)zc.o() * P_3, (float)zc.v() * P_3), sampling);
		}
		using SKImage image2 = sKSurface.Snapshot();
		using SKSurface sKSurface2 = SKSurface.Create(info);
		if (sKSurface2 == null)
		{
			return null;
		}
		using (SKPaint paint = new SKPaint
		{
			ImageFilter = SKImageFilter.CreateBlur(P_2 * P_3, P_2 * P_3, SKShaderTileMode.Clamp)
		})
		{
			sKSurface2.Canvas.DrawImage(image2, 0f, 0f, paint);
		}
		return new Xc(sKSurface2.Snapshot().ToRasterImage(ensurePixelData: true), new SKPointI(num, num2), 0.5f, P_3);
	}

	private o? o__dup102438(nint P_0, int P_1, int P_2)
	{
		if (vIz.TryGetValue(P_0, out o value) && value.Q() == P_1 && value.E() == P_2)
		{
			return value;
		}
		v__dup102449(P_0);
		nint num = W__dup102456(0);
		try
		{
			nint num2 = k(num);
			v v2 = new v
			{
				RzH = (uint)Marshal.SizeOf<v>(),
				RzU = P_1,
				Rzc = -P_2,
				Rzh = 1,
				RzI = 32
			};
			nint num3 = o__dup102448(num2, ref v2, 0u, out var num4, 0, 0u);
			if (num3 == 0 || num4 == 0)
			{
				B(num2);
				return null;
			}
			return vIz[P_0] = new o(num2, num3, num4, P_1, P_2);
		}
		finally
		{
			o__dup102447(0, num);
		}
	}

	private void v__dup102449(nint P_0)
	{
		if (vIz.Remove(P_0, out o value))
		{
			X(value.v());
			B(value.o__dup102457());
		}
	}

	public void v__dup102450()
	{
		foreach (nint item in vIz.Keys.ToList())
		{
			v__dup102449(item);
		}
	}

	public void Dispose()
	{
		v__dup102450();
	}

	private static string R__dup102453(nint P_0)
	{
		char[] array = new char[64];
		int num = o__dup102443(P_0, array, array.Length);
		if (num <= 0)
		{
			return A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		}
		return new string(array, 0, num);
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindow")]
	private static extern nint o__dup102439(string P_0, string? title);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "FindWindowEx")]
	private static extern nint o__dup102440(nint P_0, nint P_1, string P_2, string? title);

	[DllImport("user32.dll", EntryPoint = "EnumWindows")]
	private static extern bool o__dup102441(R P_0, nint P_1);

	[DllImport("user32.dll", EntryPoint = "EnumChildWindows")]
	private static extern bool o__dup102442(nint P_0, R P_1, nint P_2);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetClassName")]
	private static extern int o__dup102443(nint P_0, char[] P_1, int P_2);

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetWindowText")]
	private static extern int v__dup102451(nint P_0, char[] P_1, int P_2);

	[DllImport("user32.dll", EntryPoint = "GetParent")]
	private static extern nint Q__dup102454(nint P_0);

	[DllImport("user32.dll", EntryPoint = "IsWindowVisible")]
	private static extern bool E__dup102455(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetWindowRect")]
	private static extern bool o__dup102444(nint P_0, out Zc P_1);

	[DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")]
	private static extern uint o__dup102445(nint P_0, out uint P_1);

	[DllImport("user32.dll", EntryPoint = "PrintWindow")]
	private static extern bool o__dup102446(nint P_0, nint P_1, uint P_2);

	[DllImport("user32.dll", EntryPoint = "GetDC")]
	private static extern nint W__dup102456(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
	private static extern int o__dup102447(nint P_0, nint P_1);

	[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC")]
	private static extern nint k(nint P_0);

	[DllImport("gdi32.dll", EntryPoint = "DeleteDC")]
	private static extern bool B(nint P_0);

	[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
	private static extern nint v__dup102452(nint P_0, nint P_1);

	[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
	private static extern bool X(nint P_0);

	[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection")]
	private static extern nint o__dup102448(nint P_0, ref v P_1, uint P_2, out nint P_3, nint P_4, uint P_5);
}

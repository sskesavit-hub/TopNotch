using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using Q;
using SharpGen.Runtime;
using SkiaSharp;
using Vortice;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using W;
using Z;

namespace X;

internal sealed class XI : IDisposable
{
	private sealed class o
	{
		public readonly ID3D11Device RJj;

		public readonly ID3D11DeviceContext RJn;

		public readonly RawRect RJJ;

		private IDXGIOutputDuplication? RJm;

		private ID3D11Texture2D? RJz;

		private int RJG;

		private int RJP;

		[CompilerGenerated]
		private long Rmo;

		private const int Rmv = -2005270490;

		private const int RmR = -2005270524;

		public o(ID3D11Device P_0, IDXGIOutputDuplication P_1, RawRect P_2)
		{
			RJj = P_0;
			RJn = P_0.ImmediateContext;
			RJm = P_1;
			RJJ = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public long o__dup101125()
		{
			return Rmo;
		}

		[SpecialName]
		[CompilerGenerated]
		private void o__dup101126(long P_0)
		{
			Rmo = P_0;
		}

		[SpecialName]
		public ID3D11Texture2D v()
		{
			return RJz ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYk());
		}

		[SpecialName]
		public bool R()
		{
			return (object)RJz != null;
		}

		public void Q()
		{
			if (RJP != 0 || (object)RJm == null)
			{
				throw Marshal.GetExceptionForHR((RJP != 0) ? RJP : (-2005270490)) ?? new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYB());
			}
		}

		public bool E()
		{
			lock (this)
			{
				if (RJP != 0 || (object)RJm == null)
				{
					return false;
				}
				RJG++;
				return true;
			}
		}

		public void W()
		{
			if (--RJG <= 0)
			{
				k();
				RJn.Dispose();
				RJj.Dispose();
			}
		}

		public bool o__dup101127(uint P_0)
		{
			Q();
			try
			{
				Result result = RJm.AcquireNextFrame(P_0, out var frameInfo, out var desktopResource);
				if (result.Code == Vortice.DXGI.ResultCode.WaitTimeout.Code)
				{
					return false;
				}
				result.CheckError();
				try
				{
					if (frameInfo.LastPresentTime == 0L)
					{
						return false;
					}
					using ID3D11Texture2D iD3D11Texture2D = desktopResource.QueryInterface<ID3D11Texture2D>();
					if ((object)RJz == null)
					{
						Texture2DDescription description = iD3D11Texture2D.Description;
						Format format = description.Format;
						bool flag = ((format == Format.B8G8R8A8_UNorm || format - 90 <= Format.R32G32B32A32_Typeless) ? true : false);
						if (!flag || description.Width != RJJ.Right - RJJ.Left || description.Height != RJJ.Bottom - RJJ.Top)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(40, 5);
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYX());
							defaultInterpolatedStringHandler.AppendFormatted(description.Format);
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
							defaultInterpolatedStringHandler.AppendFormatted(description.Width);
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
							defaultInterpolatedStringHandler.AppendFormatted(description.Height);
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYZ());
							defaultInterpolatedStringHandler.AppendFormatted(RJJ.Right - RJJ.Left);
							defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
							defaultInterpolatedStringHandler.AppendFormatted(RJJ.Bottom - RJJ.Top);
							throw new COMException(defaultInterpolatedStringHandler.ToStringAndClear(), -2005270524);
						}
						RJz = RJj.CreateTexture2D(new Texture2DDescription(description.Format, description.Width, description.Height, 1u, 1u));
					}
					RJn.CopyResource(RJz, iD3D11Texture2D);
					long num = o__dup101125();
					o__dup101126(num + 1);
					return true;
				}
				finally
				{
					desktopResource?.Dispose();
					RJm.ReleaseFrame();
				}
			}
			catch (Exception ex)
			{
				o__dup101128(ex);
				throw;
			}
		}

		public void o__dup101128(Exception P_0)
		{
			if (RJP == 0)
			{
				RJP = ((P_0.HResult != 0) ? P_0.HResult : (-2005270490));
			}
			k();
		}

		private void k()
		{
			RJz?.Dispose();
			RJz = null;
			RJm?.Dispose();
			RJm = null;
		}
	}

	internal sealed class v : IDisposable
	{
		private readonly o RmQ;

		private ID3D11Texture2D? RmE;

		private (int W, int H) RmW;

		private ID3D11Texture2D? Rmk;

		private (int W, int H) RmB;

		private ulong RmX;

		private (int, int) RmZ;

		private long RmN = -1L;

		private (int X, int Y, int W, int H) Rml;

		private float RmC;

		private bool RmM = true;

		private long RmD;

		private bool RmF;

		private static readonly Dictionary<string, o> Rmx = new Dictionary<string, o>(StringComparer.OrdinalIgnoreCase);

		private static readonly object Rmp = new object();

		private static readonly HashSet<string> Rmg = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private static readonly HashSet<string> Rma = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		private static bool Rme;

		private static readonly string Rmt = Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYf());

		public const int Rmw = 3;

		private const int Rmf = -2147024891;

		private const int RmA = -2005270490;

		private const int Rmd = -2147024809;

		private const int RmO = -2147467262;

		private const int RmH = -2005270524;

		private static bool RmU;

		[CompilerGenerated]
		private double Rmc;

		private const uint Rmh = 120u;

		private const double RmI = 0.25;

		private const float Rmu = 0.004f;

		private v(o P_0)
		{
			RmQ = P_0;
		}

		public static bool o(string P_0)
		{
			lock (Rmp)
			{
				if (!Rme && File.Exists(Rmt))
				{
					Rme = true;
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYN());
				}
				return Rme || Rmg.Contains(P_0);
			}
		}

		public static bool o(int P_0)
		{
			if (P_0 == -2147024891 || P_0 == -2005270490)
			{
				return true;
			}
			return false;
		}

		public static void o(string P_0, int P_1)
		{
			lock (Rmp)
			{
				if (Rmg.Add(P_0))
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 2);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYl());
					defaultInterpolatedStringHandler.AppendFormatted(P_0);
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYC());
					defaultInterpolatedStringHandler.AppendFormatted(P_1, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
					defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXk());
					WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
				}
			}
		}

		public static v? o(int P_0, int P_1, string P_2)
		{
			lock (Rmp)
			{
				if (Rme || Rmg.Contains(P_2))
				{
					throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYM() + P_2 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYD());
				}
				if (Rmx.TryGetValue(P_2, out o value) && value.E())
				{
					return new v(value);
				}
				try
				{
					Directory.CreateDirectory(Path.GetDirectoryName(Rmt));
					File.WriteAllText(Rmt, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYF());
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYx() + ex.Message);
				}
				try
				{
					o o2 = o(P_0, P_1);
					if (o2 == null)
					{
						return null;
					}
					Rmx[P_2] = o2;
					o2.E();
					return new v(o2);
				}
				catch (Exception ex2)
				{
					if (v__dup101206(ex2.HResult))
					{
						Rmg.Add(P_2);
					}
					throw;
				}
				finally
				{
					try
					{
						File.Delete(Rmt);
					}
					catch (Exception ex3)
					{
						WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYp() + ex3.Message);
					}
				}
			}
		}

		private static bool v__dup101205(string P_0)
		{
			return Rma.Add(P_0);
		}

		internal static bool v__dup101206(int P_0)
		{
			if (P_0 == -2147467262 || P_0 == -2147024809 || P_0 == -2005270524)
			{
				return true;
			}
			return false;
		}

		private static o? o(int P_0, int P_1)
		{
			using IDXGIFactory6 iDXGIFactory = DXGI.CreateDXGIFactory1<IDXGIFactory6>();
			Exception ex = null;
			IDXGIAdapter1 adapter;
			for (uint num = 0u; iDXGIFactory.EnumAdapterByGpuPreference<IDXGIAdapter1>(num, GpuPreference.MinimumPower, out adapter).Success; num++)
			{
				using (adapter)
				{
					IDXGIOutput outputOut;
					for (uint num2 = 0u; adapter.EnumOutputs(num2, out outputOut).Success; num2++)
					{
						using (outputOut)
						{
							RawRect desktopCoordinates = outputOut.Description.DesktopCoordinates;
							if (P_0 < desktopCoordinates.Left || P_0 >= desktopCoordinates.Right || P_1 < desktopCoordinates.Top || P_1 >= desktopCoordinates.Bottom)
							{
								continue;
							}
							ModeRotation rotation = outputOut.Description.Rotation;
							if ((uint)rotation > 1u)
							{
								if (!RmU)
								{
									RmU = true;
									WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXQ() + outputOut.Description.DeviceName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYg());
								}
								return null;
							}
							ID3D11Device device = null;
							try
							{
								D3D11.D3D11CreateDevice(adapter, DriverType.Unknown, DeviceCreationFlags.BgraSupport, new FeatureLevel[2]
								{
									FeatureLevel.Level_11_1,
									FeatureLevel.Level_11_0
								}, out device).CheckError();
								using IDXGIOutput5 iDXGIOutput = outputOut.QueryInterface<IDXGIOutput5>();
								IDXGIOutputDuplication iDXGIOutputDuplication = o(iDXGIOutput, device);
								if (v__dup101205(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYa() + outputOut.Description.DeviceName))
								{
									WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYl() + outputOut.Description.DeviceName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYe() + adapter.Description1.Description);
								}
								return new o(device, iDXGIOutputDuplication, desktopCoordinates);
							}
							catch (Exception ex2)
							{
								device?.Dispose();
								ex = ex2;
								if (v__dup101205(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYt() + outputOut.Description.DeviceName + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N() + adapter.Description1.Description))
								{
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 8);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXQ());
									defaultInterpolatedStringHandler.AppendFormatted(outputOut.Description.DeviceName);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYe());
									defaultInterpolatedStringHandler.AppendFormatted(adapter.Description1.Description);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vYw());
									defaultInterpolatedStringHandler.AppendFormatted(desktopCoordinates.Left);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
									defaultInterpolatedStringHandler.AppendFormatted(desktopCoordinates.Top);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vNy());
									defaultInterpolatedStringHandler.AppendFormatted(desktopCoordinates.Right);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EP());
									defaultInterpolatedStringHandler.AppendFormatted(desktopCoordinates.Bottom);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Z());
									defaultInterpolatedStringHandler.AppendFormatted(ex2.GetType().Name);
									defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Xk());
									defaultInterpolatedStringHandler.AppendFormatted(ex2.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
									WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
								}
							}
						}
					}
				}
			}
			if (ex != null)
			{
				throw ex;
			}
			return null;
		}

		private unsafe static IDXGIOutputDuplication o(IDXGIOutput5 P_0, ID3D11Device P_1)
		{
			delegate* unmanaged[Stdcall]<nint, nint, uint, uint, Format*, nint*, int> obj = (delegate* unmanaged[Stdcall]<nint, nint, uint, uint, Format*, nint*, int>)(*(IntPtr*)((nint)(*(IntPtr*)P_0.NativePointer) + (nint)26 * (nint)sizeof(nint)));
			Format format = Format.B8G8R8A8_UNorm;
			nint nativePtr = 0;
			Marshal.ThrowExceptionForHR(obj(P_0.NativePointer, P_1.NativePointer, 0u, 1u, &format, &nativePtr));
			return new IDXGIOutputDuplication(nativePtr);
		}

		public void o()
		{
			RmX = 0uL;
		}

		public bool v__dup101207(int P_0, int P_1)
		{
			RawRect rJJ = RmQ.RJJ;
			if (P_0 >= rJJ.Left && P_0 < rJJ.Right && P_1 >= rJJ.Top)
			{
				return P_1 < rJJ.Bottom;
			}
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public double v__dup101208()
		{
			return Rmc;
		}

		[SpecialName]
		[CompilerGenerated]
		private void o(double P_0)
		{
			Rmc = P_0;
		}

		public Xc? o((int X, int Y, int W, int H) region, (int X, int Y, int W, int H) whole, float P_2, float P_3)
		{
			o(0.0);
			lock (RmQ)
			{
				ObjectDisposedException.ThrowIf(RmF, this);
				RmQ.Q();
				int num;
				if (RmQ.R())
				{
					(int, int, int, int) tuple = region;
					(int, int, int, int) rml = Rml;
					if (tuple.Item1 == rml.Item1 && tuple.Item2 == rml.Item2 && tuple.Item3 == rml.Item3 && tuple.Item4 == rml.Item4)
					{
						rml = region;
						tuple = whole;
						num = (((rml.Item1 != tuple.Item1 || rml.Item2 != tuple.Item2 || rml.Item3 != tuple.Item3 || rml.Item4 != tuple.Item4) && RmM && N() >= RmD) ? 1 : 0);
					}
					else
					{
						num = 1;
					}
				}
				else
				{
					num = 0;
				}
				bool flag = RmQ.R() && RmN != RmQ.o__dup101125();
				if (num == 0 && !flag)
				{
					flag = RmQ.o__dup101127(120u);
				}
				if (num == 0 && !flag)
				{
					return null;
				}
				if (flag)
				{
					RmM = true;
				}
				RmN = RmQ.o__dup101125();
				Rml = region;
				long num2 = N();
				try
				{
					return v__dup101209(region, whole, P_2, P_3);
				}
				catch (Exception ex)
				{
					RmQ.o__dup101128(ex);
					throw;
				}
				finally
				{
					o((double)(N() - num2) / (double)Stopwatch.Frequency);
				}
			}
		}

		private ID3D11Texture2D? o((int X, int Y, int W, int H) region, ref ID3D11Texture2D? staging, ref (int W, int H) size, out int P_3, out int P_4)
		{
			RawRect rJJ = RmQ.RJJ;
			P_3 = Math.Max(region.X, rJJ.Left);
			P_4 = Math.Max(region.Y, rJJ.Top);
			int num = Math.Min(region.X + region.W, rJJ.Right);
			int num2 = Math.Min(region.Y + region.H, rJJ.Bottom);
			if (num - P_3 < 2 || num2 - P_4 < 2)
			{
				return null;
			}
			int num3 = num - P_3;
			int num4 = num2 - P_4;
			int num5 = num3;
			if ((object)staging != null)
			{
				(int, int) tuple = size;
				int num6 = num5;
				int num7 = num4;
				if (tuple.Item1 == num6 && tuple.Item2 == num7)
				{
					goto IL_01ab;
				}
			}
			staging?.Dispose();
			staging = RmQ.RJj.CreateTexture2D(new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)num5, (uint)num4, 1u, 1u, BindFlags.None, ResourceUsage.Staging, CpuAccessFlags.Read));
			size = (W: num5, H: num4);
			goto IL_01ab;
			IL_01ab:
			RmQ.RJn.CopySubresourceRegion(staging, 0u, 0u, 0u, 0u, RmQ.v(), 0u, new Box(P_3 - rJJ.Left, P_4 - rJJ.Top, 0, num - rJJ.Left, num2 - rJJ.Top, 1));
			return staging;
		}

		private void o((int X, int Y, int W, int H) whole)
		{
			RmM = false;
			RmD = N() + Q(0.25);
			ID3D11Texture2D iD3D11Texture2D = o(whole, ref Rmk, ref RmB, out var _, out var _);
			if ((object)iD3D11Texture2D == null)
			{
				return;
			}
			MappedSubresource mappedSubresource = RmQ.RJn.Map(iD3D11Texture2D, 0u);
			try
			{
				RmC = v__dup101210(mappedSubresource.DataPointer, (int)mappedSubresource.RowPitch, RmB.W, RmB.H);
			}
			finally
			{
				RmQ.RJn.Unmap(iD3D11Texture2D, 0u);
			}
		}

		private Xc? v__dup101209((int X, int Y, int W, int H) region, (int X, int Y, int W, int H) whole, float P_2, float P_3)
		{
			if ((object)o(region, ref RmE, ref RmW, out var num, out var num2) == null)
			{
				return null;
			}
			(int W, int H) rmW = RmW;
			int item = rmW.W;
			int item2 = rmW.H;
			(int, int, int, int) tuple = region;
			(int, int, int, int) tuple2 = whole;
			bool flag = tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2 || tuple.Item3 != tuple2.Item3 || tuple.Item4 != tuple2.Item4;
			float rmC = RmC;
			if (flag && RmM && N() >= RmD)
			{
				o(whole);
				if (MathF.Abs(RmC - rmC) < 0.004f)
				{
					RmC = rmC;
				}
			}
			ID3D11DeviceContext rJn = RmQ.RJn;
			MappedSubresource mappedSubresource = rJn.Map(RmE, 0u);
			try
			{
				ulong num3 = o(mappedSubresource.DataPointer, (int)mappedSubresource.RowPitch, item, item2);
				if (num3 == RmX)
				{
					int num4 = num;
					int num5 = num2;
					(int, int) rmZ = RmZ;
					if (num4 == rmZ.Item1 && num5 == rmZ.Item2 && RmC == rmC)
					{
						return null;
					}
				}
				ulong rmX = num3;
				(int, int) rmZ2 = (num, num2);
				RmX = rmX;
				RmZ = rmZ2;
				using SKImage sKImage = SKImage.FromPixels(new SKImageInfo(item, item2, SKColorType.Bgra8888, SKAlphaType.Opaque), mappedSubresource.DataPointer, (int)mappedSubresource.RowPitch);
				if (!flag)
				{
					RmC = v__dup101210(mappedSubresource.DataPointer, (int)mappedSubresource.RowPitch, item, item2);
				}
				return new Xc(o(sKImage, P_2, P_3), new SKPointI(num, num2), RmC, v__dup101211(sKImage, P_3));
			}
			finally
			{
				rJn.Unmap(RmE, 0u);
			}
		}

		internal unsafe static ulong o(nint P_0, int P_1, int P_2, int P_3)
		{
			ulong num = 1469598103934665603uL;
			num = (num ^ (ulong)P_2) * 1099511628211L;
			num = (num ^ (ulong)P_3) * 1099511628211L;
			for (int i = 0; i < P_3; i += Math.Max(1, P_3 / 32))
			{
				uint* ptr = (uint*)(P_0 + (nint)((long)i * (long)P_1));
				for (int j = 0; j < P_2; j += Math.Max(1, P_2 / 64))
				{
					num = (num ^ ptr[j]) * 1099511628211L;
				}
			}
			return num;
		}

		internal unsafe static float v__dup101210(nint P_0, int P_1, int P_2, int P_3)
		{
			double num = 0.0;
			int num2 = 0;
			int num3 = Math.Max(1, P_2 / 24);
			int num4 = Math.Max(1, P_3 / 12);
			for (int i = 0; i < P_3; i += num4)
			{
				byte* ptr = (byte*)(P_0 + (nint)((long)i * (long)P_1));
				for (int j = 0; j < P_2; j += num3)
				{
					byte* ptr2 = ptr + j * 4;
					num += (0.0722 * (double)(int)(*ptr2) + 0.7152 * (double)(int)ptr2[1] + 0.2126 * (double)(int)ptr2[2]) / 255.0;
					num2++;
				}
			}
			if (num2 != 0)
			{
				return (float)(num / (double)num2);
			}
			return 0f;
		}

		internal static SKImage o(SKImage P_0, float P_1, float P_2 = 1f)
		{
			if (P_2 >= 0.999f)
			{
				using (SKSurface sKSurface = SKSurface.Create(new SKImageInfo(P_0.Width, P_0.Height, SKColorType.Bgra8888, SKAlphaType.Premul)))
				{
					using SKPaint paint = new SKPaint
					{
						ImageFilter = SKImageFilter.CreateBlur(P_1, P_1, SKShaderTileMode.Clamp)
					};
					sKSurface.Canvas.DrawImage(P_0, 0f, 0f, paint);
					return sKSurface.Snapshot();
				}
			}
			(int W, int H) tuple = o(P_0, P_2);
			int item = tuple.W;
			int item2 = tuple.H;
			SKImage sKImage = P_0;
			try
			{
				while (sKImage.Width > item * 2 || sKImage.Height > item2 * 2)
				{
					SKImage sKImage2 = o(sKImage, Math.Max(item, (sKImage.Width + 1) / 2), Math.Max(item2, (sKImage.Height + 1) / 2));
					if (sKImage != P_0)
					{
						sKImage.Dispose();
					}
					sKImage = sKImage2;
				}
				if (sKImage.Width != item || sKImage.Height != item2)
				{
					SKImage sKImage3 = o(sKImage, item, item2);
					if (sKImage != P_0)
					{
						sKImage.Dispose();
					}
					sKImage = sKImage3;
				}
			}
			catch
			{
				if (sKImage != P_0)
				{
					sKImage.Dispose();
				}
				throw;
			}
			using ((sKImage == P_0) ? null : sKImage)
			{
				using SKSurface sKSurface2 = SKSurface.Create(new SKImageInfo(item, item2, SKColorType.Bgra8888, SKAlphaType.Premul));
				using SKPaint paint2 = new SKPaint
				{
					ImageFilter = SKImageFilter.CreateBlur(P_1 * (float)item / (float)P_0.Width, P_1 * (float)item2 / (float)P_0.Height, SKShaderTileMode.Clamp)
				};
				sKSurface2.Canvas.DrawImage(sKImage, 0f, 0f, paint2);
				return sKSurface2.Snapshot();
			}
		}

		private static SKImage o(SKImage P_0, int P_1, int P_2)
		{
			using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(P_1, P_2, SKColorType.Bgra8888, SKAlphaType.Premul));
			sKSurface.Canvas.DrawImage(P_0, new SKRect(0f, 0f, P_1, P_2), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None));
			return sKSurface.Snapshot();
		}

		private static (int W, int H) o(SKImage source, float P_1)
		{
			return (W: Math.Max(1, (int)Math.Round((float)source.Width * P_1)), H: Math.Max(1, (int)Math.Round((float)source.Height * P_1)));
		}

		internal static float v__dup101211(SKImage P_0, float P_1)
		{
			if (!(P_1 >= 0.999f))
			{
				return (float)o(P_0, P_1).W / (float)P_0.Width;
			}
			return 1f;
		}

		public void Dispose()
		{
			lock (RmQ)
			{
				if (!RmF)
				{
					RmF = true;
					RmE?.Dispose();
					RmE = null;
					Rmk?.Dispose();
					Rmk = null;
					RmQ.W();
				}
			}
		}
	}

	private sealed class R : IDisposable
	{
		private struct o
		{
			public uint Qft;

			public int Qfw;

			public int Qff;

			public ushort QfA;

			public ushort Qfd;

			public uint QfO;

			public uint QfH;

			public int QfU;

			public int Qfc;

			public uint Qfh;

			public uint QfI;
		}

		private nint RmS;

		private nint RmK;

		private nint RmV;

		private (int W, int H) Rms;

		private ulong RmY;

		[CompilerGenerated]
		private double RmL;

		private const uint Rmy = 13369376u;

		[SpecialName]
		[CompilerGenerated]
		public double o__dup101218()
		{
			return RmL;
		}

		[SpecialName]
		[CompilerGenerated]
		private void o__dup101219(double P_0)
		{
			RmL = P_0;
		}

		public Xc? o__dup101220((int X, int Y, int W, int H) region, float P_1, float P_2)
		{
			long num = N();
			try
			{
				return v(region, P_1, P_2);
			}
			finally
			{
				o__dup101219((double)(N() - num) / (double)Stopwatch.Frequency);
			}
		}

		private Xc? v((int X, int Y, int W, int H) region, float P_1, float P_2)
		{
			int item = region.W;
			int item2 = region.H;
			int num = item;
			if (num < 2 || item2 < 2)
			{
				return null;
			}
			nint num2 = o__dup101222(0);
			try
			{
				(int, int) rms = Rms;
				int num3 = num;
				int num4 = item2;
				if (rms.Item1 != num3 || rms.Item2 != num4)
				{
					o__dup101221(num2, num, item2);
				}
				if (RmV == 0)
				{
					return null;
				}
				nint num5 = v(RmS, RmK);
				bool flag = o__dup101224(RmS, 0, 0, num, item2, num2, region.X, region.Y, 13369376u);
				v(RmS, num5);
				if (!flag)
				{
					return null;
				}
			}
			finally
			{
				o__dup101223(0, num2);
			}
			int num6 = num * 4;
			ulong num7 = XI.v.o(RmV, num6, num, item2) ^ (uint)region.X ^ ((ulong)(uint)region.Y << 32);
			if (num7 == RmY)
			{
				return null;
			}
			RmY = num7;
			using SKImage sKImage = SKImage.FromPixels(new SKImageInfo(num, item2, SKColorType.Bgra8888, SKAlphaType.Opaque), RmV, num6);
			return new Xc(XI.v.o(sKImage, P_1, P_2), new SKPointI(region.X, region.Y), XI.v.v__dup101210(RmV, num6, num, item2), XI.v.v__dup101211(sKImage, P_2));
		}

		private void o__dup101221(nint P_0, int P_1, int P_2)
		{
			v();
			RmS = v(P_0);
			o o2 = new o
			{
				Qft = (uint)Marshal.SizeOf<o>(),
				Qfw = P_1,
				Qff = -P_2,
				QfA = 1,
				Qfd = 32
			};
			RmK = o__dup101225(RmS, ref o2, 0u, out RmV, 0, 0u);
			Rms = (W: P_1, H: P_2);
			RmY = 0uL;
		}

		private void v()
		{
			if (RmK != 0)
			{
				Q(RmK);
			}
			if (RmS != 0)
			{
				R__dup101217(RmS);
			}
			RmK = (RmS = (RmV = 0));
			Rms = default;
		}

		public void R__dup101216()
		{
			RmY = 0uL;
		}

		public void Q()
		{
			v();
		}

		public void Dispose()
		{
			v();
		}

		[DllImport("user32.dll", EntryPoint = "GetDC")]
		private static extern nint o__dup101222(nint P_0);

		[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
		private static extern int o__dup101223(nint P_0, nint P_1);

		[DllImport("gdi32.dll", EntryPoint = "CreateCompatibleDC")]
		private static extern nint v(nint P_0);

		[DllImport("gdi32.dll", EntryPoint = "DeleteDC")]
		private static extern bool R__dup101217(nint P_0);

		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		private static extern nint v(nint P_0, nint P_1);

		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		private static extern bool Q(nint P_0);

		[DllImport("gdi32.dll", EntryPoint = "BitBlt")]
		private static extern bool o__dup101224(nint P_0, int P_1, int P_2, int P_3, int P_4, nint P_5, int P_6, int P_7, uint P_8);

		[DllImport("gdi32.dll", EntryPoint = "CreateDIBSection")]
		private static extern nint o__dup101225(nint P_0, ref o P_1, uint P_2, out nint P_3, nint P_4, uint P_5);
	}

	public const float vcG = 2.2f;

	private readonly Thread vcP;

	private volatile bool vho = true;

	private volatile Xc? vhv;

	private readonly Dictionary<Xc, int> vhR = new Dictionary<Xc, int>(ReferenceEqualityComparer.Instance);

	private readonly AutoResetEvent vhQ = new AutoResetEvent(initialState: false);

	private (int X, int Y, int W, int H) vhE;

	private (int X, int Y, int W, int H)? vhW;

	private volatile bool vhk;

	private const double vhB = 30.0;

	private const double vhX = 10.0;

	[CompilerGenerated]
	private double vhZ = 12.0;

	private const double vhN = 0.12;

	private const double vhl = 0.04;

	private const double vhC = 4.0;

	private const double vhM = 2.0;

	private const double vhD = 3.0;

	[CompilerGenerated]
	private static double vhF = 1.0;

	[CompilerGenerated]
	private float vhx = 2.2f;

	[CompilerGenerated]
	private float vhp = 1f;

	[CompilerGenerated]
	private bool vhg;

	private readonly object vha = new object();

	[CompilerGenerated]
	private Action? vhe;

	[CompilerGenerated]
	private double vht = 30.0;

	private volatile bool vhw;

	[CompilerGenerated]
	private int vhf;

	private readonly Func<(int X, int Y, int W, int H)>? vhA;

	private static int vhd;

	public Xc? QUd => vhv;

	[SpecialName]
	[CompilerGenerated]
	public double o__dup101104()
	{
		return vhZ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101105(double P_0)
	{
		vhZ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double v__dup101115()
	{
		return vhF;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void v__dup101116(double P_0)
	{
		vhF = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R__dup101122()
	{
		return vhx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101106(float P_0)
	{
		vhx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float Q()
	{
		return vhp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101117(float P_0)
	{
		vhp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool E()
	{
		return vhg;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101107(bool P_0)
	{
		vhg = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101108(Action? P_0)
	{
		Action action = vhe;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref vhe, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void v__dup101118(Action? P_0)
	{
		Action action = vhe;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref vhe, value, action2);
		}
		while ((object)action != action2);
	}

	public Xh k()
	{
		lock (vha)
		{
			Xc xc = vhv;
			if ((object)xc == null)
			{
				return default;
			}
			vhR[xc] = vhR.GetValueOrDefault(xc) + 1;
			return new Xh(this, xc);
		}
	}

	internal void o__dup101109(Xc? P_0)
	{
		if ((object)P_0 == null)
		{
			return;
		}
		lock (vha)
		{
			if (!vhR.TryGetValue(P_0, out var value))
			{
				return;
			}
			if (value > 1)
			{
				vhR[P_0] = value - 1;
				return;
			}
			vhR.Remove(P_0);
			if ((object)P_0 != vhv)
			{
				P_0.v().Dispose();
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public double B()
	{
		return vht;
	}

	[SpecialName]
	[CompilerGenerated]
	public void R__dup101123(double P_0)
	{
		vht = P_0;
	}

	[SpecialName]
	public bool X()
	{
		return vhw;
	}

	[SpecialName]
	public void v__dup101119(bool P_0)
	{
		bool flag = vhw;
		vhw = P_0;
		if (flag && !P_0 && vho)
		{
			vhQ.Set();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int Z()
	{
		return vhf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o__dup101110(int P_0)
	{
		vhf = P_0;
	}

	public XI(Func<(int X, int Y, int W, int H)> regionSource)
		: this(0, 0, 0, 0)
	{
		vhA = regionSource;
	}

	public XI(int P_0, int P_1, int P_2, int P_3)
	{
		vhE = (X: P_0, Y: P_1, W: P_2, H: P_3);
		vcP = new Thread(l)
		{
			IsBackground = true,
			Name = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBm(),
			Priority = ThreadPriority.BelowNormal
		};
		vcP.Start();
	}

	public void o__dup101111(int P_0, int P_1, int P_2, int P_3)
	{
		lock (vha)
		{
			vhE = (X: P_0, Y: P_1, W: P_2, H: P_3);
		}
	}

	public void o__dup101112((int X, int Y, int W, int H)? shown)
	{
		lock (vha)
		{
			(int, int, int, int)? tuple = shown;
			(int, int, int, int)? tuple2 = vhW;
			bool hasValue = tuple.HasValue;
			if (hasValue == tuple2.HasValue)
			{
				if (!hasValue)
				{
					return;
				}
				(int, int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				(int, int, int, int) valueOrDefault2 = tuple2.GetValueOrDefault();
				if (valueOrDefault.Item1 == valueOrDefault2.Item1 && valueOrDefault.Item2 == valueOrDefault2.Item2 && valueOrDefault.Item3 == valueOrDefault2.Item3 && valueOrDefault.Item4 == valueOrDefault2.Item4)
				{
					return;
				}
			}
			vhW = shown;
		}
		vhk = true;
		vhQ.Set();
	}

	[SpecialName]
	private static long N()
	{
		return Stopwatch.GetTimestamp();
	}

	private static long Q(double P_0)
	{
		return (long)(P_0 * (double)Stopwatch.Frequency);
	}

	private void v__dup101120(int P_0)
	{
		vhQ.WaitOne(P_0);
	}

	private void l()
	{
		v v2 = null;
		R r = null;
		long num = 0L;
		string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
		int num2 = 0;
		long? num3 = null;
		long num4 = 0L;
		int num5 = 0;
		int num6 = 0;
		bool flag = Environment.GetEnvironmentVariable(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ev()) == A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vP();
		double num7 = 0.0;
		long num8 = N();
		(float, float) tuple = (R__dup101122(), Q());
		long num9 = 0L;
		long num10 = 0L;
		long num11 = 0L;
		long num12 = N() + Q(3.0);
		while (vho)
		{
			try
			{
				if (X())
				{
					if (!num3.HasValue)
					{
						num3 = N();
						r?.Q();
					}
					else if (v2 != null && N() - num3 > Q(10.0))
					{
						v2.Dispose();
						v2 = null;
					}
					v__dup101120(250);
					continue;
				}
				num3 = null;
				(int, int, int, int)? tuple2 = null;
				(int, int, int, int) tuple3;
				if (vhA != null)
				{
					tuple3 = vhA();
				}
				else
				{
					lock (vha)
					{
						(int X, int Y, int W, int H) tuple4 = vhE;
						tuple2 = vhW;
						tuple3 = tuple4;
					}
				}
				if (tuple3.Item3 < 2 || tuple3.Item4 < 2)
				{
					v__dup101120(100);
					continue;
				}
				tuple3 = o__dup101114(tuple3, Z());
				int num13 = tuple3.Item1 + tuple3.Item3 / 2;
				int num14 = tuple3.Item2 + tuple3.Item4 / 2;
				int num15 = num13;
				if (v2 != null && !v2.v__dup101207(num15, num14))
				{
					v2.Dispose();
					v2 = null;
				}
				if (v2 == null)
				{
					string text2 = ZV.o__dup100946(num15, num14)?.Device ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
					if (text2 != text)
					{
						text = text2;
						num = 0L;
					}
					if (r == null || (N() >= num && !XI.v.o(text2)))
					{
						v v3 = o__dup101113(num15, num14, text2, ref num);
						if (v3 != null)
						{
							r?.Dispose();
							r = null;
							v2 = v3;
							num7 = 0.0;
						}
						else if (r == null)
						{
							r = new R();
						}
					}
				}
				bool flag2 = (double)num6 > B();
				double num16 = (flag2 ? Math.Min(o__dup101104(), B()) : B());
				if ((double)(N() - num8) / (double)Stopwatch.Frequency > 3.0)
				{
					num16 = Math.Min(num16, 4.0);
				}
				if (num7 > 0.0)
				{
					num16 = Math.Min(num16, Math.Max(2.0, (flag2 ? 0.04 : 0.12) * v__dup101115() / num7));
				}
				long num17 = (long)((double)Stopwatch.Frequency / Math.Max(1.0, num16));
				long num18 = num4 + num17 - N();
				while (num18 > 0 && vho && !vhk)
				{
					v__dup101120((int)Math.Ceiling((double)num18 * 1000.0 / (double)Stopwatch.Frequency));
					num18 = num4 + num17 - N();
				}
				if (!vho)
				{
					break;
				}
				if (vhk)
				{
					vhk = false;
					lock (vha)
					{
						tuple2 = vhW;
					}
				}
				Qd qd = Xu.o();
				(float, float) tuple5 = (E() ? (qd.v(), qd.R()) : (R__dup101122(), Q()));
				(float, float) tuple6 = tuple5;
				(float, float) tuple7 = tuple;
				if (tuple6.Item1 != tuple7.Item1 || tuple6.Item2 != tuple7.Item2)
				{
					tuple = tuple5;
					r?.R__dup101216();
					v2?.o();
				}
				long num19 = N();
				Xc xc = ((r != null) ? r.o__dup101220(tuple3, tuple.Item1, tuple.Item2) : v2.o(tuple2 ?? tuple3, tuple3, tuple.Item1, tuple.Item2));
				if (r == null)
				{
					num2 = 0;
				}
				num4 = N();
				double num20 = r?.o__dup101218() ?? v2.v__dup101208();
				if (num20 > 0.0)
				{
					num7 = ((num7 == 0.0) ? num20 : (num7 * 0.85 + Math.Min(num20, 0.25) * 0.15));
				}
				if (flag)
				{
					num9++;
					num11 += num4 - num19;
					if ((object)xc != null)
					{
						num10++;
					}
					if (num4 >= num12)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 6);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBz());
						defaultInterpolatedStringHandler.AppendFormatted((double)num9 / 3.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBG());
						defaultInterpolatedStringHandler.AppendFormatted((double)num10 / 3.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vBP());
						defaultInterpolatedStringHandler.AppendFormatted((num9 == 0L) ? 0.0 : ((double)num11 * 1000.0 / (double)Stopwatch.Frequency / (double)num9), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.EX());
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXo());
						defaultInterpolatedStringHandler.AppendFormatted((tuple2 ?? tuple3).Item3);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aS());
						defaultInterpolatedStringHandler.AppendFormatted((tuple2 ?? tuple3).Item4);
						defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.C());
						defaultInterpolatedStringHandler.AppendFormatted((r != null) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXR() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXv());
						WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
						num9 = (num10 = (num11 = 0L));
						num12 = num4 + Stopwatch.Frequency * 3;
					}
				}
				if ((object)xc == null)
				{
					num6++;
					continue;
				}
				num6 = 0;
				num8 = num4;
				v__dup101121(xc);
				num5 = 0;
				continue;
			}
			catch (Exception ex)
			{
				if (++num5 <= 3)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXQ() + ex.Message);
				}
				if (v2 != null && !XI.v.o(ex.HResult) && ++num2 >= 3)
				{
					XI.v.o(text, ex.HResult);
					num2 = 0;
				}
				v2?.Dispose();
				v2 = null;
				v__dup101120(Math.Min(5000, 500 * num5));
				continue;
			}
		}
		v2?.Dispose();
		r?.Dispose();
		x();
	}

	private static v? o__dup101113(int P_0, int P_1, string P_2, ref long P_3)
	{
		if (XI.v.o(P_2))
		{
			return null;
		}
		try
		{
			v? v2 = XI.v.o(P_0, P_1, P_2);
			if (v2 == null)
			{
				P_3 = N() + Q(30.0);
			}
			return v2;
		}
		catch (Exception ex)
		{
			P_3 = N() + Q(30.0);
			if (XI.v.o(P_2))
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(77, 2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXE());
				defaultInterpolatedStringHandler.AppendFormatted(P_2);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXW());
				defaultInterpolatedStringHandler.AppendFormatted(ex.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXk());
				WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else if (++vhd <= 3)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(98, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXB());
				defaultInterpolatedStringHandler2.AppendFormatted(ex.HResult, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Az());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vXX());
				defaultInterpolatedStringHandler2.AppendFormatted(30.0, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rx());
				defaultInterpolatedStringHandler2.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rp());
				WA.o__dup100001(defaultInterpolatedStringHandler2.ToStringAndClear());
			}
			return null;
		}
	}

	private static (int X, int Y, int W, int H) o__dup101114((int X, int Y, int W, int H) r, int P_1)
	{
		int num = Math.Max(r.X - P_1, C());
		int num2 = Math.Max(r.Y - P_1, M());
		int num3 = Math.Min(r.X + r.W + P_1, C() + D());
		int num4 = Math.Min(r.Y + r.H + P_1, M() + F());
		return (X: num, Y: num2, W: Math.Max(0, num3 - num), H: Math.Max(0, num4 - num2));
	}

	[DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
	private static extern int R__dup101124(int P_0);

	[SpecialName]
	private static int C()
	{
		return R__dup101124(76);
	}

	[SpecialName]
	private static int M()
	{
		return R__dup101124(77);
	}

	[SpecialName]
	private static int D()
	{
		return R__dup101124(78);
	}

	[SpecialName]
	private static int F()
	{
		return R__dup101124(79);
	}

	private void v__dup101121(Xc P_0)
	{
		lock (vha)
		{
			if (!vho)
			{
				P_0.v().Dispose();
				return;
			}
			Xc xc = vhv;
			vhv = P_0;
			if ((object)xc != null && !vhR.ContainsKey(xc))
			{
				xc.v().Dispose();
			}
		}
		vhe?.Invoke();
	}

	private void x()
	{
		lock (vha)
		{
			Xc xc = vhv;
			vhv = null;
			if ((object)xc != null && !vhR.ContainsKey(xc))
			{
				xc.v().Dispose();
			}
		}
	}

	public void Dispose()
	{
		vho = false;
		vhQ.Set();
		if (vcP.Join(1500))
		{
			vhQ.Dispose();
		}
	}
}
internal static class Xi
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct o
	{
		public int RGe;

		public string? RGt;

		public string? RGw;

		public string? RGf;

		public int RGA;

		public int RGd;

		public int RGO;

		public int RGH;

		public int RGU;

		public int RGc;

		public int RGh;

		public int RGI;

		public short RGu;

		public short RGS;

		public nint RGK;

		public nint RGV;

		public nint RGs;

		public nint RGY;
	}

	private struct v
	{
		public o RGL;

		public nint RGy;
	}

	private struct R
	{
		public nint RGr;

		public nint RGT;

		public int RGq;

		public int RGi;
	}

	private const int vSB = 15700;

	[CompilerGenerated]
	private static readonly bool vSX = v__dup101291();

	private const uint vSZ = 134217728u;

	private const uint vSN = 524288u;

	private const nint vSl = 131090;

	private const int vSC = 1;

	[SpecialName]
	[CompilerGenerated]
	public static bool o__dup101284()
	{
		return vSX;
	}

	public static int o__dup101285(string P_0)
	{
		string text = Environment.ProcessPath ?? throw new InvalidOperationException(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZM());
		nint num = 0;
		nint num2 = 0;
		try
		{
			nint cb = 0;
			o__dup101287(0, 1, 0, ref cb);
			num = Marshal.AllocHGlobal(cb);
			if (!o__dup101287(num, 1, 0, ref cb))
			{
				Marshal.FreeHGlobal(num);
				num = 0;
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			num2 = Marshal.AllocHGlobal(4);
			Marshal.WriteInt32(num2, 1);
			if (!o__dup101288(num, 0u, 131090, num2, 4, 0, 0))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			v v2 = new v
			{
				RGy = num
			};
			v2.RGL.RGe = Marshal.SizeOf<v>();
			if (!o__dup101286(null, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.m() + text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vZD() + P_0, 0, 0, false, 134742016u, 0, Path.GetDirectoryName(text), ref v2, out var r))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			v__dup101292(r.RGT);
			v__dup101292(r.RGr);
			return r.RGq;
		}
		finally
		{
			if (num != 0)
			{
				o__dup101289(num);
				Marshal.FreeHGlobal(num);
			}
			if (num2 != 0)
			{
				Marshal.FreeHGlobal(num2);
			}
		}
	}

	private static bool v__dup101291()
	{
		try
		{
			int num = 0;
			return o__dup101290(ref num, null) != 15700;
		}
		catch (EntryPointNotFoundException)
		{
			return false;
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateProcessW", SetLastError = true)]
	private static extern bool o__dup101286(string? P_0, string commandLine, nint P_2, nint P_3, bool P_4, uint P_5, nint P_6, string? P_7, ref v P_8, out R P_9);

	[DllImport("kernel32.dll", EntryPoint = "InitializeProcThreadAttributeList", SetLastError = true)]
	private static extern bool o__dup101287(nint P_0, int P_1, int P_2, ref nint P_3);

	[DllImport("kernel32.dll", EntryPoint = "UpdateProcThreadAttribute", SetLastError = true)]
	private static extern bool o__dup101288(nint P_0, uint P_1, nint P_2, nint P_3, nint P_4, nint P_5, nint P_6);

	[DllImport("kernel32.dll", EntryPoint = "DeleteProcThreadAttributeList")]
	private static extern void o__dup101289(nint P_0);

	[DllImport("kernel32.dll", EntryPoint = "CloseHandle")]
	private static extern bool v__dup101292(nint P_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetCurrentPackageFullName")]
	private static extern int o__dup101290(ref int P_0, char[]? P_1);
}

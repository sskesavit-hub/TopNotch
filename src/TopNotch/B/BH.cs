using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using W;
using WinRT;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;
using k;

namespace B;

internal sealed class BH
{
	[ComImport]
	[Guid("3A3DCD6C-3EAB-43DC-BCDE-45671CE800C8")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface o
	{
		void o(nint P_0, in Guid riid, out nint P_2);

		void o(nint P_0);
	}

	private static readonly Guid vZP = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ky());

	private DataTransferManager? vNo;

	private o? vNv;

	private IReadOnlyList<string> vNR = Array.Empty<string>();

	private nint vNQ;

	[CompilerGenerated]
	private bool vNE;

	[SpecialName]
	[CompilerGenerated]
	public bool o__dup100362()
	{
		return vNE;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup100363(bool P_0)
	{
		vNE = P_0;
	}

	public void o__dup100364(nint P_0)
	{
		vNQ = P_0;
		try
		{
			vNv = DataTransferManager.As<o>();
			vNv.o(P_0, in vZP, out var num);
			vNo = MarshalInterface<DataTransferManager>.FromAbi(num);
			Marshal.Release(num);
			vNo.DataRequested += o__dup100366;
			o__dup100363(true);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KY() + ex.Message);
			o__dup100363(false);
		}
	}

	public void o__dup100365(IReadOnlyList<string> P_0)
	{
		if (!o__dup100362() || vNv == null || P_0.Count == 0)
		{
			return;
		}
		vNR = P_0;
		try
		{
			vNv.o(vNQ);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.KL() + ex.Message);
		}
	}

	private void o__dup100366(DataTransferManager P_0, DataRequestedEventArgs P_1)
	{
		IReadOnlyList<string> readOnlyList = vNR;
		if (readOnlyList.Count != 0)
		{
			DataRequestDeferral deferral = P_1.Request.GetDeferral();
			o__dup100367(P_1.Request, readOnlyList, deferral);
		}
	}

	private static async Task o__dup100367(DataRequest P_0, IReadOnlyList<string> P_1, DataRequestDeferral P_2)
	{
		_ = 1;
		try
		{
			List<IStorageItem> list = new List<IStorageItem>();
			foreach (string item in P_1)
			{
				try
				{
					if (Directory.Exists(item))
					{
						List<IStorageItem> list2 = list;
						list2.Add(await StorageFolder.GetFolderFromPathAsync(item));
					}
					else if (File.Exists(item))
					{
						List<IStorageItem> list2 = list;
						list2.Add(await StorageFile.GetFileFromPathAsync(item));
					}
				}
				catch (Exception ex)
				{
					WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSc() + item + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
				}
			}
			if (list.Count == 0)
			{
				P_0.FailWithDisplayText(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSh());
				return;
			}
			DataPackagePropertySet properties = P_0.Data.Properties;
			string title;
			if (list.Count != 1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
				defaultInterpolatedStringHandler.AppendFormatted(list.Count);
				defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSI());
				title = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				title = list[0].Name;
			}
			properties.Title = title;
			P_0.Data.SetStorageItems(list);
		}
		catch (Exception ex2)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSu() + ex2.Message);
			P_0.FailWithDisplayText(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vSS());
		}
		finally
		{
			P_2.Complete();
		}
	}
}
internal static class Bh
{
	[ComImport]
	[Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface o
	{
		[PreserveSig]
		int o(v P_0, int P_1, out nint P_2);
	}

	private struct v
	{
		public int RYg;

		public int RYa;
	}

	private struct R
	{
		public int RYe;

		public int RYt;

		public int RYw;

		public int RYf;

		public ushort RYA;

		public ushort RYd;

		public nint RYO;
	}

	private struct Q
	{
		public int RYH;

		public int RYU;

		public int RYc;

		public ushort RYh;

		public ushort RYI;

		public int RYu;

		public int RYS;

		public int RYK;

		public int RYV;

		public int RYs;

		public int RYY;
	}

	private const int vNg = 1;

	private const int vNa = 4;

	private const int vNe = 8;

	private static readonly Guid vNt = new Guid(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Kb());

	private const int vNw = 4;

	private const int vNf = 256;

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHCreateItemFromParsingName", PreserveSig = false)]
	private static extern void o__dup100409(string P_0, nint P_1, [MarshalAs(UnmanagedType.LPStruct)] Guid P_2, [MarshalAs(UnmanagedType.Interface)] out o P_3);

	[DllImport("gdi32.dll", EntryPoint = "GetObject")]
	private static extern int o__dup100410(nint P_0, int P_1, out R P_2);

	[DllImport("gdi32.dll", EntryPoint = "GetDIBits")]
	private static extern int o__dup100411(nint P_0, nint P_1, uint P_2, uint P_3, byte[] P_4, ref Q P_5, uint P_6);

	[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
	private static extern bool o__dup100412(nint P_0);

	[DllImport("user32.dll", EntryPoint = "GetDC")]
	private static extern nint v__dup100421(nint P_0);

	[DllImport("user32.dll", EntryPoint = "ReleaseDC")]
	private static extern int o__dup100413(nint P_0, nint P_1);

	public static SKImage? o__dup100414(string P_0, int P_1, bool P_2 = false)
	{
		return o__dup100415(P_0, P_1, P_1, P_2);
	}

	public static SKImage? o__dup100415(string P_0, int P_1, int P_2, bool P_3 = false)
	{
		return o__dup100417(P_0, P_1, P_2, 1 | (P_3 ? 8 : 0));
	}

	public static SKImage? o__dup100416(string P_0, int P_1)
	{
		return o__dup100418(P_0, P_1, P_1, 4, Math.Min(256, P_1 * 4), true);
	}

	private static SKImage? o__dup100417(string P_0, int P_1, int P_2, int P_3)
	{
		return o__dup100418(P_0, P_1, P_2, P_3, Math.Max(P_1, P_2), false);
	}

	private static SKImage? o__dup100418(string P_0, int P_1, int P_2, int P_3, int P_4, bool P_5)
	{
		nint num = 0;
		try
		{
			o__dup100409(P_0, 0, vNt, out o o2);
			try
			{
				if (o2.o(new v
				{
					RYg = P_4,
					RYa = P_4
				}, P_3, out num) != 0 || num == 0)
				{
					return null;
				}
			}
			finally
			{
				Marshal.ReleaseComObject(o2);
			}
			return o__dup100419(num, P_1, P_2, P_5);
		}
		catch (Exception ex) when ((ex is COMException || ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is InvalidCastException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fo() + ex.Message);
			return null;
		}
		finally
		{
			if (num != 0)
			{
				o__dup100412(num);
			}
		}
	}

	private static SKImage? o__dup100419(nint P_0, int P_1, int P_2, bool P_3)
	{
		if (o__dup100410(P_0, Marshal.SizeOf<R>(), out var r) == 0 || r.RYt <= 0 || r.RYw == 0)
		{
			return null;
		}
		int rYt = r.RYt;
		int num = Math.Abs(r.RYw);
		Q q = new Q
		{
			RYH = Marshal.SizeOf<Q>(),
			RYU = rYt,
			RYc = -num,
			RYh = 1,
			RYI = 32
		};
		byte[] array = new byte[rYt * num * 4];
		nint num2 = v__dup100421(0);
		try
		{
			if (o__dup100411(num2, P_0, 0u, (uint)num, array, ref q, 0u) == 0)
			{
				return null;
			}
		}
		finally
		{
			o__dup100413(0, num2);
		}
		if (r.RYd < 32 || o__dup100420(array))
		{
			for (int i = 3; i < array.Length; i += 4)
			{
				array[i] = byte.MaxValue;
			}
		}
		SKAlphaType alphaType = (v__dup100422(array) ? SKAlphaType.Unpremul : SKAlphaType.Premul);
		SKImageInfo info = new SKImageInfo(rYt, num, SKColorType.Bgra8888, alphaType);
		SKSizeI sKSizeI = ky.o(rYt, num, P_1, P_2);
		if (sKSizeI.Width >= rYt && sKSizeI.Height >= num)
		{
			sKSizeI = new SKSizeI(rYt, num);
		}
		SKSamplingOptions sampling = (P_3 ? new SKSamplingOptions(SKCubicResampler.Mitchell) : new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
		GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
		try
		{
			using SKPixmap sKPixmap = new SKPixmap(info, gCHandle.AddrOfPinnedObject(), rYt * 4);
			using SKBitmap sKBitmap = new SKBitmap(new SKImageInfo(sKSizeI.Width, sKSizeI.Height, SKColorType.Bgra8888, SKAlphaType.Premul));
			if (!sKPixmap.ScalePixels(sKBitmap.PeekPixels(), sampling))
			{
				return null;
			}
			return SKImage.FromBitmap(sKBitmap);
		}
		finally
		{
			gCHandle.Free();
		}
	}

	private static bool o__dup100420(byte[] P_0)
	{
		for (int i = 3; i < P_0.Length; i += 4)
		{
			if (P_0[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	private static bool v__dup100422(byte[] P_0)
	{
		for (int i = 0; i < P_0.Length; i += 4)
		{
			if (Math.Max(P_0[i], Math.Max(P_0[i + 1], P_0[i + 2])) > P_0[i + 3])
			{
				return true;
			}
		}
		return false;
	}
}

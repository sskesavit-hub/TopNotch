using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using NAudio.CoreAudioApi;
using SkiaSharp;
using W;
using X;
using Z;

namespace k;

internal static class kv
{
	[ComImport]
	[Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]
	private class o
	{
	}

	[ComImport]
	[Guid("f8679f50-850a-41cf-9c72-430f290290c8")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface v
	{
		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, bool P_1, nint P_2);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1, nint P_2);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, bool P_1, nint P_2, nint P_3);

		[PreserveSig]
		int v([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1);

		[PreserveSig]
		int R([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1);

		[PreserveSig]
		int Q([MarshalAs(UnmanagedType.LPWStr)] string P_0, nint P_1);

		[PreserveSig]
		int v([MarshalAs(UnmanagedType.LPWStr)] string P_0, bool P_1, nint P_2, nint P_3);

		[PreserveSig]
		int R([MarshalAs(UnmanagedType.LPWStr)] string P_0, bool P_1, nint P_2, nint P_3);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, int P_1);

		[PreserveSig]
		int o([MarshalAs(UnmanagedType.LPWStr)] string P_0, bool P_1);
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class R
	{
		public static readonly R ReO = new R();

		public static Func<ko, string> ReH;

		public static Predicate<ko> ReU;

		internal string o(ko P_0)
		{
			return P_0.R();
		}

		internal bool v(ko P_0)
		{
			return P_0.Q();
		}
	}

	private const int mt = 0;

	private const int mw = 1;

	private const int mf = 2;

	public static IReadOnlyList<ko> o__dup101907()
	{
		return o__dup101908(DataFlow.Render, Role.Multimedia);
	}

	public static IReadOnlyList<ko> v__dup101910()
	{
		return o__dup101908(DataFlow.Capture, Role.Communications);
	}

	private static IReadOnlyList<ko> o__dup101908(DataFlow P_0, Role P_1)
	{
		try
		{
			using MMDeviceEnumerator mMDeviceEnumerator = new MMDeviceEnumerator();
			string text = A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o();
			try
			{
				using MMDevice mMDevice = mMDeviceEnumerator.GetDefaultAudioEndpoint(P_0, P_1);
				text = mMDevice.ID;
			}
			catch (COMException)
			{
			}
			List<ko> list = new List<ko>();
			foreach (MMDevice item in mMDeviceEnumerator.EnumerateAudioEndPoints(P_0, DeviceState.Active))
			{
				using (item)
				{
					list.Add(new ko(item.ID, v__dup101911(item.FriendlyName), item.ID == text, item.FriendlyName));
				}
			}
			return list.OrderBy((ko ko2) => ko2.R(), StringComparer.CurrentCultureIgnoreCase).ToArray();
		}
		catch (Exception ex2)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tz());
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tG());
			WA.o__dup100001(defaultInterpolatedStringHandler.ToStringAndClear() + ex2.Message);
			return Array.Empty<ko>();
		}
	}

	public static bool o__dup101909(string P_0)
	{
		try
		{
			v v2 = (v)new o();
			return (v2.o(P_0, 0) == 0) & (v2.o(P_0, 1) == 0) & (v2.o(P_0, 2) == 0);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.tP() + ex.Message);
			return false;
		}
	}

	public static string? R__dup101912()
	{
		IReadOnlyList<ko> readOnlyList = o__dup101907();
		if (readOnlyList.Count < 2)
		{
			return null;
		}
		int num = readOnlyList.ToList().FindIndex((ko P_0) => P_0.Q());
		ko ko2 = readOnlyList[(num + 1) % readOnlyList.Count];
		if (!o__dup101909(ko2.v()))
		{
			return null;
		}
		return ko2.R();
	}

	private static string v__dup101911(string P_0)
	{
		int num = P_0.IndexOf(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.wo(), StringComparison.Ordinal);
		if (num <= 0 || P_0.Length <= 28)
		{
			return P_0;
		}
		return P_0.Substring(0, num);
	}
}
internal static class kV
{
	private const float vvK = 360f;

	private const float vvV = 196f;

	private const float vvs = 2f;

	private static readonly SKColor vvY = new SKColor(11, 11, 12);

	private static readonly SKColor vvL = new SKColor(24, 24, 27);

	private static readonly SKColor vvy = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 26);

	private static readonly SKColor vvr = new SKColor(245, 245, 247);

	private static readonly SKColor vvT = new SKColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, 153);

	public static byte[] o(string P_0, kS P_1)
	{
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(720, 392, SKColorType.Bgra8888, SKAlphaType.Premul));
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(vvY);
		canvas.Scale(2f);
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true
		};
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = 1f,
			Color = vvy
		};
		SKRoundRect rect = new SKRoundRect(new SKRect(12f, 12f, 348f, 184f), 20f);
		sKPaint.Color = vvL;
		canvas.DrawRoundRect(rect, sKPaint);
		canvas.DrawRoundRect(rect, paint);
		SKImage sKImage = o();
		if (sKImage != null)
		{
			using (sKImage)
			{
				canvas.DrawImage(sKImage, SKRect.Create(32f, 32f, 40f, 40f), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
			}
		}
		SKTypeface typeface = o(SKFontStyleWeight.SemiBold);
		SKTypeface typeface2 = o(SKFontStyleWeight.Normal);
		using SKFont sKFont = new SKFont(typeface, 19f)
		{
			Subpixel = true
		};
		using SKFont sKFont2 = new SKFont(typeface, 30f)
		{
			Subpixel = true
		};
		using SKFont sKFont3 = new SKFont(typeface2, 12.5f)
		{
			Subpixel = true
		};
		using Xo xo = new Xo();
		sKPaint.Color = vvr;
		xo.o(canvas, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ow() + P_0, 84f, 50f, SKTextAlign.Left, sKFont, sKPaint);
		sKPaint.Color = vvT;
		xo.o(canvas, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Of()), 84f, 68f, SKTextAlign.Left, sKFont3, sKPaint);
		sKPaint.Color = vvr;
		xo.o(canvas, o(P_1.o()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OA(), 32f, 128f, SKTextAlign.Left, sKFont2, sKPaint);
		xo.o(canvas, o(P_1.v()) + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Od(), 196f, 128f, SKTextAlign.Left, sKFont2, sKPaint);
		sKPaint.Color = vvT;
		xo.o(canvas, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OO()), 32f, 148f, SKTextAlign.Left, sKFont3, sKPaint);
		xo.o(canvas, Zm.v__dup100570(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OH()), 196f, 148f, SKTextAlign.Left, sKFont3, sKPaint);
		xo.o(canvas, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OU(), 32f, 172f, SKTextAlign.Left, sKFont3, sKPaint);
		using SKImage sKImage2 = sKSurface.Snapshot();
		using SKData sKData = sKImage2.Encode(SKEncodedImageFormat.Png, 100);
		return sKData.ToArray();
	}

	public static bool o(byte[] P_0)
	{
		try
		{
			BitmapFrame image = BitmapFrame.Create(new MemoryStream(P_0), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
			DataObject dataObject = new DataObject();
			dataObject.SetData(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ak(), new MemoryStream(P_0));
			dataObject.SetImage(image);
			Clipboard.SetDataObject(dataObject, copy: true);
			return true;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oc() + ex.Message);
			return false;
		}
	}

	public static string o(double P_0)
	{
		return P_0.ToString(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RX(), CultureInfo.CurrentCulture);
	}

	private static SKImage? o()
	{
		try
		{
			using Stream stream = typeof(kV).Assembly.GetManifestResourceStream(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Oh());
			if (stream == null)
			{
				return null;
			}
			using SKData data = SKData.Create(stream);
			return SKImage.FromEncodedData(data);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.OI() + ex.Message);
			return null;
		}
	}

	private static SKTypeface o(SKFontStyleWeight P_0)
	{
		SKTypeface sKTypeface = BG.v(P_0);
		if (sKTypeface != null)
		{
			return sKTypeface;
		}
		if (Zm.v__dup100568() != 65)
		{
			SKTypeface sKTypeface2 = SKFontManager.Default.MatchCharacter(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), P_0, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright, null, Zm.v__dup100568());
			if (sKTypeface2 != null)
			{
				return sKTypeface2;
			}
		}
		return SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), P_0, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright) ?? SKTypeface.Default;
	}
}

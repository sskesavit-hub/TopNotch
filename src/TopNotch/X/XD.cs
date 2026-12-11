using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using NotchPixel.Scene;
using R;
using SkiaSharp;
using W;
using k;

namespace X;

internal sealed class XD : IDisposable
{
	public const int vHv = 6;

	public const int vHR = 60;

	[CompilerGenerated]
	private  SKImage? vHQ;

	[CompilerGenerated]
	private  SKImage? vHE;

	[CompilerGenerated]
	private  RL? vHW;

	public const float vHk = 260f;

	public const float vHB = 74f;

	private const float vHX = 245f;

	private const float vHZ = 95f;

	private const float vHN = 130f;

	[SpecialName]
	[CompilerGenerated]
	public SKImage? o()
	{
		return vHQ;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(SKImage? P_0)
	{
		vHQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public SKImage? v()
	{
		return vHE;
	}

	[SpecialName]
	[CompilerGenerated]
	private void v(SKImage? P_0)
	{
		vHE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public RL? R()
	{
		return vHW;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o(RL? P_0)
	{
		vHW = P_0;
	}

	public static SKImage? R(SKImage P_0)
	{
		try
		{
			using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(160, 160, SKColorType.Rgba8888, SKAlphaType.Premul));
			sKSurface.Canvas.DrawImage(P_0, new SKRect(0f, 0f, 160f, 160f), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
			return sKSurface.Snapshot();
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEj() + ex.Message);
			return null;
		}
	}

	public static XD Q(SKImage P_0)
	{
		SKImage sKImage = null;
		try
		{
			sKImage = E(P_0);
			XD xD = new XD();
			xD.o(sKImage);
			xD.v(W(P_0));
			xD.o(k(P_0));
			return xD;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vEj() + ex.Message);
			sKImage?.Dispose();
			return new XD();
		}
	}

	private static SKImage E(SKImage P_0)
	{
		using SKBitmap bitmap = new SKBitmap(6, 60, SKColorType.Rgba8888, SKAlphaType.Premul);
		using (SKCanvas sKCanvas = new SKCanvas(bitmap))
		{
			SKRect source = new SKRect((float)P_0.Width * 0.125f, 0f, (float)P_0.Width * 0.875f, P_0.Height);
			sKCanvas.DrawImage(P_0, source, new SKRect(0f, 0f, 6f, 60f), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
		}
		using SKImage image = SKImage.FromBitmap(bitmap);
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(245, 95, SKColorType.Rgba8888, SKAlphaType.Premul));
		using SKColorFilter colorFilter = SKColorFilter.CreateColorMatrix(o(1.7f, 1.05f));
		using SKImageFilter imageFilter = SKImageFilter.CreateBlur(1.5f, 1.5f, SKShaderTileMode.Clamp);
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true,
			ColorFilter = colorFilter,
			ImageFilter = imageFilter
		};
		sKSurface.Canvas.DrawImage(image, new SKRect(0f, 0f, 245f, 95f), new SKSamplingOptions(SKFilterMode.Linear), paint);
		return sKSurface.Snapshot();
	}

	private static SKImage W(SKImage P_0)
	{
		using SKSurface sKSurface = SKSurface.Create(new SKImageInfo(130, 130, SKColorType.Rgba8888, SKAlphaType.Premul));
		SKCanvas canvas = sKSurface.Canvas;
		canvas.Clear(SKColors.Transparent);
		using SKColorFilter colorFilter = SKColorFilter.CreateColorMatrix(o(1.6f, 1f));
		using SKImageFilter imageFilter = SKImageFilter.CreateBlur(11f, 11f, SKShaderTileMode.Decal);
		using SKPaint paint = new SKPaint
		{
			IsAntialias = true,
			ColorFilter = colorFilter,
			ImageFilter = imageFilter
		};
		float num = 21.5f;
		canvas.Translate(65f, 65f);
		canvas.RotateDegrees(92f);
		canvas.Scale(1.35f, 1.45f);
		canvas.DrawImage(P_0, new SKRect(0f - num, 0f - num, num, num), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear), paint);
		return sKSurface.Snapshot();
	}

	private static RL? k(SKImage P_0)
	{
		using SKBitmap sKBitmap = new SKBitmap(24, 24, SKColorType.Rgba8888, SKAlphaType.Premul);
		using (SKCanvas sKCanvas = new SKCanvas(sKBitmap))
		{
			sKCanvas.DrawImage(P_0, new SKRect(0f, 0f, 24f, 24f), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
		}
		Wp[] array = new Wp[576];
		for (int i = 0; i < 24; i++)
		{
			for (int j = 0; j < 24; j++)
			{
				SKColor pixel = sKBitmap.GetPixel(j, i);
				array[i * 24 + j] = new Wp(pixel.Red, pixel.Green, pixel.Blue);
			}
		}
		return RL.o(array);
	}

	private static float[] o(float P_0, float P_1)
	{
		return new float[20]
		{
			(0.2126f + 0.7874f * P_0) * P_1,
			(0.7152f - 0.7152f * P_0) * P_1,
			(0.0722f - 0.0722f * P_0) * P_1,
			0f,
			0f,
			(0.2126f - 0.2126f * P_0) * P_1,
			(0.7152f + 0.2848f * P_0) * P_1,
			(0.0722f - 0.0722f * P_0) * P_1,
			0f,
			0f,
			(0.2126f - 0.2126f * P_0) * P_1,
			(0.7152f - 0.7152f * P_0) * P_1,
			(0.0722f + 0.9278f * P_0) * P_1,
			0f,
			0f,
			0f,
			0f,
			0f,
			1f,
			0f
		};
	}

	public void Dispose()
	{
		o()?.Dispose();
		v()?.Dispose();
	}
}
public  struct Xd(DevicePickerKind P_0, IReadOnlyList<ko> P_1) : IEquatable<Xd>
{
	[CompilerGenerated]
	private  DevicePickerKind vcf = P_0;

	[CompilerGenerated]
	private  IReadOnlyList<ko> vcA = P_1;

	public static readonly Xd vcd = new Xd(DevicePickerKind.None, Array.Empty<ko>());

	[SpecialName]
	[CompilerGenerated]
	public DevicePickerKind o()
	{
		return vcf;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(DevicePickerKind P_0)
	{
		vcf = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<ko> v()
	{
		return vcA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void o(IReadOnlyList<ko> P_0)
	{
		vcA = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.vkm());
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
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.hK());
		P_0.Append(o().ToString());
		P_0.Append(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.GU());
		P_0.Append(v());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(Xd P_0, Xd P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(Xd P_0, Xd P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<DevicePickerKind>.Default.GetHashCode(vcf) * -1521134295 + EqualityComparer<IReadOnlyList<ko>>.Default.GetHashCode(vcA);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is Xd)
		{
			return Equals((Xd)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(Xd P_0)
	{
		if (EqualityComparer<DevicePickerKind>.Default.Equals(vcf, P_0.vcf))
		{
			return EqualityComparer<IReadOnlyList<ko>>.Default.Equals(vcA, P_0.vcA);
		}
		return false;
	}

	[CompilerGenerated]
	public void o(out DevicePickerKind P_0, out IReadOnlyList<ko> P_1)
	{
		P_0 = o();
		P_1 = v();
	}
}

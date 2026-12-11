using System;
using System.Collections.Generic;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;

namespace k;

public static class kY
{
	public const string vRg = "toggle-card";

	public const string vRa = "play-pause";

	public const string vRe = "timer";

	public const string vRt = "hide";

	public const string vRw = "mic-mute";

	public const string vRf = "obs-record";

	public const string vRA = "obs-stream";

	public const string vRd = "output";

	public const string vRO = "power-mode";

	public const string vRH = "color-pick";

	public const string vRU = "screenshot";

	public const string vRc = "screen-record";

	public const string vRh = "new-reminder";

	public const string vRI = "chat-drawer";

	public const string vRu = "launch-slot-1";

	public const string vRS = "launch-slot-2";

	public const string vRK = "launch-slot-3";

	public const string vRV = "launch-slot-4";

	public const string vRs = "launch-slot-5";

	public const string vRY = "launch-slot-6";

	public static readonly IReadOnlyList<(string Key, string Label)> vRL = new _003C_003Ez__ReadOnlyArray<(string, string)>(new (string, string)[20]
	{
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rt(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HF()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rf(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hx()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hp()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hg()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ru(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ha()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RA(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.He()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rd(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Ht()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hw()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RO(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hf()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RH(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HA()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RU(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hd()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.RK(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HO()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rh(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HH()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rw(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HU()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hc(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hh()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HI(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hu()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HS(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HK()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HV(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hs()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HY(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HL()),
		(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hy(), A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hr())
	});
}
internal static class ky
{
	public const long vRJ = 40000000L;

	private static readonly SKSamplingOptions vRm = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);

	public static SKSizeI o(int P_0, int P_1, int P_2)
	{
		float num = Math.Min(1f, (float)P_2 / (float)Math.Max(1, Math.Max(P_0, P_1)));
		return new SKSizeI(Math.Max(1, (int)MathF.Round((float)P_0 * num)), Math.Max(1, (int)MathF.Round((float)P_1 * num)));
	}

	public static SKSizeI o(int P_0, int P_1, int P_2, int P_3)
	{
		float num = Math.Min(1f, Math.Max((float)P_2 / (float)Math.Max(1, P_0), (float)P_3 / (float)Math.Max(1, P_1)));
		return new SKSizeI(Math.Max(1, (int)MathF.Ceiling((float)P_0 * num)), Math.Max(1, (int)MathF.Ceiling((float)P_1 * num)));
	}

	public static SKBitmap? o(SKCodec P_0, int P_1)
	{
		SKImageInfo info = P_0.Info;
		if (info.Width <= 0 || info.Height <= 0)
		{
			return null;
		}
		SKSizeI sKSizeI = o(info.Width, info.Height, P_1);
		SKSizeI scaledDimensions = P_0.GetScaledDimensions((float)sKSizeI.Width / (float)info.Width);
		if ((long)scaledDimensions.Width * (long)scaledDimensions.Height > 40000000)
		{
			return null;
		}
		SKImageInfo info2 = new SKImageInfo(scaledDimensions.Width, scaledDimensions.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
		SKBitmap sKBitmap = new SKBitmap(info2);
		SKCodecResult pixels = P_0.GetPixels(info2, sKBitmap.GetPixels());
		if ((uint)pixels > 1u)
		{
			sKBitmap.Dispose();
			if ((long)info.Width * (long)info.Height > 40000000)
			{
				return null;
			}
			sKBitmap = SKBitmap.Decode(P_0);
			if (sKBitmap == null)
			{
				return null;
			}
		}
		return o(sKBitmap, sKSizeI);
	}

	public static SKBitmap o(SKBitmap P_0, SKSizeI P_1)
	{
		if (P_0.Width <= P_1.Width && P_0.Height <= P_1.Height)
		{
			return P_0;
		}
		SKBitmap sKBitmap = P_0.Resize(new SKImageInfo(P_1.Width, P_1.Height, SKColorType.Bgra8888, SKAlphaType.Premul), vRm);
		if (sKBitmap == null)
		{
			return P_0;
		}
		P_0.Dispose();
		return sKBitmap;
	}
}

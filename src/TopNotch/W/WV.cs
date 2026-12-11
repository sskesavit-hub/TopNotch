using System;
using System.IO;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using SkiaSharp;
using Z;
using v;

namespace W;

internal static class WV
{
	private static readonly string bI = Path.Combine(ZP.vJG, A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aQ());

	private static readonly TimeSpan bu = TimeSpan.FromDays(90);

	private static bool bS;

	public static SKImage? o(string P_0, int P_1)
	{
		string text = v(P_0, P_1);
		try
		{
			if (!File.Exists(text))
			{
				return null;
			}
			using SKBitmap sKBitmap = SKBitmap.Decode(text);
			if (sKBitmap == null || sKBitmap.Width <= 0)
			{
				return null;
			}
			return SKImage.FromPixelCopy(sKBitmap.Info, sKBitmap.GetPixels(), sKBitmap.RowBytes);
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.ao() + ex.Message);
			return null;
		}
	}

	public static bool o(string P_0, int P_1, SKImage P_2)
	{
		string text = v(P_0, P_1);
		try
		{
			using SKData sKData = P_2.Encode(SKEncodedImageFormat.Png, 100);
			if (sKData == null)
			{
				return false;
			}
			byte[] array = sKData.ToArray();
			if (File.Exists(text) && ((ReadOnlySpan<byte>)File.ReadAllBytes(text).AsSpan()).SequenceEqual((ReadOnlySpan<byte>)array))
			{
				File.SetLastWriteTimeUtc(text, DateTime.UtcNow);
				return false;
			}
			Directory.CreateDirectory(bI);
			string text2 = text + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB();
			File.WriteAllBytes(text2, array);
			File.Move(text2, text, overwrite: true);
			return true;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.av() + ex.Message);
			return false;
		}
	}

	public static void o()
	{
		if (bS)
		{
			return;
		}
		bS = true;
		try
		{
			if (!Directory.Exists(bI))
			{
				return;
			}
			DateTime dateTime = DateTime.UtcNow - bu;
			foreach (string item in Directory.EnumerateFiles(bI))
			{
				if (File.GetLastWriteTimeUtc(item) < dateTime || item.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.lB(), StringComparison.OrdinalIgnoreCase))
				{
					File.Delete(item);
				}
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.aR() + ex.Message);
		}
	}

	private static string v(string P_0, int P_1)
	{
		return Path.Combine(bI, vS.o(P_0, P_1));
	}
}

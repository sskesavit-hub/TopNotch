using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public static class Qk
{
	public static int o(ReadOnlySpan<byte> P_0)
	{
		if (P_0.Length >= 4 && P_0[0] == 80 && P_0[1] == 75)
		{
			return 0;
		}
		if (P_0.Length < 16 || P_0[0] != 67 || P_0[1] != 114 || P_0[2] != 50 || P_0[3] != 52)
		{
			return -1;
		}
		long num = BinaryPrimitives.ReadUInt32LittleEndian(P_0.Slice(4)) switch
		{
			2u => 16L + (long)BinaryPrimitives.ReadUInt32LittleEndian(P_0.Slice(8)) + BinaryPrimitives.ReadUInt32LittleEndian(P_0.Slice(12)), 
			3u => 12L + (long)BinaryPrimitives.ReadUInt32LittleEndian(P_0.Slice(8)), 
			_ => -1L, 
		};
		if (num < 0 || num + 4 > P_0.Length)
		{
			return -1;
		}
		if (P_0[(int)num] != 80 || P_0[(int)num + 1] != 75)
		{
			return -1;
		}
		return (int)num;
	}
}
public static class QK
{
	public const int Nz = 16384;

	public static readonly byte[] NG = "\r\n\r\n"u8.ToArray();

	public static QS? o(string P_0)
	{
		string[] array = P_0.Split(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB());
		if (array.Length == 0)
		{
			return null;
		}
		string[] array2 = array[0].Split(' ');
		if (array2.Length != 3 || !array2[2].StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HX(), StringComparison.Ordinal))
		{
			return null;
		}
		string text = array2[0].ToUpperInvariant();
		if ((!(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HZ()) && !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HN()) && !(text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hl())) || 1 == 0)
		{
			return null;
		}
		string text2 = array2[1];
		if (!text2.StartsWith('/'))
		{
			return null;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 1; i < array.Length; i++)
		{
			int num = array[i].IndexOf(':');
			if (num > 0)
			{
				dictionary[array[i].Substring(0, num).Trim().ToLowerInvariant()] = array[i].Substring(num + 1).Trim();
			}
		}
		int num2 = text2.IndexOf('?');
		string stringToUnescape = ((num2 < 0) ? text2 : text2.Substring(0, num2));
		string text3 = ((num2 < 0) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ() : text2.Substring(num2 + 1));
		return new QS(text, Uri.UnescapeDataString(stringToUnescape), v(text3), dictionary);
	}

	public static IReadOnlyDictionary<string, string> v(string P_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string[] array = P_0.Split('&', StringSplitOptions.RemoveEmptyEntries);
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			string text2 = R((num < 0) ? text : text.Substring(0, num));
			string value = ((num < 0) ? AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ() : R(text.Substring(num + 1)));
			if (text2.Length > 0)
			{
				dictionary[text2] = value;
			}
		}
		return dictionary;
	}

	private static string R(string P_0)
	{
		try
		{
			return Uri.UnescapeDataString(P_0.Replace('+', ' '));
		}
		catch (UriFormatException)
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
		}
	}

	public static byte[] o(int P_0, string P_1, ReadOnlySpan<byte> body, string P_3 = "")
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(92, 5);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HC());
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vw());
		defaultInterpolatedStringHandler.AppendFormatted(o(P_0));
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HM());
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HD());
		defaultInterpolatedStringHandler.AppendFormatted(body.Length);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HF());
		defaultInterpolatedStringHandler.AppendFormatted(P_3);
		defaultInterpolatedStringHandler.AppendLiteral(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HB());
		string s = defaultInterpolatedStringHandler.ToStringAndClear();
		byte[] bytes = Encoding.ASCII.GetBytes(s);
		byte[] array = new byte[bytes.Length + body.Length];
		bytes.CopyTo(array, 0);
		body.CopyTo(array.AsSpan(bytes.Length));
		return array;
	}

	public static string o(int P_0)
	{
		return P_0 switch
		{
			200 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hx(), 
			303 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hp(), 
			400 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hg(), 
			401 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ha(), 
			403 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.He(), 
			404 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Ht(), 
			405 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hw(), 
			409 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hf(), 
			415 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HA(), 
			429 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hd(), 
			413 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HO(), 
			500 => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HH(), 
			_ => AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HU(), 
		};
	}
}

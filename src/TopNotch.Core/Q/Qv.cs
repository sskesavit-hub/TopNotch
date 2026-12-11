using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B941D786D_002D1F93_002D43BC_002D9998_002D638C2EED9E13_007D;

namespace Q;

public static class Qv
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct o
	{
		public uint wA;
	}

	public const string XJ = "album";

	public const string Xm = "plain";

	public const string Xz = "wave";

	public const string XG = "pixels";

	public const string XP = "comet";

	public const string Zo = "shape";

	public const string Zv = "simple";

	public const string ZR = "hearts";

	public static readonly string[] ZQ = new string[6]
	{
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wf(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wd(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wO(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wH(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wU(),
		AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wc()
	};

	public static string o__dup509(string? key)
	{
		if (key == null || !ZQ.Contains(key, StringComparer.OrdinalIgnoreCase))
		{
			return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wf();
		}
		return key.ToLowerInvariant();
	}

	public static bool v(string? P_0)
	{
		return !string.Equals(P_0, AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.wA(), StringComparison.OrdinalIgnoreCase);
	}

	public static float[] o__dup510(string P_0, int P_1)
	{
		o o2 = default;
		o2.wA = 7u;
		foreach (char c in P_0)
		{
			o2.wA = o2.wA * 31 + c;
		}
		float[] array = new float[P_1];
		float num = 0.5f;
		for (int j = 0; j < P_1; j++)
		{
			num = Math.Clamp(num + (o__dup512(ref o2) - 0.5f) * 0.45f, 0.15f, 1f);
			float num2 = Math.Min(1f, Math.Min((float)(j + 2) / 10f, (float)(P_1 - j) / 8f + 0.2f));
			array[j] = Math.Max(0.14f, num * (0.6f + 0.4f * o__dup512(ref o2)) * num2);
		}
		return array;
	}

	public static float o__dup511(float P_0, int P_1)
	{
		float num = ((P_1 > 0) ? 0.05f : (-0.05f));
		return Math.Clamp(MathF.Round((P_0 + num) * 20f) / 20f, 0f, 1f);
	}

	[CompilerGenerated]
	internal static float o__dup512(ref o P_0)
	{
		return (float)(P_0.wA = P_0.wA * 1664525 + 1013904223) / 4.2949673E+09f;
	}
}
public static class QV
{
	private sealed class o(Stream P_0)
	{
		[CompilerGenerated]
		private Stream fR = P_0;

		private byte[] fQ = new byte[131072];

		private int fE;

		private int fW;

		[SpecialName]
		public int o__dup546()
		{
			return fW - fE;
		}

		public bool v()
		{
			if (fE > 0)
			{
				Buffer.BlockCopy(fQ, fE, fQ, 0, o__dup546());
				fW -= fE;
				fE = 0;
			}
			if (fW == fQ.Length)
			{
				Array.Resize(ref fQ, fQ.Length * 2);
			}
			int num = fR.Read(fQ, fW, Math.Min(65536, fQ.Length - fW));
			if (num <= 0)
			{
				return false;
			}
			fW += num;
			return true;
		}

		public int? o__dup547(byte[] P_0, int P_1, bool P_2 = true)
		{
			do
			{
				int num = ((ReadOnlySpan<byte>)fQ.AsSpan(fE, o__dup546())).IndexOf((ReadOnlySpan<byte>)P_0);
				if (num >= 0)
				{
					return num;
				}
			}
			while (o__dup546() <= P_1 && P_2 && v());
			return null;
		}

		public ReadOnlySpan<byte> o__dup548(int P_0)
		{
			while (o__dup546() < P_0)
			{
				if (!v())
				{
					return default;
				}
			}
			return fQ.AsSpan(fE, P_0);
		}

		public ReadOnlySpan<byte> v(int P_0)
		{
			Span<byte> span = fQ.AsSpan(fE, P_0);
			fE += P_0;
			return span;
		}

		public void R(int P_0)
		{
			fE += P_0;
		}
	}

	private const int NP = 65536;

	private const int lo = 16384;

	public static IReadOnlyList<string> o__dup543(Stream P_0, string P_1, Func<string, Stream?> open, long P_3)
	{
		long num = 0L;
		o o2 = new o(P_0);
		byte[] bytes = Encoding.ASCII.GetBytes(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hc() + P_1);
		List<string> list = new List<string>();
		byte[] bytes2 = Encoding.ASCII.GetBytes(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hh() + P_1);
		int num2 = o2.o__dup547(bytes2, 16384) ?? throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HI());
		o2.R(num2 + bytes2.Length);
		while (true)
		{
			ReadOnlySpan<byte> readOnlySpan = o2.o__dup548(2);
			if (readOnlySpan.Length < 2)
			{
				throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hu());
			}
			if (readOnlySpan[0] == 45 && readOnlySpan[1] == 45)
			{
				return list;
			}
			if (readOnlySpan[0] != 13 || readOnlySpan[1] != 10)
			{
				throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HS());
			}
			o2.R(2);
			int? num3 = o2.o__dup547(QK.NG, 16384);
			if (!num3.HasValue)
			{
				break;
			}
			int valueOrDefault = num3.GetValueOrDefault();
			string text = Encoding.UTF8.GetString(o2.v(valueOrDefault));
			o2.R(QK.NG.Length);
			string text2 = o__dup545(text);
			Stream stream;
			try
			{
				stream = ((text2 == null) ? null : open(text2));
			}
			catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException) ? true : false)
			{
				throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HV() + text2, ex);
			}
			using (stream)
			{
				int? num4;
				while (true)
				{
					num4 = o2.o__dup547(bytes, int.MaxValue, false);
					if (num4.HasValue)
					{
						break;
					}
					int num5 = o2.o__dup546() - (bytes.Length - 1);
					if (num5 > 0)
					{
						o__dup544(stream, o2.v(num5), ref num, P_3);
					}
					if (!o2.v())
					{
						throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hs());
					}
				}
				int valueOrDefault2 = num4.GetValueOrDefault();
				o__dup544(stream, o2.v(valueOrDefault2), ref num, P_3);
				o2.R(bytes.Length);
				if (stream != null)
				{
					list.Add(text2);
				}
			}
		}
		throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HK());
	}

	private static void o__dup544(Stream? target, ReadOnlySpan<byte> P_1, ref long P_2, long P_3)
	{
		if (target != null)
		{
			P_2 += P_1.Length;
			if (P_2 > P_3)
			{
				throw new InvalidDataException(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HY());
			}
			target.Write(P_1);
		}
	}

	public static string? o__dup545(string P_0)
	{
		int num = P_0.IndexOf(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HL(), StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		string text = P_0.Substring(num + 9);
		string text2;
		if (text.StartsWith('"'))
		{
			int num2 = text.IndexOf('"', 1);
			text2 = ((num2 < 0) ? text.Substring(1) : text.Substring(1, num2 - 1));
		}
		else
		{
			int num3 = text.IndexOfAny(new char[3] { ';', '\r', '\n' });
			text2 = ((num3 < 0) ? text : text.Substring(0, num3));
		}
		string text3 = v(text2);
		if (text3.Length != 0)
		{
			return text3;
		}
		return null;
	}

	public static string v(string P_0)
	{
		string text = P_0.Replace('\\', '/');
		text = text.Substring(text.LastIndexOf('/') + 1).Trim();
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		string text2 = text;
		foreach (char c in text2)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			bool flag = c < ' ';
			if (!flag)
			{
				bool flag2;
				switch (c)
				{
				case '"':
				case '*':
				case ':':
				case '<':
				case '>':
				case '?':
				case '|':
					flag2 = true;
					break;
				default:
					flag2 = false;
					break;
				}
				flag = flag2;
			}
			stringBuilder2.Append(flag ? '_' : c);
		}
		string text3 = stringBuilder.ToString().Trim(new char[2] { '.', ' ' });
		if (text3.Length > 120)
		{
			string text4 = text3;
			text3 = text4.Substring(text4.Length - 120);
		}
		if (!R(text3))
		{
			return text3;
		}
		return AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.vZ();
	}

	private static bool R(string P_0)
	{
		string text = P_0.Split('.')[0].ToUpperInvariant();
		if ((text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hy() || text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hr() || text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.HT() || text == AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hq()) ? true : false)
		{
			return true;
		}
		if (text.Length == 4 && (text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hi(), StringComparison.Ordinal) || text.StartsWith(AD397C5E_002D4E2C_002D413F_002D8F4D_002D1E5C1AC7ACB0.Hb(), StringComparison.Ordinal)))
		{
			return char.IsAsciiDigit(text[3]);
		}
		return false;
	}
}

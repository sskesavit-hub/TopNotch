using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007BB8C1B779_002D7213_002D4AA6_002D9743_002DF16E2E78048E_007D;
using B;
using SkiaSharp;
using SkiaSharp.HarfBuzz;
using W;
using Z;

namespace k;

internal sealed class kt : IDisposable
{
	[Serializable]
	[CompilerGenerated]
	private sealed class o
	{
		public static readonly o RAI = new o();

		public static Func<ka, float> RAu;

		public static Func<Rune, string> RAS;

		public static Func<ka, float> RAK;

		public static Func<ka, float> RAV;

		public static Func<Rune, string> RAs;

		public static Func<ka, float> RAY;

		internal float o__dup102007(ka P_0)
		{
			return P_0.E();
		}

		internal string o__dup102008(Rune P_0)
		{
			return P_0.ToString();
		}

		internal float v(ka P_0)
		{
			return P_0.E();
		}

		internal float R(ka P_0)
		{
			return P_0.E();
		}

		internal string v(Rune P_0)
		{
			return P_0.ToString();
		}

		internal float Q(ka P_0)
		{
			return P_0.E();
		}
	}

	private readonly SKTypeface Pe;

	private readonly SKTypeface Pt;

	private readonly Dictionary<(int Codepoint, bool Bold), SKTypeface?> Pw = new Dictionary<(int, bool), SKTypeface>();

	private readonly Dictionary<SKTypeface, SKShaper> Pf = new Dictionary<SKTypeface, SKShaper>();

	private readonly Dictionary<SKTypeface, SKFont> PA = new Dictionary<SKTypeface, SKFont>();

	private readonly List<SKTypeface> Pd = new List<SKTypeface>();

	private readonly Dictionary<(string Word, bool Bold), List<ka>> PO = new Dictionary<(string, bool), List<ka>>();

	private const int PH = 5000;

	private const string PU = "Segoe UI";

	[CompilerGenerated]
	private readonly float Pc;

	[CompilerGenerated]
	private readonly float Ph;

	[SpecialName]
	[CompilerGenerated]
	public float o__dup101995()
	{
		return Pc;
	}

	[SpecialName]
	public float v()
	{
		return o__dup101995() * 1.36f;
	}

	[SpecialName]
	[CompilerGenerated]
	public float R()
	{
		return Ph;
	}

	public kt(float P_0)
	{
		Pc = P_0;
		Pe = BG.o(SKFontStyleWeight.Normal) ?? o__dup101996(SKFontStyleWeight.Normal) ?? SKTypeface.Default;
		Pt = BG.o(SKFontStyleWeight.SemiBold) ?? o__dup101996(SKFontStyleWeight.SemiBold) ?? Pe;
		Ph = 0f - v(Pe).Metrics.Ascent;
	}

	private SKTypeface? o__dup101996(SKFontStyleWeight P_0)
	{
		SKTypeface sKTypeface = SKTypeface.FromFamilyName(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), P_0, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright);
		if (sKTypeface == null)
		{
			return null;
		}
		return o__dup101997(sKTypeface);
	}

	private SKTypeface o__dup101997(SKTypeface P_0)
	{
		if (!Pd.Contains(P_0))
		{
			Pd.Add(P_0);
		}
		return P_0;
	}

	private SKFont v(SKTypeface P_0)
	{
		if (PA.TryGetValue(P_0, out SKFont value))
		{
			return value;
		}
		value = new SKFont(P_0, o__dup101995())
		{
			Subpixel = true,
			Edging = SKFontEdging.Antialias
		};
		PA[P_0] = value;
		return value;
	}

	private SKTypeface? o__dup101998(int P_0, bool P_1)
	{
		SKTypeface sKTypeface = (P_1 ? Pt : Pe);
		if (sKTypeface.ContainsGlyph(P_0))
		{
			return sKTypeface;
		}
		if (Pw.TryGetValue((P_0, P_1), out SKTypeface value))
		{
			return value;
		}
		using SKFontManager sKFontManager = SKFontManager.Default;
		SKTypeface sKTypeface2 = sKFontManager.MatchCharacter(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.fr(), P_1 ? SKFontStyleWeight.SemiBold : SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright, null, P_0);
		value = ((sKTypeface2 == null || !sKTypeface2.ContainsGlyph(P_0)) ? null : o__dup101997(sKTypeface2));
		Pw[(P_0, P_1)] = value;
		return value;
	}

	private static bool o__dup101999(Rune P_0, Rune P_1)
	{
		int value = P_0.Value;
		if (P_1.Value == 8205)
		{
			return true;
		}
		if ((value == 8205 || value == 8419 || (uint)(value - 65038) <= 1u) ? true : false)
		{
			return true;
		}
		if (value >= 127995 && value <= 127999)
		{
			return true;
		}
		if (value >= 917536 && value <= 917631)
		{
			return true;
		}
		UnicodeCategory unicodeCategory = Rune.GetUnicodeCategory(P_0);
		if ((uint)(unicodeCategory - 5) <= 2u)
		{
			return true;
		}
		return false;
	}

	private List<ka> o__dup102000(string P_0, bool P_1)
	{
		if (PO.TryGetValue((P_0, P_1), out List<ka> value))
		{
			return value;
		}
		if (PO.Count >= 5000)
		{
			PO.Clear();
		}
		value = v(P_0, P_1);
		PO[(P_0, P_1)] = value;
		return value;
	}

	private List<ka> v(string P_0, bool P_1)
	{
		List<ka> list = new List<ka>();
		if (P_0.Length == 0)
		{
			return list;
		}
		StringBuilder stringBuilder = new StringBuilder();
		SKTypeface sKTypeface = null;
		Rune rune = default;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			SKTypeface sKTypeface2 = ((sKTypeface != null && o__dup101999(item, rune)) ? sKTypeface : o__dup101998(item.Value, P_1));
			if (sKTypeface2 != null)
			{
				if (sKTypeface != null && sKTypeface2 != sKTypeface)
				{
					list.Add(o__dup102001(stringBuilder.ToString(), sKTypeface));
					stringBuilder.Clear();
				}
				sKTypeface = sKTypeface2;
				stringBuilder.Append(item.ToString());
				rune = item;
			}
		}
		if (sKTypeface != null && stringBuilder.Length > 0)
		{
			list.Add(o__dup102001(stringBuilder.ToString(), sKTypeface));
		}
		return list;
	}

	private ka o__dup102001(string P_0, SKTypeface P_1)
	{
		if (!Pf.TryGetValue(P_1, out SKShaper value))
		{
			value = new SKShaper(P_1);
			Pf[P_1] = value;
		}
		SKFont sKFont = v(P_1);
		SKShaper.Result result = value.Shape(P_0, sKFont);
		ushort[] array = new ushort[result.Codepoints.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (ushort)result.Codepoints[i];
		}
		return new ka(sKFont, array, result.Points, result.Width);
	}

	public float o__dup102002(bool P_0)
	{
		return v(P_0 ? Pt : Pe).MeasureText(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.N());
	}

	public (List<ke> Runs, int Lines) o__dup102003(IEnumerable<(string Text, bool Bold, SKColor Color)> words, float P_1, float P_2)
	{
		List<ke> list = new List<ke>();
		float num = P_1;
		int num2 = 0;
		foreach (var (text, flag, sKColor) in words)
		{
			if (text.Length == 0)
			{
				continue;
			}
			List<ka> list2 = o__dup102000(text, flag);
			float num3 = list2.Sum((ka ka2) => ka2.E());
			float num4 = o__dup102002(flag);
			if (num > 0f && num + num3 > P_2)
			{
				num2++;
				num = 0f;
			}
			if (num3 > P_2)
			{
				foreach (var item in o__dup102004(text, flag, P_2 - num, P_2))
				{
					if (item.NewLine)
					{
						num2++;
						num = 0f;
					}
					foreach (ka item2 in item.Runs)
					{
						list.Add(new ke(item2, num, num2, sKColor));
						num += item2.E();
					}
				}
				num += num4;
				continue;
			}
			foreach (ka item3 in list2)
			{
				list.Add(new ke(item3, num, num2, sKColor));
				num += item3.E();
			}
			num += num4;
		}
		return (Runs: list, Lines: num2 + 1);
	}

	private IEnumerable<(bool NewLine, List<ka> Runs)> o__dup102004(string P_0, bool P_1, float P_2, float P_3)
	{
		float num = Math.Max(P_2, o__dup101995());
		int num2 = 0;
		bool flag = true;
		List<string> list = (from rune in P_0.EnumerateRunes()
			select rune.ToString()).ToList();
		while (num2 < list.Count)
		{
			int num3;
			for (num3 = num2 + 1; num3 < list.Count && v(string.Concat(list.Skip(num2).Take(num3 + 1 - num2)), P_1).Sum((ka ka2) => ka2.E()) <= num; num3++)
			{
			}
			yield return (NewLine: !flag, Runs: v(string.Concat(list.Skip(num2).Take(num3 - num2)), P_1));
			flag = false;
			num2 = num3;
			num = P_3;
		}
	}

	public List<ka> o__dup102005(string P_0, bool P_1, float P_2)
	{
		List<ka> list = v(P_0, P_1);
		if (list.Sum((ka ka2) => ka2.E()) <= P_2)
		{
			return list;
		}
		List<string> list2 = (from rune in P_0.EnumerateRunes()
			select rune.ToString()).ToList();
		int num = 0;
		int num2 = list2.Count;
		while (num < num2)
		{
			int num3 = (num + num2 + 1) / 2;
			if (v(string.Concat(list2.Take(num3)).TrimEnd() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E(), P_1).Sum((ka ka2) => ka2.E()) <= P_2)
			{
				num = num3;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return v(string.Concat(list2.Take(num)).TrimEnd() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.E(), P_1);
	}

	public void o__dup102006(SKCanvas P_0, ka P_1, float P_2, float P_3, SKPaint P_4)
	{
		if (P_1.R().Length == 0)
		{
			return;
		}
		using SKTextBlobBuilder sKTextBlobBuilder = new SKTextBlobBuilder();
		SKPositionedRunBuffer sKPositionedRunBuffer = sKTextBlobBuilder.AllocatePositionedRun(P_1.v(), P_1.R().Length);
		Span<ushort> glyphs = sKPositionedRunBuffer.Glyphs;
		Span<SKPoint> positions = sKPositionedRunBuffer.Positions;
		for (int i = 0; i < P_1.R().Length; i++)
		{
			glyphs[i] = P_1.R()[i];
			positions[i] = new SKPoint(P_2 + P_1.Q()[i].X, P_3 + P_1.Q()[i].Y);
		}
		using SKTextBlob sKTextBlob = sKTextBlobBuilder.Build();
		if (sKTextBlob != null)
		{
			P_0.DrawText(sKTextBlob, 0f, 0f, P_4);
		}
	}

	public void Dispose()
	{
		PO.Clear();
		foreach (SKShaper value in Pf.Values)
		{
			value.Dispose();
		}
		foreach (SKFont value2 in PA.Values)
		{
			value2.Dispose();
		}
		foreach (SKTypeface item in Pd)
		{
			item.Dispose();
		}
		Pf.Clear();
		PA.Clear();
		Pd.Clear();
	}
}
internal sealed class kT : IDisposable
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct o
	{
		public nint RHU;

		public int RHc;

		public uint RHh;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string RHI;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string RHu;
	}

	[CompilerGenerated]
	private sealed class v
	{
		public kr[] RHS;

		public Func<string, bool> RHK;

		internal bool o(string P_0)
		{
			return !RHS.Any((kr kr2) => string.Equals(kr2.v(), P_0, StringComparison.OrdinalIgnoreCase));
		}
	}

	[CompilerGenerated]
	private sealed class R
	{
		public string RHV;

		internal bool o(kr P_0)
		{
			return string.Equals(P_0.v(), RHV, StringComparison.OrdinalIgnoreCase);
		}
	}

	public const int vQv = 6;

	private static readonly string[] vQR = new string[5]
	{
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uo(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Uv(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UR(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UQ(),
		A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.UE()
	};

	private readonly Dictionary<string, kr> vQQ = new Dictionary<string, kr>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private IReadOnlyList<kr> vQE = Enumerable.Repeat(kr.vQo, 6).ToArray();

	private const uint vQW = 256u;

	private const uint vQk = 0u;

	[SpecialName]
	[CompilerGenerated]
	public IReadOnlyList<kr> o__dup102009()
	{
		return vQE;
	}

	[SpecialName]
	[CompilerGenerated]
	private void o__dup102010(IReadOnlyList<kr> P_0)
	{
		vQE = P_0;
	}

	public void o__dup102011(IReadOnlyList<string> P_0)
	{
		kr[] RHS = new kr[6];
		for (int i = 0; i < 6; i++)
		{
			string text = ((i < P_0.Count) ? P_0[i].Trim() : A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o());
			RHS[i] = ((text.Length == 0) ? kr.vQo : o__dup102013(text));
		}
		o__dup102010(RHS);
		string[] array = vQQ.Keys.Where((string b) => !RHS.Any((kr kr2) => string.Equals(kr2.v(), b, StringComparison.OrdinalIgnoreCase))).ToArray();
		foreach (string key in array)
		{
			vQQ[key].QHZ?.Dispose();
			vQQ.Remove(key);
		}
	}

	public static bool o__dup102012(kr P_0)
	{
		if (P_0.E())
		{
			return false;
		}
		try
		{
			string workingDirectory = (ZZ.o__dup101044(P_0.v()) ? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o() : (Path.GetDirectoryName(P_0.v()) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()));
			Process.Start(new ProcessStartInfo(P_0.v())
			{
				UseShellExecute = true,
				WorkingDirectory = workingDirectory
			});
			return true;
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hm() + P_0.v() + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return false;
		}
	}

	private kr o__dup102013(string P_0)
	{
		if (vQQ.TryGetValue(P_0, out kr value))
		{
			return value;
		}
		kr kr2 = new kr(P_0, v__dup102016(P_0), Q(P_0));
		vQQ[P_0] = kr2;
		return kr2;
	}

	public static string v__dup102016(string P_0)
	{
		if (ZZ.o__dup101044(P_0))
		{
			return R__dup102017(ZZ.v__dup101048(P_0) ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Hz());
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(P_0.TrimEnd(new char[2] { '\\', '/' }));
		if (P_0.EndsWith(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HG(), StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				string text = (FileVersionInfo.GetVersionInfo(P_0).FileDescription ?? A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.o()).Trim();
				string[] array = vQR;
				foreach (string text2 in array)
				{
					if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && text.Length > text2.Length + 1)
					{
						text = text.Substring(text2.Length).Trim();
					}
				}
				int i = text.Length;
				if (i > 0 && i <= 24)
				{
					return text;
				}
			}
			catch (Exception)
			{
			}
		}
		if (fileNameWithoutExtension.Length <= 0)
		{
			return P_0;
		}
		return fileNameWithoutExtension;
	}

	private static string R__dup102017(string P_0)
	{
		string[] array = vQR;
		foreach (string text in array)
		{
			if (P_0.StartsWith(text, StringComparison.OrdinalIgnoreCase) && P_0.Length > text.Length + 1)
			{
				return P_0.Substring(text.Length).Trim();
			}
		}
		return P_0;
	}

	internal static SKImage? Q(string P_0)
	{
		o o2 = default;
		if (ZZ.o__dup101044(P_0))
		{
			o2.RHU = ZZ.R__dup101049(P_0);
		}
		else if (o__dup102014(P_0, 0u, ref o2, (uint)Marshal.SizeOf<o>(), 256u) == 0)
		{
			return null;
		}
		if (o2.RHU == 0)
		{
			return null;
		}
		try
		{
			using Icon icon = Icon.FromHandle(o2.RHU);
			using Bitmap bitmap = icon.ToBitmap();
			using MemoryStream memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, ImageFormat.Png);
			memoryStream.Position = 0L;
			return SKImage.FromEncodedData(memoryStream);
		}
		catch (Exception ex)
		{
			WA.o__dup100001(A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.HP() + P_0 + A8D9350C_002D4D7C_002D4B95_002D9D22_002D2EA59693E67D.Rg() + ex.Message);
			return null;
		}
		finally
		{
			o__dup102015(o2.RHU);
		}
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHGetFileInfo")]
	private static extern nint o__dup102014(string P_0, uint P_1, ref o P_2, uint P_3, uint P_4);

	[DllImport("user32.dll", EntryPoint = "DestroyIcon")]
	private static extern bool o__dup102015(nint P_0);

	public void Dispose()
	{
		foreach (kr value in vQQ.Values)
		{
			value.QHZ?.Dispose();
		}
		vQQ.Clear();
	}
}

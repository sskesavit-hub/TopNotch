using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using HarfBuzzSharp;
using SkiaSharp;
using SkiaSharp.HarfBuzz;
using v;

namespace X;

internal sealed class Xo : IDisposable
{
	private readonly Dictionary<(int Codepoint, string Family, int Weight), SKTypeface?> vxA = new Dictionary<(int, string, int), SKTypeface>();

	private readonly Dictionary<(SKTypeface Face, float Size), SKFont> vxd = new Dictionary<(SKTypeface, float), SKFont>();

	private readonly Dictionary<SKTypeface, SKShaper> vxO = new Dictionary<SKTypeface, SKShaper>();

	private readonly Dictionary<(string Text, SKTypeface Face, float Size), (SKTextBlob? Blob, float Width)> vxH = new Dictionary<(string, SKTypeface, float), (SKTextBlob, float)>();

	private const int vxU = 256;

	public float o(string P_0, SKFont P_1)
	{
		if (!string.IsNullOrEmpty(P_0))
		{
			return v(P_0, P_1).Width;
		}
		return 0f;
	}

	public void o(SKCanvas P_0, string P_1, float P_2, float P_3, SKTextAlign P_4, SKFont P_5, SKPaint P_6)
	{
		if (!string.IsNullOrEmpty(P_1))
		{
			var (sKTextBlob, num) = v(P_1, P_5);
			if (sKTextBlob != null)
			{
				P_0.DrawText(sKTextBlob, P_4 switch
				{
					SKTextAlign.Center => P_2 - num / 2f, 
					SKTextAlign.Right => P_2 - num, 
					_ => P_2, 
				}, P_3, P_6);
			}
		}
	}

	private (SKTextBlob? Blob, float Width) v(string P_0, SKFont P_1)
	{
		(string, SKTypeface, float) key = (P_0, P_1.Typeface, P_1.Size);
		if (vxH.TryGetValue(key, out (SKTextBlob, float) value))
		{
			return value;
		}
		if (vxH.Count >= 256)
		{
			o();
		}
		(SKTextBlob, float) tuple = R(P_0, P_1);
		vxH[key] = tuple;
		return tuple;
	}

	private (SKTextBlob? Blob, float Width) R(string P_0, SKFont P_1)
	{
		return XO.o__dup101967(P_0, P_1, o, o);
	}

	private SKFont? o(int P_0, SKFont P_1)
	{
		string familyName = P_1.Typeface.FamilyName;
		int fontWeight = P_1.Typeface.FontWeight;
		if (!vxA.TryGetValue((P_0, familyName, fontWeight), out SKTypeface value))
		{
			using SKFontManager sKFontManager = SKFontManager.Default;
			SKTypeface sKTypeface = sKFontManager.MatchCharacter(familyName, (SKFontStyleWeight)fontWeight, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright, null, P_0);
			value = ((sKTypeface != null && sKTypeface.ContainsGlyph(P_0)) ? sKTypeface : null);
			if (vxA.Count > 2000)
			{
				vxA.Clear();
			}
			vxA[(P_0, familyName, fontWeight)] = value;
		}
		if (value == null)
		{
			return null;
		}
		if (!vxd.TryGetValue((value, P_1.Size), out SKFont value2))
		{
			value2 = new SKFont(value, P_1.Size)
			{
				Subpixel = true,
				Edging = SKFontEdging.Antialias
			};
			vxd[(value, P_1.Size)] = value2;
		}
		return value2;
	}

	private SKShaper o(SKTypeface P_0)
	{
		if (!vxO.TryGetValue(P_0, out SKShaper value))
		{
			value = new SKShaper(P_0);
			vxO[P_0] = value;
		}
		return value;
	}

	private void o()
	{
		foreach (var value in vxH.Values)
		{
			value.Blob?.Dispose();
		}
		vxH.Clear();
	}

	public void Dispose()
	{
		o();
		foreach (SKShaper value in vxO.Values)
		{
			value.Dispose();
		}
		vxO.Clear();
		foreach (SKFont value2 in vxd.Values)
		{
			value2.Dispose();
		}
		vxd.Clear();
	}
}
internal static class XO
{
	[CompilerGenerated]
	private sealed class o
	{
		public Func<SKTypeface, SKShaper> RJc;

		internal float o__dup101971((string Text, SKFont Font, bool RightToLeft) p)
		{
			return XO.o__dup101970(RJc(p.Font.Typeface), p.Text, p.Font, p.RightToLeft).Width;
		}
	}

	public static (SKTextBlob? Blob, float Width) o__dup101967(string P_0, SKFont P_1, Func<int, SKFont, SKFont?> fallback, Func<SKTypeface, SKShaper> P_3)
	{
		using SKTextBlobBuilder sKTextBlobBuilder = new SKTextBlobBuilder();
		float num = 0f;
		foreach (var item4 in o__dup101968(P_0, P_1, fallback))
		{
			string item = item4.Text;
			SKFont item2 = item4.Font;
			bool item3 = item4.RightToLeft;
			SKShaper.Result result = o__dup101970(P_3(item2.Typeface), item, item2, item3);
			if (result.Codepoints.Length != 0)
			{
				SKPositionedRunBuffer sKPositionedRunBuffer = sKTextBlobBuilder.AllocatePositionedRun(item2, result.Codepoints.Length);
				Span<ushort> glyphs = sKPositionedRunBuffer.Glyphs;
				Span<SKPoint> positions = sKPositionedRunBuffer.Positions;
				for (int i = 0; i < result.Codepoints.Length; i++)
				{
					glyphs[i] = (ushort)result.Codepoints[i];
					positions[i] = new SKPoint(num + result.Points[i].X, result.Points[i].Y);
				}
				num += result.Width;
			}
		}
		return (Blob: sKTextBlobBuilder.Build(), Width: num);
	}

	public static float v(string P_0, SKFont P_1, Func<int, SKFont, SKFont?> fallback, Func<SKTypeface, SKShaper> P_3)
	{
		return o__dup101968(P_0, P_1, fallback).Sum(((string Text, SKFont Font, bool RightToLeft) p) => o__dup101970(P_3(p.Font.Typeface), p.Text, p.Font, p.RightToLeft).Width);
	}

	private static IEnumerable<(string Text, SKFont Font, bool RightToLeft)> o__dup101968(string P_0, SKFont P_1, Func<int, SKFont, SKFont?> fallback)
	{
		foreach (vc item3 in vh.v__dup401(P_0))
		{
			List<(string, SKFont)> list = v(P_0.Substring(item3.o(), item3.v()), P_1, fallback);
			if (item3.R())
			{
				list.Reverse();
			}
			foreach (var (item, item2) in list)
			{
				yield return (Text: item, Font: item2, RightToLeft: item3.R());
			}
		}
	}

	public static List<(string Text, SKFont Font)> v(string P_0, SKFont P_1, Func<int, SKFont, SKFont?> fallback)
	{
		List<(string, SKFont)> list = new List<(string, SKFont)>();
		StringBuilder stringBuilder = new StringBuilder();
		SKFont sKFont = null;
		foreach (Rune item in P_0.EnumerateRunes())
		{
			SKFont sKFont2;
			if (sKFont != null && o__dup101969(item))
			{
				sKFont2 = sKFont;
			}
			else
			{
				sKFont2 = ((item.Value <= 127 || P_1.Typeface.ContainsGlyph(item.Value)) ? P_1 : fallback(item.Value, P_1));
			}
			if (sKFont2 != null)
			{
				if (sKFont != null && sKFont2 != sKFont)
				{
					list.Add((stringBuilder.ToString(), sKFont));
					stringBuilder.Clear();
				}
				sKFont = sKFont2;
				stringBuilder.Append(item.ToString());
			}
		}
		if (sKFont != null && stringBuilder.Length > 0)
		{
			list.Add((stringBuilder.ToString(), sKFont));
		}
		return list;
	}

	public static bool o__dup101969(Rune P_0)
	{
		int value = P_0.Value;
		if (value >= 917536)
		{
			if (value <= 917631)
			{
				goto IL_007f;
			}
		}
		else if (value >= 127995)
		{
			if (value <= 127999)
			{
				goto IL_007f;
			}
		}
		else if (value == 8205 || value == 8419 || (uint)(value - 65038) <= 1u)
		{
			goto IL_007f;
		}
		bool flag = false;
		goto IL_0096;
		IL_0096:
		bool flag2 = flag;
		if (!flag2)
		{
			UnicodeCategory unicodeCategory = Rune.GetUnicodeCategory(P_0);
			bool flag3 = (uint)(unicodeCategory - 5) <= 2u;
			flag2 = flag3;
		}
		return flag2;
		IL_007f:
		flag = true;
		goto IL_0096;
	}

	private static SKShaper.Result o__dup101970(SKShaper P_0, string P_1, SKFont P_2, bool P_3)
	{
		using HarfBuzzSharp.Buffer buffer = new HarfBuzzSharp.Buffer();
		buffer.AddUtf16(P_1);
		buffer.GuessSegmentProperties();
		buffer.Direction = (P_3 ? Direction.RightToLeft : Direction.LeftToRight);
		return P_0.Shape(buffer, P_2);
	}
}

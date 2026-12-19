using System;
using System.Windows.Media;

namespace NotchPixel.Wallpaper;

/// <summary>
/// Screen rectangle in physical pixels, used by the liquid open/close animation host.
/// </summary>
internal readonly record struct WallpaperScreenRect(int Left, int Top, int Right, int Bottom)
{
	public int Width => Right - Left;

	public int Height => Bottom - Top;

	public bool IsValid => Width >= 4 && Height >= 4;
}

/// <summary>
/// Snapshot of the current TopNotch theme. The app host fills this from the live
/// surface/accent selection so the wallpaper gallery and settings card always match
/// the rest of the app instead of using a fixed palette.
/// </summary>
internal sealed record WallpaperTheme
{
	public Color Surface { get; init; } = Color.FromRgb(58, 22, 44);

	public bool IsGlass { get; init; } = true;

	public Color Accent { get; init; } = Color.FromRgb(255, 143, 177);

	public Color OnAccent { get; init; } = Color.FromRgb(0, 0, 0);

	public Color AccentMuted { get; init; } = Color.FromRgb(255, 163, 191);

	public Color OnAccentMuted { get; init; } = Color.FromRgb(0, 0, 0);

	public bool HigherContrast { get; init; }

	public static WallpaperTheme Default { get; } = new();

	public Color TextPrimary => Color.FromRgb(239, 237, 232);

	public Color TextSecondary => HigherContrast ? Color.FromRgb(222, 219, 211) : Color.FromRgb(185, 182, 174);

	public Color TextMuted => Blend(TextSecondary, Surface, 0.42);

	/// <summary>Matches the liquid overlay fill used by the app (XV.vIr).</summary>
	public byte PanelAlpha => IsGlass ? (byte)217 : (byte)255;

	public Color Blend(Color from, Color to, double amount)
	{
		amount = Math.Clamp(amount, 0.0, 1.0);
		return Color.FromRgb(
			(byte)Math.Round(from.R + (to.R - from.R) * amount),
			(byte)Math.Round(from.G + (to.G - from.G) * amount),
			(byte)Math.Round(from.B + (to.B - from.B) * amount));
	}

	public static Color WithAlpha(Color color, byte alpha)
	{
		return Color.FromArgb(alpha, color.R, color.G, color.B);
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NotchPixel.Wallpaper;

internal sealed class LiveOptimizeResult
{
	public IReadOnlyList<BitmapSource> Frames { get; }

	public IReadOnlyList<int> DelaysMs { get; }

	public int Width { get; }

	public int Height { get; }

	public long MemoryBytes { get; }

	public TimeSpan Duration { get; }

	public int SourceFrameCount { get; }

	public LiveOptimizeResult(IReadOnlyList<BitmapSource> frames, IReadOnlyList<int> delaysMs, int width, int height, long memoryBytes, TimeSpan duration, int sourceFrameCount)
	{
		Frames = frames;
		DelaysMs = delaysMs;
		Width = width;
		Height = height;
		MemoryBytes = memoryBytes;
		Duration = duration;
		SourceFrameCount = sourceFrameCount;
	}
}

internal static class LiveAssetOptimizer
{
	private const int MaxFrames = 120;

	private const long MemoryBudgetBytes = 134217728L;

	private static readonly HashSet<string> VideoExtensions = new(StringComparer.OrdinalIgnoreCase)
	{
		".mp4",
		".wmv",
		".avi",
		".mov",
		".m4v",
		".mpg",
		".mpeg"
	};

	public static LiveWallpaperKind? Classify(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		string extension = Path.GetExtension(path);
		if (string.Equals(extension, ".gif", StringComparison.OrdinalIgnoreCase))
		{
			return LiveWallpaperKind.Gif;
		}
		if (VideoExtensions.Contains(extension))
		{
			return LiveWallpaperKind.Video;
		}
		return null;
	}

	public static bool IsSupportedVideoExtension(string? path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return false;
		}
		return VideoExtensions.Contains(Path.GetExtension(path));
	}

	public static Task<LiveOptimizeResult> OptimizeGifAsync(string sourcePath, int targetWidth, int targetHeight, int fps)
	{
		return StaRunner.RunAsync(() => OptimizeGif(sourcePath, targetWidth, targetHeight, fps));
	}

	public static Task<BitmapSource?> LoadPreviewAsync(string sourcePath, int maxWidth, int maxHeight)
	{
		return StaRunner.RunAsync(() => LoadPreview(sourcePath, maxWidth, maxHeight));
	}

	public static LiveOptimizeResult OptimizeGif(string sourcePath, int targetWidth, int targetHeight, int fps)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
		{
			throw new FileNotFoundException("The selected GIF could not be found.", sourcePath);
		}
		targetWidth = Math.Clamp(targetWidth, 64, 16384);
		targetHeight = Math.Clamp(targetHeight, 64, 16384);
		fps = WallpaperStore.NormalizeFps(fps);

		BitmapDecoder decoder;
		using (FileStream stream = new(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
		}

		int sourceCount = decoder.Frames.Count;
		if (sourceCount <= 0)
		{
			throw new InvalidOperationException("The GIF contains no frames.");
		}

		int[] sourceDelays = new int[sourceCount];
		for (int i = 0; i < sourceCount; i++)
		{
			sourceDelays[i] = ReadFrameDelayMs(decoder.Frames[i]);
		}

		// Build the source timeline.
		long[] sourceStarts = new long[sourceCount + 1];
		for (int i = 0; i < sourceCount; i++)
		{
			sourceStarts[i + 1] = sourceStarts[i] + sourceDelays[i];
		}
		long totalMs = sourceStarts[sourceCount];
		if (totalMs <= 0)
		{
			totalMs = sourceCount * 100L;
			for (int i = 0; i <= sourceCount; i++)
			{
				sourceStarts[i] = i * 100L;
			}
		}

		// Resample onto a uniform grid. This both merges frames when the GIF exceeds
		// the chosen fps cap and caps total frames while preserving the loop duration.
		double targetIntervalMs = 1000.0 / fps;
		int outputCount = (int)Math.Floor(totalMs / targetIntervalMs + 1e-9);
		outputCount = Math.Clamp(outputCount, 1, MaxFrames);

		int[] outputDelays = new int[outputCount];
		int[] sourceIndices = new int[outputCount];
		int currentSource = 0;
		long previousBoundary = 0;
		for (int i = 0; i < outputCount; i++)
		{
			long boundary = (long)Math.Round((double)(i + 1) * totalMs / outputCount, MidpointRounding.AwayFromZero);
			if (i == outputCount - 1)
			{
				boundary = totalMs;
			}
			int delay = (int)Math.Max(1L, boundary - previousBoundary);
			outputDelays[i] = delay;
			long sampleTime = previousBoundary;
			while (currentSource < sourceCount - 1 && sampleTime >= sourceStarts[currentSource + 1])
			{
				currentSource++;
			}
			sourceIndices[i] = currentSource;
			previousBoundary = boundary;
		}

		// Fit all output frames into the memory budget by scaling down uniformly.
		int outputWidth = targetWidth;
		int outputHeight = targetHeight;
		long totalBytes = (long)outputCount * outputWidth * outputHeight * 4L;
		if (totalBytes > MemoryBudgetBytes)
		{
			double scale = Math.Sqrt(MemoryBudgetBytes / (double)totalBytes);
			outputWidth = Math.Max(2, (int)Math.Floor(targetWidth * scale));
			outputHeight = Math.Max(2, (int)Math.Floor(targetHeight * scale));
			while (outputWidth > 2 && (long)outputCount * outputWidth * outputHeight * 4L > MemoryBudgetBytes)
			{
				outputWidth = Math.Max(2, (int)Math.Floor(outputWidth * 0.98));
				outputHeight = Math.Max(2, (int)Math.Floor(outputHeight * 0.98));
			}
		}

		List<BitmapSource> frames = new(outputCount);
		for (int i = 0; i < outputCount; i++)
		{
			BitmapSource sourceFrame = decoder.Frames[sourceIndices[i]];
			frames.Add(RenderCoverFrame(sourceFrame, outputWidth, outputHeight));
		}

		return new LiveOptimizeResult(
			frames,
			outputDelays,
			outputWidth,
			outputHeight,
			(long)outputCount * outputWidth * outputHeight * 4L,
			TimeSpan.FromMilliseconds(totalMs),
			sourceCount);
	}

	public static BitmapSource? LoadPreview(string sourcePath, int maxWidth, int maxHeight)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
			{
				return null;
			}
			maxWidth = Math.Clamp(maxWidth, 32, 2048);
			maxHeight = Math.Clamp(maxHeight, 32, 2048);
			BitmapDecoder decoder;
			using (FileStream stream = new(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				decoder = BitmapDecoder.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
			}
			if (decoder.Frames.Count == 0)
			{
				return null;
			}
			BitmapSource source = decoder.Frames[0];
			if (source.PixelWidth <= 0 || source.PixelHeight <= 0)
			{
				return null;
			}
			double scale = Math.Min(1.0, Math.Min((double)maxWidth / source.PixelWidth, (double)maxHeight / source.PixelHeight));
			int width = Math.Max(1, (int)Math.Round(source.PixelWidth * scale));
			int height = Math.Max(1, (int)Math.Round(source.PixelHeight * scale));
			return RenderContainFrame(source, width, height);
		}
		catch (Exception ex)
		{
			WallpaperDiagnostics.Log("Failed to load wallpaper preview: " + ex.Message);
			return null;
		}
	}

	private static int ReadFrameDelayMs(BitmapSource frame)
	{
		try
		{
			if (frame.Metadata is BitmapMetadata metadata && metadata.ContainsQuery("/grctlext/Delay"))
			{
				object? value = metadata.GetQuery("/grctlext/Delay");
				if (value != null)
				{
					int raw = Convert.ToInt32(value);
					if (raw <= 1)
					{
						return 100;
					}
					return Math.Clamp(raw * 10, 20, 30000);
				}
			}
		}
		catch
		{
		}
		return 100;
	}

	private static BitmapSource RenderCoverFrame(BitmapSource frame, int width, int height)
	{
		double scale = Math.Max((double)width / frame.PixelWidth, (double)height / frame.PixelHeight);
		double drawWidth = frame.PixelWidth * scale;
		double drawHeight = frame.PixelHeight * scale;
		double x = (width - drawWidth) / 2.0;
		double y = (height - drawHeight) / 2.0;
		RenderTargetBitmap bitmap = new(width, height, 96.0, 96.0, PixelFormats.Pbgra32);
		DrawingVisual visual = new();
		using (DrawingContext context = visual.RenderOpen())
		{
			context.DrawRectangle(Brushes.Black, null, new Rect(0.0, 0.0, width, height));
			context.DrawImage(frame, new Rect(x, y, drawWidth, drawHeight));
		}
		bitmap.Render(visual);
		bitmap.Freeze();
		return bitmap;
	}

	private static BitmapSource RenderContainFrame(BitmapSource frame, int width, int height)
	{
		RenderTargetBitmap bitmap = new(width, height, 96.0, 96.0, PixelFormats.Pbgra32);
		DrawingVisual visual = new();
		using (DrawingContext context = visual.RenderOpen())
		{
			context.DrawImage(frame, new Rect(0.0, 0.0, width, height));
		}
		bitmap.Render(visual);
		bitmap.Freeze();
		return bitmap;
	}
}

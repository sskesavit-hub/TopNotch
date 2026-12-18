using System;
using System.IO;
using System.Threading.Tasks;
using k;
using SkiaSharp;

namespace NotchPixel.Wallpaper;

internal sealed record StaticOptimizeResult(string OutputPath, int SourceWidth, int SourceHeight, int Width, int Height, long SourceBytes, long OutputBytes);

internal static class WallpaperOptimizer
{
	private static readonly SKSamplingOptions HighQualitySampling = new(SKCubicResampler.Mitchell);

	public static Task<StaticOptimizeResult> OptimizeStaticImageAsync(string sourcePath, int targetWidth, int targetHeight, int quality, string outputPath)
	{
		return Task.Run(() => OptimizeStaticImage(sourcePath, targetWidth, targetHeight, quality, outputPath));
	}

	public static StaticOptimizeResult OptimizeStaticImage(string sourcePath, int targetWidth, int targetHeight, int quality, string outputPath)
	{
		if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
		{
			throw new FileNotFoundException("The selected image could not be found.", sourcePath);
		}
		targetWidth = Math.Clamp(targetWidth, 64, 16384);
		targetHeight = Math.Clamp(targetHeight, 64, 16384);
		quality = Math.Clamp(quality, 60, 95);
		long sourceBytes = new FileInfo(sourcePath).Length;
		using SKCodec? codec = SKCodec.Create(sourcePath);
		if (codec == null)
		{
			throw new InvalidOperationException("This image format could not be decoded.");
		}
		SKImageInfo rawInfo = codec.Info;
		if (rawInfo.Width <= 0 || rawInfo.Height <= 0)
		{
			throw new InvalidOperationException("The image has invalid dimensions.");
		}
		SKEncodedOrigin origin = codec.EncodedOrigin;
		bool swapAxes = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
		int sourceWidth = swapAxes ? rawInfo.Height : rawInfo.Width;
		int sourceHeight = swapAxes ? rawInfo.Width : rawInfo.Height;

		// Decode at a bounded size (2x the display size, capped at 4096 px) to keep peak memory
		// reasonable even for very large camera photos while preserving enough detail to crop.
		int decodeLimit = Math.Clamp(Math.Max(targetWidth, targetHeight) * 2, 1024, 4096);
		SKBitmap? decoded = ky.o(codec, decodeLimit);
		if (decoded == null || decoded.Width <= 0 || decoded.Height <= 0)
		{
			decoded?.Dispose();
			throw new InvalidOperationException("This image could not be decoded.");
		}
		using (decoded)
		{
			int decodedWidth = decoded.Width;
			int decodedHeight = decoded.Height;
			bool swapped = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
			int orientedWidth = swapped ? decodedHeight : decodedWidth;
			int orientedHeight = swapped ? decodedWidth : decodedHeight;

			// Crop to the display aspect ratio first (cover), then only shrink toward the target.
			double targetAspect = (double)targetWidth / targetHeight;
			double sourceAspect = (double)orientedWidth / orientedHeight;
			float cropWidth;
			float cropHeight;
			if (sourceAspect > targetAspect)
			{
				cropHeight = orientedHeight;
				cropWidth = (float)(orientedHeight * targetAspect);
			}
			else
			{
				cropWidth = orientedWidth;
				cropHeight = (float)(orientedWidth / targetAspect);
			}
			cropWidth = Math.Max(1f, Math.Min(orientedWidth, cropWidth));
			cropHeight = Math.Max(1f, Math.Min(orientedHeight, cropHeight));
			float cropX = (orientedWidth - cropWidth) / 2f;
			float cropY = (orientedHeight - cropHeight) / 2f;
			double fitScale = Math.Min(1.0, Math.Min(targetWidth / (double)cropWidth, targetHeight / (double)cropHeight));
			int outputWidth = Math.Max(1, (int)Math.Round(cropWidth * fitScale));
			int outputHeight = Math.Max(1, (int)Math.Round(cropHeight * fitScale));

			int rotation;
			bool flipX = false;
			bool flipY = false;
			switch (origin)
			{
			case SKEncodedOrigin.TopRight:
				rotation = 0;
				flipX = true;
				break;
			case SKEncodedOrigin.BottomRight:
				rotation = 180;
				break;
			case SKEncodedOrigin.BottomLeft:
				rotation = 0;
				flipY = true;
				break;
			case SKEncodedOrigin.LeftTop:
				rotation = 90;
				flipX = true;
				break;
			case SKEncodedOrigin.RightTop:
				rotation = 90;
				break;
			case SKEncodedOrigin.RightBottom:
				rotation = 90;
				flipY = true;
				break;
			case SKEncodedOrigin.LeftBottom:
				rotation = 270;
				break;
			default:
				rotation = 0;
				break;
			}

			using SKBitmap output = new(new SKImageInfo(outputWidth, outputHeight, SKColorType.Bgra8888, SKAlphaType.Premul));
			using (SKCanvas canvas = new(output))
			{
				canvas.Clear(SKColors.Black);
				float scaleX = outputWidth / cropWidth;
				float scaleY = outputHeight / cropHeight;
				canvas.Scale(scaleX, scaleY);
				canvas.Translate(-cropX, -cropY);
				canvas.Translate(orientedWidth / 2f, orientedHeight / 2f);
				if (rotation != 0)
				{
					canvas.RotateDegrees(rotation);
				}
				if (flipX || flipY)
				{
					canvas.Scale(flipX ? -1f : 1f, flipY ? -1f : 1f);
				}
				canvas.Translate(-decodedWidth / 2f, -decodedHeight / 2f);
				using SKImage decodedImage = SKImage.FromBitmap(decoded);
				canvas.DrawImage(decodedImage, new SKRect(0f, 0f, decodedWidth, decodedHeight), HighQualitySampling);
			}

			using SKImage encodedImage = SKImage.FromBitmap(output);
			using SKData? encodedData = encodedImage.Encode(SKEncodedImageFormat.Jpeg, quality);
			if (encodedData == null)
			{
				throw new InvalidOperationException("The optimized image could not be encoded.");
			}
			byte[] bytes = encodedData.ToArray();
			string? directory = Path.GetDirectoryName(outputPath);
			if (!string.IsNullOrEmpty(directory))
			{
				Directory.CreateDirectory(directory);
			}
			string temp = outputPath + ".tmp";
			File.WriteAllBytes(temp, bytes);
			File.Move(temp, outputPath, overwrite: true);
			return new StaticOptimizeResult(outputPath, sourceWidth, sourceHeight, outputWidth, outputHeight, sourceBytes, bytes.LongLength);
		}
	}
}

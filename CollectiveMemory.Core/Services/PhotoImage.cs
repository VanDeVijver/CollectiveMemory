using SkiaSharp;

namespace CollectiveMemory.Core.Services
{
    /// <summary>
    /// Turns an uploaded picture into the two JPEGs the photo book stores. The pictures are drawn again from
    /// their pixels, so nothing else in the upload (GPS position, camera details) is kept.
    /// </summary>
    public sealed record PhotoImage(byte[] Large, byte[] Thumb, int Width, int Height)
    {
        private const int LargeSide = 1600;   // longest side
        private const int ThumbSide = 400;    // shortest side: thumbnails are cropped to a square on the page

        // Decoding takes 4 bytes per pixel, and the free Render plan has 512 MB of memory.
        private const long MaxDecodedPixels = 40_000_000;

        /// <summary>Null when the bytes aren't a readable JPEG or PNG, or the picture is too big to open.</summary>
        public static PhotoImage? TryCreate(byte[] upload)
        {
            using var data = SKData.CreateCopy(upload);
            using var codec = SKCodec.Create(data);
            if (codec?.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png)) return null;

            // JPEGs can be decoded at 1/2, 1/4 or 1/8 size, which keeps large phone photos cheap.
            var full = codec.Info;
            var shrink = Math.Min(1f, (float)LargeSide / Math.Max(full.Width, full.Height));
            var size = codec.GetScaledDimensions(shrink);
            if (Math.Max(size.Width, size.Height) < Math.Min(LargeSide, Math.Max(full.Width, full.Height)))
                size = codec.GetScaledDimensions(Math.Min(1f, shrink * 2));
            if ((long)size.Width * size.Height > MaxDecodedPixels) return null;

            using var srgb = SKColorSpace.CreateSrgb();
            using var decoded = new SKBitmap(new SKImageInfo(size.Width, size.Height, SKColorType.Rgba8888, SKAlphaType.Premul, srgb));
            if (codec.GetPixels(decoded.Info, decoded.GetPixels()) != SKCodecResult.Success) return null;

            // Phones store portrait photos sideways, with a note about which way is up.
            var origin = codec.EncodedOrigin;
            var sideways = origin >= SKEncodedOrigin.LeftTop;
            var (width, height) = sideways ? (full.Height, full.Width) : (full.Width, full.Height);

            using var source = SKImage.FromBitmap(decoded);
            var (large, w, h) = Render(source, origin, width, height, Math.Min(1f, (float)LargeSide / Math.Max(width, height)), 82);
            var (thumb, _, _) = Render(source, origin, width, height, Math.Min(1f, (float)ThumbSide / Math.Min(width, height)), 78);
            return new PhotoImage(large, thumb, w, h);
        }

        private static (byte[] Jpeg, int Width, int Height) Render(
            SKImage source, SKEncodedOrigin origin, int width, int height, float scale, int quality)
        {
            var w = Math.Max(1, (int)Math.Round(width * scale));
            var h = Math.Max(1, (int)Math.Round(height * scale));
            using var srgb = SKColorSpace.CreateSrgb();
            using var surface = SKSurface.Create(new SKImageInfo(w, h, SKColorType.Rgba8888, SKAlphaType.Premul, srgb));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.White);   // JPEG has no transparency

            // Each matrix puts the stored picture upright inside the w x h result.
            canvas.Concat(origin switch
            {
                SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, w, 0, 1, 0, 0, 0, 1),
                SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, w, 0, -1, h, 0, 0, 1),
                SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, h, 0, 0, 1),
                SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
                SKEncodedOrigin.RightTop => new SKMatrix(0, -1, w, 1, 0, 0, 0, 0, 1),
                SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, w, -1, 0, h, 0, 0, 1),
                SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, h, 0, 0, 1),
                _ => SKMatrix.Identity,
            });

            var target = origin >= SKEncodedOrigin.LeftTop ? SKRect.Create(h, w) : SKRect.Create(w, h);
            canvas.DrawImage(source, target, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

            using var image = surface.Snapshot();
            using var jpeg = image.Encode(SKEncodedImageFormat.Jpeg, quality);
            return (jpeg.ToArray(), w, h);
        }
    }
}

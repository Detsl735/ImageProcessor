using OpenCvSharp;

namespace ImageProcessor.Core.Processing;

public static class ImageResizer
{
    public static Mat ResizeTo640(Mat input)
    {
        const int target = 640;

        if (input is null) throw new ArgumentNullException(nameof(input));
        if (input.Empty()) throw new InvalidDataException("Пустой Mat на входе");

        Mat? resized = null;
        Mat? canvas = null;
        Mat? roi = null;

        try
        {
            var scale = Math.Min((double)target / input.Width, (double)target / input.Height);
            var newW = Math.Max(1, (int)Math.Round(input.Width * scale));
            var newH = Math.Max(1, (int)Math.Round(input.Height * scale));

            resized = new Mat();
            Cv2.Resize(input, resized, new Size(newW, newH), 0, 0, InterpolationFlags.Linear);

            canvas = new Mat(new Size(target, target), resized.Type(), Scalar.Black);

            var x = (target - newW) / 2;
            var y = (target - newH) / 2;

            roi = new Mat(canvas, new Rect(x, y, newW, newH));
            resized.CopyTo(roi);

            return canvas;
        }
        catch
        {
            canvas?.Dispose();
            throw;
        }
        finally
        {
            roi?.Dispose();
            resized?.Dispose();
        }
    }
}

using OpenCvSharp;
using System.Collections.Concurrent;
using System.Diagnostics;
using ImageProcessor.Core.Diagnostics;

namespace ImageProcessor.Core.Processing;

public sealed record ProgressInfo(int Done, int Total);

public sealed class PipelineResult
{
    public required ProcessingStats Stats { get; init; }
    public required IReadOnlyList<string> Errors { get; init; }
}

public static class ImagePipeline
{
    public static PipelineResult Run(string inputDir, string outputDir, Action<ProgressInfo>? onProgress = null)
    {
        var inDir = new DirectoryInfo(inputDir);
        if (!inDir.Exists)
            throw new DirectoryNotFoundException($"Директория с исходными изображениями не найдена: {inDir.FullName}");

        Directory.CreateDirectory(outputDir);

        var files = inDir.GetFiles("*.jpg", SearchOption.TopDirectoryOnly);
        var total = files.Length;

        if (total == 0)
        {
            return new PipelineResult
            {
                Stats = new ProcessingStats { TotalFiles = 0, SuccessfulFiles = 0, Elapsed = TimeSpan.Zero },
                Errors = Array.Empty<string>()
            };
        }

        var processed = 0;
        var success = 0;
        var errors = new ConcurrentBag<string>();

        var sw = Stopwatch.StartNew();

        Parallel.ForEach(files, file =>
        {
            try
            {
                ProcessOne(file, outputDir);
                Interlocked.Increment(ref success);
            }
            catch (Exception ex)
            {
                errors.Add($"{file.Name}: {ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                var done = Interlocked.Increment(ref processed);
                onProgress?.Invoke(new ProgressInfo(done, total));
            }
        });

        sw.Stop();

        return new PipelineResult
        {
            Stats = new ProcessingStats
            {
                TotalFiles = total,
                SuccessfulFiles = success,
                Elapsed = sw.Elapsed
            },
            Errors = errors.ToArray()
        };
    }

    private static void ProcessOne(FileInfo file, string outputDir)
    {
        Mat? src = null;
        Mat? gray = null;
        Mat? resized = null;

        try
        {
            src = Cv2.ImRead(file.FullName, ImreadModes.Color);
            if (src.Empty())
                throw new InvalidDataException("Файл повреждён");

            gray = new Mat();
            Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);

            resized = ImageResizer.ResizeTo640(gray);

            var outPath = Path.Combine(outputDir, file.Name);
            var ok = Cv2.ImWrite(outPath, resized);
            if (!ok)
                throw new IOException("Не удалось сохранить результат");
        }
        finally
        {
            resized?.Dispose();
            gray?.Dispose();
            src?.Dispose();
        }
    }
}

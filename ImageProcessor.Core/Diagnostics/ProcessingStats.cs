namespace ImageProcessor.Core.Diagnostics;

public sealed class ProcessingStats
{
    public int TotalFiles { get; init; }
    public int SuccessfulFiles { get; init; }
    public int FailedFiles => TotalFiles - SuccessfulFiles;
    public TimeSpan Elapsed { get; init; }

    public double AvgMsPerFrame => TotalFiles == 0 ? 0 : Elapsed.TotalMilliseconds / TotalFiles;

    public override string ToString()
    {
        return string.Join(Environment.NewLine, new[]
        {
            "=== Итоговая статистика ===",
            $"Всего файлов: {TotalFiles}",
            $"Успешно: {SuccessfulFiles}",
            $"Ошибок: {FailedFiles}",
            $"Общее время: {Elapsed.TotalSeconds:F2} сек",
            $"Среднее время на кадр: {AvgMsPerFrame:F2} мс"
        });
    }
}

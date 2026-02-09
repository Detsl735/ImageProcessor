using System.CommandLine;
using System.CommandLine.Parsing;
using ImageProcessor.Core.Processing;

namespace ImageProcessor.Cli;

public static class CommandLineRunner
{
    public static Task<int> RunAsync(string[] args)
    {
        var inputOption = new Option<DirectoryInfo>("--input")
        {
            Description = "Путь к директории с исходными изображениями (.jpg)",
            Required = true
        };

        var outputOption = new Option<DirectoryInfo>("--output")
        {
            Description = "Путь к директории для сохранения результатов",
            Required = true
        };

        var rootCommand = new RootCommand("Image preprocessing pipeline");
        rootCommand.Options.Add(inputOption);
        rootCommand.Options.Add(outputOption);

        rootCommand.SetAction((ParseResult parseResult, CancellationToken token) =>
        {
            if (parseResult.Errors.Count > 0)
            {
                foreach (var e in parseResult.Errors)
                    Console.Error.WriteLine(e.Message);
                return Task.FromResult(1);
            }

            var inputDir = parseResult.GetValue(inputOption)
                ?? throw new InvalidOperationException("inputDir пустая");
            var outputDir = parseResult.GetValue(outputOption)
                ?? throw new InvalidOperationException("outputDir пустая");

            try
            {
                var result = ImagePipeline.Run(
                    inputDir.FullName,
                    outputDir.FullName,
                    p =>
                    {
                        Console.Write($"\rОбработано {p.Done}/{p.Total}");
                        if (p.Done == p.Total)
                            Console.WriteLine();
                    }
                );

                Console.WriteLine();
                Console.WriteLine(result.Stats);

                if (result.Errors.Count > 0)
                {
                    Console.WriteLine();
                    Console.WriteLine("Ошибки:");
                    foreach (var e in result.Errors)
                        Console.WriteLine(e);
                }

                return Task.FromResult(0);
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.Error.WriteLine(ex.Message);
                return Task.FromResult(1);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"{ex.GetType().Name}: {ex.Message}");
                return Task.FromResult(1);
            }
        });

        return rootCommand.Parse(args).InvokeAsync();
    }
}

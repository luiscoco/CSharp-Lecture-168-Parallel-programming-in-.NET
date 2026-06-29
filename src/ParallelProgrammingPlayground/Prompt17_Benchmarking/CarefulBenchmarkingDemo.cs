using System.Diagnostics;
using ParallelProgrammingPlayground.Prompt02_SequentialVsParallelFor;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt17_Benchmarking;

public sealed record BenchmarkComparisonResult(
    long SequentialTotal,
    long ParallelTotal,
    double AverageSequentialMilliseconds,
    double AverageParallelMilliseconds);

public static class CarefulBenchmarkingDemo
{
    public static BenchmarkComparisonResult Compare(int taskCount = 50_000, int runs = 5)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        // Warm up before measuring. JIT compilation and first-run effects can
        // distort the first timing run.
        _ = SequentialVsParallelForDemo.CalculateWithForLoop(tasks);
        _ = SequentialVsParallelForDemo.CalculateWithParallelFor(tasks);

        var sequentialTimings = new List<double>(runs);
        var parallelTimings = new List<double>(runs);
        long sequentialTotal = 0;
        long parallelTotal = 0;
        var stopwatch = new Stopwatch();

        for (var run = 0; run < runs; run++)
        {
            stopwatch.Restart();
            var sequential = SequentialVsParallelForDemo.CalculateWithForLoop(tasks);
            stopwatch.Stop();
            sequentialTimings.Add(stopwatch.Elapsed.TotalMilliseconds);
            sequentialTotal = sequential.Sum(static score => (long)score);

            stopwatch.Restart();
            var parallel = SequentialVsParallelForDemo.CalculateWithParallelFor(tasks);
            stopwatch.Stop();
            parallelTimings.Add(stopwatch.Elapsed.TotalMilliseconds);
            parallelTotal = parallel.Sum(static score => (long)score);
        }

        return new BenchmarkComparisonResult(
            sequentialTotal,
            parallelTotal,
            sequentialTimings.Average(),
            parallelTimings.Average());
    }

    public static void Run()
    {
        var result = Compare();

        // One timing run is not enough. Debug builds, machine load, and CPU
        // topology affect measurements. BenchmarkDotNet is better for serious
        // benchmarking. Always verify correctness before comparing speed.
        Console.WriteLine($"Sequential total:         {result.SequentialTotal:N0}");
        Console.WriteLine($"Parallel total:           {result.ParallelTotal:N0}");
        Console.WriteLine($"Totals match:             {result.SequentialTotal == result.ParallelTotal}");
        Console.WriteLine($"Average sequential time:  {result.AverageSequentialMilliseconds:N2} ms");
        Console.WriteLine($"Average parallel time:    {result.AverageParallelMilliseconds:N2} ms");
    }
}

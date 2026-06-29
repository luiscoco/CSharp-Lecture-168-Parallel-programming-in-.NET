using System.Diagnostics;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt05_ParallelOptions;

public sealed record ParallelOptionsRunResult(int MaxDegreeOfParallelism, int MaximumObservedConcurrency, TimeSpan Elapsed);

public static class ParallelOptionsDemo
{
    public static IReadOnlyList<ParallelOptionsRunResult> Compare(int taskCount = 20_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        return new[]
        {
            RunWithMaxDegree(tasks, 1),
            RunWithMaxDegree(tasks, 2),
            RunWithMaxDegree(tasks, Environment.ProcessorCount)
        };
    }

    public static ParallelOptionsRunResult RunWithMaxDegree(IReadOnlyList<TaskItem> tasks, int maxDegreeOfParallelism)
    {
        var currentConcurrency = 0;
        var maximumObservedConcurrency = 0;
        var options = new ParallelOptions { MaxDegreeOfParallelism = maxDegreeOfParallelism };

        var stopwatch = Stopwatch.StartNew();
        Parallel.ForEach(tasks, options, task =>
        {
            var nowRunning = Interlocked.Increment(ref currentConcurrency);
            UpdateMax(ref maximumObservedConcurrency, nowRunning);

            try
            {
                _ = TaskScoring.CalculateTaskScore(task);
            }
            finally
            {
                Interlocked.Decrement(ref currentConcurrency);
            }
        });
        stopwatch.Stop();

        return new ParallelOptionsRunResult(maxDegreeOfParallelism, maximumObservedConcurrency, stopwatch.Elapsed);
    }

    private static void UpdateMax(ref int target, int candidate)
    {
        while (true)
        {
            var current = Volatile.Read(ref target);
            if (candidate <= current)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref target, candidate, current) == current)
            {
                return;
            }
        }
    }

    public static void Run()
    {
        // MaxDegreeOfParallelism limits how many operations run at once. Limiting
        // parallelism can protect CPU and other resources. More parallelism is
        // not always better; the best value depends on workload and machine.
        // Environment.ProcessorCount is a useful reference point, not a magic rule.
        foreach (var result in Compare())
        {
            Console.WriteLine(
                $"MaxDegreeOfParallelism={result.MaxDegreeOfParallelism}, " +
                $"max observed concurrency={result.MaximumObservedConcurrency}, " +
                $"elapsed={result.Elapsed.TotalMilliseconds:N2} ms");
        }
    }
}

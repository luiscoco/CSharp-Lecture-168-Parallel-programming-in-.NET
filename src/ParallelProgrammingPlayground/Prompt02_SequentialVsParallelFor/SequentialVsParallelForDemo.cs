using System.Diagnostics;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt02_SequentialVsParallelFor;

public sealed record LoopComparisonResult(
    int TaskCount,
    long SequentialTotal,
    long ParallelTotal,
    TimeSpan SequentialElapsed,
    TimeSpan ParallelElapsed);

public static class SequentialVsParallelForDemo
{
    public static LoopComparisonResult Compare(int taskCount = 50_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        var stopwatch = Stopwatch.StartNew();
        var sequentialScores = CalculateWithForLoop(tasks);
        stopwatch.Stop();
        var sequentialElapsed = stopwatch.Elapsed;

        stopwatch.Restart();
        var parallelScores = CalculateWithParallelFor(tasks);
        stopwatch.Stop();

        return new LoopComparisonResult(
            tasks.Count,
            sequentialScores.Sum(static score => (long)score),
            parallelScores.Sum(static score => (long)score),
            sequentialElapsed,
            stopwatch.Elapsed);
    }

    public static int[] CalculateWithForLoop(IReadOnlyList<TaskItem> tasks)
    {
        var scores = new int[tasks.Count];

        for (var i = 0; i < tasks.Count; i++)
        {
            scores[i] = TaskScoring.CalculateTaskScore(tasks[i]);
        }

        return scores;
    }

    public static int[] CalculateWithParallelFor(IReadOnlyList<TaskItem> tasks)
    {
        var scores = new int[tasks.Count];

        // Parallel.For splits loop iterations across worker threads. The loop
        // body should be independent. A preallocated array avoids unsafe shared
        // collection writes because each iteration writes to a unique index.
        Parallel.For(0, tasks.Count, i =>
        {
            scores[i] = TaskScoring.CalculateTaskScore(tasks[i]);
        });

        return scores;
    }

    public static void Run()
    {
        var result = Compare();

        // Timing varies by CPU, workload, build configuration, and machine load.
        // Small workloads may be slower in parallel because scheduling work has
        // overhead.
        Console.WriteLine($"Tasks:              {result.TaskCount:N0}");
        Console.WriteLine($"Sequential total:   {result.SequentialTotal:N0}");
        Console.WriteLine($"Parallel total:     {result.ParallelTotal:N0}");
        Console.WriteLine($"Totals match:       {result.SequentialTotal == result.ParallelTotal}");
        Console.WriteLine($"Sequential elapsed: {result.SequentialElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Parallel elapsed:   {result.ParallelElapsed.TotalMilliseconds:N2} ms");
    }
}

using System.Collections.Concurrent;
using System.Diagnostics;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt01_Playground;

public sealed record PlaygroundResult(
    int TotalTasks,
    long SequentialTotal,
    long ParallelTotal,
    TimeSpan SequentialElapsed,
    TimeSpan ParallelElapsed,
    IReadOnlyCollection<int> ParallelThreadIds);

public static class ParallelProgrammingPlaygroundDemo
{
    public static PlaygroundResult CompareScores(int taskCount = 20_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        var stopwatch = Stopwatch.StartNew();
        var sequentialTotal = CalculateSequential(tasks);
        stopwatch.Stop();
        var sequentialElapsed = stopwatch.Elapsed;

        var threadIds = new ConcurrentDictionary<int, byte>();
        long parallelTotal = 0;

        stopwatch.Restart();
        Parallel.ForEach(
            tasks,
            () => 0L,
            (task, _, localTotal) =>
            {
                // Parallel programming is useful when independent CPU-bound work
                // can be split across worker threads.
                threadIds.TryAdd(Environment.CurrentManagedThreadId, 0);
                return localTotal + TaskScoring.CalculateTaskScore(task);
            },
            localTotal => Interlocked.Add(ref parallelTotal, localTotal));
        stopwatch.Stop();

        return new PlaygroundResult(
            tasks.Count,
            sequentialTotal,
            parallelTotal,
            sequentialElapsed,
            stopwatch.Elapsed,
            threadIds.Keys.Order().ToArray());
    }

    public static long CalculateSequential(IReadOnlyList<TaskItem> tasks)
    {
        long total = 0;

        foreach (var task in tasks)
        {
            total += TaskScoring.CalculateTaskScore(task);
        }

        return total;
    }

    public static void Run()
    {
        var result = CompareScores();

        // Parallelism is not the same as async/await. Parallelism uses multiple
        // cores for CPU work; async/await helps free threads while waiting on I/O.
        // Parallelism also has overhead, so parallel code is not always faster.
        // Shared mutable state must be handled carefully; this demo uses local
        // totals plus Interlocked.Add instead of updating one shared total inside
        // every loop iteration.
        Console.WriteLine($"Total tasks processed: {result.TotalTasks:N0}");
        Console.WriteLine($"Sequential total:      {result.SequentialTotal:N0}");
        Console.WriteLine($"Parallel total:        {result.ParallelTotal:N0}");
        Console.WriteLine($"Sequential elapsed:    {result.SequentialElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Parallel elapsed:      {result.ParallelElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Parallel thread IDs:   {string.Join(", ", result.ParallelThreadIds)}");
    }
}

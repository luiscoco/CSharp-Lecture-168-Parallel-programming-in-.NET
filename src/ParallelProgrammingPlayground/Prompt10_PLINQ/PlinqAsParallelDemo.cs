using System.Diagnostics;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt10_PLINQ;

public sealed record ScoredTask(int Id, string Title, int Score);

public sealed record PlinqComparisonResult(
    IReadOnlyList<ScoredTask> SequentialResults,
    IReadOnlyList<ScoredTask> ParallelResults,
    TimeSpan SequentialElapsed,
    TimeSpan ParallelElapsed);

public static class PlinqAsParallelDemo
{
    public static PlinqComparisonResult Compare(int taskCount = 50_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        var stopwatch = Stopwatch.StartNew();
        var sequential = RunSequentialQuery(tasks);
        stopwatch.Stop();
        var sequentialElapsed = stopwatch.Elapsed;

        stopwatch.Restart();
        var parallel = RunParallelQuery(tasks);
        stopwatch.Stop();

        return new PlinqComparisonResult(sequential, parallel, sequentialElapsed, stopwatch.Elapsed);
    }

    public static List<ScoredTask> RunSequentialQuery(IReadOnlyList<TaskItem> tasks)
    {
        return tasks
            .Where(static task => task.Priority >= 4 && !task.IsCompleted)
            .Select(static task => new ScoredTask(task.Id, task.Title, TaskScoring.CalculateTaskScore(task)))
            .OrderByDescending(static result => result.Score)
            .ThenBy(static result => result.Id)
            .ToList();
    }

    public static List<ScoredTask> RunParallelQuery(IReadOnlyList<TaskItem> tasks)
    {
        // PLINQ parallelizes LINQ to Objects queries. AsParallel tells LINQ to
        // attempt parallel execution for suitable CPU-bound work over collections.
        return tasks
            .AsParallel()
            .Where(static task => task.Priority >= 4 && !task.IsCompleted)
            .Select(static task => new ScoredTask(task.Id, task.Title, TaskScoring.CalculateTaskScore(task)))
            .OrderByDescending(static result => result.Score)
            .ThenBy(static result => result.Id)
            .ToList();
    }

    public static void Run()
    {
        var result = Compare();
        var equivalent = result.SequentialResults.SequenceEqual(result.ParallelResults);

        // PLINQ is not automatically faster. Ordering may change unless explicitly
        // requested by the query. It works best for CPU-bound query operations
        // over large collections.
        Console.WriteLine($"Sequential elapsed: {result.SequentialElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"PLINQ elapsed:      {result.ParallelElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Equivalent results: {equivalent}");
        Console.WriteLine("Sample results:");
        foreach (var item in result.ParallelResults.Take(5))
        {
            Console.WriteLine($"  Task {item.Id}: score {item.Score:N0}");
        }
    }
}

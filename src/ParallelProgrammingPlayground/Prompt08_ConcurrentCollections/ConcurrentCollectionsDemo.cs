using System.Collections.Concurrent;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt08_ConcurrentCollections;

public sealed record TaskAnalysisResult(int TaskId, int Score);

public sealed record CollectionComparisonResult(int InputCount, int ConcurrentBagCount, int PreallocatedArrayCount);

public static class ConcurrentCollectionsDemo
{
    public static CollectionComparisonResult CompareCollections(int taskCount = 20_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);
        var bagResults = CollectWithConcurrentBag(tasks);
        var arrayResults = CollectWithPreallocatedArray(tasks);

        return new CollectionComparisonResult(tasks.Count, bagResults.Count, arrayResults.Length);
    }

    public static IReadOnlyCollection<TaskAnalysisResult> CollectWithConcurrentBag(IReadOnlyList<TaskItem> tasks)
    {
        var results = new ConcurrentBag<TaskAnalysisResult>();

        Parallel.ForEach(tasks, task =>
        {
            results.Add(new TaskAnalysisResult(task.Id, TaskScoring.CalculateTaskScore(task)));
        });

        return results;
    }

    public static TaskAnalysisResult[] CollectWithPreallocatedArray(IReadOnlyList<TaskItem> tasks)
    {
        var results = new TaskAnalysisResult[tasks.Count];

        Parallel.For(0, tasks.Count, i =>
        {
            var task = tasks[i];
            results[i] = new TaskAnalysisResult(task.Id, TaskScoring.CalculateTaskScore(task));
        });

        return results;
    }

    public static void Run()
    {
        // Unsafe example, shown as a teaching warning:
        //
        // var list = new List<TaskAnalysisResult>();
        // Parallel.ForEach(tasks, task => list.Add(...));
        //
        // List<T> is not safe for concurrent writes.
        var result = CompareCollections();

        // ConcurrentBag<T> supports concurrent additions. A preallocated array can
        // be efficient when each iteration writes to a unique index. Thread-safe
        // does not automatically mean fastest; choose based on the problem.
        Console.WriteLine($"Input tasks:            {result.InputCount:N0}");
        Console.WriteLine($"ConcurrentBag results:  {result.ConcurrentBagCount:N0}");
        Console.WriteLine($"Preallocated results:   {result.PreallocatedArrayCount:N0}");
    }
}

using System.Collections.Concurrent;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt12_PLINQForAll;

public sealed record PlinqProcessingEntry(int TaskId, int ThreadId);

public sealed record ForAllComparisonResult(
    IReadOnlyList<PlinqProcessingEntry> ForeachEntries,
    IReadOnlyList<PlinqProcessingEntry> ForAllEntries);

public static class PlinqForAllDemo
{
    public static ForAllComparisonResult Compare(int taskCount = 40)
    {
        var query = DemoData.CreateTasks(taskCount)
            .AsParallel()
            .Where(static task => task.Priority >= 4)
            .Select(static task => task.Id);

        var foreachEntries = new List<PlinqProcessingEntry>();
        foreach (var taskId in query)
        {
            // foreach consumes the query results in the caller's flow.
            foreachEntries.Add(new PlinqProcessingEntry(taskId, Environment.CurrentManagedThreadId));
        }

        var forAllEntries = new ConcurrentBag<PlinqProcessingEntry>();
        query.ForAll(taskId =>
        {
            // ForAll lets PLINQ process results in parallel. Use it only when side
            // effects are safe, and use thread-safe handling for shared state.
            forAllEntries.Add(new PlinqProcessingEntry(taskId, Environment.CurrentManagedThreadId));
        });

        return new ForAllComparisonResult(foreachEntries, forAllEntries.ToArray());
    }

    public static void Run()
    {
        var result = Compare();

        // Output order may differ with ForAll.
        Console.WriteLine("foreach entries:");
        foreach (var item in result.ForeachEntries.Take(10))
        {
            Console.WriteLine($"  Task {item.TaskId} processed on thread {item.ThreadId}");
        }

        Console.WriteLine("ForAll entries:");
        foreach (var item in result.ForAllEntries.Take(10))
        {
            Console.WriteLine($"  Task {item.TaskId} processed on thread {item.ThreadId}");
        }
    }
}

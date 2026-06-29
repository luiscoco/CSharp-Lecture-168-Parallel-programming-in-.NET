using System.Collections.Concurrent;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt16_Mistakes;

public static class ParallelProgrammingMistakes
{
    public static void Run()
    {
        var tasks = DemoData.CreateTasks(100);

        Console.WriteLine("Parallel programming mistakes and safer alternatives:");
        Console.WriteLine($"Tiny workload sequential count: {TinyWorkloadSequential(tasks)}");
        Console.WriteLine($"ConcurrentBag count:            {SafeConcurrentCollection(tasks).Count}");
        Console.WriteLine($"Interlocked counter:            {SafeCounter(tasks)}");
        Console.WriteLine($"Bounded async notifications:    {ProcessAsyncWithBoundedConcurrencyAsync(tasks.Take(8)).GetAwaiter().GetResult()}");
        Console.WriteLine("See source comments for the wrong examples and corrected versions.");
    }

    public static int TinyWorkloadSequential(IReadOnlyList<TaskItem> tasks)
    {
        // Mistake 1: parallelizing a tiny workload can cost more than it saves.
        // Corrected version: keep tiny, cheap work sequential unless measurement
        // proves a benefit.
        var count = 0;
        foreach (var task in tasks.Take(10))
        {
            if (task.Priority > 2)
            {
                count++;
            }
        }

        return count;
    }

    public static IReadOnlyCollection<int> SafeConcurrentCollection(IEnumerable<TaskItem> tasks)
    {
        // Mistake 2:
        // var list = new List<int>();
        // Parallel.ForEach(tasks, task => list.Add(task.Id)); // unsafe
        var bag = new ConcurrentBag<int>();
        Parallel.ForEach(tasks, task => bag.Add(task.Id));
        return bag.ToArray();
    }

    public static int SafeCounter(IEnumerable<TaskItem> tasks)
    {
        // Mistake 3:
        // completed++; // shared counter without Interlocked or lock
        var completed = 0;
        Parallel.ForEach(tasks, _ => Interlocked.Increment(ref completed));
        return completed;
    }

    public static async Task<int> ProcessAsyncWithBoundedConcurrencyAsync(IEnumerable<TaskItem> tasks)
    {
        // Mistake 4: using Parallel.ForEach for normal async I/O calls.
        // Corrected version: use async/await with bounded fan-out.
        using var semaphore = new SemaphoreSlim(4);
        var processed = 0;

        var operations = tasks.Select(async task =>
        {
            await semaphore.WaitAsync();
            try
            {
                await Task.Delay(10);
                Interlocked.Increment(ref processed);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(operations);
        return processed;
    }

    public static void MoreMistakesAsTeachingNotes()
    {
        // Mistake 5: blocking inside parallel loops with Thread.Sleep. For CPU
        // demonstrations use computation; for waiting use async APIs.
        //
        // Mistake 6: assuming parallel output order is deterministic. Preserve
        // ordering explicitly only when the business requirement needs it.
        //
        // Mistake 7: ignoring exceptions. Collect per-item failures when a batch
        // should continue after invalid records.
        //
        // Mistake 8: using too much parallelism without throttling. Use
        // ParallelOptions.MaxDegreeOfParallelism when appropriate.
        //
        // Mistake 9: parallelizing code with hidden dependencies between
        // iterations. The loop body should be independent.
        //
        // Mistake 10: making performance claims without measuring. Use Stopwatch
        // for teaching demos and BenchmarkDotNet for serious benchmarking.
    }
}

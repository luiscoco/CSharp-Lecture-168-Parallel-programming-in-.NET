using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt07_RaceConditions;

public sealed record CounterComparisonResult(int ExpectedCount, int BrokenCount, int InterlockedCount, int LockCount);

public static class RaceConditionDemo
{
    public static CounterComparisonResult CompareCounters(int reportCount = 100_000)
    {
        var reports = DemoData.CreateTasks(reportCount);

        return new CounterComparisonResult(
            reports.Count,
            CountWithRaceCondition(reports),
            CountWithInterlocked(reports),
            CountWithLock(reports));
    }

    public static int CountWithRaceCondition(IReadOnlyList<TaskItem> reports)
    {
        var completed = 0;

        // Broken on purpose: completed++ reads, increments, and writes. Multiple
        // threads can interleave those steps and lose updates. The result may be
        // incorrect because this is a race condition on shared mutable state.
        Parallel.ForEach(reports, _ =>
        {
            completed++;
        });

        return completed;
    }

    public static int CountWithInterlocked(IReadOnlyList<TaskItem> reports)
    {
        var completed = 0;

        Parallel.ForEach(reports, _ =>
        {
            // Interlocked.Increment is an atomic operation.
            Interlocked.Increment(ref completed);
        });

        return completed;
    }

    public static int CountWithLock(IReadOnlyList<TaskItem> reports)
    {
        var completed = 0;
        var gate = new object();

        Parallel.ForEach(reports, _ =>
        {
            // lock protects a critical section so only one thread enters at a time.
            lock (gate)
            {
                completed++;
            }
        });

        return completed;
    }

    public static void Run()
    {
        var result = CompareCounters();

        // Thread safety is required when parallel code touches shared mutable
        // state. Often the best fix is avoiding shared mutable state rather than
        // locking everything.
        Console.WriteLine($"Expected count:      {result.ExpectedCount:N0}");
        Console.WriteLine($"Broken count:        {result.BrokenCount:N0}");
        Console.WriteLine($"Interlocked count:   {result.InterlockedCount:N0}");
        Console.WriteLine($"Lock count:          {result.LockCount:N0}");
    }
}

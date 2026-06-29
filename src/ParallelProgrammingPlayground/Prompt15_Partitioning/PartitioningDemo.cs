using System.Collections.Concurrent;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt15_Partitioning;

public sealed record PartitionSubtotal(int FromInclusive, int ToExclusive, long Subtotal, int ThreadId);

public sealed record PartitioningResult(long TotalScore, IReadOnlyCollection<PartitionSubtotal> Partitions);

public static class PartitioningDemo
{
    public static PartitioningResult ProcessInPartitions(int taskCount = 20_000, int rangeSize = 1_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);
        var subtotals = new ConcurrentBag<PartitionSubtotal>();
        long total = 0;

        // Partitioning splits work into chunks. Chunking can reduce overhead for
        // very small per-item operations, but it is an advanced optimization.
        var ranges = Partitioner.Create(0, tasks.Count, rangeSize);

        Parallel.ForEach(ranges, range =>
        {
            long subtotal = 0;

            for (var i = range.Item1; i < range.Item2; i++)
            {
                subtotal += TaskScoring.CalculateTaskScore(tasks[i], 20);
            }

            Interlocked.Add(ref total, subtotal);
            subtotals.Add(new PartitionSubtotal(range.Item1, range.Item2, subtotal, Environment.CurrentManagedThreadId));
        });

        return new PartitioningResult(total, subtotals.ToArray());
    }

    public static void Run()
    {
        var result = ProcessInPartitions();

        // Beginners should first learn Parallel.ForEach and PLINQ. Introduce
        // partitioning only when profiling shows a need.
        Console.WriteLine($"Total score: {result.TotalScore:N0}");
        foreach (var partition in result.Partitions.OrderBy(static item => item.FromInclusive).Take(10))
        {
            Console.WriteLine(
                $"Items {partition.FromInclusive:N0}-{partition.ToExclusive - 1:N0} " +
                $"subtotal {partition.Subtotal:N0} on thread {partition.ThreadId}");
        }
    }
}

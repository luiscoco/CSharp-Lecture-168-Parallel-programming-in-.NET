using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt09_ThreadLocalAggregation;

public sealed record AggregationComparisonResult(double SequentialTotal, double NaiveParallelTotal, double ThreadLocalParallelTotal);

public static class ThreadLocalAggregationDemo
{
    public static AggregationComparisonResult CompareTotals(int taskCount = 100_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        return new AggregationComparisonResult(
            CalculateSequentialTotal(tasks),
            CalculateNaiveParallelTotal(tasks),
            CalculateThreadLocalParallelTotal(tasks));
    }

    public static double CalculateSequentialTotal(IReadOnlyList<TaskItem> tasks)
    {
        double total = 0;

        foreach (var task in tasks)
        {
            total += task.EstimatedHours;
        }

        return total;
    }

    public static double CalculateNaiveParallelTotal(IReadOnlyList<TaskItem> tasks)
    {
        double total = 0;

        // Unsafe on purpose: aggregation with shared state can create race
        // conditions because multiple threads update the same variable.
        Parallel.ForEach(tasks, task =>
        {
            total += task.EstimatedHours;
        });

        return total;
    }

    public static double CalculateThreadLocalParallelTotal(IReadOnlyList<TaskItem> tasks)
    {
        double total = 0;
        var gate = new object();

        // Thread-local state reduces contention. The final aggregation still
        // needs synchronization because local totals are combined into one value.
        Parallel.ForEach(
            tasks,
            () => 0.0,
            (task, _, localTotal) => localTotal + task.EstimatedHours,
            localTotal =>
            {
                lock (gate)
                {
                    total += localTotal;
                }
            });

        return total;
    }

    public static void Run()
    {
        var result = CompareTotals();

        // Parallel aggregation is more complex than sequential aggregation. Use it
        // only when the workload justifies the extra complexity.
        Console.WriteLine($"Sequential total hours:    {result.SequentialTotal:N2}");
        Console.WriteLine($"Naive parallel total:      {result.NaiveParallelTotal:N2}");
        Console.WriteLine($"Thread-local total:        {result.ThreadLocalParallelTotal:N2}");
        Console.WriteLine($"Safe total matches:        {Math.Abs(result.SequentialTotal - result.ThreadLocalParallelTotal) < 0.0001}");
    }
}

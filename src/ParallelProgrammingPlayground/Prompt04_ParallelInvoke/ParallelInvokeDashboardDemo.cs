using System.Diagnostics;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt04_ParallelInvoke;

public sealed record DashboardSummary(
    long PrioritySummary,
    long CompletionStatistics,
    long WorkloadDistribution,
    long RiskScore);

public sealed record DashboardRunResult(
    DashboardSummary Summary,
    TimeSpan SequentialElapsed,
    TimeSpan ParallelElapsed,
    IReadOnlyDictionary<string, int> ParallelThreadIds);

public static class ParallelInvokeDashboardDemo
{
    public static DashboardRunResult Compare(int taskCount = 30_000)
    {
        var tasks = DemoData.CreateTasks(taskCount);
        var threadIds = new Dictionary<string, int>();

        var stopwatch = Stopwatch.StartNew();
        var sequentialSummary = new DashboardSummary(
            CalculatePrioritySummary(tasks),
            CalculateCompletionStatistics(tasks),
            CalculateWorkloadDistribution(tasks),
            CalculateRiskScore(tasks));
        stopwatch.Stop();
        var sequentialElapsed = stopwatch.Elapsed;

        long priority = 0;
        long completion = 0;
        long workload = 0;
        long risk = 0;
        var gate = new object();

        stopwatch.Restart();
        // Parallel.Invoke runs a small number of independent actions potentially
        // in parallel. Each action should be CPU-bound or computational.
        Parallel.Invoke(
            () =>
            {
                priority = CalculatePrioritySummary(tasks);
                lock (gate) threadIds["CalculatePrioritySummary"] = Environment.CurrentManagedThreadId;
            },
            () =>
            {
                completion = CalculateCompletionStatistics(tasks);
                lock (gate) threadIds["CalculateCompletionStatistics"] = Environment.CurrentManagedThreadId;
            },
            () =>
            {
                workload = CalculateWorkloadDistribution(tasks);
                lock (gate) threadIds["CalculateWorkloadDistribution"] = Environment.CurrentManagedThreadId;
            },
            () =>
            {
                risk = CalculateRiskScore(tasks);
                lock (gate) threadIds["CalculateRiskScore"] = Environment.CurrentManagedThreadId;
            });
        stopwatch.Stop();

        return new DashboardRunResult(
            new DashboardSummary(priority, completion, workload, risk),
            sequentialElapsed,
            stopwatch.Elapsed,
            threadIds);
    }

    public static long CalculatePrioritySummary(IReadOnlyList<TaskItem> tasks)
    {
        return tasks.Sum(static task => (long)TaskScoring.CalculateTaskScore(task, 20) * task.Priority);
    }

    public static long CalculateCompletionStatistics(IReadOnlyList<TaskItem> tasks)
    {
        return tasks.Sum(static task => task.IsCompleted ? TaskScoring.CalculateTaskScore(task, 15) : 0L);
    }

    public static long CalculateWorkloadDistribution(IReadOnlyList<TaskItem> tasks)
    {
        return tasks.Sum(static task => (long)(task.EstimatedHours * TaskScoring.CalculateTaskScore(task, 15)));
    }

    public static long CalculateRiskScore(IReadOnlyList<TaskItem> tasks)
    {
        return tasks.Where(static task => !task.IsCompleted && task.Priority >= 4)
            .Sum(static task => (long)TaskScoring.CalculateTaskScore(task, 20));
    }

    public static void Run()
    {
        var result = Compare();

        // Do not use Parallel.Invoke just to parallelize I/O-bound async methods.
        // Exceptions from parallel actions need careful handling because more
        // than one action may fail.
        Console.WriteLine($"Sequential elapsed: {result.SequentialElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Parallel elapsed:   {result.ParallelElapsed.TotalMilliseconds:N2} ms");
        foreach (var item in result.ParallelThreadIds.OrderBy(static item => item.Key))
        {
            Console.WriteLine($"{item.Key} ran on thread {item.Value}");
        }
    }
}

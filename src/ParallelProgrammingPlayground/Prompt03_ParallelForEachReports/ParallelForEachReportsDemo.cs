using System.Collections.Concurrent;
using System.Diagnostics;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt03_ParallelForEachReports;

public sealed record TaskReportInput(int Id, string Owner, int Priority, double EstimatedHours);

public sealed record ProcessedTaskReport(int Id, string Owner, int Score, int ThreadId);

public sealed record ReportProcessingResult(
    int InputCount,
    int SequentialCount,
    int ParallelCount,
    TimeSpan SequentialElapsed,
    TimeSpan ParallelElapsed,
    IReadOnlyCollection<int> ParallelThreadIds);

public static class ParallelForEachReportsDemo
{
    public static ReportProcessingResult Compare(int reportCount = 20_000)
    {
        var reports = CreateReports(reportCount);

        var stopwatch = Stopwatch.StartNew();
        var sequentialResults = ProcessSequentially(reports);
        stopwatch.Stop();
        var sequentialElapsed = stopwatch.Elapsed;

        stopwatch.Restart();
        var parallelResults = ProcessInParallel(reports);
        stopwatch.Stop();

        return new ReportProcessingResult(
            reports.Count,
            sequentialResults.Count,
            parallelResults.Count,
            sequentialElapsed,
            stopwatch.Elapsed,
            parallelResults.Select(static result => result.ThreadId).Distinct().Order().ToArray());
    }

    public static List<TaskReportInput> CreateReports(int count)
    {
        return Enumerable.Range(1, count)
            .Select(i => new TaskReportInput(i, $"Owner {(i % 7) + 1}", (i % 5) + 1, 1 + (i % 10)))
            .ToList();
    }

    public static ProcessedTaskReport ProcessReport(TaskReportInput report)
    {
        var task = new TaskItem(report.Id, $"Report {report.Id}", report.Priority, report.EstimatedHours, false);
        return new ProcessedTaskReport(
            report.Id,
            report.Owner,
            TaskScoring.CalculateTaskScore(task),
            Environment.CurrentManagedThreadId);
    }

    public static List<ProcessedTaskReport> ProcessSequentially(IReadOnlyList<TaskReportInput> reports)
    {
        var results = new List<ProcessedTaskReport>(reports.Count);

        foreach (var report in reports)
        {
            results.Add(ProcessReport(report));
        }

        return results;
    }

    public static IReadOnlyCollection<ProcessedTaskReport> ProcessInParallel(IReadOnlyList<TaskReportInput> reports)
    {
        var results = new ConcurrentBag<ProcessedTaskReport>();

        // Parallel.ForEach is loop-oriented parallelism. It is a good fit when
        // each item can be processed independently. Do not write to List<T> from
        // multiple parallel iterations; use ConcurrentBag<T>, preallocated arrays,
        // or local aggregation instead.
        Parallel.ForEach(reports, report =>
        {
            results.Add(ProcessReport(report));
        });

        return results;
    }

    public static void Run()
    {
        var result = Compare();

        // Parallel.ForEach is mainly for synchronous CPU-bound work. Do not use
        // it for normal asynchronous I/O calls.
        Console.WriteLine($"Reports processed:  {result.InputCount:N0}");
        Console.WriteLine($"Sequential count:   {result.SequentialCount:N0}");
        Console.WriteLine($"Parallel count:     {result.ParallelCount:N0}");
        Console.WriteLine($"Sequential elapsed: {result.SequentialElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Parallel elapsed:   {result.ParallelElapsed.TotalMilliseconds:N2} ms");
        Console.WriteLine($"Parallel threads:   {string.Join(", ", result.ParallelThreadIds)}");
    }
}

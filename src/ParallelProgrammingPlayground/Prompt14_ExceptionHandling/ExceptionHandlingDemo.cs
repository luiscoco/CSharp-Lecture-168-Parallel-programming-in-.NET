using System.Collections.Concurrent;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt14_ExceptionHandling;

public sealed record FailedTask(int TaskId, string Error);

public sealed record BatchProcessingResult(int SuccessfulCount, int FailedCount, IReadOnlyCollection<FailedTask> Failures);

public static class ExceptionHandlingDemo
{
    public static List<TaskItem> CreateTasksWithInvalidRecords(int count)
    {
        var tasks = DemoData.CreateTasks(count);

        for (var i = 9; i < tasks.Count; i += 10)
        {
            tasks[i] = tasks[i] with { EstimatedHours = -1 };
        }

        return tasks;
    }

    public static void ProcessWithThrowingParallelLoop(IReadOnlyList<TaskItem> tasks)
    {
        Parallel.ForEach(tasks, task =>
        {
            ValidateTask(task);
            _ = TaskScoring.CalculateTaskScore(task);
        });
    }

    public static BatchProcessingResult ProcessSafely(IReadOnlyList<TaskItem> tasks)
    {
        var successes = 0;
        var failures = new ConcurrentBag<FailedTask>();

        Parallel.ForEach(tasks, task =>
        {
            try
            {
                ValidateTask(task);
                _ = TaskScoring.CalculateTaskScore(task);
                Interlocked.Increment(ref successes);
            }
            catch (Exception ex)
            {
                // Batch processing often needs per-item error collection rather
                // than allowing one failed item to stop the whole operation.
                failures.Add(new FailedTask(task.Id, ex.Message));
            }
        });

        return new BatchProcessingResult(successes, failures.Count, failures.ToArray());
    }

    public static void ValidateTask(TaskItem task)
    {
        if (task.EstimatedHours < 0)
        {
            throw new InvalidOperationException($"Task {task.Id} has invalid estimated hours.");
        }
    }

    public static void Run()
    {
        var tasks = CreateTasksWithInvalidRecords(100);

        try
        {
            ProcessWithThrowingParallelLoop(tasks);
        }
        catch (Exception ex)
        {
            // Exceptions in parallel loops need careful handling. AggregateException
            // may appear in some parallel/TPL scenarios, and strategy depends on
            // business requirements.
            Console.WriteLine($"Throwing loop stopped with: {ex.GetType().Name}");
        }

        var result = ProcessSafely(tasks);
        Console.WriteLine($"Successful items: {result.SuccessfulCount}");
        Console.WriteLine($"Failed items:     {result.FailedCount}");
        foreach (var failure in result.Failures.OrderBy(static failure => failure.TaskId).Take(5))
        {
            Console.WriteLine($"  Task {failure.TaskId}: {failure.Error}");
        }
    }
}

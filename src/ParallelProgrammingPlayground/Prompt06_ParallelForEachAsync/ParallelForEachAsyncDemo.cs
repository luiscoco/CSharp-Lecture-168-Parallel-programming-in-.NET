using System.Collections.Concurrent;

namespace ParallelProgrammingPlayground.Prompt06_ParallelForEachAsync;

public sealed record TaskNotification(int Id, string Recipient);

public sealed record NotificationProcessingResult(
    int ProcessedCount,
    int MaximumObservedConcurrency,
    IReadOnlyCollection<int> ThreadIds);

public static class ParallelForEachAsyncDemo
{
    public static List<TaskNotification> CreateNotifications(int count)
    {
        return Enumerable.Range(1, count)
            .Select(i => new TaskNotification(i, $"person{i}@example.test"))
            .ToList();
    }

    public static async Task<NotificationProcessingResult> ProcessNotificationsAsync(
        IReadOnlyList<TaskNotification> notifications,
        CancellationToken cancellationToken)
    {
        var processed = 0;
        var currentConcurrency = 0;
        var maximumObservedConcurrency = 0;
        var threadIds = new ConcurrentDictionary<int, byte>();
        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 4,
            CancellationToken = cancellationToken
        };

        // Parallel.ForEachAsync is useful for many independent asynchronous
        // operations. MaxDegreeOfParallelism prevents uncontrolled fan-out, and
        // cancellation should be passed into the loop body.
        await Parallel.ForEachAsync(notifications, options, async (notification, token) =>
        {
            var nowRunning = Interlocked.Increment(ref currentConcurrency);
            UpdateMax(ref maximumObservedConcurrency, nowRunning);

            try
            {
                threadIds.TryAdd(Environment.CurrentManagedThreadId, 0);
                await SimulateNotificationAsync(notification, token);
                Interlocked.Increment(ref processed);
            }
            finally
            {
                Interlocked.Decrement(ref currentConcurrency);
            }
        });

        return new NotificationProcessingResult(processed, maximumObservedConcurrency, threadIds.Keys.Order().ToArray());
    }

    public static async Task SimulateNotificationAsync(TaskNotification notification, CancellationToken cancellationToken)
    {
        await Task.Delay(25, cancellationToken);
        Console.WriteLine($"Notification {notification.Id} processed on thread {Environment.CurrentManagedThreadId}");
    }

    private static void UpdateMax(ref int target, int candidate)
    {
        while (true)
        {
            var current = Volatile.Read(ref target);
            if (candidate <= current)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref target, candidate, current) == current)
            {
                return;
            }
        }
    }

    public static async Task RunAsync()
    {
        using var cts = new CancellationTokenSource();
        var notifications = CreateNotifications(12);
        var result = await ProcessNotificationsAsync(notifications, cts.Token);

        // This differs from Parallel.ForEach, which is mainly for synchronous
        // CPU-bound work. Task.WhenAll plus SemaphoreSlim is another valid
        // throttling pattern.
        Console.WriteLine($"Processed notifications:       {result.ProcessedCount}");
        Console.WriteLine($"Maximum observed concurrency:  {result.MaximumObservedConcurrency}");
        Console.WriteLine($"Thread IDs observed:           {string.Join(", ", result.ThreadIds)}");
    }
}

using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt13_Cancellation;

public sealed record CancellationResult(int ProcessedCount, bool WasCanceled);

public static class CancellationDemo
{
    public static CancellationResult RunParallelForEachCancellation(int taskCount = 5_000, int cancelAfterProcessed = 150)
    {
        var tasks = DemoData.CreateTasks(taskCount);
        using var cts = new CancellationTokenSource();
        var processed = 0;
        var wasCanceled = false;

        try
        {
            Parallel.ForEach(
                tasks,
                new ParallelOptions
                {
                    CancellationToken = cts.Token,
                    MaxDegreeOfParallelism = Environment.ProcessorCount
                },
                task =>
                {
                    cts.Token.ThrowIfCancellationRequested();
                    _ = TaskScoring.CalculateTaskScore(task, 30);

                    if (Interlocked.Increment(ref processed) >= cancelAfterProcessed)
                    {
                        cts.Cancel();
                    }

                    cts.Token.ThrowIfCancellationRequested();
                });
        }
        catch (OperationCanceledException)
        {
            wasCanceled = true;
        }

        return new CancellationResult(processed, wasCanceled);
    }

    public static async Task<CancellationResult> RunParallelForEachAsyncCancellation(int itemCount = 200, int cancelAfterProcessed = 20)
    {
        var items = Enumerable.Range(1, itemCount).ToArray();
        using var cts = new CancellationTokenSource();
        var processed = 0;
        var wasCanceled = false;

        try
        {
            await Parallel.ForEachAsync(
                items,
                new ParallelOptions { MaxDegreeOfParallelism = 4, CancellationToken = cts.Token },
                async (_, token) =>
                {
                    await Task.Delay(20, token);

                    if (Interlocked.Increment(ref processed) >= cancelAfterProcessed)
                    {
                        cts.Cancel();
                    }

                    token.ThrowIfCancellationRequested();
                });
        }
        catch (OperationCanceledException)
        {
            wasCanceled = true;
        }

        return new CancellationResult(processed, wasCanceled);
    }

    public static async Task RunAsync()
    {
        // Cancellation is cooperative. Passing a token into ParallelOptions or
        // async operations does not forcibly kill a thread; the work must observe
        // the token. Partial results must be handled carefully.
        var parallelResult = RunParallelForEachCancellation();
        Console.WriteLine($"Parallel.ForEach canceled:      {parallelResult.WasCanceled}");
        Console.WriteLine($"Parallel.ForEach processed:     {parallelResult.ProcessedCount:N0}");

        var asyncResult = await RunParallelForEachAsyncCancellation();
        Console.WriteLine($"Parallel.ForEachAsync canceled: {asyncResult.WasCanceled}");
        Console.WriteLine($"Parallel.ForEachAsync processed:{asyncResult.ProcessedCount:N0}");
    }
}

using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt18_AspNetCoreWarning;

public static class ParallelismInAspNetCoreWarning
{
    public static int QuestionableCpuWorkInsideRequest(IReadOnlyList<TaskItem> requestItems)
    {
        var total = 0;

        // Questionable inside a web request: ASP.NET Core already handles many
        // requests concurrently. CPU-heavy parallel loops inside requests can hurt
        // server throughput by competing with other requests for thread-pool and
        // CPU resources.
        Parallel.ForEach(
            requestItems,
            () => 0,
            (item, _, local) => local + TaskScoring.CalculateTaskScore(item),
            local => Interlocked.Add(ref total, local));

        return total;
    }

    public static async Task<int> BetterAsyncIoWithBoundedConcurrencyAsync(IReadOnlyList<TaskItem> requestItems)
    {
        // I/O-bound work should use async/await. Bounded concurrency controls
        // fan-out instead of starting unlimited operations.
        using var semaphore = new SemaphoreSlim(4);
        var completed = 0;

        var operations = requestItems.Select(async item =>
        {
            await semaphore.WaitAsync();
            try
            {
                await Task.Delay(10);
                Interlocked.Increment(ref completed);
            }
            finally
            {
                semaphore.Release();
            }
        });

        await Task.WhenAll(operations);
        return completed;
    }

    public static string BetterCpuBoundGuidance()
    {
        // Task.Run is not a magic scalability tool in server apps. Heavy CPU-bound
        // work should be isolated, measured, and often moved to a background queue
        // or worker service when it does not need to complete inside the request.
        return "Move heavy CPU-bound work to a measured background queue or worker service when appropriate.";
    }

    public static async Task RunAsync()
    {
        var requestItems = DemoData.CreateTasks(20);

        Console.WriteLine($"Questionable in-request CPU total: {QuestionableCpuWorkInsideRequest(requestItems):N0}");
        Console.WriteLine($"Better async I/O processed:        {await BetterAsyncIoWithBoundedConcurrencyAsync(requestItems)}");
        Console.WriteLine(BetterCpuBoundGuidance());
    }
}

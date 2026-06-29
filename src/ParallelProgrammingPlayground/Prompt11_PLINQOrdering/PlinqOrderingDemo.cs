using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Prompt11_PLINQOrdering;

public sealed record OrderingSamples(IReadOnlyList<int> Unordered, IReadOnlyList<int> Ordered, IReadOnlyList<int> ExplicitlyUnordered);

public static class PlinqOrderingDemo
{
    public static OrderingSamples CreateSamples(int taskCount = 100)
    {
        var tasks = DemoData.CreateTasks(taskCount);

        // Parallel queries may not preserve ordering by default.
        var unordered = tasks
            .AsParallel()
            .Where(static task => task.Priority >= 3)
            .Select(static task => task.Id)
            .Take(12)
            .ToList();

        // AsOrdered preserves source order but can reduce performance.
        var ordered = tasks
            .AsParallel()
            .AsOrdered()
            .Where(static task => task.Priority >= 3)
            .Select(static task => task.Id)
            .Take(12)
            .ToList();

        // AsUnordered allows more freedom when order is not a business requirement.
        var explicitlyUnordered = tasks
            .AsParallel()
            .AsOrdered()
            .Where(static task => task.Priority >= 3)
            .AsUnordered()
            .Select(static task => task.Id)
            .Take(12)
            .ToList();

        return new OrderingSamples(unordered, ordered, explicitlyUnordered);
    }

    public static void Run()
    {
        var samples = CreateSamples();

        // Only preserve order when the business requirement needs it. Correctness
        // matters more than speed.
        Console.WriteLine($"AsParallel sample:  {string.Join(", ", samples.Unordered)}");
        Console.WriteLine($"AsOrdered sample:   {string.Join(", ", samples.Ordered)}");
        Console.WriteLine($"AsUnordered sample: {string.Join(", ", samples.ExplicitlyUnordered)}");
    }
}

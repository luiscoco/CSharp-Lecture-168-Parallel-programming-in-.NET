using ParallelProgrammingPlayground.Prompt01_Playground;
using ParallelProgrammingPlayground.Prompt02_SequentialVsParallelFor;
using ParallelProgrammingPlayground.Prompt03_ParallelForEachReports;
using ParallelProgrammingPlayground.Prompt04_ParallelInvoke;
using ParallelProgrammingPlayground.Prompt05_ParallelOptions;
using ParallelProgrammingPlayground.Prompt06_ParallelForEachAsync;
using ParallelProgrammingPlayground.Prompt07_RaceConditions;
using ParallelProgrammingPlayground.Prompt08_ConcurrentCollections;
using ParallelProgrammingPlayground.Prompt09_ThreadLocalAggregation;
using ParallelProgrammingPlayground.Prompt10_PLINQ;
using ParallelProgrammingPlayground.Prompt11_PLINQOrdering;
using ParallelProgrammingPlayground.Prompt12_PLINQForAll;
using ParallelProgrammingPlayground.Prompt13_Cancellation;
using ParallelProgrammingPlayground.Prompt14_ExceptionHandling;
using ParallelProgrammingPlayground.Prompt15_Partitioning;
using ParallelProgrammingPlayground.Prompt16_Mistakes;
using ParallelProgrammingPlayground.Prompt17_Benchmarking;
using ParallelProgrammingPlayground.Prompt18_AspNetCoreWarning;

var demos = new (string Key, string Title, Func<Task> Run)[]
{
    ("1", "Parallel Programming Playground", RunSync(ParallelProgrammingPlaygroundDemo.Run)),
    ("2", "Sequential loop vs Parallel.For", RunSync(SequentialVsParallelForDemo.Run)),
    ("3", "Parallel.ForEach with task reports", RunSync(ParallelForEachReportsDemo.Run)),
    ("4", "Parallel.Invoke for independent actions", RunSync(ParallelInvokeDashboardDemo.Run)),
    ("5", "Control parallelism with ParallelOptions", RunSync(ParallelOptionsDemo.Run)),
    ("6", "Parallel.ForEachAsync with bounded concurrency", ParallelForEachAsyncDemo.RunAsync),
    ("7", "Race condition in parallel programming", RunSync(RaceConditionDemo.Run)),
    ("8", "Concurrent collections in parallel code", RunSync(ConcurrentCollectionsDemo.Run)),
    ("9", "Parallel aggregation with thread-local state", RunSync(ThreadLocalAggregationDemo.Run)),
    ("10", "PLINQ with AsParallel", RunSync(PlinqAsParallelDemo.Run)),
    ("11", "PLINQ ordering: AsOrdered and AsUnordered", RunSync(PlinqOrderingDemo.Run)),
    ("12", "PLINQ ForAll vs foreach", RunSync(PlinqForAllDemo.Run)),
    ("13", "Cancellation in parallel loops", CancellationDemo.RunAsync),
    ("14", "Exception handling in Parallel.ForEach", RunSync(ExceptionHandlingDemo.Run)),
    ("15", "Partitioning for advanced parallel work", RunSync(PartitioningDemo.Run)),
    ("16", "Parallel programming anti-patterns", RunSync(ParallelProgrammingMistakes.Run)),
    ("17", "Benchmarking parallel code carefully", RunSync(CarefulBenchmarkingDemo.Run)),
    ("18", "Parallel programming in ASP.NET Core warning", ParallelismInAspNetCoreWarning.RunAsync),
};

if (args.Length == 0 || args[0].Equals("list", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine("Parallel Programming Playground");
    Console.WriteLine("Run a single demo with: dotnet run --project src/ParallelProgrammingPlayground -- <number>");
    Console.WriteLine("Run all demos with:    dotnet run --project src/ParallelProgrammingPlayground -- all");
    Console.WriteLine();

    foreach (var demo in demos)
    {
        Console.WriteLine($"{demo.Key.PadLeft(2)} - {demo.Title}");
    }

    return;
}

if (args[0].Equals("all", StringComparison.OrdinalIgnoreCase))
{
    foreach (var demo in demos)
    {
        Console.WriteLine();
        Console.WriteLine($"===== Prompt {demo.Key}: {demo.Title} =====");
        await demo.Run();
    }

    return;
}

var selectedDemo = demos.FirstOrDefault(demo => demo.Key == args[0]);
if (selectedDemo.Run is null)
{
    Console.WriteLine($"Unknown demo '{args[0]}'. Use 'list' to see available demos.");
    return;
}

await selectedDemo.Run();

static Func<Task> RunSync(Action action)
{
    return () =>
    {
        action();
        return Task.CompletedTask;
    };
}

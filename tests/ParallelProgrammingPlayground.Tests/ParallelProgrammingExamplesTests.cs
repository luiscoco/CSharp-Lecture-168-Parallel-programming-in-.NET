using ParallelProgrammingPlayground.Prompt02_SequentialVsParallelFor;
using ParallelProgrammingPlayground.Prompt03_ParallelForEachReports;
using ParallelProgrammingPlayground.Prompt05_ParallelOptions;
using ParallelProgrammingPlayground.Prompt06_ParallelForEachAsync;
using ParallelProgrammingPlayground.Prompt07_RaceConditions;
using ParallelProgrammingPlayground.Prompt08_ConcurrentCollections;
using ParallelProgrammingPlayground.Prompt09_ThreadLocalAggregation;
using ParallelProgrammingPlayground.Prompt10_PLINQ;
using ParallelProgrammingPlayground.Prompt13_Cancellation;
using ParallelProgrammingPlayground.Prompt14_ExceptionHandling;
using ParallelProgrammingPlayground.Shared;

namespace ParallelProgrammingPlayground.Tests;

public class ParallelProgrammingExamplesTests
{
    [Fact]
    public void ParallelForProducesSameResultsAsSequentialCalculation()
    {
        var tasks = DemoData.CreateTasks(1_000);

        var sequential = SequentialVsParallelForDemo.CalculateWithForLoop(tasks);
        var parallel = SequentialVsParallelForDemo.CalculateWithParallelFor(tasks);

        Assert.Equal(sequential, parallel);
    }

    [Fact]
    public void ParallelForEachProducesExpectedNumberOfProcessedResults()
    {
        var reports = ParallelForEachReportsDemo.CreateReports(500);

        var results = ParallelForEachReportsDemo.ProcessInParallel(reports);

        Assert.Equal(reports.Count, results.Count);
        Assert.Equal(reports.Select(report => report.Id).Order(), results.Select(result => result.Id).Order());
    }

    [Fact]
    public void InterlockedCounterReachesExpectedCount()
    {
        var tasks = DemoData.CreateTasks(2_000);

        var count = RaceConditionDemo.CountWithInterlocked(tasks);

        Assert.Equal(tasks.Count, count);
    }

    [Fact]
    public void ConcurrentBagReceivesAllExpectedResults()
    {
        var tasks = DemoData.CreateTasks(1_000);

        var results = ConcurrentCollectionsDemo.CollectWithConcurrentBag(tasks);

        Assert.Equal(tasks.Count, results.Count);
        Assert.Equal(tasks.Select(task => task.Id).Order(), results.Select(result => result.TaskId).Order());
    }

    [Fact]
    public void ThreadLocalAggregationMatchesSequentialAggregation()
    {
        var tasks = DemoData.CreateTasks(10_000);

        var sequential = ThreadLocalAggregationDemo.CalculateSequentialTotal(tasks);
        var parallel = ThreadLocalAggregationDemo.CalculateThreadLocalParallelTotal(tasks);

        Assert.Equal(sequential, parallel, precision: 4);
    }

    [Fact]
    public void PlinqQueryProducesEquivalentLogicalResultsToSequentialLinq()
    {
        var tasks = DemoData.CreateTasks(2_000);

        var sequential = PlinqAsParallelDemo.RunSequentialQuery(tasks);
        var parallel = PlinqAsParallelDemo.RunParallelQuery(tasks);

        Assert.Equal(sequential, parallel);
    }

    [Fact]
    public void CancellationStopsLongRunningParallelOperation()
    {
        var result = CancellationDemo.RunParallelForEachCancellation(taskCount: 10_000, cancelAfterProcessed: 100);

        Assert.True(result.WasCanceled);
        Assert.InRange(result.ProcessedCount, 1, 9_999);
    }

    [Fact]
    public void PerItemExceptionCollectionCapturesInvalidRecords()
    {
        var tasks = ExceptionHandlingDemo.CreateTasksWithInvalidRecords(100);

        var result = ExceptionHandlingDemo.ProcessSafely(tasks);

        Assert.Equal(90, result.SuccessfulCount);
        Assert.Equal(10, result.FailedCount);
    }

    [Fact]
    public void MaxDegreeOfParallelismIsRespected()
    {
        var tasks = DemoData.CreateTasks(1_000);

        var result = ParallelOptionsDemo.RunWithMaxDegree(tasks, maxDegreeOfParallelism: 2);

        Assert.InRange(result.MaximumObservedConcurrency, 1, 2);
    }

    [Fact]
    public async Task ParallelForEachAsyncCanBeCancelled()
    {
        var result = await CancellationDemo.RunParallelForEachAsyncCancellation(itemCount: 200, cancelAfterProcessed: 12);

        Assert.True(result.WasCanceled);
        Assert.InRange(result.ProcessedCount, 1, 199);
    }

    [Fact]
    public async Task ParallelForEachAsyncUsesBoundedConcurrency()
    {
        var notifications = ParallelForEachAsyncDemo.CreateNotifications(20);

        var result = await ParallelForEachAsyncDemo.ProcessNotificationsAsync(notifications, CancellationToken.None);

        Assert.Equal(notifications.Count, result.ProcessedCount);
        Assert.InRange(result.MaximumObservedConcurrency, 1, 4);
    }
}

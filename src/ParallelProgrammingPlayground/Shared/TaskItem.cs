namespace ParallelProgrammingPlayground.Shared;

public sealed record TaskItem(
    int Id,
    string Title,
    int Priority,
    double EstimatedHours,
    bool IsCompleted);

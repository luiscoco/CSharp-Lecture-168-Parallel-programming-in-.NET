namespace ParallelProgrammingPlayground.Shared;

public static class TaskScoring
{
    public static int CalculateTaskScore(TaskItem task, int rounds = 80)
    {
        var score = task.Priority * 100
            + (int)(task.EstimatedHours * 10)
            + (task.IsCompleted ? -40 : 80);

        // This loop simulates CPU-bound work. There is no await here because the
        // work is computation, not waiting on I/O.
        for (var i = 0; i < rounds; i++)
        {
            score = Math.Abs((score * 31 + task.Id + i) % 1_000_003);
        }

        return score;
    }

    public static long SumScores(IEnumerable<TaskItem> tasks, int rounds = 80)
    {
        long total = 0;

        foreach (var task in tasks)
        {
            total += CalculateTaskScore(task, rounds);
        }

        return total;
    }
}

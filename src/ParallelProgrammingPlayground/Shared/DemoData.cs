namespace ParallelProgrammingPlayground.Shared;

public static class DemoData
{
    public static List<TaskItem> CreateTasks(int count)
    {
        var tasks = new List<TaskItem>(count);

        for (var i = 1; i <= count; i++)
        {
            tasks.Add(new TaskItem(
                Id: i,
                Title: $"Task {i}",
                Priority: (i % 5) + 1,
                EstimatedHours: 1 + (i % 12) * 0.5,
                IsCompleted: i % 4 == 0));
        }

        return tasks;
    }
}

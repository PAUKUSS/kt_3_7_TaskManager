using kt_3_7_TaskManager.Models;

namespace kt_3_7_TaskManager.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly List<TaskItem> _tasks;
    private int _nextId = 1;

    public InMemoryTaskRepository()
    {
        _tasks = new List<TaskItem>
        {
            new TaskItem
            {
                Id = _nextId++,
                Title = "Подготовить отчет",
                Description = "Собрать материалы и оформить итоговый отчет по проекту.",
                DueDate = DateTime.Today.AddDays(2),
                IsCompleted = false,
                Priority = TaskPriority.High
            },
            new TaskItem
            {
                Id = _nextId++,
                Title = "Позвонить заказчику",
                Description = "Уточнить замечания и сроки следующего этапа.",
                DueDate = DateTime.Today.AddDays(1),
                IsCompleted = false,
                Priority = TaskPriority.Medium
            },
            new TaskItem
            {
                Id = _nextId++,
                Title = "Проверить документацию",
                Description = "Перечитать требования и обновить список задач.",
                DueDate = DateTime.Today.AddDays(-1),
                IsCompleted = true,
                Priority = TaskPriority.Low
            }
        };
    }

    public Task<List<TaskItem>> GetAllTasksAsync()
    {
        List<TaskItem> result = _tasks
            .OrderBy(t => t.IsCompleted)
            .ThenBy(t => t.DueDate)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        TaskItem? task = _tasks.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(task);
    }

    public Task<int> SaveTaskAsync(TaskItem task)
    {
        if (task.Id == 0)
        {
            task.Id = _nextId++;
            _tasks.Add(task);
        }

        return Task.FromResult(task.Id);
    }

    public Task<int> DeleteTaskAsync(TaskItem task)
    {
        bool removed = _tasks.Remove(task);
        return Task.FromResult(removed ? 1 : 0);
    }
}
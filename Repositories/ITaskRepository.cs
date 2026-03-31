using kt_3_7_TaskManager.Models;

namespace kt_3_7_TaskManager.Repositories;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllTasksAsync();
    Task<TaskItem?> GetTaskByIdAsync(int id);
    Task<int> SaveTaskAsync(TaskItem task);
    Task<int> DeleteTaskAsync(TaskItem task);
}
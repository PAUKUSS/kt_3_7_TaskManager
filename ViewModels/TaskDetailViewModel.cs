using System.Collections.ObjectModel;
using kt_3_7_TaskManager.Commands;
using kt_3_7_TaskManager.Models;
using kt_3_7_TaskManager.Repositories;
using Microsoft.Maui.Controls;

namespace kt_3_7_TaskManager.ViewModels;

public class TaskDetailViewModel : BaseViewModel
{
    private readonly ITaskRepository _repository;
    private TaskItem _currentTask = new();

    public TaskItem CurrentTask
    {
        get => _currentTask;
        set
        {
            if (SetProperty(ref _currentTask, value))
            {
                OnPropertyChanged(nameof(CanDelete));
                OnPropertyChanged(nameof(PageTitle));
                OnPropertyChanged(nameof(SelectedPriority));
            }
        }
    }

    public bool CanDelete => CurrentTask.Id != 0;

    public string PageTitle => CurrentTask.Id == 0 ? "Новая задача" : "Детали задачи";

    public ObservableCollection<string> PriorityOptions { get; } = new()
    {
        "Low",
        "Medium",
        "High"
    };

    public string SelectedPriority
    {
        get => CurrentTask.Priority.ToString();
        set
        {
            if (Enum.TryParse(value, out TaskPriority priority))
            {
                CurrentTask.Priority = priority;
                OnPropertyChanged();
            }
        }
    }

    public AsyncRelayCommand SaveCommand { get; }
    public AsyncRelayCommand DeleteCommand { get; }
    public AsyncRelayCommand ToggleStatusCommand { get; }
    public AsyncRelayCommand BackCommand { get; }

    public TaskDetailViewModel(ITaskRepository repository)
    {
        _repository = repository;
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync);
        ToggleStatusCommand = new AsyncRelayCommand(ToggleStatusAsync);
        BackCommand = new AsyncRelayCommand(BackAsync);
    }

    public async Task LoadTaskAsync(int taskId)
    {
        if (taskId <= 0)
        {
            CurrentTask = new TaskItem
            {
                DueDate = DateTime.Today.AddDays(1),
                Priority = TaskPriority.Medium,
                IsCompleted = false
            };

            return;
        }

        TaskItem? task = await _repository.GetTaskByIdAsync(taskId);

        CurrentTask = task ?? new TaskItem
        {
            DueDate = DateTime.Today.AddDays(1),
            Priority = TaskPriority.Medium,
            IsCompleted = false
        };
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentTask.Title))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Введите название задачи.", "OK");
            return;
        }

        await _repository.SaveTaskAsync(CurrentTask);
        await Shell.Current.GoToAsync("..");
    }

    private async Task DeleteAsync()
    {
        if (CurrentTask.Id == 0)
            return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Удаление",
            "Удалить задачу?",
            "Да",
            "Нет");

        if (!confirm)
            return;

        await _repository.DeleteTaskAsync(CurrentTask);
        await Shell.Current.GoToAsync("..");
    }

    private Task ToggleStatusAsync()
    {
        CurrentTask.IsCompleted = !CurrentTask.IsCompleted;
        return Task.CompletedTask;
    }

    private async Task BackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
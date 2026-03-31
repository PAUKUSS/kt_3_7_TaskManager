using System.Collections.ObjectModel;
using kt_3_7_TaskManager.Commands;
using kt_3_7_TaskManager.Models;
using kt_3_7_TaskManager.Pages;
using kt_3_7_TaskManager.Repositories;
using Microsoft.Maui.Controls;

namespace kt_3_7_TaskManager.ViewModels;

public class TaskListViewModel : BaseViewModel
{
    private readonly ITaskRepository _repository;
    private readonly List<TaskItem> _allTasks = new();

    private string _searchText = string.Empty;
    private string _selectedStatusFilter = "Все";
    private TaskItem? _selectedTask;

    public ObservableCollection<TaskItem> Tasks { get; } = new();

    public ObservableCollection<string> StatusFilters { get; } = new()
    {
        "Все",
        "Активные",
        "Выполненные"
    };

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilter();
            }
        }
    }

    public string SelectedStatusFilter
    {
        get => _selectedStatusFilter;
        set
        {
            if (SetProperty(ref _selectedStatusFilter, value))
            {
                ApplyFilter();
            }
        }
    }

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set
        {
            if (SetProperty(ref _selectedTask, value) && value is not null)
            {
                SelectTaskCommand.Execute(value);
                _selectedTask = null;
                OnPropertyChanged();
            }
        }
    }

    public AsyncRelayCommand LoadTasksCommand { get; }
    public AsyncRelayCommand AddTaskCommand { get; }
    public AsyncRelayCommand<TaskItem> SelectTaskCommand { get; }

    public TaskListViewModel(ITaskRepository repository)
    {
        _repository = repository;
        Title = "Список задач";

        LoadTasksCommand = new AsyncRelayCommand(LoadTasksAsync);
        AddTaskCommand = new AsyncRelayCommand(AddTaskAsync);
        SelectTaskCommand = new AsyncRelayCommand<TaskItem>(SelectTaskAsync);
    }

    private async Task LoadTasksAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            List<TaskItem> items = await _repository.GetAllTasksAsync();

            _allTasks.Clear();
            _allTasks.AddRange(items);

            ApplyFilter();
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<TaskItem> filtered = _allTasks;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            string search = SearchText.Trim().ToLowerInvariant();

            filtered = filtered.Where(t =>
                t.Title.ToLowerInvariant().Contains(search) ||
                t.Description.ToLowerInvariant().Contains(search));
        }

        filtered = SelectedStatusFilter switch
        {
            "Активные" => filtered.Where(t => !t.IsCompleted),
            "Выполненные" => filtered.Where(t => t.IsCompleted),
            _ => filtered
        };

        Tasks.Clear();

        foreach (TaskItem task in filtered)
        {
            Tasks.Add(task);
        }
    }

    private async Task AddTaskAsync()
    {
        await Shell.Current.GoToAsync($"{nameof(TaskDetailPage)}?taskId=0");
    }

    private async Task SelectTaskAsync(TaskItem? task)
    {
        if (task is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(TaskDetailPage)}?taskId={task.Id}");
    }
}
using kt_3_7_TaskManager.Services;
using kt_3_7_TaskManager.ViewModels;
using Microsoft.Maui.Controls;

namespace kt_3_7_TaskManager.Pages;

public partial class TaskDetailPage : ContentPage, IQueryAttributable
{
    private TaskDetailViewModel ViewModel => (TaskDetailViewModel)BindingContext;

    public TaskDetailPage()
    {
        InitializeComponent();
        BindingContext = ServiceHelper.GetService<TaskDetailViewModel>();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        int taskId = 0;

        if (query.TryGetValue("taskId", out object? taskIdValue))
            int.TryParse(taskIdValue?.ToString(), out taskId);

        _ = ViewModel.LoadTaskAsync(taskId);
    }
}
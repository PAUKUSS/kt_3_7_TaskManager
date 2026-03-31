using kt_3_7_TaskManager.Services;
using kt_3_7_TaskManager.ViewModels;
using Microsoft.Maui.Controls;

namespace kt_3_7_TaskManager.Pages;

public partial class TaskListPage : ContentPage
{
    private TaskListViewModel ViewModel => (TaskListViewModel)BindingContext;

    public TaskListPage()
    {
        InitializeComponent();
        BindingContext = ServiceHelper.GetService<TaskListViewModel>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!ViewModel.IsBusy)
            ViewModel.LoadTasksCommand.Execute(null);
    }
}
using kt_3_7_TaskManager.Pages;
using Microsoft.Maui.Controls;

namespace kt_3_7_TaskManager;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(TaskDetailPage), typeof(TaskDetailPage));
    }
}
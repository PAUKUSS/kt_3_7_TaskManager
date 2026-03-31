using Microsoft.Maui.Controls;

namespace kt_3_7_TaskManager;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
    }
}
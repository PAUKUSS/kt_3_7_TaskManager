using kt_3_7_TaskManager.Repositories;
using kt_3_7_TaskManager.Services;
using kt_3_7_TaskManager.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace kt_3_7_TaskManager;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

        builder.Services.AddSingleton<TaskListViewModel>();
        builder.Services.AddTransient<TaskDetailViewModel>();

        MauiApp app = builder.Build();

        ServiceHelper.Initialize(app.Services);

        return app;
    }
}
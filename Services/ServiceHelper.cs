using Microsoft.Extensions.DependencyInjection;

namespace kt_3_7_TaskManager.Services;

public static class ServiceHelper
{
    public static IServiceProvider? Services { get; private set; }

    public static void Initialize(IServiceProvider services)
    {
        Services = services ?? throw new ArgumentNullException(nameof(services));
    }

    public static T GetService<T>() where T : notnull
    {
        if (Services is null)
            throw new InvalidOperationException(
                "DI-контейнер не инициализирован. Проверь MauiProgram.CreateMauiApp().");

        return Services.GetRequiredService<T>();
    }
}
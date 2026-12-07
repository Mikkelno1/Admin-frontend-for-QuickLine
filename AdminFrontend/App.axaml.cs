using System;
using AdminFrontend.Interfaces;
using AdminFrontend.Services;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using AdminFrontend.ViewModels;
using AdminFrontend.Views;
using Avalonia.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace AdminFrontend;

public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; set; }
    
    public override void Initialize()
    {
        ServiceProvider = ConfigureServices();
        
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            
            var mainViewModel = ServiceProvider.GetRequiredService<MainViewModel>();

            //Setting the start page to LoginView
            mainViewModel.CurrentPage = ServiceProvider.GetRequiredService<AdminLoginViewModel>();
            
            //Creating MainWindow and sets mainViewModel as its datacontext
            desktop.MainWindow = new MainView
            {
                DataContext = mainViewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<AdminViewModel>();
        services.AddSingleton<MainViewModel>();
        
        services.AddTransient<AdminLoginViewModel>();

        return services.BuildServiceProvider();
    }
}
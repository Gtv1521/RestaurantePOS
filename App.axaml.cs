using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Platform;
using Avalonia.Styling;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using MiComanderaApp.Core.Domain.Interfaces;
using MiComanderaApp.Interfaces;
using MiComanderaApp.Presentation.Services;
using MiComanderaApp.ViewModels;
using MiComanderaApp.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MiComanderaApp;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {

        try
        {

            var configBuilder = new ConfigurationBuilder();

            if (OperatingSystem.IsAndroid())
            {
                var uri = new Uri("avares://MiComanderaApp/appsettings.json");

                using var assetStream = AssetLoader.Open(uri);

                var memoryStream = new MemoryStream();
                assetStream.CopyTo(memoryStream);

                memoryStream.Position = 0;

                configBuilder.AddJsonStream(memoryStream);
            }
            else
            {
                // Código para escritorio
                configBuilder.SetBasePath(Directory.GetCurrentDirectory())
                             .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            }

            var configuration = configBuilder.Build();

            var services = new ServiceCollection();

            services.AddMiComanderaServices(configuration);

            var serviceProvider = services.BuildServiceProvider();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {

                var vm = serviceProvider.GetRequiredService<MainWindowViewModel>();
                var window = new MainWindow { DataContext = vm };

                // Registrar la ventana en el proveedor (si lo usas)
                var windowProvider = serviceProvider.GetRequiredService<IWindowProvider>();
                windowProvider.MainWindow = window;

                desktop.MainWindow = window;
            }
            else if (ApplicationLifetime is IActivityApplicationLifetime singleViewFactoryApplicationLifetime)
            {
                singleViewFactoryApplicationLifetime.MainViewFactory = () =>
                {
                    var view = new MainView();
                    view.DataContext = serviceProvider.GetRequiredService<MainWindowViewModel>();
                    return view;
                };

            }
            else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
            {
                singleViewPlatform.MainView = new MainWindow
                {
                    DataContext = new MainWindow()
                };
            }

            base.OnFrameworkInitializationCompleted();

        }
        catch (Exception ex)
        {
            Console.WriteLine(">>> !!! ERROR EN FRAMEWORK INIT !!!");
            Console.WriteLine(ex);
            throw;
        }
    }
}
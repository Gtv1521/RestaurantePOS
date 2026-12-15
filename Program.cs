using Avalonia;
using System;
using Avalonia.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MiComanderaApp.ViewModels;
using MiComanderaApp.ViewModels.Orders;
using MiComanderaApp.Interfaces;
using MiComanderaApp.Services.Routing;
using MiComanderaApp.Models;
using System.Net.Http;
using Microsoft.Extensions.Configuration;
using System.IO;
using MiComanderaApp.ViewModels.Mesas;
using MiComanderaApp.Services.Factorys;
using MiComanderaApp.ViewModels.Components;
using MiComanderaApp.Views.Routes;
using MiComanderaApp.ViewModels.Routes;
using MiComanderaApp.ViewModels.Components.Admin;
using MiComanderaApp.ViewModels.Components.Products;
using MiComanderaApp.Infrastructure.Api;
using MiComanderaApp.Core.Infrastructure.SignalR;
using LiveChartsCore.Drawing.Segments;
using MiComanderaApp.Core.Infrastructure.SignalR.Events;
using MiComanderaApp.Core.Domain.Interfaces;
using MiComanderaApp.Core.Application.UseCases.Session;
using MiComanderaApp.Core.Application.UseCases.Catalogo;
using MiComanderaApp.Core.Infrastructure.Api;
using MiComanderaApp.Core.Application.Request;
using MiComanderaApp.Core.Domain.Models;
using System.Net;
using Microsoft.Extensions.Options;
using MiComanderaApp.Presentation.States;
using MiComanderaApp.Views;
using MiComanderaApp.Services;
using MiComanderaApp.Core.Application.UseCases.Product;
using MiComanderaApp.Core.Application.UseCases.Table;
using MiComanderaApp.Presentation.Messages;
using CommunityToolkit.Mvvm.Messaging;
using MiComanderaApp.Core.Application.UseCases.Observacion;
using MiComanderaApp.Core.Application.UseCases.Inventario;
using MiComanderaApp.Core.Application.UseCases.Print;
using MiComanderaApp.Presentation.Views.Dialogs.Modals;
using MiComanderaApp.ViewModels.Dialogs.Modals;
using MiComanderaApp.Views.Dialogs.Modals;
using MiComanderaApp.Presentation.Services;
using MiComanderaApp.Core.Application.UseCases.Venta;
using MiComanderaApp.Core.Application.UseCases.Termino;
using MiComanderaApp.Core.Application.UseCases.Acompanamiento;
using RestaurantePOS.Core.Application.UseCases.Receta;
using RestaurantePOS.Core.Domain.Models;
using RestaurantePOS.Core.Application.UseCases.Ingrediente;
using MiComanderaApp.Presentation.Views.Components.Admin;
using MiComanderaApp.Presentation.ViewModels.Components.Admin;
using MiComanderaApp.Core.Application.UseCases.User;
using MiComanderaApp.Request;
using MiComanderaApp.Presentation.Views.Components.Generales;
using MiComanderaApp.ViewModels.Components.Configuracion;
using MiComanderaApp.Core.Application.UseCases.Configuracion;
using MiComanderaApp.Core.Application.Services;
using MiComanderaApp.Core.Application.UseCases.Estadisticas;
using ReactiveUI.Avalonia;

namespace MiComanderaApp;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    // public static IHost? AppHost { get; private set; }

    // [STAThread]
    // public static void Main(string[] args)
    // {
    //     // 1. Inicializamos el Host de .NET y registramos todos los servicios
    //     AppHost = Host.CreateDefaultBuilder(args)
    //         .ConfigureAppConfiguration((context, config) =>
    //         {
    //             // Aseguramos que lea el archivo appsettings.json en la raíz
    //             config.SetBasePath(Directory.GetCurrentDirectory());
    //             config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    //         })
    //         .ConfigureServices((hostContext, services) =>
    //         {

    //             services.AddSingleton<CookieContainer>();


    //         })
    //         .Build();

    //     // 2. Encendemos el Host en segundo plano
    //     AppHost.Start();

    //     // 3. Arrancamos Avalonia normalmente como lo tenías originalmente
    //     BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    // }

    // public static AppBuilder BuildAvaloniaApp()
    // {

    //     return AppBuilder.Configure<App>()
    //     .UsePlatformDetect()
    //     .LogToTrace();
    // }


    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}

using System;
using System.Diagnostics;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using MiComanderaApp.Core.Infrastructure.SignalR;
using MiComanderaApp.Core.Infrastructure.SignalR.Events;
using MiComanderaApp.Interfaces;
using MiComanderaApp.Presentation.Services;
using MiComanderaApp.ViewModels.Orders;
using Microsoft.Extensions.DependencyInjection;

namespace MiComanderaApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public INavigationService Navigation { get; }
    public LoadingState Loading { get; }
    private readonly SignalRService _signalR;
    private readonly SignalREventRegistry _registrar;

    public MainWindowViewModel(INavigationService navigationService, SignalRService signalR, SignalREventRegistry registrar, LoadingState loading)
    {
        Navigation = navigationService;
        Loading = loading;
        _registrar = registrar;
        _signalR = signalR;
        _ = Initialize();
    }

    private async Task Initialize()
    {
        Loading.Show("Conectando con el servidor...");
        try
        {
            _registrar.RegisterAll(_signalR);
            Navigation.NavigateTo<LoginViewModel>();
            await _signalR.ConnectAsync();
            Loading.Hide();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"SignalR connect failed: {ex}");
        }

    }
}

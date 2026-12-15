using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace MiComanderaApp.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // Obtener el TopLevel de la vista actual
        var topLevel = TopLevel.GetTopLevel(this);
        var insetsManager = topLevel?.InsetsManager;

        if (insetsManager != null)
        {
            // Oculta las barras del sistema (estado y navegación)
            insetsManager.IsSystemBarVisible = false;
        }
    }
}
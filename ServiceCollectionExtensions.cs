using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using MiComanderaApp.Core.Application.Request;
using MiComanderaApp.Core.Application.Services;
using MiComanderaApp.Core.Application.UseCases.Acompanamiento;
using MiComanderaApp.Core.Application.UseCases.Catalogo;
using MiComanderaApp.Core.Application.UseCases.Configuracion;
using MiComanderaApp.Core.Application.UseCases.Estadisticas;
using MiComanderaApp.Core.Application.UseCases.Inventario;
using MiComanderaApp.Core.Application.UseCases.Observacion;
using MiComanderaApp.Core.Application.UseCases.Print;
using MiComanderaApp.Core.Application.UseCases.Product;
using MiComanderaApp.Core.Application.UseCases.Session;
using MiComanderaApp.Core.Application.UseCases.Table;
using MiComanderaApp.Core.Application.UseCases.Termino;
using MiComanderaApp.Core.Application.UseCases.User;
using MiComanderaApp.Core.Application.UseCases.Venta;
using MiComanderaApp.Core.Domain.Interfaces;
using MiComanderaApp.Core.Domain.Models;
using MiComanderaApp.Core.Infrastructure.Api;
using MiComanderaApp.Core.Infrastructure.SignalR;
using MiComanderaApp.Core.Infrastructure.SignalR.Events;
using MiComanderaApp.Infrastructure.Api;
using MiComanderaApp.Interfaces;
using MiComanderaApp.Models;
using MiComanderaApp.Presentation.Services;
using MiComanderaApp.Presentation.States;
using MiComanderaApp.Presentation.ViewModels.Components.Admin;
using MiComanderaApp.Presentation.Views.Components.Admin;
using MiComanderaApp.Presentation.Views.Components.Generales;
using MiComanderaApp.Presentation.Views.Dialogs.Modals;
using MiComanderaApp.Request;
using MiComanderaApp.Services.Factorys;
using MiComanderaApp.Services.Routing;
using MiComanderaApp.ViewModels;
using MiComanderaApp.ViewModels.Components;
using MiComanderaApp.ViewModels.Components.Admin;
using MiComanderaApp.ViewModels.Components.Configuracion;
using MiComanderaApp.ViewModels.Components.Products;
using MiComanderaApp.ViewModels.Dialogs.Modals;
using MiComanderaApp.ViewModels.Mesas;
using MiComanderaApp.ViewModels.Orders;
using MiComanderaApp.ViewModels.Routes;
using MiComanderaApp.Views;
using MiComanderaApp.Views.Dialogs.Modals;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using RestaurantePOS.Core.Application.UseCases.Ingrediente;
using RestaurantePOS.Core.Application.UseCases.Receta;

namespace MiComanderaApp
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMiComanderaServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Pega aquí TODO el contenido de tu ConfigureServices actual
            services.AddSingleton<CookieContainer>();

            services.AddHttpClient("MiComanderaApi", (sp, client) =>
                {
                    var settings = sp.GetRequiredService<IOptions<ApiSettings>>().Value;
                    client.BaseAddress = new Uri(settings.BaseUrl);
                })
                .ConfigurePrimaryHttpMessageHandler(sp =>
                {
                    // Todos los servicios compartirán este mismo frasco de cookies
                    var cookies = sp.GetRequiredService<CookieContainer>();

                    return new HttpClientHandler
                    {
                        CookieContainer = cookies,
                        UseCookies = true,
                        // Si usas HTTP local o certificados de prueba en Arch Linux, esto evita que se bloquee:
                        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
                    };
                });

            services.AddSingleton<IViewModelFactory, ViewModelFactory>();
            services.Configure<ApiSettings>(configuration.GetSection("ApiSettings"));
            services.AddSingleton<Func<Type, ViewModelBase>>(provider =>
                type => (ViewModelBase)provider.GetRequiredService(type));


            services.AddSingleton<IWindowProvider, WindowProvider>();
            services.AddSingleton<LoadingState>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IFocusService, FocusService>();

            // 🖥️ 2. Ventana principal
            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<LoginViewModel>();
            services.AddSingleton<EstadisticasRepository>();
            services.AddSingleton<AdminDashboardViewModel>();

            services.AddTransient<TablesViewModel>();
            services.AddTransient<InventarioViewModel>();
            services.AddTransient<TableViewModel>();
            services.AddTransient<NewOrderViewModel>();
            services.AddTransient<DataTableViewModel>();
            services.AddTransient<ActiveTablesComponentViewModel>();
            services.AddTransient<AllTablesComponentViewModel>();
            services.AddTransient<EstadisticasComponentViewModel>();
            services.AddTransient<MenuComponentViewModel>();
            services.AddTransient<ProductViewModel>();
            services.AddTransient<CantidadPaxViewModel>();
            services.AddTransient<UsuariosViewModel>();
            services.AddTransient<UserViewModel>();
            services.AddTransient<TecladoComponentViewModel>();
            services.AddTransient<InventarioComponentViewModel>();
            services.AddTransient<ReportesInventarioViewModel>();
            services.AddTransient<AjustarStockDialogViewModel>();
            services.AddTransient<ConfirmDialogViewModel>();
            services.AddTransient<AutorizacionPinDialogViewModel>();
            services.AddTransient<ReportesComponentViewModel>();

            services.AddTransient<ConfiguracionViewModel>();
            services.AddTransient<GeneralSettingsComponentViewModel>();
            services.AddTransient<PrintersComponentViewModel>();

            // modal
            services.AddTransient<NewUserModalViewModel>();

            // global states
            services.AddScoped<TableState>();

            // 🖥️ 3. Servicios
            services.AddSingleton<HttpClient>();
            services.AddScoped<ISession<SessionModel>, SessionService>();
            services.AddScoped<IMultipleCrud<CatalogoModel, CatalogoRequest>, CatalogoRepository>();
            services.AddScoped<IMultipleCrud<ProductoModel, ProductoRequest>, ProductoRepository>();
            services.AddScoped<TerminoRepository>();
            services.AddScoped<AcompanamientoRepository>();
            services.AddScoped<IMultipleCrud<IngredienteModel, IngredienteRequest>, IngredienteRepository>(); services.AddScoped<IGetList<ProductoModel>, ProductoRepository>();
            services.AddScoped<IMultipleCrud<TableModel, TableRequest>, TablesRepository>();
            services.AddScoped<IOptionsMesas<VentaModel>, TablesRepository>();
            services.AddScoped<IGetOpens<VentaModel>, TablesRepository>();
            services.AddScoped<IMultipleCrud<ObservacionModel, ObservacionRequest>, ObservacionRepository>();
            services.AddScoped<IOptionVenta, VentaRepository>();
            services.AddScoped<IRecetaRepository, RecetaRepository>();
            services.AddScoped<IMultipleCrud<UsuarioModel, UserRequest>, UserRepository>();
            services.AddScoped<IEstadisticas, EstadisticasRepository>();


            // usescases 
            services.AddScoped<GetSessionSave>();
            services.AddScoped<GetAllCatalogoUseCase>();
            services.AddScoped<CreateCatalogoUseCase>();
            services.AddScoped<DeleteCatalogoUseCase>();
            services.AddScoped<GetCatalogoXIdProdUseCase>();
            services.AddScoped<GetAllTablesUseCase>();

            services.AddScoped<GetAllProductUseCase>();
            services.AddScoped<UpdateProductUseCase>();
            services.AddScoped<GetAllAcompanamientosUseCase>();
            services.AddScoped<CreateAcompanamientoUseCase>();
            services.AddScoped<DeleteAcompanamientoUseCase>();
            services.AddScoped<GetAllTerminosUseCase>();
            services.AddScoped<CreateTerminoUseCase>();
            services.AddScoped<DeleteTerminoUseCase>();
            services.AddScoped<InsertProductUseCase>();
            services.AddScoped<DeleteProductUseCase>();
            services.AddScoped<GetEstadisticasUseCase>();
            services.AddScoped<GetMasVendidoUseCase>();
            services.AddScoped<GetMenosVendidosUseCase>();

            services.AddScoped<OcuparTableUseCase>();
            services.AddScoped<GetTablesOpenUseCase>();
            services.AddScoped<GetAllIngredientesUseCase>();
            services.AddScoped<GetAllObservacionUseCase>();
            services.AddScoped<CreateObservacionUseCase>();
            services.AddScoped<DeleteObservacionUseCase>();
            services.AddScoped<UpdatePaxUseCase>();
            services.AddScoped<CrearComandaUseCase>();
            services.AddScoped<ComandaRepository>();
            services.AddScoped<GetAllRecetasUseCase>();
            services.AddScoped<CreateIngredienteUseCase>();
            services.AddScoped<EditIngredienteUseCase>();
            services.AddScoped<DeleteIngredienteUseCase>();
            services.AddScoped<CreateRecetaUseCase>();
            services.AddScoped<UpdateRecetaUseCase>();
            services.AddScoped<DeleteRecetaUseCase>();
            services.AddScoped<AllUserUseCase>();
            services.AddScoped<CreateUserUseCase>();
            services.AddScoped<GetVentasActivasUseCase>();
            services.AddScoped<GetVentaDetalleUseCase>();
            services.AddScoped<ActualizarClienteUseCase>();
            services.AddScoped<CerrarVentaUseCase>();
            services.AddScoped<ImpresoraRepository>();
            services.AddScoped<GetImpresorasUseCase>();
            services.AddScoped<CreateImpresoraUseCase>();
            services.AddScoped<UpdateImpresoraUseCase>();
            services.AddScoped<DeleteImpresoraUseCase>();
            services.AddScoped<DiscoverImpresorasUseCase>();
            services.AddScoped<RegisterDiscoveredImpresoraUseCase>();
            services.AddScoped<ImprimirDocumentoUseCase>();
            services.AddSingleton<GeneralSettingsRepository>();
            services.AddScoped<GetGeneralSettingsUseCase>();
            services.AddScoped<UpdateGeneralSettingsUseCase>();
            services.AddSingleton<GeneralSettingsStore>();
            services.AddScoped<StockRepository>();
            services.AddScoped<AjustarStockUseCase>();
            services.AddScoped<InventarioRepository>();
            services.AddScoped<GetReporteInventarioUseCase>();

            // signalR
            services.AddSingleton<SignalRService>();
            services.AddSingleton<SignalREventRegistry>();
            services.AddSingleton<ProductEvents>();
            services.AddSingleton<OrderEvents>();
            services.AddSingleton<TablesEvents>();
            services.AddSingleton<AvailabilityEvents>();

            // Mapeo de interfaz → concreto (misma instancia)
            services.AddSingleton<ISignalREventHandler>(sp => sp.GetRequiredService<ProductEvents>());
            services.AddSingleton<ISignalREventHandler>(sp => sp.GetRequiredService<OrderEvents>());
            services.AddSingleton<ISignalREventHandler>(sp => sp.GetRequiredService<TablesEvents>());
            services.AddSingleton<ISignalREventHandler>(sp => sp.GetRequiredService<AvailabilityEvents>());


            services.AddSingleton<MainWindow>();
            services.AddTransient<MainContentViewModel>();
            services.AddTransient<CreateProductViewModel>();
            services.AddTransient<CreateProduct>();
            services.AddTransient<CreateIngredienteDialogViewModel>();
            services.AddTransient<CreateIngrediente>();
            services.AddTransient<CreateUser>();
            services.AddTransient<CreateUserViewModel>();
            services.AddTransient<EditIngrediente>();
            services.AddTransient<RecipeEditorView>();
            services.AddTransient<SelectProductForRecipeView>();
            services.AddTransient<TerminosCatalogoView>();
            services.AddTransient<AcompanamientosCatalogoView>();
            services.AddTransient<CategoriasCatalogoView>();
            services.AddTransient<ObservacionesCatalogoView>();
            services.AddSingleton<IDialogService, DialogService>();


            // messager
            services.AddSingleton<IMessenger, WeakReferenceMessenger>();
            // ... y el resto de registros ...

            return services;
        }
    }
}
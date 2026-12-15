using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MiComanderaApp.Core.Application.UseCases.Estadisticas;
using MiComanderaApp.Core.Domain.Models;
using MiComanderaApp.Core.Infrastructure.Api;
using MiComanderaApp.Models;
using MiComanderaApp.ViewModels;
using SkiaSharp;

namespace MiComanderaApp.ViewModels.Components.Admin;

public partial class EstadisticasComponentViewModel : ViewModelBase
{
    private readonly GetEstadisticasUseCase _getEstadisticasUseCase;
    private readonly GetMasVendidoUseCase _getMasVendidoUseCase;
    private readonly GetMenosVendidosUseCase _getMenosVendidosUseCase;

    [ObservableProperty]
    public ISeries[]? _monthlySeries;
    [ObservableProperty]
    public ISeries[]? _trimestreSeries;
    [ObservableProperty]
    public ISeries[]? _anualSeries;
    [ObservableProperty]
    public List<SalesCardModel>? _salesCards;
    [ObservableProperty]
    public List<WaiterPerformanceModel>? _waitersPerformance;
    [ObservableProperty]
    public List<ProductoEstadistica>? _productosMasVendidos;
    [ObservableProperty]
    public List<ProductoEstadistica>? _productosMenosVendidos;

    [ObservableProperty]
    public EstadisticasDto? _dataEstadisticas;

    public EstadisticasComponentViewModel(
        GetEstadisticasUseCase getEstadisticasUseCase,
        GetMasVendidoUseCase getMasVendidoUseCase,
        GetMenosVendidosUseCase getMenosVendidosUseCase
    )
    {
        _getEstadisticasUseCase = getEstadisticasUseCase;
        _getMasVendidoUseCase = getMasVendidoUseCase;
        _getMenosVendidosUseCase = getMenosVendidosUseCase;
        _ = LoadEstadisticasAsync();
    }


    public async Task LoadEstadisticasAsync()
    {
        await LoadGraficos(); // primero los graficos
        await LoadTops(); // luego los tops
    }

    // private async Task LoadGraficos()
    // {
    //     DataEstadisticas = await _getEstadisticasUseCase.ExecuteAsync();

    //     MonthlySeries = new ISeries[]
    //     {
    //         new LineSeries<decimal>
    //         {
    //             Values = DataEstadisticas?.VentasMensuales?.Grafico,
    //             GeometrySize = 0,
    //             Stroke = new SolidColorPaint(SKColor.Parse("#5cb334")) { StrokeThickness = 2 },
    //             Fill = new LinearGradientPaint(
    //                 new SKColor[] { SKColor.Parse("#465e6dc8"), SKColors.Transparent },
    //                 new SKPoint(0.5f, 0),
    //                 new SKPoint(0.5f, 1))
    //     }};

    //     TrimestreSeries = new ISeries[]
    //     {
    //         new LineSeries<decimal>
    //         {
    //             Values = DataEstadisticas?.VentasTrimestrales?.Grafico,
    //             GeometrySize = 0,
    //             Stroke = new SolidColorPaint(SKColor.Parse("#2831e0")) { StrokeThickness = 2 },
    //             Fill = new LinearGradientPaint(
    //                 new SKColor[] { SKColor.Parse("#465e6dc8"), SKColors.Transparent },
    //                 new SKPoint(0.5f, 0),
    //                 new SKPoint(0.5f, 1))
    //     }};

    //     AnualSeries = new ISeries[]
    //     {
    //         new LineSeries<decimal>
    //         {
    //             Values = DataEstadisticas?.VentasAnuales?.Grafico,
    //             GeometrySize = 0,
    //             Stroke = new SolidColorPaint(SKColor.Parse("#28e08a")) { StrokeThickness = 2 },
    //             Fill = new LinearGradientPaint(
    //                 new SKColor[] { SKColor.Parse("#465e6dc8"), SKColors.Transparent },
    //                 new SKPoint(0.5f, 0),
    //                 new SKPoint(0.5f, 1))
    //     }};

    //     SalesCards = new List<SalesCardModel>
    //     {
    //         new() {
    //             Title = "VENTAS MENSUALES",
    //             Amount = @$"S/  {DataEstadisticas?.VentasMensuales?.TotalVentas ?? 0}",
    //             PercentageText = @$"+{DataEstadisticas?.VentasMensuales?.Rendimiento ?? 0}% vs período anterior",
    //             ChartSeries = MonthlySeries! // Tu configuración existente de LiveCharts
    //         },
    //         new() {
    //             Title = "VENTAS TRIMESTRALES",
    //             Amount = @$"S/  {DataEstadisticas?.VentasTrimestrales?.TotalVentas ?? 0}",
    //             PercentageText = @$"+{DataEstadisticas?.VentasTrimestrales?.Rendimiento ?? 0}% vs período anterior",
    //             ChartSeries = TrimestreSeries!
    //         },
    //         new() {
    //             Title = "VENTAS ANUALES",
    //             Amount = @$"S/  {DataEstadisticas?.VentasAnuales?.TotalVentas ?? 0}",
    //             PercentageText = @$"+{DataEstadisticas?.VentasAnuales?.Rendimiento ?? 0}% vs período anterior",
    //             ChartSeries = AnualSeries!
    //         }
    //     };

    //     // WaitersPerformance
    //     WaitersPerformance = DataEstadisticas?.RendimientoMeseros?.Select(m => new WaiterPerformanceModel
    //     {
    //         Name = m.nombre,
    //         Percentage = m.rendimiento,
    //     }).ToList();
    // }



    private async Task LoadGraficos()
    {
        try
        {
            DataEstadisticas = await _getEstadisticasUseCase.ExecuteAsync();
        }
        catch (System.Exception ex)
        {

            System.Console.WriteLine($"Error al cargar estadísticas: {ex.Message}");
            throw;
        }

        // 1. Crear las series de forma reutilizable
        MonthlySeries = CreateSeries(DataEstadisticas?.VentasMensuales?.Grafico, "#5cb334");
        TrimestreSeries = CreateSeries(DataEstadisticas?.VentasTrimestrales?.Grafico, "#2831e0");
        AnualSeries = CreateSeries(DataEstadisticas?.VentasAnuales?.Grafico, "#28e08a");

        // 2. Crear las tarjetas de forma reutilizable
        SalesCards = new List<SalesCardModel>
    {
        CreateCard("VENTAS MENSUALES",    DataEstadisticas?.VentasMensuales,    MonthlySeries),
        CreateCard("VENTAS TRIMESTRALES", DataEstadisticas?.VentasTrimestrales, TrimestreSeries),
        CreateCard("VENTAS ANUALES",      DataEstadisticas?.VentasAnuales,      AnualSeries),
    };

        // 3. Rendimiento de meseros (con null-conditional seguro)
        WaitersPerformance = DataEstadisticas?.RendimientoMeseros?
            .Select(m => new WaiterPerformanceModel
            {
                Name = m.nombre,
                Percentage = m.rendimiento,
            })
            .ToList() ?? new List<WaiterPerformanceModel>();
    }

    private static ISeries[] CreateSeries(IEnumerable<decimal>? values, string colorHex)
    {
        var color = SKColor.Parse(colorHex);
        var gradientStart = SKColor.Parse("#465e6dc8");

        return new ISeries[]
        {
        new LineSeries<decimal>
        {
            Values = values?.ToList() ?? new List<decimal>(),
            GeometrySize = 0,
            Stroke = new SolidColorPaint(color) { StrokeThickness = 2 },
            Fill = new LinearGradientPaint(
                new[] { gradientStart, SKColors.Transparent },
                new SKPoint(0.5f, 0),
                new SKPoint(0.5f, 1))
        }
        };
    }

    private static SalesCardModel CreateCard(string title, VentasMensuales? periodo, ISeries[] series)
    {
        return new SalesCardModel
        {
            Title = title,
            Amount = $"S/  {periodo?.TotalVentas ?? 0}",
            PercentageText = $"+{periodo?.Rendimiento ?? 0}% vs período anterior",
            ChartSeries = series
        };
    }

    private async Task LoadTops()
    {
        ProductosMasVendidos = (await _getMasVendidoUseCase.ExecuteAsync()).Select((p, index) =>
        {
            p.Posicion = index + 1;
            return p;
        }).ToList();

        ProductosMenosVendidos = (await _getMenosVendidosUseCase.ExecuteAsync()).Select((p, index) =>
        {
            p.Posicion = index + 1;
            return p;
        }).ToList();
    }
}
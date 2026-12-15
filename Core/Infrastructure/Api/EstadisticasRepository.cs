using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MiComanderaApp.Core.Application.Request;
using MiComanderaApp.Core.Domain.Models;
using MiComanderaApp.Exceptions;
using MiComanderaApp.Interfaces;
using MiComanderaApp.Models;
using Microsoft.Extensions.Options;

namespace MiComanderaApp.Core.Infrastructure.Api
{
    // DTOs locales para las estadísticas (mismo esquema que la API)
    public class EstadisticasDto
    {
        public VentasMensuales? VentasMensuales { get; set; }
        public VentasMensuales? VentasTrimestrales { get; set; }
        public VentasMensuales? VentasAnuales { get; set; }
        public List<RendimientoMeseros>? RendimientoMeseros { get; set; } = new();
        public List<ProductoTopDto> ProductosMasVendidos { get; set; } = new();
        public List<ProductoTopDto> ProductosMenosVendidos { get; set; } = new();
    }

    public class VentasMensuales
    {
        public int TotalVentas { get; set; }
        public double? Rendimiento { get; set; }
        public List<decimal>? Grafico { get; set; }
    }

    public class RendimientoMeseros
    {
        public string nombre { get; set; } = string.Empty;
        public double rendimiento { get; set; }
    }

    public class ProductoTopDto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int TotalVendido { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal PrecioPromedio { get; set; }
        public double PorcentajeDelTotal { get; set; }
    }

    public class EstadisticasRepository : IEstadisticas
    {
        private readonly HttpClient _http;
        private readonly string _url;

        public EstadisticasRepository(IHttpClientFactory factory, IOptions<ApiSettings> settings)
        {
            _http = factory.CreateClient("MiComanderaApi");
            _url = $"{settings.Value.BaseUrl}/api/admin";
        }

        public async Task<EstadisticasDto?> GetDashboardStatsAsync()
        {
            var response = await _http.GetAsync($"{_url}/dashboard");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => new UnauthorizedAccessException(error),
                    HttpStatusCode.NotFound => new NotFoundException(error),
                    _ => new HttpRequestException($"Error {(int)response.StatusCode}: {error}")
                };
            }
            return await response.Content.ReadFromJsonAsync<EstadisticasDto>();
        }

        public async Task<IEnumerable<ProductoEstadistica>> GetTopProductosMenosVendidosAsync()
        {
            var response = await _http.GetAsync($"{_url}/productos/menos-vendidos");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => new UnauthorizedAccessException(error),
                    HttpStatusCode.NotFound => new NotFoundException(error),
                    _ => new HttpRequestException($"Error {(int)response.StatusCode}: {error}")
                };
            }
            return await response.Content.ReadFromJsonAsync<IEnumerable<ProductoEstadistica>>() ?? new List<ProductoEstadistica>();
        }

        public async Task<IEnumerable<ProductoEstadistica>> GetTopProductosVendidosAsync()
        {
            var response = await _http.GetAsync($"{_url}/productos/mas-vendidos");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw response.StatusCode switch
                {
                    HttpStatusCode.Unauthorized => new UnauthorizedAccessException(error),
                    HttpStatusCode.NotFound => new NotFoundException(error),
                    _ => new HttpRequestException($"Error {(int)response.StatusCode}: {error}")
                };
            }
            return await response.Content.ReadFromJsonAsync<IEnumerable<ProductoEstadistica>>() ?? new List<ProductoEstadistica>();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiComanderaApp.Core.Domain.Models;
using MiComanderaApp.Interfaces;
using MiComanderaApp.Models;

namespace MiComanderaApp.Core.Application.UseCases.Estadisticas
{
    public class GetMasVendidoUseCase
    {
        private readonly IEstadisticas _estadisticasRepository;

        public GetMasVendidoUseCase(IEstadisticas estadisticasRepository)
        {
            _estadisticasRepository = estadisticasRepository;
        }

        public async Task<IEnumerable<ProductoEstadistica>> ExecuteAsync()
        {
            return await _estadisticasRepository.GetTopProductosVendidosAsync();
        }
    }
}
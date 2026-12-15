using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MiComanderaApp.Core.Infrastructure.Api;
using MiComanderaApp.Interfaces;

namespace MiComanderaApp.Core.Application.UseCases.Estadisticas
{
    public class GetEstadisticasUseCase
    {
        private readonly IEstadisticas _repo;

        public GetEstadisticasUseCase(IEstadisticas repo)
        {
            _repo = repo;
        }

        public async Task<EstadisticasDto?> ExecuteAsync()
        {
            return await _repo.GetDashboardStatsAsync();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MiComanderaApp.Models
{
    public class ProductoEstadistica
    {
        public int ProductoId { get; set; }
        public int Posicion { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public int TotalVendido { get; set; }
        public decimal TotalIngresos { get; set; }
        public decimal PrecioPromedio { get; set; }
        public decimal PorcentajeDelTotal { get; set; }
    }
}
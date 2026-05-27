using System;
using System.Collections.Generic;
using System.Text;

namespace AgroLinkIA.APL.DTOs
{
    public class PrecioProductoDto
    {
        public string Producto { get; set; } = "";
        public decimal PrecioActual { get; set; }
        public string Unidad { get; set; } = "Kg";
        public decimal VariacionPorcentaje { get; set; }
        public string Tendencia { get; set; } = "Estable"; // Alcista, Bajista, Estable
        public string IconoTendencia { get; set; } = "➡️";
        public decimal PrecioMinimoSemana { get; set; }
        public decimal PrecioMaximoSemana { get; set; }
        public string MercadoPrincipal { get; set; } = "Corabastos";
        public DateTime UltimaActualizacion { get; set; } = DateTime.Now;
    }
}

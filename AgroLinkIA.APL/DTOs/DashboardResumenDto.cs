using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;

namespace AgroLinkIA.APL.DTOs
{
    public class DashboardResumenDto
    {
        public decimal TotalHectareas { get; set; }
        public int TotalCultivos { get; set; }
        public int CultivosActivos { get; set; }
        public int CultivosEnRiesgo { get; set; }

        public List<Cultivo> Cultivos { get; set; } = new();

        public DateTime UltimaActualizacion { get; set; } = DateTime.Now;
    }
}

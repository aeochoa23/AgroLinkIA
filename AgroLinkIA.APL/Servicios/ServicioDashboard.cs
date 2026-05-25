using System;
using System.Collections.Generic;
using System.Text;

using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Interfaces;

namespace AgroLinkIA.APL.Servicios
{
    public class ServicioDashboard : IServicioDashboard
    {
        private readonly IRepositorioCultivo _repositorioCultivo;
        public ServicioDashboard(IRepositorioCultivo repositorioCultivo)
        {
            _repositorioCultivo = repositorioCultivo;
        }

        public async Task<DashboardResumenDto> ObtenerResumenAsync()
        {
            var cultivos = (await _repositorioCultivo.ObtenerTodosAsync()).ToList();

            return new DashboardResumenDto
            {
                TotalHectareas = cultivos.Sum(c => c.HectareasSembradas),
                TotalCultivos = cultivos.Count,
                CultivosActivos = cultivos.Count(c =>
                    c.Estado.Trim().ToLower() == "activo"),
                CultivosEnRiesgo = cultivos.Count(c =>
                    c.Estado.Trim().ToLower() == "en riesgo"),
                Cultivos = cultivos,
                UltimaActualizacion = DateTime.Now
            };
        }
    }
}

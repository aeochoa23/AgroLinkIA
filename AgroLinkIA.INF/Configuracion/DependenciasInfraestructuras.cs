using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Interfaces;
using AgroLinkIA.INF.Persistencia;
using AgroLinkIA.INF.Persistencia.Configuraciones;
using AgroLinkIA.INF.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AgroLinkIA.INF.Configuracion
{
    public static class DependenciasInfraestructuras
    {
        public static IServiceCollection AgregarInfraestructura(
            this IServiceCollection servicios,
            string cadenaConexion)
        {
            servicios.AddDbContext<AgroLinkDbContext>(opciones =>
            {
                opciones.UseSqlServer(cadenaConexion);
            });

            servicios.AddScoped<IRepositorioCultivo, RepositorioCultivo>();

            return servicios;
        }
    }
}

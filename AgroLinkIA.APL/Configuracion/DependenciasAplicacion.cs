using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.APL.Servicios;
using Microsoft.Extensions.DependencyInjection;

namespace AgroLinkIA.APL.Configuracion
{
    public static class DependenciasAplicacion
    {
        public static IServiceCollection AgregarAplicacion(
            this IServiceCollection servicios)
        {
            servicios.AddScoped<IServicioCultivo, ServicioCultivo>();

            servicios.AddScoped<IServicioDashboard, ServicioDashboard>();

            return servicios;
        }
    }
}

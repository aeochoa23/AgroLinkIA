using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.INF.Persistencia.Configuraciones;
using Microsoft.EntityFrameworkCore;

namespace AgroLinkIA.INF.Persistencia
{
    public class DatosIniciales
    {
        public static async Task SembrarAsync(AgroLinkDbContext contexto)
        {
            if (await contexto.Cultivos.AnyAsync())
            {
                return;
            }

            var cultivos = new List<Cultivo>
            {
                new Cultivo
                {
                    Nombre="Maíz",
                    Variedad = "Maíz Dulce Amarillo",
                    HectareasSembradas = 140,
                    FechaSiembra = new DateTime(2025, 1, 15),
                    FechaCosechaEstimada = new DateTime(2025, 6, 15),
                    Estado = "Activo",
                    ColorHex = "#EF9F27",
                    ZonaGeografica = "Villeta",
                    Notas = "Excelente desarrollo vegetativo"
                },
                new Cultivo
                {
                    Nombre = "Trigo",
                    Variedad = "Trigo Blando",
                    HectareasSembradas = 120,
                    FechaSiembra = new DateTime(2025, 2, 1),
                    FechaCosechaEstimada = new DateTime(2025, 7, 1),
                    Estado = "Activo",
                    ColorHex = "#1D9E75",
                    ZonaGeografica = "Girardot",
                    Notas = "Riego programado cada 3 días"
                }
            };
            await contexto.Cultivos.AddRangeAsync(cultivos);
            await contexto.SaveChangesAsync();
        }
    }
}

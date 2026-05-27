using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.INF.Persistencia.Configuraciones;
using Microsoft.EntityFrameworkCore;
using AgroLinkIA.INF.Persistencia;

namespace AgroLinkIA.INF.Persistencia
{
    public static class DatosIniciales
    {
        public static async Task SembrarAsync(AgroLinkDbContext contexto)
        {
            // Crea la base de datos y todas las tablas si aún no existen.
            // Esto reemplaza la necesidad de aplicar migraciones manualmente
            // y es compatible con el provider de SQL Server configurado.
            await contexto.Database.EnsureCreatedAsync();

            // Si ya hay datos, no hacemos nada.
            if (await contexto.Cultivos.AnyAsync())
                return;

            Console.WriteLine("Sembrando datos iniciales...");

            // Generamos 100 cultivos realistas colombianos.
            var cultivos = GeneradorDatos.GenerarCultivos(100);

            await contexto.Cultivos.AddRangeAsync(cultivos);
            await contexto.SaveChangesAsync();

            Console.WriteLine($"✅ {cultivos.Count} cultivos insertados correctamente.");
        }
    }
}

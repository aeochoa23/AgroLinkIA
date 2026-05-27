using AgroLinkIA.INF.Persistencia.Configuraciones;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.INF.Persistencia;


namespace AgroLinkIA.INF.Persistencia
{
    public class AgroLinkDbContextFactory : IDesignTimeDbContextFactory<AgroLinkDbContext>
    {
        public AgroLinkDbContext CreateDbContext(string[] args)
        {
            var opciones = new DbContextOptionsBuilder<AgroLinkDbContext>();

            opciones.UseSqlServer(
                "Server=ALE\\SQLEXPRESS;Database=AgroLinkIA;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new AgroLinkDbContext(opciones.Options);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using Microsoft.EntityFrameworkCore;

namespace AgroLinkIA.INF.Persistencia.Configuraciones
{
    public class AgroLinkDbContext : DbContext
    {
        public AgroLinkDbContext(DbContextOptions<AgroLinkDbContext> opciones)
            :base(opciones)
        {
        }

        public DbSet<Cultivo> Cultivos { set; get; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AgroLinkDbContext).Assembly    
            );
            base.OnModelCreating(modelBuilder);
        }
    }
}

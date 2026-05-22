using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.DOM.Interfaces;
using AgroLinkIA.INF.Persistencia;
using AgroLinkIA.INF.Persistencia.Configuraciones;
using Microsoft.EntityFrameworkCore;

namespace AgroLinkIA.INF.Repositorios
{
    public class RepositorioCultivo : IRepositorioCultivo
    {
        private readonly AgroLinkDbContext _contexto;

        public RepositorioCultivo(AgroLinkDbContext contexto)
        {
            _contexto = contexto;
        }

        public async Task<IEnumerable<Cultivo>> ObtenerTodosAsync()
        {
            return await _contexto.Cultivos
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<Cultivo?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Cultivos.FindAsync(id);
        }

        public async Task AgregarAsync(Cultivo cultivo)
        {
            await _contexto.Cultivos.AddAsync(cultivo);
            await _contexto.SaveChangesAsync();
        }

        public async Task ActualizarAsync(Cultivo cultivo)
        {
            _contexto.Cultivos.Update(cultivo);
            await _contexto.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var cultivo = await _contexto.Cultivos.FindAsync(id);
            if (cultivo != null)
            {
                _contexto.Cultivos.Remove(cultivo);
                await _contexto.SaveChangesAsync();
            }
        }

        public async Task<bool> ExisteAsync(string nombre)
        {
            return await _contexto.Cultivos
                .AnyAsync(c => c.Nombre.ToLower() == nombre.ToLower());
        }
    }
}

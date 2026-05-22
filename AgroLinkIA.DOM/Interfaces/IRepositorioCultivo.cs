using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;

namespace AgroLinkIA.DOM.Interfaces
{
    public interface IRepositorioCultivo
    {
        Task<IEnumerable<Cultivo>> ObtenerTodosAsync();
        Task<Cultivo?> ObtenerPorIdAsync(int id);
        Task AgregarAsync(Cultivo cultivo);
        Task ActualizarAsync(Cultivo cultivo);
        Task EliminarAsync(int id);
        Task<bool> ExisteAsync(string nombre);
    }

}

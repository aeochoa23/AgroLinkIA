using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.APL.DTOs;

namespace AgroLinkIA.APL.Interfaces
{
    public interface IServicioCultivo
    {
        Task<IEnumerable<Cultivo>> ObtenerTodosAsync();
        Task<Cultivo?> ObtenerPorIdAsync(int id);
        Task<ResultadoOperacion> RegistrarAsync(Cultivo cultivo);
        Task<ResultadoOperacion> ActualizarAsync(Cultivo cultivo);
        Task<ResultadoOperacion> EliminarAsync(int id);
    }
}

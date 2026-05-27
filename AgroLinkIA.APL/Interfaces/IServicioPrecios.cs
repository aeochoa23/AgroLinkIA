using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AgroLinkIA.APL.DTOs;

namespace AgroLinkIA.APL.Interfaces
{
    public interface IServicioPrecios
    {
        Task<List<PrecioProductoDto>> ObtenerPreciosMercadoAsync();
    }
}

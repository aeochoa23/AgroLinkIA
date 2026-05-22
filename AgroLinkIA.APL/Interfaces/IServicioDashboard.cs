using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.APL.DTOs;

namespace AgroLinkIA.APL.Interfaces
{
    public interface IServicioDashboard
    {
        Task<DashboardResumenDto> ObtenerResumenAsync();
    }
}

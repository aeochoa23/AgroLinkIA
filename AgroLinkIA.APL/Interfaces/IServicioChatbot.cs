using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AgroLinkIA.APL.DTOs;

namespace AgroLinkIA.APL.Interfaces
{
    public interface IServicioChatbot
    {
        Task<MensajeChatDto> EnviarConsultaAsync(string consulta);
    }
}

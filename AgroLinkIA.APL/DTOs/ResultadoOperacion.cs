using System;
using System.Collections.Generic;
using System.Text;

namespace AgroLinkIA.APL.DTOs
{
    public class ResultadoOperacion
    {
        public bool FueExitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public object? Datos { get; set; }

        public static ResultadoOperacion Exito(string mensaje, object? datos = null)
        {
            return new ResultadoOperacion()
            {
                FueExitoso = true,
                Mensaje = mensaje,
                Datos = datos
            };
        }
        public static ResultadoOperacion Error(string mensaje)
        {
            return new ResultadoOperacion()
            {
                FueExitoso = false,
                Mensaje = mensaje
            };
        }
    }
}
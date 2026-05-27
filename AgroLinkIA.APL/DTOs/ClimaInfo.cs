using System;
using System.Collections.Generic;
using System.Text;

namespace AgroLinkIA.APL.DTOs
{
    public class ClimaInfo
    {
        public string Zona { get; set; } = "";
        public double Temperatura { get; set; }
        public double Humedad { get; set; }
        public double VientoKmH { get; set; }
        public string Condicion { get; set; } = "Despejado";
        public string Icono { get; set; } = "☀️";
        public string RecomendacionAgricola { get; set; } = "";
        public List<PronosticoDiaInfo> PronosticoSemanal { get; set; } = new();
    }

    public class PronosticoDiaInfo
    {
        public string Dia { get; set; } = "";
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public string Condicion { get; set; } = "Despejado";
        public string Icono { get; set; } = "☀️";
    }
}

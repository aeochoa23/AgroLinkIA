using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;

namespace AgroLinkIA.APL.Servicios
{
    public class ServicioClima : IServicioClima
    {
        private static readonly Random _rnd = new Random();

        private static readonly string[] _dias = new[] { "Lun", "Mar", "Mié", "Jue", "Vie", "Sáb", "Dom" };

        public Task<ClimaInfo> ObtenerClimaPorZonaAsync(string zona)
        {
            if (string.IsNullOrWhiteSpace(zona))
                zona = "Fusagasugá";

            var clima = GenerarClimaRealista(zona);
            return Task.FromResult(clima);
        }

        private ClimaInfo GenerarClimaRealista(string zona)
        {
            double tempBase = 22.0;
            double humedadBase = 70.0;
            double vientoBase = 12.0;
            string condicion = "Parcialmente Nublado";
            string icono = "⛅";
            string recomendacion = "Condiciones generales óptimas para labores agrícolas.";

            // Clasificación climática por zona geográfica colombiana clásica
            string zonaNorm = zona.Trim().ToLower();

            if (zonaNorm.Contains("girardot") || zonaNorm.Contains("neiva") || zonaNorm.Contains("montería") || 
                zonaNorm.Contains("riohacha") || zonaNorm.Contains("valledupar") || zonaNorm.Contains("santa marta") ||
                zonaNorm.Contains("sincelejo") || zonaNorm.Contains("cúcuta") || zonaNorm.Contains("villeta") || zonaNorm.Contains("espinal"))
            {
                // Clima Cálido / Seco
                tempBase = 31.0 + _rnd.NextDouble() * 4.0;
                humedadBase = 45.0 + _rnd.NextDouble() * 15.0;
                vientoBase = 10.0 + _rnd.NextDouble() * 10.0;
                
                var opciones = new[] {
                    ("Soleado", "☀️", "Alta evaporación. Aumente la frecuencia de riego por goteo en cultivos de Maíz, Cítricos y Caña de Azúcar para evitar estrés hídrico."),
                    ("Despejado", "☀️", "Radiación solar intensa. Excelente día para la cosecha mecánica de Arroz y Caña. Evite la aplicación de agroquímicos foliares al mediodía."),
                    ("Sofocante", "☀️", "Temperaturas elevadas. Monitoree estrés térmico en plántulas y asegure la hidratación del suelo.")
                };
                var op = opciones[_rnd.Next(opciones.Length)];
                condicion = op.Item1;
                icono = op.Item2;
                recomendacion = op.Item3;
            }
            else if (zonaNorm.Contains("pasto") || zonaNorm.Contains("tunja") || zonaNorm.Contains("sogamoso") || 
                     zonaNorm.Contains("duitama") || zonaNorm.Contains("manizales") || zonaNorm.Contains("popayán") || zonaNorm.Contains("mocoa"))
            {
                // Clima Frío / Lluvioso / Páramo
                tempBase = 11.0 + _rnd.NextDouble() * 4.0;
                humedadBase = 75.0 + _rnd.NextDouble() * 20.0;
                vientoBase = 14.0 + _rnd.NextDouble() * 12.0;

                var opciones = new[] {
                    ("Lluvia Moderada", "🌧️", "Precipitaciones continuas. Riesgo de encharcamiento en Papa. Asegure canales de drenaje activos y evite fertilización granulada."),
                    ("Neblina", "🌫️", "Alta humedad relativa. Propicio para el desarrollo de tizón tardío y hongos. Revise preventivos fungicidas."),
                    ("Frío Intenso", "❄️", "Riesgo latente de heladas nocturnas en zonas altas. Se recomienda riego por aspersión al final de la tarde para proteger brotes de Papa y Hortalizas.")
                };
                var op = opciones[_rnd.Next(opciones.Length)];
                condicion = op.Item1;
                icono = op.Item2;
                recomendacion = op.Item3;
            }
            else
            {
                // Clima Templado / Cafetero (e.g. Fusagasugá, Palmira, Armenia, Pereira, Bucaramanga, Ibagué, Tuluá, Buga, Cartago)
                tempBase = 20.0 + _rnd.NextDouble() * 4.0;
                humedadBase = 60.0 + _rnd.NextDouble() * 15.0;
                vientoBase = 8.0 + _rnd.NextDouble() * 8.0;

                var opciones = new[] {
                    ("Lloviznas", "🌦️", "Humedad moderada. Ideal para siembra manual de Café y Plátano. Se sugiere aplicar abonos orgánicos húmedos."),
                    ("Parcialmente Nublado", "⛅", "Clima favorable. Día perfecto para podas de formación en Aguacate Hass y aplicación controlada de fungicidas para la Roya."),
                    ("Despejado", "☀️", "Brillo solar óptimo. Fomenta el secado del grano de Café en paseras. Buen momento para control de malezas.")
                };
                var op = opciones[_rnd.Next(opciones.Length)];
                condicion = op.Item1;
                icono = op.Item2;
                recomendacion = op.Item3;
            }

            var info = new ClimaInfo
            {
                Zona = zona,
                Temperatura = Math.Round(tempBase, 1),
                Humedad = Math.Round(humedadBase, 0),
                VientoKmH = Math.Round(vientoBase, 1),
                Condicion = condicion,
                Icono = icono,
                RecomendacionAgricola = recomendacion
            };

            // Generar el pronóstico de los siguientes 5 días
            var indexDiaActual = (int)DateTime.Today.DayOfWeek;
            for (int i = 1; i <= 5; i++)
            {
                var diaSemana = _dias[(indexDiaActual + i) % 7];
                double offsetMin = _rnd.NextDouble() * 4.0;
                double offsetMax = _rnd.NextDouble() * 4.0;

                double tMin = Math.Round(tempBase - 5.0 - offsetMin, 1);
                double tMax = Math.Round(tempBase + 4.0 + offsetMax, 1);

                string condDia = "Parcialmente Nublado";
                string icoDia = "⛅";

                int randCond = _rnd.Next(4);
                if (randCond == 0) { condDia = "Soleado"; icoDia = "☀️"; }
                else if (randCond == 1) { condDia = "Lluvioso"; icoDia = "🌧️"; }
                else if (randCond == 2) { condDia = "Tormenta"; icoDia = "⛈️"; }

                info.PronosticoSemanal.Add(new PronosticoDiaInfo
                {
                    Dia = diaSemana,
                    TempMin = tMin,
                    TempMax = tMax,
                    Condicion = condDia,
                    Icono = icoDia
                });
            }

            return info;
        }
    }
}

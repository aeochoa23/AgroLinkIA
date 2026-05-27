using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;

namespace AgroLinkIA.APL.Servicios
{
    public class ServicioPrecios : IServicioPrecios
    {
        private static readonly Random _rnd = new Random();

        // Lista de productos reales colombianos y su precio base promedio
        private static readonly List<(string Producto, decimal PrecioBase, string Unidad, string Mercado)> _productosBase = new()
        {
            ("Café Pergamino",   1920000m, "Carga (125Kg)", "Bolsa Nacional"),
            ("Cacao en Grano",     18500m, "Kg",            "Nacional"),
            ("Papa Pastusa",       135000m, "Saco (50Kg)",   "Corabastos"),
            ("Papa Criolla",        160000m, "Saco (50Kg)",   "Corabastos"),
            ("Aguacate Hass",        9500m, "Kg",            "Corabastos"),
            ("Tomate Chonto",       68000m, "Caja (22Kg)",   "Corabastos"),
            ("Frijol Cargamanto",  380000m, "Saco (50Kg)",   "Corabastos"),
            ("Arroz Blanco",        42000m, "Arroba (12.5Kg)","Corabastos"),
            ("Caña Panelera",        3200m, "Kg",            "Hoya del Río Suárez"),
            ("Plátano Hartón",      90000m, "Bolsa (20Kg)",  "Corabastos"),
            ("Yuca Criolla",        85000m, "Saco (50Kg)",   "Corabastos"),
            ("Cebolla Cabezona",    75000m, "Bulto (50Kg)",  "Corabastos"),
            ("Zanahoria Criolla",   55000m, "Bulto (50Kg)",  "Corabastos"),
            ("Mango Tommy",          4500m, "Kg",            "Corabastos"),
            ("Banano Urabá",         3200m, "Kg",            "Nacional")
        };

        public Task<List<PrecioProductoDto>> ObtenerPreciosMercadoAsync()
        {
            var precios = new List<PrecioProductoDto>();

            foreach (var baseInfo in _productosBase)
            {
                // Fluctuación diaria aleatoria entre -6% y +6%
                double randFluct = (_rnd.NextDouble() * 12.0) - 6.0;
                decimal variacion = Math.Round((decimal)randFluct, 2);

                decimal precioActual = baseInfo.PrecioBase * (1m + (variacion / 100m));
                precioActual = Math.Round(precioActual, 0);

                string tendencia = "Estable";
                string icono = "➡️";

                if (variacion > 1.2m)
                {
                    tendencia = "Alcista";
                    icono = "📈";
                }
                else if (variacion < -1.2m)
                {
                    tendencia = "Bajista";
                    icono = "📉";
                }

                // Precios máximos y mínimos de la semana
                decimal offsetMin = baseInfo.PrecioBase * 0.92m;
                decimal offsetMax = baseInfo.PrecioBase * 1.08m;

                precios.Add(new PrecioProductoDto
                {
                    Producto = baseInfo.Producto,
                    PrecioActual = precioActual,
                    Unidad = baseInfo.Unidad,
                    VariacionPorcentaje = variacion,
                    Tendencia = tendencia,
                    IconoTendencia = icono,
                    PrecioMinimoSemana = Math.Round(offsetMin, 0),
                    PrecioMaximoSemana = Math.Round(offsetMax, 0),
                    MercadoPrincipal = baseInfo.Mercado,
                    UltimaActualizacion = DateTime.Now.AddMinutes(-_rnd.Next(1, 120))
                });
            }

            return Task.FromResult(precios);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.DOM.Entidades;

namespace AgroLinkIA.INF.Persistencia
{
    public static class GeneradorDatos
    {
        private static readonly Random _rnd = new Random(42);

        // ── Datos reales colombianos ───────────────────────────────────

        private static readonly string[] _cultivos = new[]
        {
            "Maíz", "Café", "Papa", "Arroz", "Caña de Azúcar",
            "Plátano", "Yuca", "Tomate", "Frijol", "Cacao",
            "Aguacate", "Mango", "Banano", "Cebolla", "Zanahoria",
            "Trigo", "Soya", "Sorgo", "Algodón", "Palma de Aceite"
        };

        private static readonly Dictionary<string, string[]> _variedades = new()
        {
            { "Maíz",            new[] { "Maíz Dulce Amarillo", "Maíz Blanco ICA V-109", "Maíz Híbrido DK-7088", "Maíz Pira Morado" } },
            { "Café",            new[] { "Café Arábica Colombiano", "Café Castillo", "Café Caturra", "Café Variedad Colombia" } },
            { "Papa",            new[] { "Papa Pastusa Suprema", "Papa Criolla Galeras", "Papa R-12 Negra", "Papa Única" } },
            { "Arroz",           new[] { "Arroz Fedearroz 60", "Arroz IR-22", "Arroz Oryzica 1", "Arroz Diamante 601" } },
            { "Caña de Azúcar",  new[] { "Caña CC 85-92", "Caña MZC 74-275", "Caña SP 70-1143", "Caña RD 75-11" } },
            { "Plátano",         new[] { "Plátano Hartón", "Plátano Dominico-Hartón", "Plátano Cachaco", "Plátano Barraganete" } },
            { "Yuca",            new[] { "Yuca Venezolana", "Yuca CM 523-7", "Yuca Chirosa", "Yuca Corpoica Negrita" } },
            { "Tomate",          new[] { "Tomate Chonto", "Tomate Milano", "Tomate Río Grande", "Tomate Cherry Rojo" } },
            { "Frijol",          new[] { "Frijol Cargamanto Rojo", "Frijol Bola Roja", "Frijol Radical", "Frijol Bacatá" } },
            { "Cacao",           new[] { "Cacao Clonal CCN-51", "Cacao ICS-60", "Cacao IMC-67", "Cacao Trinitario" } },
            { "Aguacate",        new[] { "Aguacate Hass", "Aguacate Lorena", "Aguacate Booth 8", "Aguacate Fuerte" } },
            { "Mango",           new[] { "Mango Tommy Atkins", "Mango Magdalena River", "Mango Azúcar", "Mango Keith" } },
            { "Banano",          new[] { "Banano Cavendish", "Banano Williams", "Banano Gran Enano", "Banano Valery" } },
            { "Cebolla",         new[] { "Cebolla Cabezona Roja", "Cebolla Ocañera", "Cebolla Junca", "Cebolla Rama" } },
            { "Zanahoria",       new[] { "Zanahoria Chantenay", "Zanahoria Nantes", "Zanahoria Criolla", "Zanahoria Corpoica" } },
            { "Trigo",           new[] { "Trigo Blando ICA Miramar", "Trigo Duro Yecora", "Trigo Corpoica Espiga", "Trigo Obonuco" } },
            { "Soya",            new[] { "Soya Corpoica Taluma", "Soya ICA Tunía", "Soya P-34", "Soya Cristalina" } },
            { "Sorgo",           new[] { "Sorgo Corpoica Cañaveral", "Sorgo Pioneer 84G62", "Sorgo ICA Nataima", "Sorgo NK-7829" } },
            { "Algodón",         new[] { "Algodón Delta Pine", "Algodón Fiber Max", "Algodón Stoneville", "Algodón Nuopal" } },
            { "Palma de Aceite", new[] { "Palma Híbrida OxG", "Palma Ténera Deli", "Palma Dura Deli", "Palma Corpoica" } }
        };

        private static readonly string[] _zonas = new[]
        {
            "Villeta", "Girardot", "Fusagasugá", "Espinal",
            "Ibagué", "Neiva", "Palmira", "Buga",
            "Tuluá", "Cartago", "Manizales", "Armenia",
            "Pereira", "Montería", "Sincelejo", "Valledupar",
            "Santa Marta", "Riohacha", "Cúcuta", "Bucaramanga",
            "Barrancabermeja", "Sogamoso", "Duitama", "Tunja",
            "Pasto", "Popayán", "Florencia", "Mocoa"
        };

        private static readonly string[] _colores = new[]
        {
            "#1D9E75", "#EF9F27", "#534AB7", "#E24B4A",
            "#0F6E56", "#2196F3", "#9C27B0", "#FF5722",
            "#607D8B", "#795548", "#009688", "#F44336",
            "#3F51B5", "#8BC34A", "#FFC107", "#00BCD4",
            "#E91E63", "#4CAF50", "#FF9800", "#673AB7"
        };

        private static readonly string[] _estados = new[]
        {
            "Activo", "Activo", "Activo", "Activo",
            "Activo", "Activo", "En riesgo", "En cosecha",
            "Finalizado", "Planificado"
        };

        private static readonly string[] _notas = new[]
        {
            "Desarrollo vegetativo óptimo. Riego programado.",
            "Monitoreo de plagas activo. Sin incidencias.",
            "Aplicación de fertilizante nitrogenado completada.",
            "Inspección semanal realizada. Estado favorable.",
            "Control de malezas ejecutado satisfactoriamente.",
            "Suelo con buen nivel de humedad. Sin intervención.",
            "Requiere atención por presencia de hongos foliares.",
            "Temperatura adecuada para el ciclo actual.",
            "Se observa crecimiento acelerado post-lluvia.",
            "Preparación para cosecha en las próximas semanas.",
            "Análisis de suelo pendiente. Rendimiento normal.",
            "Cobertura vegetal uniforme en toda la parcela.",
            "Riesgo por heladas en zona alta. Monitoreo activo.",
            "Producción estimada superior a la temporada anterior.",
            "Implementación de riego por goteo en proceso."
        };

        // ── Generador principal ────────────────────────────────────────

        public static List<Cultivo> GenerarCultivos(int cantidad = 100)
        {
            var lista = new List<Cultivo>();
            var fechaBase = DateTime.Now.AddMonths(-18);

            for (int i = 0; i < cantidad; i++)
            {
                var nombreCultivo = _cultivos[i % _cultivos.Length];
                var variedades = _variedades[nombreCultivo];
                var variedad = variedades[_rnd.Next(variedades.Length)];
                var zona = _zonas[_rnd.Next(_zonas.Length)];
                var color = _colores[i % _colores.Length];
                var estado = _estados[_rnd.Next(_estados.Length)];
                var nota = _notas[_rnd.Next(_notas.Length)];

                // Fecha de siembra aleatoria en los últimos 18 meses
                var diasOffset = _rnd.Next(0, 540);
                var fechaSiembra = fechaBase.AddDays(diasOffset);

                // Duración del ciclo según el cultivo (en días)
                var duracionCiclo = ObtenerDuracionCiclo(nombreCultivo);
                var fechaCosecha = fechaSiembra.AddDays(duracionCiclo);

                // Hectáreas según el tipo de cultivo
                var hectareas = ObtenerHectareas(nombreCultivo);

                lista.Add(new Cultivo
                {
                    Nombre = nombreCultivo,
                    Variedad = variedad,
                    HectareasSembradas = hectareas,
                    FechaSiembra = fechaSiembra,
                    FechaCosechaEstimada = fechaCosecha,
                    Estado = estado,
                    ColorHex = color,
                    ZonaGeografica = zona,
                    Notas = nota,
                    FechaRegistro = fechaSiembra.AddDays(-_rnd.Next(1, 10))
                });
            }

            return lista;
        }

        // ── Duración realista del ciclo por cultivo ────────────────────
        private static int ObtenerDuracionCiclo(string cultivo)
        {
            return cultivo switch
            {
                "Maíz" => _rnd.Next(90, 120),
                "Café" => _rnd.Next(270, 365),
                "Papa" => _rnd.Next(90, 120),
                "Arroz" => _rnd.Next(120, 150),
                "Caña de Azúcar" => _rnd.Next(365, 540),
                "Plátano" => _rnd.Next(270, 365),
                "Yuca" => _rnd.Next(240, 365),
                "Tomate" => _rnd.Next(70, 90),
                "Frijol" => _rnd.Next(60, 90),
                "Cacao" => _rnd.Next(180, 270),
                "Aguacate" => _rnd.Next(365, 540),
                "Mango" => _rnd.Next(120, 180),
                "Banano" => _rnd.Next(270, 365),
                "Cebolla" => _rnd.Next(90, 120),
                "Zanahoria" => _rnd.Next(80, 100),
                "Trigo" => _rnd.Next(120, 150),
                "Soya" => _rnd.Next(100, 130),
                "Sorgo" => _rnd.Next(90, 120),
                "Algodón" => _rnd.Next(150, 180),
                "Palma de Aceite" => _rnd.Next(365, 730),
                _ => _rnd.Next(90, 180)
            };
        }

        // ── Hectáreas realistas por cultivo ───────────────────────────
        private static decimal ObtenerHectareas(string cultivo)
        {
            var (min, max) = cultivo switch
            {
                "Café" => (5.0, 50.0),
                "Caña de Azúcar" => (50.0, 500.0),
                "Palma de Aceite" => (100.0, 1000.0),
                "Arroz" => (20.0, 200.0),
                "Maíz" => (10.0, 150.0),
                "Soya" => (30.0, 300.0),
                "Plátano" => (5.0, 80.0),
                "Banano" => (20.0, 200.0),
                "Tomate" => (1.0, 20.0),
                "Frijol" => (2.0, 30.0),
                "Papa" => (3.0, 40.0),
                _ => (5.0, 100.0)
            };

            var valor = min + (_rnd.NextDouble() * (max - min));
            return Math.Round((decimal)valor, 2);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;

namespace AgroLinkIA.APL.Servicios
{
    public class ServicioChatbot : IServicioChatbot
    {
        public async Task<MensajeChatDto> EnviarConsultaAsync(string consulta)
        {
            if (string.IsNullOrWhiteSpace(consulta))
            {
                return new MensajeChatDto
                {
                    Contenido = "Por favor, escribe una pregunta relacionada con la agricultura y estaré encantado de ayudarte.",
                    EsUsuario = false
                };
            }

            // Simular un pequeño retardo de red/procesamiento de IA para realismo
            await Task.Delay(1200);

            string respuesta = ProcesarConsultaAgronomica(consulta.Trim().ToLower());

            return new MensajeChatDto
            {
                Contenido = respuesta,
                EsUsuario = false
            };
        }

        private string ProcesarConsultaAgronomica(string query)
        {
            // 1. Caso: ROYA EN CAFE
            if (query.Contains("roya") || (query.Contains("café") && (query.Contains("hongo") || query.Contains("mancha"))))
            {
                return "💡 **Asesoría sobre la Roya del Café (Hemileia vastatrix):**\n\n" +
                       "La roya es la enfermedad fúngica más crítica en el café. Produce manchas anaranjadas en el envés de las hojas.\n\n" +
                       "⚠️ **Acciones Recomendadas:**\n" +
                       "1. **Monitoreo Continuo:** Inspeccione 30-50 plantas por lote cada mes. Si la incidencia supera el 10%, inicie aspersiones.\n" +
                       "2. **Poda de Sombreado:** Regule el exceso de sombra para permitir mayor radiación solar directa y flujo de viento, lo que reduce la humedad foliar.\n" +
                       "3. **Nutrición Sólida:** Un cafeto bien nutrido con Nitrógeno (N) y Potasio (K) resiste mejor la defoliación.\n\n" +
                       "🧪 **Tratamiento Fitosanitario:**\n" +
                       "* **Control Preventivo:** Caldo Bordelés o fungicidas cúpricos (e.g., Oxicloruro de Cobre a dosis de 2-3 g/L).\n" +
                       "* **Control Curativo:** Triazoles (como Ciproconazol o Triadimenol) combinados con estrobirulinas. Aplique siempre con boquillas de cono hueco dirigidas al envés.";
            }

            // 2. Caso: PAPA (Tizón / Plagas)
            if (query.Contains("papa") && (query.Contains("tizón") || query.Contains("mancha") || query.Contains("enfermedad") || query.Contains("hongo")))
            {
                return "🥔 **Diagnóstico para el Tizón Tardío de la Papa (Phytophthora infestans):**\n\n" +
                       "Es el enemigo número uno de la papa, especialmente peligroso en climas fríos y húmedos como el altiplano colombiano.\n\n" +
                       "🔍 **Síntomas:** Manchas necróticas de color marrón oscuro con un halo verde pálido, a menudo con vellosidad blanca en el envés húmedo.\n\n" +
                       "🛠 **Medidas Preventivas:**\n" +
                       "1. **Semilla Certificada:** Utilice variedades resistentes (como la Papa Criolla Colombia o variedades mejoradas).\n" +
                       "2. **Distancia de Siembra:** Evite altas densidades de siembra para favorecer la circulación del aire.\n\n" +
                       "🧪 **Tratamiento y Control:**\n" +
                       "* **Fase Preventiva:** Clorotalonil o Mancozeb (2.0 Kg/Ha) al iniciar el crecimiento activo.\n" +
                       "* **Brote Detectado:** Use fungicidas sistémicos específicos como Metalaxil + Mancozeb (Ridomil) o Dimetomorf. Rote grupos químicos para evitar resistencia.";
            }

            // 3. Caso: ABONOS / FERTILIZANTES
            if (query.Contains("fertiliz") || query.Contains("abono") || query.Contains("compost") || query.Contains("nutri") || query.Contains("npk"))
            {
                return "🌱 **Plan de Nutrición y Fertilización Agrícola:**\n\n" +
                       "La fertilización eficiente debe basarse en un **Análisis de Suelo**. Los tres macro-elementos principales son N-P-K (Nitrógeno, Fósforo y Potasio).\n\n" +
                       "📌 **Funciones Clave:**\n" +
                       "* **Nitrógeno (N):** Promueve el crecimiento de hojas y tallos. (e.g., Urea).\n" +
                       "* **Fósforo (P):** Estimula el enraizamiento y la floración inicial. (e.g., DAP).\n" +
                       "* **Potasio (K):** Clave para el llenado y maduración de frutos, otorgando resistencia a sequías y plagas. (e.g., KCL).\n\n" +
                       "💡 **Recomendación Ecológica:**\n" +
                       "Incorpore materia orgánica compostada (gallinaza, porquinaza tratada o humus de lombriz) para mejorar la estructura del suelo, la retención de humedad y la microflora bacteriana benéfica.";
            }

            // 4. Caso: SUELO / pH / ACIDEZ
            if (query.Contains("suelo") || query.Contains("ph") || query.Contains("acidez") || query.Contains("cal "))
            {
                return "⛰ **Gestión del Suelo y pH Agrícola:**\n\n" +
                       "La mayoría de cultivos colombianos rinden óptimamente en suelos ligeramente ácidos a neutros (pH entre 5.5 y 6.8).\n\n" +
                       "⚠️ **Suelos Muy Ácidos (pH < 5.2):**\n" +
                       "Bloquean la absorción de Fósforo, Calcio y Magnesio, y liberan Aluminio que es tóxico para las raíces de plantas jóvenes.\n\n" +
                       "🛠 **Cómo Enmendar la Acidez:**\n" +
                       "* **Encalado:** Aplique **Cal Dolomita** o Cal Agrícola según el análisis de suelo. Incorpórela al suelo entre 30 y 45 días antes de la siembra o fertilización para dar tiempo de reacción.\n" +
                       "* **Dosis Promedio:** Suele variar entre 1 y 3 Toneladas por Hectárea dependiendo de la textura del suelo.";
            }

            // 5. Caso: AGUACATE HASS (Plagas / Cuidados)
            if (query.Contains("aguacate") || query.Contains("hass"))
            {
                return "🥑 **Guía de Cuidado del Aguacate Hass:**\n\n" +
                       "El aguacate Hass es altamente demandado, pero es extremadamente sensible al encharcamiento e infecciones radiculares.\n\n" +
                       "⚠️ **Pudrición Radicular (Phytophthora cinnamomi):**\n" +
                       "Es la enfermedad más letal. Las raíces se tornan negras y quebradizas, y las hojas de la copa amarillean y caen.\n\n" +
                       "🛡 **Plan de Acción:**\n" +
                       "1. **Drenaje Impecable:** Nunca siembre en terrenos planos sin caballones elevados. El agua no debe estancarse en la base del tronco.\n" +
                       "2. **Poda Sanitaria:** Mantenga despejada la falda del árbol (al menos a 50 cm del suelo) para evitar humedad ascendente.\n" +
                       "3. **Control Biológico:** Aplique hongo benéfico *Trichoderma harzianum* en el plato del árbol para colonizar el suelo y desplazar patógenos.";
            }

            // 6. Caso: CONTROL DE PLAGAS GENERAL / INSECTOS
            if (query.Contains("plaga") || query.Contains("insecto") || query.Contains("bicho") || query.Contains("hormiga") || query.Contains("gusano") || query.Contains("pulgón"))
            {
                return "🐛 **Estrategia de Manejo Integrado de Plagas (MIP):**\n\n" +
                       "El MIP combina controles físicos, biológicos y químicos para mantener las plagas por debajo del umbral de daño económico.\n\n" +
                       "🚨 **Pautas de Acción:**\n" +
                       "1. **Control Físico:** Use trampas cromáticas (plásticos amarillos con pegamento para mosca blanca y pulgones; azules para trips).\n" +
                       "2. **Control Biológico:** Promueva insectos benéficos como la mariquita (depredadora de pulgones) o aplique *Bacillus thuringiensis* para control de orugas/gusanos masticadores.\n" +
                       "3. **Control Químico Racional:** Use insecticidas específicos solo cuando se supere el límite de alarma, alternando ingredientes activos para mitigar la resistencia de los insectos.";
            }

            // Fallback: Conversación Agrónoma General
            return "👨‍🌾 **Hola, soy tu Consultor Agrícola de AgroLink IA.**\n\n" +
                   "He analizado tu consulta y te comento que para darte un diagnóstico 100% preciso, siempre es vital evaluar el microclima de tu parcela y las condiciones de humedad relativa.\n\n" +
                   "Puedo ayudarte con recomendaciones de fertilización foliar, control ecológico de plagas (como trips, cochinilla y roya), encalado de suelos ácidos, manejo del riego o técnicas de poda para cultivos como **Café, Papa, Aguacate Hass, Cítricos, Plátano o Caña**.\n\n" +
                   "👉 *¿Te gustaría profundizar sobre algún síntoma específico o plaga que estés observando en tus plantas actualmente?*";
        }
    }
}

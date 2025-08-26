using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Psicologia.ApiService.Services
{
    public class OpenAiService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;
        private static readonly JsonSerializerOptions jsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public OpenAiService(IConfiguration cfg, HttpClient http)
        {
            _http = http;
            _apiKey = cfg["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:ApiKey no configurado.");
            _model = cfg["OpenAI:Model"] ?? "gpt-4o-mini";
        }

        private async Task<string> ChatAsync(string systemPrompt, string userPrompt, double temperature = 0.2)
        {
            var payload = new
            {
                model = _model,
                messages = new object[]
                {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = userPrompt }
                },
                temperature
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            req.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            using var res = await _http.SendAsync(req);
            var body = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode) throw new Exception($"OpenAI error {res.StatusCode}: {body}");

            using var doc = JsonDocument.Parse(body);
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content ?? string.Empty;
        }

        // ---------- Casos IA ----------

        public record SoapDraft(string Subjetivo, string Objetivo, string Analisis, string Plan, string Tecnicas);
        public async Task<SoapDraft> GenerarBorradorSoapAsync(string contextoClinico)
        {
            var sys = "Eres un asistente clínico para psicología. No das diagnósticos definitivos ni reemplazas el juicio clínico. Responde en español y solo con el contenido solicitado.";
            var user = $@"Genera un borrador de nota SOAP en JSON con campos:
subjetivo, objetivo, analisis, plan, tecnicas.
Contexto clínico (resumen): 
{contextoClinico}

Formato JSON:
{{
  ""subjetivo"": """",
  ""objetivo"": """",
  ""analisis"": """",
  ""plan"": """",
  ""tecnicas"": """"
}}";

            var text = await ChatAsync(sys, user);
            // Limpieza básica por si el modelo rodea con texto
            var json = TryExtractJson(text);
            var draft = JsonSerializer.Deserialize<SoapDraft>(json, jsonOpts)
                        ?? new SoapDraft("", "", "", "", "");
            return draft with
            {
                Subjetivo = draft.Subjetivo ?? "",
                Objetivo = draft.Objetivo ?? "",
                Analisis = draft.Analisis ?? "",
                Plan = draft.Plan ?? "",
                Tecnicas = draft.Tecnicas ?? ""
            };
        }

        public async Task<string> SugerirIntervencionesAsync(string resumenCaso)
        {
            var sys = "Eres un asistente clínico para psicología. Sugerencias basadas en evidencia (CBT, sistémico, conductual), sin reemplazar criterio clínico. Español.";
            var user = $"Sugiere intervenciones y ejercicios concretos (listas con viñetas) para este caso:\n{resumenCaso}";
            return await ChatAsync(sys, user, temperature: 0.5);
        }

        public async Task<string> SugerirHipotesisDxAsync(string resumenCaso)
        {
            var sys = "Eres un asistente clínico. Sugerirás hipótesis diagnósticas tentativas (no definitivas) y qué información faltante sería útil. Español.";
            var user = $"Con base en este caso, sugiere hipótesis diagnósticas tentativas (no confirmadas) y señales para descartar/confirmar. Caso:\n{resumenCaso}";
            return await ChatAsync(sys, user, temperature: 0.3);
        }

        public async Task<string> ResumirHistoriaAsync(string historiaLarga)
        {
            var sys = "Eres un asistente clínico. Resume en bullets claros (≤10 ítems) en español.";
            var user = $"Resume la historia clínica en bullets clave para handoff o reporte:\n{historiaLarga}";
            return await ChatAsync(sys, user, temperature: 0.2);
        }

        public async Task<string> DetectarPatronesEvolucionAsync(string notasCronologicas)
        {
            var sys = "Eres un asistente clínico. Identifica patrones de evolución (mejoras, recaídas, adherencia) en español.";
            var user = $"Analiza estas notas cronológicas y lista patrones relevantes:\n{notasCronologicas}";
            return await ChatAsync(sys, user, temperature: 0.2);
        }

        public async Task<string> SugerirTestsAsync(string sintomasReporte)
        {
            var sys = "Eres un asistente clínico. Sugiere tests/cuestionarios psicológicos apropiados y explica por qué. Español.";
            var user = $"Según estos síntomas, sugiere tests (ej. BDI, STAI, M-CHAT, etc.) y por qué aplicar cada uno:\n{sintomasReporte}";
            return await ChatAsync(sys, user, temperature: 0.4);
        }

        public record RiesgoOut(string Nivel, string[] Razones, bool BanderaInmediata);
        public async Task<RiesgoOut> DetectarRiesgoAsync(string texto)
        {
            var sys = "Eres un asistente clínico de seguridad. Clasifica nivel de riesgo (ninguno, bajo, moderado, alto, critico) y devuelve JSON.";
            var user = $@"Texto a evaluar (español):
{texto}

Devuelve solo JSON:
{{
  ""nivel"": ""ninguno|bajo|moderado|alto|critico"",
  ""razones"": [""..."",""...""],
  ""banderaInmediata"": true|false
}}";
            var text = await ChatAsync(sys, user);
            var json = TryExtractJson(text);
            var r = JsonSerializer.Deserialize<RiesgoOut>(json, jsonOpts)
                    ?? new RiesgoOut("ninguno", Array.Empty<string>(), false);
            return r with { Nivel = r.Nivel?.ToLowerInvariant() ?? "ninguno", Razones = r.Razones ?? Array.Empty<string>() };
        }

        private static string TryExtractJson(string s)
        {
            // intenta recortar hasta el primer '{' y último '}' para parsear
            var start = s.IndexOf('{');
            var end = s.LastIndexOf('}');
            if (start >= 0 && end > start) return s.Substring(start, end - start + 1);
            return s;
        }
    }
}

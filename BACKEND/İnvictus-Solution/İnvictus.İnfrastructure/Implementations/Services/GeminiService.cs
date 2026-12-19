using Invictus.Application.Abstractions.DTOs.Workout;
using Invictus.Application.Abstractions.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Invictus.Infrastructure.Implementations.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public GeminiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<AiPlanDto> ConvertPlanTextToJsonAsync(string planText)
        {
            var apiKey = _configuration["Gemini:ApiKey"];
            string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var prompt = $@"
        Aşağıdakı idman planı mətnini analiz et və yalnız bu JSON formatında cavab qaytar (heç bir əlavə söz yazma, yalnız JSON olsun):
        {{
            ""name"": ""Planın adı"", ""difficulty"": ""Beginner"", ""durationWeeks"": 4,
            ""days"": [
                {{
                    ""dayNumber"": 1, ""muscleGroup"": ""Sinə"",
                    ""exercises"": [ {{ ""exerciseName"": ""Bench Press"", ""sets"": 3, ""reps"": ""12"", ""note"": ""Asta"" }} ]
                }}
            ]
        }}
        Qeyd: reps həmişə string olmalıdır. Məsələn: ""12"" və ya ""10-12"".
        Analiz ediləcək plan mətni:
        {planText}";

            var payload = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(endpoint, content);
            if (!response.IsSuccessStatusCode) throw new Exception("AI transformasiya xətası.");

            var responseString = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(responseString);
            var aiJsonOutput = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            aiJsonOutput = aiJsonOutput.Replace("```json", "").Replace("```", "").Trim();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<AiPlanDto>(aiJsonOutput, options);
        }
    }
}

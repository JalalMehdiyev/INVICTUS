using Invictus.Application.Abstractions.DTOs.Workout;
using Invictus.Application.Abstractions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Invictus.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AiController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWorkoutPlanService _workoutPlanService;
        private readonly ILogger<AiController> _logger;

        public AiController(
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
            IWorkoutPlanService workoutPlanService,
            ILogger<AiController> logger)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _workoutPlanService = workoutPlanService;
            _logger = logger;
        }

        // ==========================================
        // 1. AI-DAN PLAN YARATMAQ (Sənin köhnə kodun)
        // ==========================================
        [HttpPost("ask")]
        public async Task<IActionResult> AskAi([FromBody] AiRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Sual boş ola bilməz.");
            }

            var apiKey = _configuration["Gemini:ApiKey"];
            string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={apiKey}";

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = request.Prompt }
                        }
                    }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.PostAsync(endpoint, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Gemini API error: {StatusCode} - {Body}", response.StatusCode, responseString);
                    return StatusCode(502, "AI xidməti ilə əlaqə zamanı xəta baş verdi.");
                }

                using JsonDocument doc = JsonDocument.Parse(responseString);
                var answer = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text").GetString();

                return Ok(new { answer = answer });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AskAi failed.");
                return StatusCode(500, "Daxili xəta baş verdi.");
            }
        }

        // ==========================================
        // 2. YARADILMIŞ PLANI YADDA SAXLAMAQ (YENİ)
        // ==========================================
        [HttpPost("save-plan")]
        public async Task<IActionResult> SavePlan([FromBody] SavePlanRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.PlanText))
            {
                return BadRequest("Plan mətni boş ola bilməz.");
            }

            // Token-dən istifadəçi ID-sini oxuyuruq
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized("İstifadəçi tapılmadı və ya token etibarsızdır.");
            }

            try
            {
                // Bütün çətin işi (AI-dan JSON almaq, entity-lərə map etmək və bazaya yazmaq) Service-ə həvalə edirik
                var result = await _workoutPlanService.SaveAiGeneratedPlanAsync(userId, request.PlanText);

                if (result)
                {
                    return Ok(new { message = "Plan uğurla yadda saxlanıldı!" });
                }

                return BadRequest("Planı yadda saxlamaq mümkün olmadı.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SavePlan failed for user {UserId}.", userId);
                return StatusCode(500, "Daxili xəta baş verdi.");
            }
        }
        [HttpGet("my-plan")]
        public async Task<IActionResult> GetMyPlan()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
            {
                return Unauthorized("İstifadəçi tapılmadı.");
            }

            try
            {
                // Service-dən tam planı çəkirik
                var plan = await _workoutPlanService.GetCurrentPlanAsync(userId);

                if (plan == null)
                {
                    return NotFound("Aktiv plan tapılmadı.");
                }

                // Təmiz JSON obyekti yaradırıq
                var result = new
                {
                    planName = plan.Name,
                    difficulty = plan.Difficulty,
                    durationWeeks = plan.DurationWeeks,
                    days = plan.WorkoutDays.OrderBy(d => d.DayNumber).Select(d => new
                    {
                        Id = d.Id,
                        dayNumber = d.DayNumber,
                        muscleGroup = d.MuscleGroup,
                        exercises = d.Exercises.Select(e => new
                        {
                            exerciseName = e.ExerciseName,
                            sets = e.Sets,
                            reps = e.Reps,
                            note = e.Note
                        }).ToList()
                    }).ToList()
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetMyPlan failed for user {UserId}.", userId);
                return StatusCode(500, "Daxili xəta baş verdi.");
            }
        }
    }

    // Frontend-dən gələn sualı qəbul etmək üçün
    public class AiRequest
    {
        public string Prompt { get; set; }
    }
}
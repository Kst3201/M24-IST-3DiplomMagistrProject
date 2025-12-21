using DiplomMagistrProject.Application.ViewModels.Business.PCs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace DiplomMagistrProject.Application.Controllers.API
{
    using DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions;
    using DiplomMagistrProject.Application.Services.PersonalComputer;
    using DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/pc")]
    public class PCApiController : ControllerBase
    {
        private readonly IPCBuildService _pcBuildService;
        private readonly ILogger<PCApiController> _logger;

        public PCApiController(IPCBuildService pcBuildService, ILogger<PCApiController> logger)
        {
            _pcBuildService = pcBuildService;
            _logger = logger;
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchPCBuilds([FromBody] SearchRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.SelectedPreset))
                {
                    return BadRequest(new { message = "Выберите тип сборки" });
                }

                if (request.Cost <= 0)
                {
                    return BadRequest(new { message = "Укажите корректный бюджет" });
                }

                var preset = GetPresetByName(request.SelectedPreset);
                if (preset == null)
                {
                    return BadRequest(new { message = "Неизвестный тип сборки" });
                }

                var function = new WeightAverageOfPeaksDeffuzifyFunction();
                var pcs = await _pcBuildService.GetPComputersByPreset(preset, function, request.Cost);

                return Ok(pcs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске сборок ПК");
                return StatusCode(500, new { message = "Внутренняя ошибка сервера" });
            }
        }

        private IPCPreset? GetPresetByName(string name)
        {
            var presetCreator = new PCPresetCreator();
            var presets = presetCreator.CreateAll();
            return presets.FirstOrDefault(p => p.Name == name);
        }
    }
    public class SearchRequest
    {
        public string SelectedPreset { get; set; } = string.Empty;
        public double Cost { get; set; }
    }
}

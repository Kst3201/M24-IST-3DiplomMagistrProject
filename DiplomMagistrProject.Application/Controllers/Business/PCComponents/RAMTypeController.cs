using DiplomMagistrProject.Application.Services.RAM.RAMType;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class RAMTypeController : Controller
    {
        private readonly IRAMTypeService _ramTypeService;

        public RAMTypeController(IRAMTypeService ramTypeService)
        {
            _ramTypeService = ramTypeService;
        }

        public async Task<IActionResult> Index(string search = "")
        {
            var ramTypesDto = await _ramTypeService.GetAll();

            // Фильтрация по поиску
            if (!string.IsNullOrEmpty(search))
            {
                ramTypesDto = ramTypesDto.Where(r =>
                    r.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var ramTypes = ramTypesDto.Select(dto => new RAMTypeViewModel(dto)).ToList();

            var model = new RAMTypesViewModel
            {
                RAMTypes = ramTypes,
                CurrentRAMType = new RAMTypeViewModel(),
                SearchTerm = search
            };

            // Восстанавливаем сообщения из TempData
            if (TempData["Message"] != null)
            {
                model.Message = TempData["Message"]?.ToString() ?? string.Empty;
                model.MessageType = TempData["MessageType"]?.ToString() ?? string.Empty;
            }

            return View(model);
        }

        // POST: RAMTypes/Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(RAMTypesViewModel model)
        {
            // Отладочный вывод в консоль
            foreach (var key in ModelState.Keys)
            {
                var entry = ModelState[key];
                foreach (var error in entry.Errors)
                {
                    Console.WriteLine($"Key: {key}, Error: {error.ErrorMessage}");
                }
            }

            if (!ModelState.IsValid)
            {
                // Перезагружаем данные при ошибке валидации
                var ramTypesDto = await _ramTypeService.GetAll();
                model.RAMTypes = ramTypesDto.Select(dto => new RAMTypeViewModel(dto)).ToList();
                return View("Index", model);
            }

            try
            {
                var dto = new RAMTypeDTO(
                    model.CurrentRAMType.ID,
                    model.CurrentRAMType.Name,
                    model.CurrentRAMType.ScoreOne,
                    model.CurrentRAMType.ScoreTwo,
                    model.CurrentRAMType.ScoreThree,
                    model.CurrentRAMType.ScoreFour,
                    model.CurrentRAMType.ScoreFive
                );

                if (model.IsEditing)
                {
                    // Обновление существующего
                    await _ramTypeService.Update(dto);
                    TempData["Message"] = $"Тип RAM '{dto.Name}' успешно обновлен";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    // Создание нового
                    await _ramTypeService.Add(dto);
                    TempData["Message"] = $"Тип RAM '{dto.Name}' успешно добавлен";
                    TempData["MessageType"] = "success";
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Ошибка: {ex.Message}";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("Index");
        }
        
        // POST: RAMTypes/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _ramTypeService.Remove(id);
                TempData["Message"] = "Тип RAM успешно удален";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Ошибка удаления: {ex.Message}";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("Index");
        }

        // GET: RAMTypes/GetById/{id} (для AJAX запросов)
        [HttpGet]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var ramTypeDto = await _ramTypeService.GetByID(id);
                if (ramTypeDto == null)
                    return NotFound();

                return Json(new
                {
                    id = ramTypeDto.ID,
                    name = ramTypeDto.Name,
                    scoreOne = ramTypeDto.ScoreOne,
                    scoreTwo = ramTypeDto.ScoreTwo,
                    scoreThree = ramTypeDto.ScoreThree,
                    scoreFour = ramTypeDto.ScoreFour,
                    scoreFive = ramTypeDto.ScoreFive
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}

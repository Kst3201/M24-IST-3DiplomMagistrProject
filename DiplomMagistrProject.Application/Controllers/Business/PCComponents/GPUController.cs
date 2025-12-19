using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard.GPU;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class GPUController : Controller
    {
        private readonly IGPUService _service;

        public GPUController(IGPUService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string search = "", string sortBy = "Name")
        {
            // Получаем типы памяти в формате RAMTypeInfoViewModel
            var viewModel = new GPUsViewModel()
            {
                Items = (await _service.GetAllSearch(search)).Select(item => new GPUViewModel(item)).ToList(),
                SearchTerm = search,
                SortBy = sortBy
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(GPUsViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {// Перезагружаем типы памяти при ошибке валидации
                viewModel.Items = (await _service.GetAll()).Select(item => new GPUViewModel(item)).ToList();
                return View("Index", viewModel);
            }
            try
            {
                GPUViewModel cur = viewModel.SelectedItem;
                var data = new GPUDTO(cur.ID, cur.Name, cur.Manufacturer, cur.Model, cur.BaseFrequency, cur.CountUniversalProcessors, cur.CountTexturerBlocks,
                    cur.CountRasterizationBlocks, cur.CountRTCores, cur.CountTensorCores);
                if (viewModel.IsEditing)
                {
                    await _service.Update(data);
                    TempData["Message"] = "Процессор успешно обновлен";
                    TempData["MessageType"] = "success";
                }
                else
                {
                    await _service.Add(data);
                    TempData["Message"] = "Процессор успешно добавлен";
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.Remove(id);
                TempData["Message"] = "Видеочип успешно удален";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Ошибка удаления: {ex.Message}";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GetItem(int id)
        {
            var dto = await _service.GetByID(id);
            if (dto == null)
                return NotFound();

            return Json(new
            {
                dto.ID,
                dto.Name,
                dto.Manufacturer,
                dto.Model,
                dto.BaseFrequency,
                dto.CountUniversalProcessors,
                dto.CountTexturerBlocks,
                dto.CountRasterizationBlocks,
                dto.CountRTCores,
                dto.CountTensorCores
            });

        }
    }
}

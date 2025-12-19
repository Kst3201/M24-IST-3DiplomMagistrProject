using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class DriveController : Controller
    {
        private readonly IDriveService _service;

        public DriveController(IDriveService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string search = "", string sortBy = "Name")
        {
            // Получаем типы памяти в формате RAMTypeInfoViewModel
            var viewModel = new DrivesViewModel()
            {
                Items = (await _service.GetAllAsync(search)).Select(item => new DriveViewModel(item)).ToList(),
                SearchTerm = search,
                SortBy = sortBy
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(DrivesViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {// Перезагружаем типы памяти при ошибке валидации
                viewModel.Items = (await _service.GetAll()).Select(item => new DriveViewModel(item)).ToList();
                return View("Index", viewModel);
            }
            try
            {
                DriveViewModel cur = viewModel.SelectedItem;
                var data = new DriveDTO(cur.ID, cur.Name, cur.Manufacturer, cur.Model, cur.Capacity, cur.SpeedData, cur.Price, cur.ConnectionInterface);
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
                TempData["Message"] = "Процессор успешно удален";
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
                dto.Capacity,
                dto.SpeedData,
                dto.Price,
                dto.ConnectionInterface
            });

        }
    }
}

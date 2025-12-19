using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.Motherboard;
using DiplomMagistrProject.Application.Services.RAM.RAMType;
using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class MotherboardController : Controller
    {
        private readonly IMotherboardService _service;
        private readonly IRAMTypeService _ramTypeService;

        public MotherboardController(IMotherboardService service, IRAMTypeService ramTypeService)
        {
            _service = service;
            _ramTypeService = ramTypeService;
        }

        public async Task<IActionResult> Index(string search = "", string sortBy = "Name")
        {
            var ramTypes = (await _ramTypeService.GetAll()).Select(item => new RAMTypeInfoViewModel(item.ID, item.Name)).ToList();


            // Получаем типы памяти в формате RAMTypeInfoViewModel
            var viewModel = new MotherboardsViewModel()
            {
                Items = (await _service.GetAllSearch(search)).Select(item => new MotherboardViewModel(item)).ToList(),
                RAMTypes = ramTypes,
                SearchTerm = search,
                SortBy = sortBy
            };

            if (viewModel.SelectedItem != null && viewModel.SelectedItem.ID > 0)
            {
                viewModel.SelectedItem.RAMTypeID = viewModel.RAMTypes.FirstOrDefault()?.ID ?? 0;
            }
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(MotherboardsViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {// Перезагружаем типы памяти при ошибке валидации
                viewModel.Items = (await _service.GetAll()).Select(item => new MotherboardViewModel(item)).ToList();
                return View("Index", viewModel);
            }
            try
            {
                MotherboardViewModel cur = viewModel.SelectedItem;
                var data = new MotherboardDTO(cur.ID, cur.Name, cur.Manufacturer, cur.Model, cur.Size, cur.Socket, cur.RAMTypeID, cur.RAMCountSlots,
                    cur.MaxRAMValue, cur.MaxRAMFrequency, cur.PCIEInterface, cur.CountPCIEX16Slots, cur.CountM2Slots, cur.CountSATASlots, cur.Price);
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
                dto.Size,
                dto.Socket,
                dto.RAMTypeID,
                dto.RAMCountSlots,
                dto.MaxRAMValue,
                dto.MaxRAMFrequency,
                dto.PCIEInterface,
                dto.CountPCIEX16Slots,
                dto.CountM2Slots,
                dto.CountSATASlots,
                dto.Price
            });

        }
    }
}

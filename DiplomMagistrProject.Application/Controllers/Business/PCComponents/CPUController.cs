using DiplomMagistrProject.Application.Controllers.Business.PCBuild;
using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.Services.RAM.RAMType;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class CPUController : Controller
    {
        private readonly ICPUService _service;
        private readonly IRAMTypeService _ramTypeService;

        public CPUController(ICPUService service, IRAMTypeService ramTypeService)
        {
            _service = service;
            _ramTypeService = ramTypeService;
        }

        public async Task<IActionResult> Index(string search = "", string sortBy = "Name")
        {
            // Получаем типы памяти в формате RAMTypeInfoViewModel
            var ramTypeDTOs = await _ramTypeService.GetAll();
            var ramTypes = ramTypeDTOs.Select(item => new RAMTypeInfoViewModel(item.ID, item.Name));
            var viewModel = new CPUsViewModel()
            {
                CPUs = (await _service.GetAllAsync(search)).Select(item => new CPUViewModel(item)).ToList(),
                RAMTypes = ramTypes.ToList(),
                SearchTerm = search,
                SortBy = sortBy
            };

            if (viewModel.CurrentCPU != null && viewModel.CurrentCPU.ID > 0)
            {
                viewModel.CurrentCPU.RAMTypeID = viewModel.RAMTypes.FirstOrDefault()?.ID ?? 0;
            }
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CPUsViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {// Перезагружаем типы памяти при ошибке валидации
                var ramTypes = await _ramTypeService.GetAll();
                viewModel.RAMTypes = ramTypes.Select(r => new RAMTypeInfoViewModel(r.ID, r.Name)).ToList();
                viewModel.CPUs = (await _service.GetAll()).Select(item => new CPUViewModel(item)).ToList();
                return View("Index", viewModel);
            }
            try
            {
                CPUViewModel cur = viewModel.CurrentCPU;
                var data = new CPUDTO(cur.ID, cur.Name, cur.Manufacturer, cur.Model, cur.SocketName, cur.CountCores, cur.CountThreads, cur.BaseFrequency, cur.Price, cur.RAMTypeID);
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
        public async Task<IActionResult> GetCPU(int id)
        {
            var cpu = await _service.GetByID(id);
            if (cpu == null)
                return NotFound();

            // Получаем название типа памяти
            var ramTypes = await _ramTypeService.GetAll();
            var ramType = ramTypes.FirstOrDefault(r => r.ID == cpu.RAMTypeID);

            return Json(new
            {
                cpu.ID,
                cpu.Name,
                cpu.Manufacturer,
                cpu.Model,
                cpu.SocketName,
                cpu.CountCores,
                cpu.CountThreads,
                cpu.BaseFrequency,
                cpu.Price,
                cpu.RAMTypeID,
                RAMTypeName = ramType?.Name
            });

        }
    }
}

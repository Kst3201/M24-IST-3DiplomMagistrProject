using DiplomMagistrProject.Application.Services.RAM;
using DiplomMagistrProject.Application.Services.RAM.RAMType;
using DiplomMagistrProject.Application.Services.VideoCard;
using DiplomMagistrProject.Application.Services.VideoCard.GPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard.GPU;
using Microsoft.AspNetCore.Mvc;

namespace DiplomMagistrProject.Application.Controllers.Business.PCComponents
{
    public class VideoCardController : Controller
    {
        private readonly IVideoCardService _service;
        private readonly IGPUService _gpuService;
        private readonly IRAMTypeService _ramTypeService;

        public VideoCardController(IVideoCardService service, IRAMTypeService ramTypeService, IGPUService gpuService)
        {
            _service = service;
            _gpuService = gpuService;
            _ramTypeService = ramTypeService;
        }

        public async Task<IActionResult> Index(string search = "", string sortBy = "Name")
        {
            var gpus = (await _gpuService.GetAll()).Select(item => new GPUInfoViewModel(item)).ToList();


            // Получаем типы памяти в формате RAMTypeInfoViewModel
            var viewModel = new VideoCardsViewModel()
            {
                Items = (await _service.GetAllSearch(search)).Select(item => new VideoCardViewModel(item)).ToList(),
                GPUs = gpus,
                SearchTerm = search,
                SortBy = sortBy
            };

            if (viewModel.SelectedItem != null && viewModel.SelectedItem.ID > 0)
            {
                viewModel.SelectedItem.GPUID = viewModel.GPUs.FirstOrDefault()?.ID ?? 0;
            }
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(VideoCardsViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {// Перезагружаем типы памяти при ошибке валидации
                viewModel.Items = (await _service.GetAll()).Select(item => new VideoCardViewModel(item)).ToList();
                return View("Index", viewModel);
            }
            try
            {
                VideoCardViewModel cur = viewModel.SelectedItem;
                var data = new VideoCardDTO(cur.ID, cur.Name, cur.Manufacturer, cur.Model, cur.GPUID, cur.PCIEInterface,
                    cur.CountPCIELines, cur.RecommendedBlockPower, cur.CountPinsAdditionalPower, cur.CapacityVideoMemory, cur.MaxThroughputCapacity,
                    cur.MemoryFrequency, cur.CountMonitors, cur.Price);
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
                dto.GPUID,
                dto.PCIEInterface,
                dto.CountPCIELines,
                dto.RecommendedBlockPower,
                dto.CountPinsAdditionalPower,
                dto.CapacityVideoMemory,
                dto.MaxThroughputCapacity,
                dto.MemoryFrequency,
                dto.CountMonitors,
                dto.Price
            });

        }
    }
}

using DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions;
using DiplomMagistrProject.Application.Services.PersonalComputer;
using DiplomMagistrProject.Application.ViewModels.Business;
using DiplomMagistrProject.Application.ViewModels.Business.PCs;
using DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DiplomMagistrProject.Application.Controllers.Business.PCBuild
{
    public class PCBuildController : Controller
    {
        private readonly IPCBuildService _service;
        private readonly IEnumerable<IPCPreset> _presets;
        private readonly PCBuildHelper _helper;
        private readonly PCPresetCreator _creator;

        public PCBuildController(IPCBuildService service)
        {
            _service = service;
            _creator = new PCPresetCreator();
            _presets = _creator.CreateAll();
            _helper = new PCBuildHelper();
        }

        public IActionResult Index()
        {
            return View(new PCBuildViewModel
            {
                Presets = _presets,
                Cost = 50000
            });
        }
    }
}

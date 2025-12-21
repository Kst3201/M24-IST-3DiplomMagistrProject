using DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions;
using DiplomMagistrProject.Application.ViewModels.Business.PCs;
using DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets;

namespace DiplomMagistrProject.Application.Services.PersonalComputer
{
    public interface IPCBuildService
    {
        Task<IEnumerable<PCViewModel>> GetPComputersByPreset(IPCPreset preset, IDefuzzifyFunction function, double cost);

    }
}

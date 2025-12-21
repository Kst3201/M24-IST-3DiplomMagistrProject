using DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCs
{
    public class PCBuildViewModel
    {
        public IEnumerable<IPCPreset> Presets { get; set; } = new List<IPCPreset>();
        public string? SelectedPreset { get; set; }
        public double Cost { get; set; }
        public IEnumerable<PCViewModel> PCs { get; set; } = new List<PCViewModel>();
        public int? SelectedPCID { get; set; }
        public PCViewModel? SelectedPC { get; set; }

        public string Message { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;


        public string SearchTerm { get; set; } = string.Empty;
        public string SortBy { get; set; } = "Name";
        public bool SortAscending { get; set; } = true;


    }
}

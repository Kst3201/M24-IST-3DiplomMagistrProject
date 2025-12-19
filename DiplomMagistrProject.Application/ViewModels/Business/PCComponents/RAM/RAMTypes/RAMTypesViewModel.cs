namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes
{
    public class RAMTypesViewModel
    {
        public List<RAMTypeViewModel> RAMTypes { get; set; } = new List<RAMTypeViewModel>();
        public RAMTypeViewModel CurrentRAMType { get; set; } = new RAMTypeViewModel();
        public bool IsEditing { get; set; } = false;
        public string Message { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty; // "success", "error", "info"
        public string SearchTerm { get; set; } = string.Empty;
    }
}

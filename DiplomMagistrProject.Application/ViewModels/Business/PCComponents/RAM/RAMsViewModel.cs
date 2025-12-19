using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM
{
    public class RAMsViewModel
    {
        public RAMViewModel SelectedItem { get; set; } = new RAMViewModel();
        public List<RAMViewModel> Items { get; set; } = new();
        public RAMTypeInfoViewModel? SelectedRAMType { get; set; }
        public List<RAMTypeInfoViewModel> RAMTypes { get; set; } = new();
        public bool IsEditing
        {
            get
            {
                int id = SelectedItem?.ID ?? 0;
                return !(id == 0);
            }
        }
        public string Message { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;


        public string SearchTerm { get; set; } = string.Empty;
        public string SortBy { get; set; } = "Name";
        public bool SortAscending { get; set; } = true;
    }
}

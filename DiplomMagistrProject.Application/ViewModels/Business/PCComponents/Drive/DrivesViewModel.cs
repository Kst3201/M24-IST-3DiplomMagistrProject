using DiplomMagistrProject.Application.ViewModels.Buisness.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive
{
    public class DrivesViewModel
    {
        public DriveViewModel SelectedItem { get; set; } = new DriveViewModel();
        public List<DriveViewModel> Items { get; set; } = new();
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

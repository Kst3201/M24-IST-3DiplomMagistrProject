using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM.RAMTypes;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard.GPU;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard
{
    public class VideoCardsViewModel
    {
        public VideoCardViewModel SelectedItem { get; set; } = new VideoCardViewModel();
        public List<VideoCardViewModel> Items { get; set; } = new();
        public GPUInfoViewModel? GPUInfo { get; set; }
        public List<GPUInfoViewModel> GPUs { get; set; } = new();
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

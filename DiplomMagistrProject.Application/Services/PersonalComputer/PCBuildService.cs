using DiplomMagistrProject.Application.Services.CPU;
using DiplomMagistrProject.Application.Services.Drive;
using DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions;
using DiplomMagistrProject.Application.Services.Motherboard;
using DiplomMagistrProject.Application.Services.RAM;
using DiplomMagistrProject.Application.Services.VideoCard;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard;
using DiplomMagistrProject.Application.ViewModels.Business.PCs;
using DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.Threading.Tasks;

namespace DiplomMagistrProject.Application.Services.PersonalComputer
{

    public class PCBuildService : IPCBuildService
    {
        private const int PCBUFFERSIZE = 10;
        private readonly IDefuzzifyFunction _function;
        private readonly ICPUService _cpuService;
        private readonly IMotherboardService _motherboardService;
        private readonly IRAMService _ramService;
        private readonly IVideoCardService _videoCardService;
        private readonly IDriveService _driveService;

        public PCBuildService(ICPUService cpuService, IMotherboardService motherboardService, IRAMService ramService,
            IVideoCardService videoCardService, IDriveService driveService)
        {
            _function = new WeightAverageOfPeaksDeffuzifyFunction();
            _cpuService = cpuService;
            _motherboardService = motherboardService;
            _ramService = ramService;
            _videoCardService = videoCardService;
            _driveService = driveService;
        }

        public async Task<IEnumerable<PCViewModel>> GetPComputersByPreset(IPCPreset preset, IDefuzzifyFunction function, double cost)
        {
            ScoreComparer comparer = new ScoreComparer(_function);
            List<CPUInfoViewModel> cpus = await GetCPUs();
            cpus.Sort((x, y) => comparer.Compare(x.TotalScore, y.TotalScore));
            List<MotherboardInfoViewModel> motherboards = await GetMotherboards();
            motherboards.Sort((x, y) => comparer.Compare(x.TotalScore, y.TotalScore));
            List<DriveInfoViewModel> drives = await GetDrives();
            drives.Sort((x, y) => comparer.Compare(x.TotalScore, y.TotalScore));
            List<RAMInfoViewModel> rams = await GetRAMs();
            rams.Sort((x, y) => comparer.Compare(x.TotalScore, y.TotalScore));
            List<VideoCardInfoViewModel> videoCards = await GetVideoCard();
            videoCards.Sort((x, y) => comparer.Compare(x.TotalScore, y.TotalScore));
            PriorityQueue<PCViewModel, double> result = new PriorityQueue<PCViewModel, double>(PCBUFFERSIZE);
            int id = 0;
            foreach (var cpu in cpus)
            {
                foreach (var motherboard in motherboards)
                {
                    if (motherboard.Socket.ToLower().Trim() != cpu.SocketName.ToLower().Trim() ||
                        motherboard.RAMTypeID != cpu.RAMTypeID) continue;
                    foreach (var drive in drives)
                    {
                        string intrf = drive.ConnectionInterface.ToLower().Trim();
                        if (intrf == "sata" && motherboard.CountSATASlots <= 0) continue;
                        if (intrf == "m2" && motherboard.CountM2Slots <= 0) continue;
                        foreach (var ram in rams)
                        {
                            if (cpu.RAMTypeID != ram.RAMTypeID) continue;
                            foreach (var videoCard in videoCards)
                            {
                                string pcieInterface = videoCard.PCIEInterface.ToLower().Trim();
                                int countPCIELines = videoCard.CountPCIELines + videoCard.CountPinsAdditionalPower;
                                if (pcieInterface.Equals(motherboard.PCIEInterface.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                                if (countPCIELines > (motherboard.CountPCIEX16Slots * 16)) continue;
                                double sum = cpu.Price + motherboard.Price + drive.Price + ram.Price + videoCard.Price;
                                if (sum > cost * 1.05) continue;
                                PCViewModel pc = new PCViewModel(++id, cpu, motherboard, ram, videoCard, drive, preset, function);
                                if (result.Count < PCBUFFERSIZE)
                                {
                                    result.Enqueue(pc, pc.TotalDefuzScore);
                                }
                                else
                                {
                                    result.TryPeek(out PCViewModel? worstPC, out double worstScore);
                                    if (pc.TotalDefuzScore > worstScore)
                                    {
                                        result.Dequeue();
                                        result.Enqueue(pc, pc.TotalDefuzScore);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            List<PCViewModel> resultList = result.UnorderedItems.Select(x => x.Element).ToList();
            resultList.Sort((x, y) => comparer.Compare(x.TotalScore, y.TotalScore));
            return resultList;
        }

        private async Task<List<CPUInfoViewModel>> GetCPUs()
        {
            List<CPUDTO> cpus = (await _cpuService.GetAll()).ToList();
            return cpus.Select(item => new CPUInfoViewModel(item)).ToList();
        }

        private async Task<List<MotherboardInfoViewModel>> GetMotherboards()
        {
            List<MotherboardDTO> motherboards = (await _motherboardService.GetAll()).ToList();
            return motherboards.Select(item => new MotherboardInfoViewModel(item)).ToList();
        }

        private async Task<List<DriveInfoViewModel>> GetDrives()
        {
            List<DriveDTO> drives = (await _driveService.GetAll()).ToList();
            return drives.Select(item => new DriveInfoViewModel(item)).ToList();
        }

        private async Task<List<RAMInfoViewModel>> GetRAMs()
        {
            List<RAMDTO> rams = (await _ramService.GetAll()).ToList();
            return rams.Select(item => new RAMInfoViewModel(item)).ToList();
        }

        private async Task<List<VideoCardInfoViewModel>> GetVideoCard()
        {
            List<VideoCardDTO> videoCards = (await _videoCardService.GetAll()).ToList();
            return videoCards.Select(item => new VideoCardInfoViewModel(item)).ToList();
        }
    }
}

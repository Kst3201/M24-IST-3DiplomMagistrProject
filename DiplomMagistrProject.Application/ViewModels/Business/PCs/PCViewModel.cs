using DiplomMagistrProject.Application.Helpers;
using DiplomMagistrProject.Application.Services.Fuzzy.DefuzzifyFunctions;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.CPU;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Drive;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.Motherboard;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.RAM;
using DiplomMagistrProject.Application.ViewModels.Business.PCComponents.VideoCard;
using DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets;
using DiplomMagistrProject.Application.ViewModels.Business.Scores;
using System.Text.Json.Serialization;

namespace DiplomMagistrProject.Application.ViewModels.Business.PCs
{
    public class PCViewModel
    {
        public int ID { get; set; } = 0;
        public CPUInfoViewModel CPU { get; set; } = null!;
        public ScoreCoefficiented CPUScore { get; set; } = null!;
        public double CPUDefuzScore { get; set; } = 0;
        public MotherboardInfoViewModel Motherboard { get; set; } = null!;
        public ScoreCoefficiented MotherboardScore { get; set; } = null!;
        public double MotherboardDefuzScore { get; set; } = 0!;
        public RAMInfoViewModel RAM { get; set; } = null!;
        public ScoreCoefficiented RAMScore { get; set; } = null!;
        public double RAMDefuzScore { get; set; } = 0!;
        public VideoCardInfoViewModel VideoCard { get; set; } = null!;
        public ScoreCoefficiented VideoCardScore { get; set; } = null!;
        public double VideoCardDefuzScore { get; set; } = 0;
        public DriveInfoViewModel Drive { get; set; } = null!;
        public ScoreCoefficiented DriveScore { get; set; } = null!;
        public double DriveDefuzScore { get; set; } = 0!;
        public double TotalPrice { get; set; } = 0;
        public Score TotalScore { get; set; }
        public double TotalDefuzScore {  get; set; } = 0;



        public PCViewModel(int id, CPUInfoViewModel cpu, MotherboardInfoViewModel motherboard, RAMInfoViewModel ram,
            VideoCardInfoViewModel videoCard, DriveInfoViewModel drive, IPCPreset preset, IDefuzzifyFunction function)
        {
            ID = id;
            CPU = cpu;
            CPUScore = new ScoreCoefficiented(cpu.TotalScore, preset.CPUCoeff);
            Motherboard = motherboard;
            MotherboardScore = new ScoreCoefficiented(Motherboard.TotalScore, preset.MotherboardCoeff);
            RAM = ram;
            RAMScore = new ScoreCoefficiented(RAM.TotalScore, preset.RAMCoeff);
            VideoCard = videoCard;
            VideoCardScore = new ScoreCoefficiented(VideoCard.TotalScore, preset.VideoCardCoeff);
            Drive = drive;
            DriveScore = new ScoreCoefficiented(Drive.TotalScore, preset.DriveCoeff);
            TotalPrice = CPU.Price + Motherboard.Price + RAM.Price + Drive.Price + VideoCard.Price;
            TotalScore = ReassessmentHelper.Help(CPUScore, MotherboardScore, RAMScore,  VideoCardScore, DriveScore);
            CPUDefuzScore = function.Defuzzify(CPUScore);
            MotherboardDefuzScore = function.Defuzzify(MotherboardScore);
            RAMDefuzScore = function.Defuzzify(RAMScore);
            VideoCardDefuzScore = function.Defuzzify(VideoCardScore);
            DriveDefuzScore = function.Defuzzify(DriveScore);
            TotalDefuzScore = function.Defuzzify(TotalScore);

        }

        [JsonConstructor]
        public PCViewModel(int iD, CPUInfoViewModel cPU, ScoreCoefficiented cPUScore, double cPUDefuzScore,
            MotherboardInfoViewModel motherboard, ScoreCoefficiented motherboardScore, double motherboardDefuzScore,
            RAMInfoViewModel rAM, ScoreCoefficiented rAMScore, double rAMDefuzScore, VideoCardInfoViewModel videoCard,
            ScoreCoefficiented videoCardScore, double videoCardDefuzScore, DriveInfoViewModel drive, ScoreCoefficiented driveScore,
            double driveDefuzScore, double totalPrice, Score totalScore, double totalDefuzScore)
        {
            ID = iD;
            CPU = cPU;
            CPUScore = cPUScore;
            CPUDefuzScore = cPUDefuzScore;
            Motherboard = motherboard;
            MotherboardScore = motherboardScore;
            MotherboardDefuzScore = motherboardDefuzScore;
            RAM = rAM;
            RAMScore = rAMScore;
            RAMDefuzScore = rAMDefuzScore;
            VideoCard = videoCard;
            VideoCardScore = videoCardScore;
            VideoCardDefuzScore = videoCardDefuzScore;
            Drive = drive;
            DriveScore = driveScore;
            DriveDefuzScore = driveDefuzScore;
            TotalPrice = totalPrice;
            TotalScore = totalScore;
            TotalDefuzScore = totalDefuzScore;
        }
    }
}

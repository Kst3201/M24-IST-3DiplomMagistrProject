namespace DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets
{
    public interface IPCPreset
    {
        string Name { get; }
        double CPUCoeff { get; }
        double MotherboardCoeff { get; }
        double DriveCoeff { get; }
        double VideoCardCoeff { get; }
        double RAMCoeff { get; }
    }
}

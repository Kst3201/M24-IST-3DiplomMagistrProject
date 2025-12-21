namespace DiplomMagistrProject.Application.ViewModels.Business.PCs.PCPresets
{
    public class PCPreset : IPCPreset
    {
        public string Name { get; }
        public double CPUCoeff { get; }

        public double MotherboardCoeff { get; }

        public double DriveCoeff { get; }

        public double VideoCardCoeff { get; }

        public double RAMCoeff { get; }

        public PCPreset(string name, double cpuCoeff, double motherboardCoeff, double driveCoeff, double videoCardCoeff, double ramCoeff)
        {
            Name = name;
            CPUCoeff = cpuCoeff;
            MotherboardCoeff = motherboardCoeff;
            DriveCoeff = driveCoeff;
            VideoCardCoeff = videoCardCoeff;
            RAMCoeff = ramCoeff;
        }
    }
}

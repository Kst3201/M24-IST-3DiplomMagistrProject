using DiplomMagistrProject.Application.Data.Configurations;
using DiplomMagistrProject.Application.Data.Configurations.CPU;
using DiplomMagistrProject.Application.Data.Configurations.Drive;
using DiplomMagistrProject.Application.Data.Configurations.Motherboard;
using DiplomMagistrProject.Application.Data.Configurations.PersonalComputer;
using DiplomMagistrProject.Application.Data.Configurations.RAM;
using DiplomMagistrProject.Application.Data.Configurations.Service;
using DiplomMagistrProject.Application.Data.Configurations.VideoCards;
using DiplomMagistrProject.Application.Data.Configurations.VideoCards.GPU;
using DiplomMagistrProject.Application.Models.Auth;
using DiplomMagistrProject.Application.Models.Components.CPU;
using DiplomMagistrProject.Application.Models.Components.Drives;
using DiplomMagistrProject.Application.Models.Components.Motherboard;
using DiplomMagistrProject.Application.Models.Components.RAMs;
using DiplomMagistrProject.Application.Models.Components.VideoCards;
using DiplomMagistrProject.Application.Models.Components.VideoCards.GPUs;
using DiplomMagistrProject.Application.Models.PersonalComputer;
using Microsoft.EntityFrameworkCore;

namespace DiplomMagistrProject.Application.Data
{
    public class UpgradePCApplicationContext : DbContext
    {
        public UpgradePCApplicationContext(DbContextOptions<UpgradePCApplicationContext> options) : base(options) { }

        public DbSet<CPUEntity> CPUs { get; set; }
        public DbSet<CPUSocketEntity> Sockets { get; set; }
        public DbSet<CPUThreadsCountiesEntity> CPUThreadsCounties { get; set; }
        public DbSet<CPUCoreCountiesEntity> CPUCoreCounties { get; set; }
        public DbSet<CPUBaseFrequnciesEntity> CPUBaseFrequncies { get; set; }
        public DbSet<CPUPriceEntity> CPUPrices { get; set; }
        public DbSet<DriveCapacityEntity> DriveCapacities { get; set; }
        public DbSet<DriveConnectionInterfaceEntity> DriveConnectionInterfaces { get; set; }
        public DbSet<DriveEntity> Drives { get; set; }
        public DbSet<DriveSpeedDataTransferEntity> DriveDataTransferSpeeds { get; set; }
        public DbSet<DrivePriceEntity> DrivePrices { get; set; }
        public DbSet<MBCountM2SlotsEntity> MBCountM2Slots { get; set; }
        public DbSet<MBCountPCIEX16SlotsEntity> MBCountPCIEX16Slots { get; set; }
        public DbSet<MBCountSATASlotsEntity> MBCountSATASlots { get; set; }
        public DbSet<MBRAMFrequecyEntity> MBRAMFrequecies { get; set; }
        public DbSet<MBRAMSlotsCountiesEntity> MBRAMSlotsCounties { get; set; }
        public DbSet<MBRAMValueEntity> MBRAMValues { get; set; }
        public DbSet<MBSizeEntity> MBSizes { get; set; }
        public DbSet<MBPriceEntity> MBPrices { get; set; }
        public DbSet<MotherboardEntity> Motherboards { get; set; }
        public DbSet<PCEntity> PCs { get; set; }
        public DbSet<HistoryPCEntity> HistoryPCs { get; set; }
        public DbSet<RAMCountModulesEntity> RAMModulesCounties { get; set; }
        public DbSet<RAMEntity> RAMs { get; set; }
        public DbSet<RAMPriceEntity> RAMPrices { get; set; }
        public DbSet<RAMFrequencyEntity> RAMFrequencies { get; set; }
        public DbSet<RAMSingleModuleCapacityEntity> RAMSingleModuleCapacities { get; set; }
        public DbSet<RAMTypeEntity> RAMTypes { get; set; }
        public DbSet<RoleEntity> Roles { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<GPUCountRasterizationBlocksEntity> GPURasterizationBlocksCounties { get; set; }
        public DbSet<GPUCountRTCoresEntity> GPURTCoresCounties { get; set; }
        public DbSet<GPUCountTensorCoresEntity> GPUTensorCoresCounties { get; set; }
        public DbSet<GPUCountTexturerBlocksEntity> GPUTexturesBlocksCounties { get; set; }
        public DbSet<GPUCountUniversalProcessorsEntity> GPUUniversalProcessorsCounties { get; set; }
        public DbSet<GPUEntity> GPUs { get; set; }
        public DbSet<GPUFrequencyEntity> GPUFrequencies { get; set; }
        public DbSet<PCIEInterfaceEntity> PCIEInterfaces { get; set; }
        public DbSet<VCCapacityVideoMemoryEntity> VCVideoMemoryCapacities { get; set; }
        public DbSet<VCCountMonitorsEntity> VCMonitorsCounties { get; set; }
        public DbSet<VCMemoryFrequencyEntity> VCMemoryFrequencies { get; set; }
        public DbSet<VCThroughputCapacityEntity> VCThroughputCapacities { get; set; }
        public DbSet<VCPriceEntity> VCPrices { get; set; }
        public DbSet<VideoCardEntity> VideoCards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration(new ScoredConfiguration());
            //modelBuilder.ApplyConfiguration(new IntValueScoredConfiguration());
            modelBuilder.ApplyConfiguration(new CPUBaseFrequenciesConfiguration());
            modelBuilder.ApplyConfiguration(new CPUConfiguration());
            modelBuilder.ApplyConfiguration(new CPUCoreCountiesConfiguration());
            modelBuilder.ApplyConfiguration(new CPUSocketConfiguration());
            modelBuilder.ApplyConfiguration(new CPUThreadsCountiesConfiguration());
            modelBuilder.ApplyConfiguration(new CPUPriceConfiguration());
            modelBuilder.ApplyConfiguration(new DriveCapacityConfiguration());
            modelBuilder.ApplyConfiguration(new DriveConfiguration());
            modelBuilder.ApplyConfiguration(new DriveConnectionInterfaceConfiguration());
            modelBuilder.ApplyConfiguration(new DriveSpeedDataTransferConfiguration());
            modelBuilder.ApplyConfiguration(new DrivePriceConfiguration());
            modelBuilder.ApplyConfiguration(new MBCountM2SlotsConfiguration());
            modelBuilder.ApplyConfiguration(new MBCountPCIEX16SlotsConfiguration());
            modelBuilder.ApplyConfiguration(new MBCountSATASlotsConfiguration());
            modelBuilder.ApplyConfiguration(new MBRAMFrequencyConfiguration());
            modelBuilder.ApplyConfiguration(new MBRAMSlotsCountiesConfiguration());
            modelBuilder.ApplyConfiguration(new MBRAMValueConfiguration());
            modelBuilder.ApplyConfiguration(new MBSizeConfiguration());
            modelBuilder.ApplyConfiguration(new MBPriceConfiguration());
            modelBuilder.ApplyConfiguration(new MotherboardConfiguration());
            modelBuilder.ApplyConfiguration(new HistoryPCConfiguration());
            modelBuilder.ApplyConfiguration(new PCConfiguration());
            modelBuilder.ApplyConfiguration(new RAMConfiguration());
            modelBuilder.ApplyConfiguration(new RAMCountModulesConfiguration());
            modelBuilder.ApplyConfiguration(new RAMFrequencyConfiguration());
            modelBuilder.ApplyConfiguration(new RAMSingleModuleCapacityConfiguration());
            modelBuilder.ApplyConfiguration(new RAMTypeConfiguration());
            modelBuilder.ApplyConfiguration(new RAMPriceConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new GPUConfiguration());
            modelBuilder.ApplyConfiguration(new GPUCountRasterizationBlocksConfiguration());
            modelBuilder.ApplyConfiguration(new GPUCountRTCoresConfiguration());
            modelBuilder.ApplyConfiguration(new GPUCountTensorCoresConfiguration());
            modelBuilder.ApplyConfiguration(new GPUCountTexturerBlocksConfiguration());
            modelBuilder.ApplyConfiguration(new GPUCountUniversalProcessorsConfiguration());
            modelBuilder.ApplyConfiguration(new PCIEInterfaceConfiguration());
            modelBuilder.ApplyConfiguration(new VCCapacityVideoMemoryConfiguration());
            modelBuilder.ApplyConfiguration(new VCCountMonitorsConfiguration());
            modelBuilder.ApplyConfiguration(new VCMemoryFrequencyConfiguration());
            modelBuilder.ApplyConfiguration(new VCThroughputCapacityConfiguration());
            modelBuilder.ApplyConfiguration(new VideoCardPriceConfiguration());
            modelBuilder.ApplyConfiguration(new VideoCardConfiguration());

            base.OnModelCreating(modelBuilder);
        }

    }
}

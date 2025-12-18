using DiplomMagistrProject.Application.Models.PersonalComputer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.PersonalComputer
{
    public class PCConfiguration : IEntityTypeConfiguration<PCEntity>
    {
        public void Configure(EntityTypeBuilder<PCEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasOne(x => x.CPU)
                .WithMany(y => y.PCs)
                .HasForeignKey(x => x.CPUID)
                .IsRequired();

            builder.HasOne(x => x.Motherboard)
                .WithMany(y => y.PCs)
                .HasForeignKey(x => x.MotherboardID)
                .IsRequired();

            builder.HasOne(x => x.Drive)
                .WithMany(y => y.PCs)
                .HasForeignKey(x => x.DriveID)
                .IsRequired();

            builder.HasOne(x => x.RAM)
                .WithMany(y => y.PCs)
                .HasForeignKey(x => x.RAMID)
                .IsRequired();

            builder.HasOne(x => x.VideoCard)
                .WithMany(y => y.PCs)
                .HasForeignKey(x => x.VideoCardID)
                .IsRequired();

            builder.HasOne(x => x.HistoryPC)
                .WithOne(y => y.PC)
                .HasForeignKey<PCEntity>(x => x.HistoryPCID);

            builder.Property(model => model.ScoreOne)
                .IsRequired();
            builder.Property(model => model.ScoreTwo)
                .IsRequired();
            builder.Property(model => model.ScoreThree)
                .IsRequired();
            builder.Property(model => model.ScoreFour)
                .IsRequired();
            builder.Property(model => model.ScoreFive)
                .IsRequired();
        }
    }
}

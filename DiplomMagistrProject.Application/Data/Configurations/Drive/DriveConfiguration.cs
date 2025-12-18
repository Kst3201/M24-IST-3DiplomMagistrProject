using DiplomMagistrProject.Application.Models.Drives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.Drive
{
    public class DriveConfiguration : IEntityTypeConfiguration<DriveEntity>
    {
        public void Configure(EntityTypeBuilder<DriveEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.Property(x => x.Name)
                .IsRequired();

            builder.Property(x => x.Manufacturer)
                .IsRequired();

            builder.Property(x => x.Model)
                .IsRequired();

            builder.HasOne(x => x.SpeedDataTransfer)
                .WithMany(y => y.Drives)
                .HasForeignKey(x => x.SpeedDataTransferID)
                .IsRequired();

            builder.HasOne(x => x.ConnectorInterface)
                .WithMany(y => y.Drives)
                .HasForeignKey(x => x.ConnectorInterfaceID)
                .IsRequired();

            builder.HasOne(x => x.Capacity)
                .WithMany(y => y.Drives)
                .HasForeignKey(x => x.CapacityID)
                .IsRequired();

            builder.HasMany(x => x.PCs)
                .WithOne(y => y.Drive)
                .HasForeignKey(y => y.DriveID)
                .IsRequired();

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

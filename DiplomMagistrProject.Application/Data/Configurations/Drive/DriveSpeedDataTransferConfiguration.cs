using DiplomMagistrProject.Application.Models.Components.Drives;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.Drive
{
    public class DriveSpeedDataTransferConfiguration : IEntityTypeConfiguration<DriveSpeedDataTransferEntity>
    {
        public void Configure(EntityTypeBuilder<DriveSpeedDataTransferEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.Drives)
                .WithOne(y => y.SpeedDataTransfer)
                .HasForeignKey(y => y.SpeedDataTransferID)
                .IsRequired();

            builder.Property(model => model.Value)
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

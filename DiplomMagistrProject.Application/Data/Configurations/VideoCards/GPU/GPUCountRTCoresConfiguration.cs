using DiplomMagistrProject.Application.Models.Components.VideoCards.GPUs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.VideoCards.GPU
{
    public class GPUCountRTCoresConfiguration : IEntityTypeConfiguration<GPUCountRTCoresEntity>
    {
        public void Configure(EntityTypeBuilder<GPUCountRTCoresEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.GPUs)
                .WithOne(y => y.CountRTCores)
                .HasForeignKey(y => y.CountRTCoresID)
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

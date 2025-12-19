using DiplomMagistrProject.Application.Models.Components.VideoCards.GPUs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.VideoCards.GPU
{
    public class GPUCountRasterizationBlocksConfiguration : IEntityTypeConfiguration<GPUCountRasterizationBlocksEntity>
    {
        public void Configure(EntityTypeBuilder<GPUCountRasterizationBlocksEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.GPUs)
                .WithOne(y => y.CountRasterizationBlocks)
                .HasForeignKey(y => y.CountRasterizationBlocksID)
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

using DiplomMagistrProject.Application.Models.Components.VideoCards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.VideoCards
{
    public class VCCapacityVideoMemoryConfiguration : IEntityTypeConfiguration<VCCapacityVideoMemoryEntity>
    {
        public void Configure(EntityTypeBuilder<VCCapacityVideoMemoryEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.VideoCards)
                .WithOne(y => y.CapacityVideoMemory)
                .HasForeignKey(y => y.CapacityVideoMemoryID)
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

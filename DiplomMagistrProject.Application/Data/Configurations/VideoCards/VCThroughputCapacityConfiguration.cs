using DiplomMagistrProject.Application.Models.Components.VideoCards;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.VideoCards
{
    public class VCThroughputCapacityConfiguration : IEntityTypeConfiguration<VCThroughputCapacityEntity>
    {
        public void Configure(EntityTypeBuilder<VCThroughputCapacityEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.VideoCards)
                .WithOne(y => y.MaxThroughputCapacity)
                .HasForeignKey(y => y.MaxThroughputCapacityID)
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

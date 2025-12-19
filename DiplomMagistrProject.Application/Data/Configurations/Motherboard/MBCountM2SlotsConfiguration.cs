using DiplomMagistrProject.Application.Models.Components.Motherboard;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.Motherboard
{
    public class MBCountM2SlotsConfiguration : IEntityTypeConfiguration<MBCountM2SlotsEntity>
    {
        public void Configure(EntityTypeBuilder<MBCountM2SlotsEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.Motherboards)
                .WithOne(y => y.CountM2Slots)
                .HasForeignKey(y => y.CountM2SlotsID)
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

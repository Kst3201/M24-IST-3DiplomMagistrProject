using DiplomMagistrProject.Application.Models.Components.RAMs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.RAM
{
    public class RAMSingleModuleCapacityConfiguration : IEntityTypeConfiguration<RAMSingleModuleCapacityEntity>
    {
        public void Configure(EntityTypeBuilder<RAMSingleModuleCapacityEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.RAMs)
                .WithOne(y => y.SingleModuleCapacity)
                .HasForeignKey(y => y.SingleModuleCapacityID)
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

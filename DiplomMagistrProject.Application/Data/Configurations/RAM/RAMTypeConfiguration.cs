using DiplomMagistrProject.Application.Models.Components.RAMs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.RAM
{
    public class RAMTypeConfiguration : IEntityTypeConfiguration<RAMTypeEntity>
    {
        public void Configure(EntityTypeBuilder<RAMTypeEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.Property(x => x.Name)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.HasMany(x => x.CPUs)
                .WithOne(y => y.RAMType)
                .HasForeignKey(y => y.RAMTypeID)
                .IsRequired();

            builder.HasMany(x => x.Motherboards)
                .WithOne(y => y.RAMType)
                .HasForeignKey(y => y.RAMTypeID)
                .IsRequired();

            builder.HasMany(x => x.RAMs)
                .WithOne(y => y.RAMType)
                .HasForeignKey(y => y.RAMTypeID)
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

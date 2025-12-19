using DiplomMagistrProject.Application.Models.Components.CPU;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.CPU
{
    public class CPUThreadsCountiesConfiguration : IEntityTypeConfiguration<CPUThreadsCountiesEntity>
    {
        public void Configure(EntityTypeBuilder<CPUThreadsCountiesEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.HasMany(x => x.CPUs)
                .WithOne(y => y.CountThreads)
                .HasForeignKey(y => y.CountThreadsID)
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

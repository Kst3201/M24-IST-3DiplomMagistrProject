using DiplomMagistrProject.Application.Models.Components.CPU;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.CPU
{
    public class CPUBaseFrequenciesConfiguration : IEntityTypeConfiguration<CPUBaseFrequnciesEntity>
    {
        public void Configure(EntityTypeBuilder<CPUBaseFrequnciesEntity> builder)
        {
            builder.HasKey(model => model.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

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

            builder.HasMany(x => x.CPUs)
                .WithOne(y => y.BaseFrequency)
                .HasForeignKey(y => y.BaseFrequencyID)
                .IsRequired();
        }
    }
}

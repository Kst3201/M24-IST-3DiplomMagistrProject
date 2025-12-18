using DiplomMagistrProject.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations
{
    public class ScoredConfiguration : IEntityTypeConfiguration<ScoredEntity>
    {
        public void Configure(EntityTypeBuilder<ScoredEntity> builder)
        {
            builder.Property(x => x.ScoreOne)
                .IsRequired();
            builder.Property(x => x.ScoreTwo)
                .IsRequired();
            builder.Property(x => x.ScoreThree)
                .IsRequired();
            builder.Property(x => x.ScoreFour)
                .IsRequired();
            builder.Property(x => x.ScoreFive)
                .IsRequired();
        }
    }
}

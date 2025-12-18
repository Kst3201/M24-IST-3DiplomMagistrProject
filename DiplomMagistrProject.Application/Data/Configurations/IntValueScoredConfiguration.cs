using DiplomMagistrProject.Application.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations
{
    public class IntValueScoredConfiguration : IEntityTypeConfiguration<IntValueScoredEntity>
    {
        public void Configure(EntityTypeBuilder<IntValueScoredEntity> builder)
        {
            builder.Property(x => x.Value)
                .IsRequired();
        }
    }
}

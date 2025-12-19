using DiplomMagistrProject.Application.Models.Components.CPU;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.CPU
{
    public class CPUSocketConfiguration : IEntityTypeConfiguration<CPUSocketEntity>
    {
        public void Configure(EntityTypeBuilder<CPUSocketEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.Property(x => x.Name)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.HasMany(x => x.CPUs)
                .WithOne(y => y.Socket)
                .HasForeignKey(y => y.SocketID)
                .IsRequired();

            builder.HasMany(x => x.Motherboards)
                .WithOne(y => y.Socket)
                .HasForeignKey(y => y.SocketID)
                .IsRequired();
        }
    }
}

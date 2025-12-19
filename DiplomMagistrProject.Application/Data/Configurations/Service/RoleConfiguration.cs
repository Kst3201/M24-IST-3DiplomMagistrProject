using DiplomMagistrProject.Application.Models.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.Service
{
    public class RoleConfiguration : IEntityTypeConfiguration<RoleEntity>
    {
        public void Configure(EntityTypeBuilder<RoleEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.Property(x => x.Name)
                .IsRequired();

            builder.HasMany(x => x.Users)
                .WithOne(y => y.Role)
                .HasForeignKey(y => y.RoleID)
                .IsRequired();
        }
    }
}

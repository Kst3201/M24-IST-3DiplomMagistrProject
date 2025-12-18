using DiplomMagistrProject.Application.Models.PersonalComputer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DiplomMagistrProject.Application.Data.Configurations.PersonalComputer
{
    public class HistoryPCConfiguration : IEntityTypeConfiguration<HistoryPCEntity>
    {
        public void Configure(EntityTypeBuilder<HistoryPCEntity> builder)
        {
            builder.HasKey(x => x.ID);

            builder.Property(model => model.ID)
                .UseIdentityAlwaysColumn();

            builder.Property(x => x.DateUpgrade)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .IsRequired();

            builder.HasOne(x => x.PC)
                .WithOne(y => y.HistoryPC)
                .HasForeignKey<HistoryPCEntity>(x => x.PCID)
                .IsRequired();

            builder.HasOne(x => x.User)
                .WithMany(y => y.HistoryPCs)
                .HasForeignKey(x => x.UserID)
                .IsRequired();

        }
    }
}

using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithOilCooler
    {
        public static void ConnectKrpanCranesWithOilCooler(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneOilCooler>()
                .HasMany(o => o.KrpanCranes)
                .WithOne(c => c.KrpanCraneOilCooler)
                .HasForeignKey(c => c.KrpanCraneOilCoolerId)
                .IsRequired(false);
        }
    }
}

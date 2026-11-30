using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithOilTanks
    {
        public static void ConnectKrpanCranesWithOilTank(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneOilTank>()
                .HasMany(o => o.KrpanCranes)
                .WithOne(c => c.KrpanCraneOilTank)
                .HasForeignKey(c => c.KrpanCraneOilTankId)
                .IsRequired(false);
        }
    }
}

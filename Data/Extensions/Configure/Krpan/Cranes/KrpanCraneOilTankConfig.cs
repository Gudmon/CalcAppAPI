using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneOilTankConfig
    {
        public static void ConfigureMultipleKrpanCraneOilTanks(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneOilTank>().HasData(
                new KrpanCraneOilTank
                {
                    Id = 1,
                    Name = "100 l-es olajtartály",
                    Code = "",
                    Description = "",
                    Price = "0"
                });
        }
    }
}

using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneOilCoolerConfig
    {
        public static void ConfigureMultipleKrpanCraneOilCoolers(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneOilCooler>().HasData(
                new KrpanCraneOilCooler
                {
                    Id = 1,
                    Name = "Olajhűtő",
                    Code = "",
                    Description = "",
                    Price = "0"
                },
                new KrpanCraneOilCooler
                {
                    Id = 2,
                    Name = "Olajhűtő",
                    Code = "",
                    Description = "",
                    Price = "694,17"
                }
                );
        }
    }
}

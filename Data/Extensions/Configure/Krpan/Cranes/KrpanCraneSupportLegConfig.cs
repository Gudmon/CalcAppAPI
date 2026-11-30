using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneSupportLegConfig
    {
        public static void ConfigureMultipleKrpanCraneSupportLegs(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneSupportLeg>().HasData(
                new KrpanCraneSupportLeg
                {
                    Id = 1,
                    Name = "Lehajtható támasztólábak",
                    Code = "",
                    Description = "",
                    Price = "0"
                },
                new KrpanCraneSupportLeg
                {
                    Id = 2,
                    Name = "A-támasztók",
                    Code = "",
                    Description = "",
                    Price = "255,00"
                }
                );
        }
    }
}

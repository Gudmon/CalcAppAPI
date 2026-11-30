using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneHydraulicOilConfig
    {
        public static void ConfigureMultipleKrpanCraneHydraulicOils(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneHydraulicOil>().HasData(
                new KrpanCraneHydraulicOil
                {
                    Id = 1,
                    Name = "BIO hidraulikaolaj",
                    Code = "",
                    Description = "csak önálló hidraulikarendszerrel",
                    Price = "497,00"
                },
                new KrpanCraneHydraulicOil
                {
                    Id = 2,
                    Name = "BIO hidraulikaolaj",
                    Code = "",
                    Description = "csak önálló hidraulikarendszerrel",
                    Price = "568,00"
                },
                new KrpanCraneHydraulicOil
                {
                    Id = 3,
                    Name = "Hidraulikaolaj VG 46",
                    Code = "",
                    Description = "csak önálló hidraulikarendszerrel",
                    Price = "0"
                },
                new KrpanCraneHydraulicOil
                {
                    Id = 4,
                    Name = "BIO hidraulikaolaj",
                    Code = "",
                    Description = "csak önálló hidraulikarendszerrel",
                    Price = "711,23"
                },
                new KrpanCraneHydraulicOil
                {
                    Id = 5,
                    Name = "HVLP 32",
                    Code = "",
                    Description = "alacsony nyomású vezérléssel",
                    Price = "104,76"
                }
                );
        }
    }
}

using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCranePlatformConfig
    {
        public static void ConfigureMultipleKrpanCranePlatforms(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCranePlatform>().HasData(
                new KrpanCranePlatform
                {
                    Id = 1,
                    Name = "Állóplatform",
                    Code = "",
                    Description = "",
                    Price = "578,00"
                },
                new KrpanCraneShockAbsorber
                {
                    Id = 2,
                    Name = "Állóplatform két létrával",
                    Code = "",
                    Description = "",
                    Price = "798,83"
                },
                new KrpanCranePlatform
                {
                    Id = 3,
                    Name = "Állóplatform",
                    Code = "",
                    Description = "",
                    Price = "0"
                },
                new KrpanCraneShockAbsorber
                {
                    Id = 4,
                    Name = "Állóplatform két létrával",
                    Code = "",
                    Description = "",
                    Price = "220,83"
                },
                new KrpanCraneShockAbsorber
                {
                    Id = 5,
                    Name = "Állóplatform nélkül",
                    Code = "",
                    Description = "",
                    Price = "-289,00"
                }
                );
        }
    }
}

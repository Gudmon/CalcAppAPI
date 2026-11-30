using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneShockAbsorberConfig
    {
        public static void ConfigureMultipleKrpanCraneShockAbsorbers(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneShockAbsorber>().HasData(
                new KrpanCraneShockAbsorber
                {
                    Id = 1,
                    Name = "Szimpla lengéscsillapító",
                    Code = "",
                    Description = "",
                    Price = "257,50"
                },
                new KrpanCraneShockAbsorber
                {
                    Id = 2,
                    Name = "Dupla lengéscsillapító",
                    Code = "",
                    Description = "",
                    Price = "360,83"
                });
        }
    }
}

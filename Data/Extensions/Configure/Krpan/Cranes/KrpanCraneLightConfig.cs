using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneLightConfig
    {
        public static void ConfigureMultipleKrpanCraneLights(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneLight>().HasData(
                new KrpanCraneLight
                {
                    Id = 1,
                    Name = "2x LED munkalámpa",
                    Code = "",
                    Description = "",
                    Price = "318,33"
                },
                new KrpanCraneLight
                {
                    Id = 2,
                    Name = "4x LED munkalámpa",
                    Code = "",
                    Description = "",
                    Price = "520,00"
                }
                );
        }
    }
}

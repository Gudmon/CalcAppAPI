using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneCardanShaftConfig
    {
        public static void ConfigureMultipleKrpanCraneCardanShafts(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneCardanShaft>().HasData(
                new KrpanCraneCardanShaft
                {
                    Id = 1,
                    Name = "Kardántengely Walterscheid WWE 2480-SDF25-910",
                    Code = "",
                    Description = "ajánlott opció, egyoldali nagy szögű",
                    Price = "435,00"
                },
                new KrpanCraneCardanShaft
                {
                    Id = 2,
                    Name = "Kardántengely Walterscheid W2300",
                    Code = "",
                    Description = "",
                    Price = "199,17"
                }
                );
        }
    }
}

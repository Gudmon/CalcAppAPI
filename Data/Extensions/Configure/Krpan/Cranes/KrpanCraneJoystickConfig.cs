using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCraneJoystickConfig
    {
        public static void ConfigureMultipleKrpanCraneJoysticks(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCraneJoystick>().HasData(
                new KrpanCraneJoystick
                {
                    Id = 1,
                    Name = "Rádiós távirányító előkészítés",
                    Code = "",
                    Description = "",
                    Price = "418,33"
                },
                new KrpanCraneJoystick
                {
                    Id = 2,
                    Name = "Rádiós távirányító HBC Spectrum 1",
                    Code = "",
                    Description = "proporcionális funkcióval (8 csatorna), csak elektromos vezérléssel",
                    Price = "2988,91"
                },
                new KrpanCraneJoystick
                {
                    Id = 3,
                    Name = "Rádiós távirányító HBC Spectrum 1 - joystickok nélkül",
                    Code = "",
                    Description = "csak LX6 szelepek választása esetén",
                    Price = "1870,48"
                }
                );
        }
    }
}

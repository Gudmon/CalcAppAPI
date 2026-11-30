using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes
{
    public static class KrpanCranePumpConfig
    {
        public static void ConfigureMultipleKrpanCranePumps(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCranePump>().HasData(
                new KrpanCranePump
                {
                    Id = 1,
                    Name = "Önálló hidraulikarendszer öntöttvas szivattyúval (1 funkció)",
                    Code = "",
                    Description = "BASIC",
                    Price = "1411,20"
                },
                new KrpanCranePump
                {
                    Id = 2,
                    Name = "Önálló hidraulikarendszer öntöttvas szivattyúval (1 funkció)",
                    Code = "",
                    Description = "BASIC",
                    Price = "1703,33"
                },
                new KrpanCranePump
                {
                    Id = 3,
                    Name = "LX6 + öntöttvas szivattyú (max 3 funkció)",
                    Code = "",
                    Description = "PROFI 1",
                    Price = "1703,33"
                },
                new KrpanCranePump
                {
                    Id = 4,
                    Name = "LX6 (LS) + traktor hidraulikus LS-rendszer (max 6 funkció)",
                    Code = "",
                    Description = "PROFI+",
                    Price = "366,84"
                },
                new KrpanCranePump
                {
                    Id = 5,
                    Name = "LX6 + tandem öntöttvas szivattyú (max 4 funkció)",
                    Code = "",
                    Description = "PROFI 2",
                    Price = "2203,00"
                },
                new KrpanCranePump
                {
                    Id = 6,
                    Name = "LX6 + öntöttvas szivattyú (max 3 funkció)",
                    Code = "",
                    Description = "PROFI 1",
                    Price = "0"
                },
                new KrpanCranePump
                {
                    Id = 7,
                    Name = "Dugattyús szivattyú multiplikátorral (1 funkció)",
                    Code = "",
                    Description = "BASIC",
                    Price = "1268,33"
                },
                new KrpanCranePump
                {
                    Id = 8,
                    Name = "Tandem öntöttvas szivattyú (max 2 funkció - kétkörös szeleppel)",
                    Code = "",
                    Description = "SEMI PROFI",
                    Price = "500,00"
                },
                new KrpanCranePump
                {
                    Id = 9,
                    Name = "Kétáramú dugattyús szivattyú multiplikátorral (max 2 funkció - kétkörös szeleppel)",
                    Code = "",
                    Description = "SEMI PROFI",
                    Price = "2750,83"
                },
                new KrpanCranePump
                {
                    Id = 10,
                    Name = "LX6 + kétáramú dugattyús szivattyú multiplikátorral (max 3 funkció)",
                    Code = "",
                    Description = "PROFI 1",
                    Price = "768,33"
                },
                new KrpanCranePump
                {
                    Id = 11,
                    Name = "LX6 + tandem öntöttvas szivattyú (max 4 funkció)",
                    Code = "",
                    Description = "PROFI 2",
                    Price = "500,00"
                },
                new KrpanCranePump
                {
                    Id = 12,
                    Name = "LX6 + kétáramú dugattyús szivattyú multiplikátorral (max 4 funkció)",
                    Code = "",
                    Description = "PROFI 2",
                    Price = "2750,83"
                },
                new KrpanCranePump
                {
                    Id = 13,
                    Name = "LX6 (LS) + LS változó dugattyús szivattyú multiplikátorral (max 6 funkció)",
                    Code = "",
                    Description = "PROFI+",
                    Price = "4361,67"
                },
                new KrpanCranePump
                {
                    Id = 14,
                    Name = "LX6 (LS) + traktor hidraulikus LS-rendszer (max 6 funkció)",
                    Code = "",
                    Description = "PROFI+",
                    Price = "0"
                }
                );
        }
    }
}

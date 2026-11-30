using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithLights
    {
        public static void ConnectKrpanCranesWithLights(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCraneLights)
                .WithMany(g => g.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCraneKrpanCraneLights")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 1, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 1, KrpanCraneLightsId = 2 },

                        //KRPAN GD 7,4K (GP 11 D GP) //
                        new { KrpanCranesId = 2, KrpanCraneLightsId = 2 },

                        //KRPAN GD 7,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 3, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 3, KrpanCraneLightsId = 2 },

                        //KRPAN GD 8,6 K (GP 11/13/15 D) //
                        new { KrpanCranesId = 4, KrpanCraneLightsId = 2 },

                        //KRPAN GD 7,2 Z //
                        new { KrpanCranesId = 5, KrpanCraneLightsId = 2 },

                        //KRPAN GD 8,4 Z //
                        new { KrpanCranesId = 6, KrpanCraneLightsId = 2 },

                        //KRPAN GD 5,6K //
                        new { KrpanCranesId = 7, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 7, KrpanCraneLightsId = 2 },

                        //KRPAN GD 6,2K //
                        new { KrpanCranesId = 8, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 8, KrpanCraneLightsId = 2 },

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 9, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 9, KrpanCraneLightsId = 2 },

                        // KRPAN GD 6,6K(GP 11 D) //
                        new { KrpanCranesId = 10, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 10, KrpanCraneLightsId = 2 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 11, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 11, KrpanCraneLightsId = 2 },

                        // KRPAN GD 7,6K(GP 11 D) //
                        new { KrpanCranesId = 12, KrpanCraneLightsId = 1 },
                        new { KrpanCranesId = 12, KrpanCraneLightsId = 2 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF) //
                        new { KrpanCranesId = 13, KrpanCraneLightsId = 2 }
                    ));
        }
    }
}

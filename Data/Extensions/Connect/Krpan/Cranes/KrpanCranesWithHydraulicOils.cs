using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithHydraulicOils
    {
        public static void ConnectKrpanCranesWithHydraulicOils(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCraneHydraulicOils)
                .WithMany(g => g.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCraneKrpanCraneHydraulicOils")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 1, KrpanCraneHydraulicOilsId = 1 },

                        //KRPAN GD 7,4K (GP 11 D GP) //
                        new { KrpanCranesId = 2, KrpanCraneHydraulicOilsId = 4 },
                        new { KrpanCranesId = 2, KrpanCraneHydraulicOilsId = 5 },

                        //KRPAN GD 7,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 3, KrpanCraneHydraulicOilsId = 1 },

                        //KRPAN GD 8,6 K (GP 11/13/15 D) //
                        new { KrpanCranesId = 4, KrpanCraneHydraulicOilsId = 4 },
                        new { KrpanCranesId = 4, KrpanCraneHydraulicOilsId = 5 },

                        //KRPAN GD 7,2 Z //
                        new { KrpanCranesId = 5, KrpanCraneHydraulicOilsId = 4 },
                        new { KrpanCranesId = 5, KrpanCraneHydraulicOilsId = 5 },

                        //KRPAN GD 8,4 Z //
                        new { KrpanCranesId = 6, KrpanCraneHydraulicOilsId = 4 },
                        new { KrpanCranesId = 6, KrpanCraneHydraulicOilsId = 5 },

                        //KRPAN GD 5,6K //
                        new { KrpanCranesId = 7, KrpanCraneHydraulicOilsId = 1 },

                        //KRPAN GD 6,2K //
                        new { KrpanCranesId = 8, KrpanCraneHydraulicOilsId = 1 },

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 9, KrpanCraneHydraulicOilsId = 3 },
                        new { KrpanCranesId = 9, KrpanCraneHydraulicOilsId = 2 },

                        // KRPAN GD 6,6K(GP 11 D) //
                        new { KrpanCranesId = 10, KrpanCraneHydraulicOilsId = 1 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 11, KrpanCraneHydraulicOilsId = 3 },
                        new { KrpanCranesId = 11, KrpanCraneHydraulicOilsId = 2 },

                        // KRPAN GD 7,6K(GP 11 D) //
                        new { KrpanCranesId = 12, KrpanCraneHydraulicOilsId = 1 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF) //
                        new { KrpanCranesId = 13, KrpanCraneHydraulicOilsId = 4 },
                        new { KrpanCranesId = 13, KrpanCraneHydraulicOilsId = 5 }
                    ));
        }
    }
}

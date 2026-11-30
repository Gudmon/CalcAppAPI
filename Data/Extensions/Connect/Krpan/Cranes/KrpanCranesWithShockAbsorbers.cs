using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithShockAbsorbers
    {
        public static void ConnectKrpanCranesWithShockAbsorbers(this ModelBuilder modelBuilder)
        {
        modelBuilder.Entity<KrpanCrane>()
            .HasMany(c => c.KrpanCraneShockAbsorbers)
            .WithMany(g => g.KrpanCranes)
            .UsingEntity(j => j.ToTable("KrpanCraneShockAbsorbers")
                .HasData(
                    //KRPAN GD 6,6K (GP 8/9/10 S) //
                    new { KrpanCranesId = 1, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 1, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 7,4K (GP 11 D GP) //
                    new { KrpanCranesId = 2, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 2, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 7,6K (GP 8/9/10 S) //
                    new { KrpanCranesId = 3, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 3, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 8,6 K (GP 11/13/15 D) //
                    new { KrpanCranesId = 4, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 4, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 7,2 Z //
                    new { KrpanCranesId = 5, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 5, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 8,4 Z //
                    new { KrpanCranesId = 6, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 6, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 5,6K //
                    new { KrpanCranesId = 7, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 7, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 6,2K //
                    new { KrpanCranesId = 8, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 8, KrpanCraneShockAbsorbersId = 2 },

                    // KRPAN GD 6,6K(GP 8 / 9 / 10 DF) //
                    new { KrpanCranesId = 9, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 9, KrpanCraneShockAbsorbersId = 2 },

                    // KRPAN GD 6,6K(GP 11 D) //
                    new { KrpanCranesId = 10, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 10, KrpanCraneShockAbsorbersId = 2 },

                    // KRPAN GD 7,6K(GP 8 / 9 / 10 DF) //
                    new { KrpanCranesId = 11, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 11, KrpanCraneShockAbsorbersId = 2 },

                    // KRPAN GD 7,6K(GP 11 D) //
                    new { KrpanCranesId = 12, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 12, KrpanCraneShockAbsorbersId = 2 },

                    //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF) //
                    new { KrpanCranesId = 13, KrpanCraneShockAbsorbersId = 1 },
                    new { KrpanCranesId = 13, KrpanCraneShockAbsorbersId = 2 }
                ));
    }
}
}

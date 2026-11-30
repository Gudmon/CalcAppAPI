using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithSupportLegs
    {
        public static void ConnectKrpanCranesWithSupportLegs(this ModelBuilder modelBuilder)
        {
            //TODO: ADD
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCraneSupportLegs)
                .WithMany(g => g.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCraneKrpanCraneSupportLegs")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S)

                        //KRPAN GD 7,4K (GP 11 D GP)
                        new { KrpanCranesId = 2, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 2, KrpanCraneSupportLegsId = 2 },

                        //KRPAN GD 7,6K (GP 8/9/10 S)

                        //KRPAN GD 8,6 K (GP 11/13/15 D)
                        new { KrpanCranesId = 4, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 4, KrpanCraneSupportLegsId = 2 },

                        //KRPAN GD 7,2 Z
                        new { KrpanCranesId = 5, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 5, KrpanCraneSupportLegsId = 2 },

                        //KRPAN GD 8,4 Z
                        new { KrpanCranesId = 6, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 6, KrpanCraneSupportLegsId = 2 },

                        //KRPAN GD 5,6K

                        //KRPAN GD 6,2K

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF)
                        new { KrpanCranesId = 9, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 9, KrpanCraneSupportLegsId = 2 },

                        // KRPAN GD 6,6K(GP 11 D)
                        new { KrpanCranesId = 10, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 10, KrpanCraneSupportLegsId = 2 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF)
                        new { KrpanCranesId = 11, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 11, KrpanCraneSupportLegsId = 2 },

                        // KRPAN GD 7,6K(GP 11 D)
                        new { KrpanCranesId = 12, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 12, KrpanCraneSupportLegsId = 2 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF)
                        new { KrpanCranesId = 13, KrpanCraneSupportLegsId = 1 },
                        new { KrpanCranesId = 13, KrpanCraneSupportLegsId = 2 }
                    ));
        }
    }
}

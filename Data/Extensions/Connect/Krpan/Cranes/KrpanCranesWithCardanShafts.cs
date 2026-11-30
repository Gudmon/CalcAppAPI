using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithCardanShafts
    {
        public static void ConnectKrpanCranesWithCardanShafts(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCraneCardanShafts)
                .WithMany(g => g.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCranesCardanShafts")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 1, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 1, KrpanCraneCardanShaftsId = 2 },

                        //KRPAN GD 7,4K (GP 11 D GP) //
                        new { KrpanCranesId = 2, KrpanCraneCardanShaftsId = 1 },

                        //KRPAN GD 7,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 3, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 3, KrpanCraneCardanShaftsId = 2 },

                        //KRPAN GD 8,6 K (GP 11/13/15 D) //
                        new { KrpanCranesId = 4, KrpanCraneCardanShaftsId = 1 },

                        //KRPAN GD 7,2 Z //
                        new { KrpanCranesId = 5, KrpanCraneCardanShaftsId = 1 },

                        //KRPAN GD 8,4 Z //
                        new { KrpanCranesId = 6, KrpanCraneCardanShaftsId = 1 },

                        //KRPAN GD 5,6K //
                        new { KrpanCranesId = 7, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 7, KrpanCraneCardanShaftsId = 2 },

                        //KRPAN GD 6,2K //
                        new { KrpanCranesId = 8, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 8, KrpanCraneCardanShaftsId = 2 },

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 9, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 9, KrpanCraneCardanShaftsId = 2 },

                        // KRPAN GD 6,6K(GP 11 D) //
                        new { KrpanCranesId = 10, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 10, KrpanCraneCardanShaftsId = 2 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 11, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 11, KrpanCraneCardanShaftsId = 2 },

                        // KRPAN GD 7,6K(GP 11 D) //
                        new { KrpanCranesId = 12, KrpanCraneCardanShaftsId = 1 },
                        new { KrpanCranesId = 12, KrpanCraneCardanShaftsId = 2 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF) //
                        new { KrpanCranesId = 13, KrpanCraneCardanShaftsId = 1 }
                    ));
        }
    }
}

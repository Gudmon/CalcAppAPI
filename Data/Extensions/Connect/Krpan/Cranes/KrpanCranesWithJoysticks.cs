using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithJoysticks
    {
        public static void ConnectKrpanCranesWithJoysticks(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCraneJoysticks)
                .WithMany(j => j.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCraneKrpanCraneJoysticks")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S)

                        //KRPAN GD 7,4K (GP 11 D GP)
                        new { KrpanCranesId = 2, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 2, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 2, KrpanCraneJoysticksId = 3 },

                        //KRPAN GD 7,6K (GP 8/9/10 S)

                        //KRPAN GD 8,6 K (GP 11/13/15 D)
                        new { KrpanCranesId = 4, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 4, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 4, KrpanCraneJoysticksId = 3 },

                        //KRPAN GD 7,2 Z
                        new { KrpanCranesId = 5, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 5, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 5, KrpanCraneJoysticksId = 3 },

                        //KRPAN GD 8,4 Z
                        new { KrpanCranesId = 6, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 6, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 6, KrpanCraneJoysticksId = 3 },

                        //KRPAN GD 5,6K

                        //KRPAN GD 6,2K

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF)
                        new { KrpanCranesId = 9, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 9, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 9, KrpanCraneJoysticksId = 3 },

                        // KRPAN GD 6,6K(GP 11 D)
                        new { KrpanCranesId = 10, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 10, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 10, KrpanCraneJoysticksId = 3 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF)
                        new { KrpanCranesId = 11, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 11, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 11, KrpanCraneJoysticksId = 3 },

                        // KRPAN GD 7,6K(GP 11 D)
                        new { KrpanCranesId = 12, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 12, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 12, KrpanCraneJoysticksId = 3 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF)
                        new { KrpanCranesId = 13, KrpanCraneJoysticksId = 1 },
                        new { KrpanCranesId = 13, KrpanCraneJoysticksId = 2 },
                        new { KrpanCranesId = 13, KrpanCraneJoysticksId = 3 }
                    ));
        }
    }
}

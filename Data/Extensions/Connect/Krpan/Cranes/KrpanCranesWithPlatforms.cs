using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithPlatforms
    {
        public static void ConnectKrpanCranesWithPlatforms(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCranePlatforms)
                .WithMany(g => g.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCranePlatforms")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 1, KrpanCranePlatformsId = 1 },
                        new { KrpanCranesId = 1, KrpanCranePlatformsId = 2 },

                        //KRPAN GD 7,4K (GP 11 D GP) //
                        new { KrpanCranesId = 2, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 2, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 2, KrpanCranePlatformsId = 5 },

                        //KRPAN GD 7,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 3, KrpanCranePlatformsId = 1 },
                        new { KrpanCranesId = 3, KrpanCranePlatformsId = 2 },

                        //KRPAN GD 8,6 K (GP 11/13/15 D) //
                        new { KrpanCranesId = 4, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 4, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 4, KrpanCranePlatformsId = 5 },

                        //KRPAN GD 7,2 Z //
                        new { KrpanCranesId = 5, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 5, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 5, KrpanCranePlatformsId = 5 },

                        //KRPAN GD 8,4 Z //
                        new { KrpanCranesId = 6, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 6, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 6, KrpanCranePlatformsId = 5 },

                        //KRPAN GD 5,6K //
                        new { KrpanCranesId = 7, KrpanCranePlatformsId = 1 },
                        new { KrpanCranesId = 7, KrpanCranePlatformsId = 2 },

                        //KRPAN GD 6,2K //
                        new { KrpanCranesId = 8, KrpanCranePlatformsId = 1 },
                        new { KrpanCranesId = 8, KrpanCranePlatformsId = 2 },

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 9, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 9, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 9, KrpanCranePlatformsId = 5 },

                        // KRPAN GD 6,6K(GP 11 D) //
                        new { KrpanCranesId = 10, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 10, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 10, KrpanCranePlatformsId = 5 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 11, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 11, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 11, KrpanCranePlatformsId = 5 },

                        // KRPAN GD 7,6K(GP 11 D) //
                        new { KrpanCranesId = 12, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 12, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 12, KrpanCranePlatformsId = 5 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF) //
                        new { KrpanCranesId = 13, KrpanCranePlatformsId = 3 },
                        new { KrpanCranesId = 13, KrpanCranePlatformsId = 4 },
                        new { KrpanCranesId = 13, KrpanCranePlatformsId = 5 }
                    ));
        }
    }
}

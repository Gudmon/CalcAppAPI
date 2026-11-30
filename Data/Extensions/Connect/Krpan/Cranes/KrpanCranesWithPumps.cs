using CalcAppAPI.Models.Machine.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class KrpanCranesWithPumps
    {
        public static void ConnectKrpanCranesWithPumps(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KrpanCrane>()
                .HasMany(c => c.KrpanCranePumps)
                .WithMany(g => g.KrpanCranes)
                .UsingEntity(j => j.ToTable("KrpanCranesPumps")
                    .HasData(
                        //KRPAN GD 6,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 1, KrpanCranePumpsId = 1 },

                        //KRPAN GD 7,4K (GP 11 D GP) //
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 6 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 7 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 8 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 9 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 10 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 11 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 12 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 13 },
                        new { KrpanCranesId = 2, KrpanCranePumpsId = 14 },

                        //KRPAN GD 7,6K (GP 8/9/10 S) //
                        new { KrpanCranesId = 3, KrpanCranePumpsId = 1 },

                        //KRPAN GD 8,6 K (GP 11/13/15 D) //
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 6 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 7 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 8 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 9 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 10 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 11 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 12 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 13 },
                        new { KrpanCranesId = 4, KrpanCranePumpsId = 14 },

                        //KRPAN GD 7,2 Z //
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 6 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 7 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 8 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 9 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 10 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 11 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 12 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 13 },
                        new { KrpanCranesId = 5, KrpanCranePumpsId = 14 },

                        //KRPAN GD 8,4 Z //
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 6 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 7 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 8 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 9 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 10 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 11 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 12 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 13 },
                        new { KrpanCranesId = 6, KrpanCranePumpsId = 14 },

                        //KRPAN GD 5,6K //
                        new { KrpanCranesId = 7, KrpanCranePumpsId = 1 },

                        //KRPAN GD 6,2K //
                        new { KrpanCranesId = 8, KrpanCranePumpsId = 1 },

                        // KRPAN GD 6,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 9, KrpanCranePumpsId = 2 },
                        new { KrpanCranesId = 9, KrpanCranePumpsId = 3 },
                        new { KrpanCranesId = 9, KrpanCranePumpsId = 4 },

                        // KRPAN GD 6,6K(GP 11 D) //
                        new { KrpanCranesId = 10, KrpanCranePumpsId = 2 },
                        new { KrpanCranesId = 10, KrpanCranePumpsId = 3 },
                        new { KrpanCranesId = 10, KrpanCranePumpsId = 4 },
                        new { KrpanCranesId = 10, KrpanCranePumpsId = 5 },

                        // KRPAN GD 7,6K(GP 8 / 9 / 10 DF) //
                        new { KrpanCranesId = 11, KrpanCranePumpsId = 2 },
                        new { KrpanCranesId = 11, KrpanCranePumpsId = 3 },
                        new { KrpanCranesId = 11, KrpanCranePumpsId = 4 },

                        // KRPAN GD 7,6K(GP 11 D) //
                        new { KrpanCranesId = 12, KrpanCranePumpsId = 2 },
                        new { KrpanCranesId = 12, KrpanCranePumpsId = 3 },
                        new { KrpanCranesId = 12, KrpanCranePumpsId = 4 },
                        new { KrpanCranesId = 12, KrpanCranePumpsId = 5 },

                        //KRPAN GD 7,4K (GP 13/15 D GP 12/14 DF) //
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 6 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 7 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 8 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 9 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 10 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 11 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 12 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 13 },
                        new { KrpanCranesId = 13, KrpanCranePumpsId = 14 }
                    ));
        }
    }
}

using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Connect.Krpan.Cranes
{
    public static class ConnectKrpanCraneOptions
    {
        public static void ConnectAllKrpanCranesOptions(this ModelBuilder modelBuilder)
        {
            modelBuilder.ConnectKrpanCranesWithCraneControl();
            modelBuilder.ConnectKrpanCranesWithSlewingDrive();
            modelBuilder.ConnectKrpanCranesWithRotators();
            modelBuilder.ConnectKrpanCranesWithGrapples();
            modelBuilder.ConnectKrpanCranesWithShockAbsorbers();
            modelBuilder.ConnectKrpanCranesWithPlatforms();
            modelBuilder.ConnectKrpanCranesWithLights();
            modelBuilder.ConnectKrpanCranesWithHydraulicOils();
            modelBuilder.ConnectKrpanCranesWithCardanShafts();
            modelBuilder.ConnectKrpanCranesWithPumps();
            modelBuilder.ConnectKrpanCranesWithSupportLegs();
            modelBuilder.ConnectKrpanCranesWithJoysticks();
            modelBuilder.ConnectKrpanCranesWithOilCooler();
            modelBuilder.ConnectKrpanCranesWithOilTank();
        }
    }
}

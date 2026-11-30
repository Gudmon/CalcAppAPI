using CalcAppAPI.Data.Extensions.Configure.Krpan.Cranes;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.Data.Extensions.Configure.Krpan
{
    public static class ConfigureKrpanCraneOptions
    {
        public static void ConfigureAllKrpanCraneOptions(this ModelBuilder modelBuilder)
        {
            modelBuilder.ConfigureMultipleKrpanCranes();
            modelBuilder.ConfigureMultipleKrpanCraneControlConfigs();
            modelBuilder.ConfigureMultipleKrpanCraneSlewingDrive();
            modelBuilder.ConfigureMultipleKrpanCraneControlLeverProtections();
            modelBuilder.ConfigureMultipleKrpanCraneTractorHydraulics();
            modelBuilder.ConfigureMultipleKrpanCraneRotators();
            modelBuilder.ConfigureMultipleKrpanGrapples();
            modelBuilder.ConfigureMultipleKrpanCraneShockAbsorbers();
            modelBuilder.ConfigureMultipleKrpanCranePlatforms();
            modelBuilder.ConfigureMultipleKrpanCraneLights();
            modelBuilder.ConfigureMultipleKrpanCraneHydraulicOils();
            modelBuilder.ConfigureMultipleKrpanCraneCardanShafts();
            modelBuilder.ConfigureMultipleKrpanCranePumps();
            modelBuilder.ConfigureMultipleKrpanCraneSupportLegs();
            modelBuilder.ConfigureMultipleKrpanCraneJoysticks();
            modelBuilder.ConfigureMultipleKrpanCraneOilTanks();
            modelBuilder.ConfigureMultipleKrpanCraneOilCoolers();
        }
    }
}

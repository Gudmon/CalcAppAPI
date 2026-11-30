using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using CalcAppAPI.Models.Machine.Configurations.Krpan.Trailers;
using CalcAppAPI.Models.Machine.Krpan.Trailers;

namespace CalcAppAPI.Models.Machine.Krpan.Cranes
{
    public class KrpanCrane
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Price { get; set; }
        public string MaxReach { get; set; }
        public string MaxReachWithGrabOpen { get; set; }
        public string NetLiftingTorque { get; set; }
        public string BrutLiftingTorque { get; set; }
        public string LiftCapacityAtFourMeters { get; set; }
        public string LiftCapacityAtMaxReach { get; set; }
        public string Weight { get; set; }
        public string SlewTorque { get; set; }
        public string SlewingAngle { get; set; }
        public string SystemPressure { get; set; }
        public string OilQuantityInTank { get; set; }
        public string SlewCylinders { get; set; }
        public string TelescopicStages { get; set; }
        public IEnumerable<KrpanTrailer> KrpanTrailer { get; set; }
        public IEnumerable<KrpanCraneControl> KrpanCraneControls { get; set; }
        public KrpanCraneSlewingDrive? KrpanCraneSlewingDrive { get; set; }
        public int? KrpanCraneSlewingDriveId { get; set; }
        public KrpanCraneControlLeverProtection? KrpanCraneControlLeverProtection { get; set; }
        public int? KrpanCraneControlLeverProtectionId { get; set; }
        public KrpanCraneTractorHydraulics? KrpanCraneTractorHydraulics { get; set; }
        public int? KrpanCraneTractorHydraulicsId { get; set; }
        public IEnumerable<KrpanCraneRotator> KrpanCraneRotators { get; set; }
        public IEnumerable<KrpanGrapple> KrpanGrapples { get; set; }
        public IEnumerable<KrpanCraneShockAbsorber> KrpanCraneShockAbsorbers { get; set; }
        public IEnumerable<KrpanCranePlatform> KrpanCranePlatforms { get; set; }
        public IEnumerable<KrpanCraneLight> KrpanCraneLights { get; set; }
        public IEnumerable<KrpanCraneHydraulicOil> KrpanCraneHydraulicOils { get; set; }
        public IEnumerable<KrpanCraneCardanShaft> KrpanCraneCardanShafts { get; set; }
        public IEnumerable<KrpanCranePump> KrpanCranePumps { get; set; }
        public IEnumerable<KrpanCraneSupportLeg> KrpanCraneSupportLegs { get; set; }
        public IEnumerable<KrpanCraneJoystick> KrpanCraneJoysticks { get; set; }
        public int? KrpanCraneOilTankId { get; set; }
        public KrpanCraneOilTank? KrpanCraneOilTank { get; set; }
        public int? KrpanCraneOilCoolerId { get; set; }
        public KrpanCraneOilCooler? KrpanCraneOilCooler { get; set; }
    }
}

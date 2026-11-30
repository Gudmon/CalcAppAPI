using CalcAppAPI.Data;
using CalcAppAPI.Models.Machine.Configurations.Krpan.Cranes;
using CalcAppAPI.Models.Machine.Configurations.Krpan.Trailers;
using CalcAppAPI.Models.Machine.Configurations.Palms.Cranes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CalcAppAPI.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class KrpanCraneConfigController : ControllerBase
    {
        private readonly ILogger<KrpanCraneConfigController> _logger;
        private readonly DataContext _dbContext;
        public KrpanCraneConfigController(ILogger<KrpanCraneConfigController> logger, DataContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        [HttpGet("cranes/{id}/slewingdrive")]
        public async Task<ActionResult<KrpanCraneSlewingDrive>> GetSlewingDrive(int id)
        {
            var slewingDrive = await _dbContext.KrpanCraneSlewingDrive
                .Include(s => s.KrpanCranes)
                .Where(s => s.KrpanCranes.Any(t => t.Id == id))
                .FirstOrDefaultAsync();

            return Ok(slewingDrive);
        }

        [HttpGet("cranes/{id}/cranecontrols")]
        public async Task<ActionResult<IEnumerable<KrpanCraneControl>>> GetKrpanCraneControls(int id)
        {
            var craneControls = await _dbContext.KrpanCraneControl
                .Where(b => b.KrpanCrane.Any(t => t.Id == id))
                .ToListAsync();

            return Ok(craneControls);
        }

        [HttpGet("cranes/{id}/controllevelprotection")]
        public async Task<ActionResult<KrpanCraneControlLeverProtection>> GetControlLevelProection(int id)
        {
            var controllevelprotection = await _dbContext.KrpanCraneControlLeverProtection
                .Include(c => c.KrpanCranes)
                .Where(c => c.KrpanCranes.Any(t => t.Id == id))
                .FirstOrDefaultAsync();

            return Ok(controllevelprotection);
        }

        [HttpGet("cranes/{id}/tractorhydraulics")]
        public async Task<ActionResult<KrpanCraneTractorHydraulics>> GetTractorHydraulics(int id)
        {
            var tractorHydraulics = await _dbContext.KrpanCraneTractorHydraulics
                .Include(t => t.KrpanCranes)
                .Where(t => t.KrpanCranes.Any(v => v.Id == id))
                .FirstOrDefaultAsync();

            return Ok(tractorHydraulics);
        }

        [HttpGet("cranes/{id}/rotators")]
        public async Task<ActionResult<IEnumerable<KrpanCraneRotator>>> GetKrpanCraneRotators(int id)
        {
            var craneRotators = await _dbContext.KrpanCraneRotator
                .Where(r => r.KrpanCranes.Any(t => t.Id == id))
                .ToListAsync();

            return Ok(craneRotators);
        }


        [HttpGet("cranes/{id}/grapples")]
        public async Task<ActionResult<IEnumerable<KrpanGrapple>>> GetKrpanGrapples(int id)
        {
            var grapples = await _dbContext.KrpanGrapple
                .Where(g => g.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(grapples);
        }

        [HttpGet("cranes/{id}/shockabsorbers")]
        public async Task<ActionResult<IEnumerable<KrpanCraneShockAbsorber>>> GetKrpanShockAbsorbers(int id)
        {
            var shockAbsorbers = await _dbContext.KrpanCraneShockAbsorber
                .Where(s => s.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(shockAbsorbers);
        }

        [HttpGet("cranes/{id}/platforms")]
        public async Task<ActionResult<IEnumerable<KrpanCranePlatform>>> GetKrpanPlatforms(int id)
        {
            var platforms = await _dbContext.KrpanCranePlatform
                .Where(p => p.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(platforms);
        }

        [HttpGet("cranes/{id}/lights")]
        public async Task<ActionResult<IEnumerable<KrpanCraneLight>>> GetKrpanLights(int id)
        {
            var lights = await _dbContext.KrpanCraneLights
                .Where(l => l.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(lights);
        }

        [HttpGet("cranes/{id}/hydraulicoils")]
        public async Task<ActionResult<IEnumerable<KrpanCraneHydraulicOil>>> GetKrpanHydraulicOils(int id)
        {
            var hydraulicOils = await _dbContext.KrpanCraneHydraulicOils
                .Where(h => h.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(hydraulicOils);
        }

        [HttpGet("cranes/{id}/cardanshafts")]
        public async Task<ActionResult<IEnumerable<KrpanCraneCardanShaft>>> GetKrpanCardanShafts(int id)
        {
            var cardanShafts = await _dbContext.KrpanCraneCardanShafts
                .Where(c => c.KrpanCranes.Any(h => h.Id == id))
                .ToListAsync();

            return Ok(cardanShafts);
        }

        [HttpGet("cranes/{id}/pumps")]
        public async Task<ActionResult<IEnumerable<KrpanCranePump>>> GetKrpanPumps(int id)
        {
            var pumps = await _dbContext.KrpanCranePumps
                .Where(p => p.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(pumps);
        }

        [HttpGet("cranes/{id}/supportlegs")]
        public async Task<ActionResult<IEnumerable<KrpanCraneSupportLeg>>> GetKrpanSupportLegs(int id)
        {
            var supportLegs = await _dbContext.KrpanCraneSupportLegs
                .Where(p => p.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(supportLegs);
        }

        [HttpGet("cranes/{id}/joysticks")]
        public async Task<ActionResult<IEnumerable<KrpanCraneJoystick>>> GetKrpanJoysticks(int id)
        {
            var joysticks = await _dbContext.KrpanCraneJoysticks
                .Where(j => j.KrpanCranes.Any(c => c.Id == id))
                .ToListAsync();

            return Ok(joysticks);
        }

        [HttpGet("cranes/{id}/oiltank")]
        public async Task<ActionResult<KrpanCraneOilTank>> GetOilTank(int id)
        {
            var oilTank = await _dbContext.KrpanCraneOilTanks
                .Include(o => o.KrpanCranes)
                .Where(o => o.KrpanCranes.Any(v => v.Id == id))
                .FirstOrDefaultAsync();

            return Ok(oilTank);
        }

        [HttpGet("cranes/{id}/oilcooler")]
        public async Task<ActionResult<KrpanCraneOilCooler>> GetOilCooler(int id)
        {
            var oilCooler = await _dbContext.KrpanCraneOilCooler
                .Include(o => o.KrpanCranes)
                .Where(o => o.KrpanCranes.Any(v => v.Id == id))
                .FirstOrDefaultAsync();

            return Ok(oilCooler);
        }
    }
}

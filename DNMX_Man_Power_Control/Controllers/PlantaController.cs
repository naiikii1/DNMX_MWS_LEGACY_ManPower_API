using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlantaController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public PlantaController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET api/planta
        [HttpGet]
        public async Task<ActionResult> GetPlantas()
        {
            try
            {
                var plantas = await _context.Plantas
                    .AsNoTracking()
                    .OrderBy(planta => planta.IdPlanta)
                    .Select(planta => new PlantaResponse
                    {
                        id_planta = planta.IdPlanta,
                        nomPlanta = planta.NomPlanta,
                        codigo = planta.Codigo,
                        estadoPlant = planta.EstadoPlant
                    })
                    .ToListAsync();

                return Ok(plantas);
            }
            catch (Exception)
            {
                //_logger.LogError(ex, "");

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "Ocurrió un error interno."
                    });
            }
        }
    }
}

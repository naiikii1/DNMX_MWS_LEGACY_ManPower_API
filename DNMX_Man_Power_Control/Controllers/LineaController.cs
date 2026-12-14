using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LineaController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public LineaController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetLineas()
        {
            try
            {
                var lineas = await _context.Lineas
                    .AsNoTracking()
                    .OrderBy(x => x.IdLinea)
                    .Select(x => new LineaResponse
                    {
                        id_linea = x.IdLinea,
                        nomLinea = x.NomLinea,
                        id_area = x.IdArea
                    })
                    .ToListAsync();

                return Ok(lineas);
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

        [HttpGet("{id_area:int}")]
        public async Task<ActionResult> GetLineasByArea(int id_area)
        {
            try
            {
                if (id_area <= 0)
                {
                    return BadRequest(new { message = "El id_area debe ser mayor que cero." });
                }

                var areaExiste = await _context.Areas
                    .AsNoTracking()
                    .AnyAsync(x => x.IdArea == id_area);

                if (!areaExiste)
                {
                    return NotFound(new
                    {
                        message = $"No existe un área con id {id_area}."
                    });
                }

                var lineas = await _context.Lineas
                    .AsNoTracking()
                    .Where(x => x.IdArea == id_area)
                    .OrderBy(x => x.IdLinea)
                    .Select(x => new LineaResponse
                    {
                        id_linea = x.IdLinea,
                        nomLinea = x.NomLinea,
                        id_area = x.IdArea
                    })
                    .ToListAsync();

                
                return Ok(lineas);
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
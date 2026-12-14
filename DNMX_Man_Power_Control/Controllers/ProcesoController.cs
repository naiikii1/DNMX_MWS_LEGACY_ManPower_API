using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProcesoController : ControllerBase
    {

        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public ProcesoController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private IQueryable<ProcesoResponse> BuildQuery()
        {
            return from p in _context.Procesos.AsNoTracking()
                   join l in _context.Lineas.AsNoTracking()
                       on p.IdLinea equals l.IdLinea
                   join a in _context.Areas.AsNoTracking()
                       on l.IdArea equals a.IdArea
                   join d in _context.Departamentos.AsNoTracking()
                       on a.IdDepartamento equals d.IdDepartamento
                   join pl in _context.Plantas.AsNoTracking()
                       on d.IdPlanta equals pl.IdPlanta
                   select new ProcesoResponse
                   {
                       id_proceso = p.IdProceso,
                       nombre_proceso = p.NomProceso,
                       no_proceso = p.Ordenar,
                       id_linea = p.IdLinea,
                       noSerie_Beacon = p.NoSerieBeacon,
                       nomPlanta = pl.NomPlanta,
                       nomDepartamento = d.NomDepartamento,
                       nomArea = a.NomArea,
                       nomLinea = l.NomLinea
                   };
        }

        [HttpGet]
        public async Task<ActionResult> GetProcesos()
        {
            try
            {
                var procesos = await BuildQuery()
                    .OrderBy(x => x.id_proceso)
                    .ToListAsync();

                return Ok(procesos);
            }
            catch (Exception ex)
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

        [HttpGet("linea/{id_linea:int}")]
        public async Task<ActionResult> GetProcesosByLinea(
            [FromRoute] int id_linea)
        {
            if (id_linea <= 0)
                return BadRequest(new
                {
                    message = "El id_linea debe ser mayor que cero."
                });

            try
            {
                var lineaExiste = await _context.Lineas
                    .AsNoTracking()
                    .AnyAsync(x => x.IdLinea == id_linea);

                if (!lineaExiste)
                    return NotFound(new
                    {
                        message = $"No existe la línea {id_linea}."
                    });

                var procesos = await BuildQuery()
                    .Where(x => x.id_linea == id_linea)
                    .OrderBy(x => x.id_proceso)
                    .ToListAsync();

                return Ok(procesos);
            }
            catch (Exception ex)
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

        [HttpGet("beacon/{noSerie_Beacon}")]
        public async Task<ActionResult> GetProcesosByBeacon(
            [FromRoute] string noSerie_Beacon)
        {
            if (string.IsNullOrWhiteSpace(noSerie_Beacon))
                return BadRequest(new
                {
                    message = "El noSerie_Beacon es obligatorio."
                });

            try
            {
                var procesos = await BuildQuery()
                    .Where(x => x.noSerie_Beacon == noSerie_Beacon)
                    .OrderBy(x => x.id_proceso)
                    .ToListAsync();

                if (procesos.Count == 0)
                    return NotFound(new
                    {
                        message = $"No existe un proceso con el beacon {noSerie_Beacon}."
                    });

                return Ok(procesos);
            }
            catch (Exception ex)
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
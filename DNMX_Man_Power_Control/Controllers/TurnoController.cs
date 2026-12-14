using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TurnoController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public TurnoController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetTurnos()
        {
            try
            {
                var datos = await _context.Turnos
                    .AsNoTracking()
                    .OrderBy(x => x.IdTurno)
                    .ToListAsync();

                var turnos = datos.Select(x => new TurnoResponse
                {
                    id_turno = x.IdTurno,
                    nomTurno = x.NomTurno,
                    alias = x.Alias,
                    horaInicio = x.HoraInicio.ToString(@"hh\:mm\:ss"),
                    horaFin = x.HoraFin.ToString(@"hh\:mm\:ss"),
                    id_planta = x.IdPlanta
                });

                return Ok(turnos);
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

        [HttpGet("{id_planta:int}")]
        public async Task<ActionResult> GetTurnosByPlanta(int id_planta)
        {
            try
            {
                if (id_planta <= 0)
                {
                    return BadRequest(new { message = "El id_planta debe ser mayor que cero." });
                }
                
                var plantaExiste = await _context.Plantas
                    .AsNoTracking()
                    .AnyAsync(x => x.IdPlanta == id_planta);

                if (!plantaExiste)
                {
                    return NotFound(new
                    {
                        message = $"No existe una planta con id {id_planta}."
                    });
                }

                var datos = await _context.Turnos
                    .AsNoTracking()
                    .Where(x => x.IdPlanta == id_planta)
                    .OrderBy(x => x.IdTurno)
                    .ToListAsync();

                var turnos = datos.Select(x => new TurnoResponse
                {
                    id_turno = x.IdTurno,
                    nomTurno = x.NomTurno,
                    alias = x.Alias,
                    horaInicio = x.HoraInicio.ToString(@"hh\:mm\:ss"),
                    horaFin = x.HoraFin.ToString(@"hh\:mm\:ss"),
                    id_planta = x.IdPlanta
                });

                return Ok(turnos);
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
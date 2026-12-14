using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistroAsistenciaController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public RegistroAsistenciaController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        private IQueryable<RegistroAsistenciaResponse> BuildQuery()
        {
            return
                from registro in _context.Registros.AsNoTracking()

                join turno in _context.Turnos.AsNoTracking()
                    on registro.IdTurno equals turno.IdTurno

                join linea in _context.Lineas.AsNoTracking()
                    on registro.IdLinea equals linea.IdLinea

                join area in _context.Areas.AsNoTracking()
                    on linea.IdArea equals area.IdArea

                join departamento in _context.Departamentos.AsNoTracking()
                    on area.IdDepartamento equals departamento.IdDepartamento

                join planta in _context.Plantas.AsNoTracking()
                    on departamento.IdPlanta equals planta.IdPlanta

                select new RegistroAsistenciaResponse
                {
                    id_turno = registro.IdTurno,
                    id_linea = registro.IdLinea,
                    nomTurno = turno.NomTurno,
                    nomPlanta = planta.NomPlanta,
                    nomDepartamento = departamento.NomDepartamento,
                    nomArea = area.NomArea,
                    nomLinea = linea.NomLinea
                };
        }

        // GET api/RegistroAsistencia
        [HttpGet]
        public async Task<ActionResult> GetRegistrosAsistencia()
        {
            try
            {
                var registros = await BuildQuery()
                    .OrderBy(x => x.id_linea)
                    .ThenBy(x => x.id_turno)
                    .ToListAsync();

                return Ok(registros);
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

        // GET api/RegistroAsistencia/{id_linea}
        [HttpGet("{id_linea:int}")]
        public async Task<ActionResult> GetRegistrosAsistenciaByLinea(
            [FromRoute] int id_linea)
        {
            try
            {
                var lineaExiste = await _context.Lineas
                    .AsNoTracking()
                    .AnyAsync(x => x.IdLinea == id_linea);

                if (!lineaExiste)
                {
                    return NotFound(new
                    {
                        message = $"No existe una línea con id {id_linea}."
                    });
                }

                if (id_linea <= 0)
                {
                    return StatusCode(
                        StatusCodes.Status400BadRequest,
                        new
                        {
                            message = "El id_linea debe ser mayor que cero."
                        }
                    );
                }

                var existeLinea = await _context.Lineas
                    .AsNoTracking()
                    .AnyAsync(x => x.IdLinea == id_linea);

                if (!existeLinea)
                {
                    return StatusCode(
                        StatusCodes.Status404NotFound,
                        new
                        {
                            message = "La línea indicada no existe."
                        }
                    );
                }

                var registros = await BuildQuery()
                    .Where(x => x.id_linea == id_linea)
                    .OrderBy(x => x.id_turno)
                    .ToListAsync();

                return Ok(registros);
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
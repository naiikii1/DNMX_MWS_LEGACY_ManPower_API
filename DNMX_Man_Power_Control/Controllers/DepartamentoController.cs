using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartamentoController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public DepartamentoController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetDepartamentos()
        {
            try
            {
                var departamentos = await _context.Departamentos
                    .AsNoTracking()
                    .OrderBy(x => x.IdDepartamento)
                    .Select(x => new DepartamentoResponse
                    {
                        id_departamento = x.IdDepartamento,
                        nomDepartamento = x.NomDepartamento,
                        noDepartamento = x.NoDepartamento,
                        id_planta = x.IdPlanta
                    })
                    .ToListAsync();
                
                
                return Ok(departamentos);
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
        public async Task<ActionResult> GetDepartamentosByPlanta(int id_planta)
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

                var departamentos = await _context.Departamentos
                    .AsNoTracking()
                    .Where(x => x.IdPlanta == id_planta)
                    .OrderBy(x => x.IdDepartamento)
                    .Select(x => new DepartamentoResponse
                    {
                        id_departamento = x.IdDepartamento,
                        nomDepartamento = x.NomDepartamento,
                        noDepartamento = x.NoDepartamento,
                        id_planta = x.IdPlanta
                    })
                    .ToListAsync();

                return Ok(departamentos);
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
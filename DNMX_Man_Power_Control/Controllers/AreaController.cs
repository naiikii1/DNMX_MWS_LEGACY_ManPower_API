using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AreaController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;

        public AreaController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetAreas()
        {
            try
            {
                var areas = await _context.Areas
                    .AsNoTracking()
                    .OrderBy(x => x.IdArea)
                    .Select(x => new AreaResponse
                    {
                        id_area = x.IdArea,
                        nomArea = x.NomArea,
                        id_departamento = x.IdDepartamento
                    })
                    .ToListAsync();

                return Ok(areas);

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

        [HttpGet("{id_departamento:int}")]
        public async Task<ActionResult> GetAreasByDepartamento(int id_departamento)
        {
            try
            {
                if (id_departamento <= 0)
                {
                    return BadRequest(new { message = "El id_departamento debe ser mayor que cero." });
                }
                var departamentoExiste = await _context.Departamentos
                    .AsNoTracking()
                    .AnyAsync(x => x.IdDepartamento == id_departamento);

                if (!departamentoExiste)
                {
                    return NotFound(new
                    {
                        message = $"No existe un departamento con id {id_departamento}."
                    });
                }

                var areas = await _context.Areas
                    .AsNoTracking()
                    .Where(x => x.IdDepartamento == id_departamento)
                    .OrderBy(x => x.IdArea)
                    .Select(x => new AreaResponse
                    {
                        id_area = x.IdArea,
                        nomArea = x.NomArea,
                        id_departamento = x.IdDepartamento
                    })
                    .ToListAsync();

                return Ok(areas);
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
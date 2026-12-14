using DNMX_Man_Power_Control.Models;
using DNMX_Man_Power_Control.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNMX_Man_Power_Control.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly ManpowerContext _context;
        private readonly ILogger<ProcesoController> _logger;
        
        public UserController(ManpowerContext context, ILogger<ProcesoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> GetUsers()
        {
            try
            {
                var users = await _context.Empleados
                    .AsNoTracking()
                    .OrderBy(x => x.IdEmpleado)
                    .Select(x => new UserResponse
                    {
                        id_user = x.Nomina,
                        name = x.NomEmpleado,
                        second_name = null,
                        father_last_name = x.ApellidoPaterno,
                        mother_last_name = x.ApellidoMaterno,
                        position_name = x.Subposition,
                        manger_id = x.ManagerId,
                        id_chief = x.IdChief,
                        id_tag = x.IdTag,
                        id_proceso = 0
                    })
                    .ToListAsync();

                return Ok(users);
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

        // GET api/user/{id_tag}
        [HttpGet("{id_tag:int}")]
        public async Task<ActionResult> GetUserByTag(int id_tag)
        {
            try
            {
                if (id_tag <= 0)
                {
                    return BadRequest(new { message = "El id_tag debe ser mayor que cero." });
                }
                
                var user = await _context.Empleados
                    .AsNoTracking()
                    .Where(x => x.IdTag == id_tag)
                    .Select(x => new UserResponse
                    {
                        id_user = x.Nomina,
                        name = x.NomEmpleado,
                        second_name = null,
                        father_last_name = x.ApellidoPaterno,
                        mother_last_name = x.ApellidoMaterno,
                        position_name = x.Subposition,
                        manger_id = x.ManagerId,
                        id_chief = x.IdChief,
                        id_tag = x.IdTag,
                        id_proceso = 0
                    })
                    .FirstOrDefaultAsync();

                if (user == null)
                {
                    return NotFound(new
                    {
                        message = $"No existe un usuario con id_tag {id_tag}."
                    });
                }

                return Ok(user);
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
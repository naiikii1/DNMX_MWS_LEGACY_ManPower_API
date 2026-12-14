using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("empleado", Schema = "dbo")]
    public class EmpleadoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_empleado")]
        public int IdEmpleado { get; set; }

        [Required]
        [StringLength(200)]
        [Column("nomEmpleado")]
        public string NomEmpleado { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("apellidoPaterno")]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("ApellidoMaterno")]
        public string ApellidoMaterno { get; set; } = string.Empty;

        [Column("nomina")]
        public int Nomina { get; set; }

        [Required]
        [StringLength(50)]
        [Column("password")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("correo")]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Column("imgEmpleado")]
        public string ImgEmpleado { get; set; } = string.Empty;

        [Column("id_departamento")]
        public int IdDepartamento { get; set; }

        [Column("id_tipoEmpleado")]
        public int IdTipoEmpleado { get; set; }

        [Column("estadoEmpleado")]
        public int EstadoEmpleado { get; set; }

        [Column("id_chief")]
        public int IdChief { get; set; }

        [Column("manger_id")]
        public int ManagerId { get; set; }

        [Required]
        [StringLength(150)]
        [Column("subposition")]
        public string Subposition { get; set; } = string.Empty;

        [Column("id_position_level")]
        public int IdPositionLevel { get; set; }

        [Column("id_employee_type")]
        public int IdEmployeeType { get; set; }

        [Required]
        [StringLength(150)]
        [Column("employee_type")]
        public string EmployeeType { get; set; } = string.Empty;

        [Column("type_tpc_user")]
        public int? TypeTpcUser { get; set; }

        [Column("auth_hash", TypeName = "varchar(max)")]
        public string? AuthHash { get; set; }

        [Column("JrModule")]
        public int? JrModule { get; set; }

        [Column("id_tag")]
        public int? IdTag { get; set; }
    }
}
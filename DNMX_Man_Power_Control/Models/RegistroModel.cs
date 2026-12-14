using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("registro", Schema = "dbo")]
    public class RegistroModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_registro")]
        public int IdRegistro { get; set; }

        [Column("id_turno")]
        public int IdTurno { get; set; }

        [Column("id_empleado")]
        public int IdEmpleado { get; set; }

        [Column("id_linea")]
        public int IdLinea { get; set; }

        [Column("fechaRegistro", TypeName = "date")]
        public DateOnly FechaRegistro { get; set; }

        [Column("estadoReg")]
        public int EstadoReg { get; set; }

        [Required]
        [StringLength(50)]
        [Column("descEstado")]
        public string DescEstado { get; set; } = string.Empty;

        [Column("id_conf_turno")]
        public int IdConfTurno { get; set; }

        [Column("isOvertime")]
        public int? IsOvertime { get; set; }

        [Column("isReduced")]
        public int IsReduced { get; set; }
    }
}
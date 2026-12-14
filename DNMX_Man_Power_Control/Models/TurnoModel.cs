using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("turno", Schema = "dbo")]
    public class TurnoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_turno")]
        public int IdTurno { get; set; }

        [Required]
        [StringLength(100)]
        [Column("nomTurno")]
        public string NomTurno { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("alias")]
        public string Alias { get; set; } = string.Empty;

        [Column("horaInicio")]
        public TimeSpan HoraInicio { get; set; }

        [Column("horaFin")]
        public TimeSpan HoraFin { get; set; }

        [Column("tiempoDisponible")]
        public int TiempoDisponible { get; set; }

        [Required]
        [StringLength(20)]
        [Column("letra")]
        public string Letra { get; set; } = string.Empty;

        [Column("id_tipoTurno")]
        public int IdTipoTurno { get; set; }

        [Column("estadoTurno")]
        public int EstadoTurno { get; set; }

        [Column("id_planta")]
        public int IdPlanta { get; set; }
    }
}
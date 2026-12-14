using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("proceso", Schema = "dbo")]
    public class ProcesoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_proceso")]
        public int IdProceso { get; set; }

        [Required]
        [StringLength(400)]
        [Column("nomProceso")]
        public string NomProceso { get; set; } = string.Empty;

        [Column("inspeccion")]
        public int Inspeccion { get; set; }

        [Required]
        [StringLength(200)]
        [Column("desc_insp")]
        public string DescInspeccion { get; set; } = string.Empty;

        [Column("estadoProceso")]
        public int EstadoProceso { get; set; }

        [Column("ordenar")]
        public int Ordenar { get; set; }

        [Column("id_linea")]
        public int IdLinea { get; set; }

        [Column("created_by")]
        public int CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("update_by")]
        public int UpdatedBy { get; set; }

        [Column("update_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("is_after_performance")]
        public int IsAfterPerformance { get; set; }

        [Column("noSerie_Beacon", TypeName = "varchar(50)")]
        [StringLength(50)]
        public string? NoSerieBeacon { get; set; }
    }
}
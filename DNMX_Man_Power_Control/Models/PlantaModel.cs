using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("planta", Schema = "dbo")]
    public class PlantaModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_planta")]
        public int IdPlanta { get; set; }

        [Required]
        [StringLength(150)]
        [Column("nomPlanta")]
        public string NomPlanta { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Column("codigo")]
        public string Codigo { get; set; } = string.Empty;

        [StringLength(300)]
        [Column("imagen")]
        public string? Imagen { get; set; }

        [Column("estadoPlant")]
        public int EstadoPlant { get; set; }

        [Column("created_by")]
        public int CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("update_by")]
        public int UpdatedBy { get; set; }

        [Column("update_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("identifier")]
        public string? Identifier { get; set; }

        [Column("initial")]
        public string? Initial { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("area", Schema = "dbo")]
    public class AreaModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_area")]
        public int IdArea { get; set; }

        [Required]
        [StringLength(200)]
        [Column("nomArea")]
        public string NomArea { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("classArea")]
        public string ClassArea { get; set; } = string.Empty;

        [Column("estadoArea")]
        public int EstadoArea { get; set; }

        [Column("id_departamento")]
        public int IdDepartamento { get; set; }

        [Column("id_planta")]
        public int? IdPlanta { get; set; }

        [Column("created_by")]
        public int CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("update_by")]
        public int UpdatedBy { get; set; }

        [Column("update_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("ShowQrCode")]
        public int? ShowQrCode { get; set; }
    }
}
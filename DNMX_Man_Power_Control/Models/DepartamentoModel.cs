using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("departamento", Schema = "dbo")]
    public class DepartamentoModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_departamento")]
        public int IdDepartamento { get; set; }

        [Required]
        [StringLength(200)]
        [Column("nomDepartamento")]
        public string NomDepartamento { get; set; } = string.Empty;

        [Column("noDepartamento")]
        public int NoDepartamento { get; set; }

        [Column("estadoDep")]
        public int EstadoDep { get; set; }

        [Column("id_planta")]
        public int IdPlanta { get; set; }

        [Column("created_by")]
        public int CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("update_by")]
        public int? UpdatedBy { get; set; }

        [Column("update_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("ShowQrCode")]
        public int? ShowQrCode { get; set; }

        [Column("ShowQrCode2")]
        public int? ShowQrCode2 { get; set; }

        [Column("ShowQrCode3")]
        public int? ShowQrCode3 { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNMX_Man_Power_Control.Models
{
    [Table("linea", Schema = "dbo")]
    public class LineaModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_linea")]
        public int IdLinea { get; set; }

        [Required]
        [StringLength(200)]
        [Column("nomLinea")]
        public string NomLinea { get; set; } = string.Empty;

        [Column("id_area")]
        public int IdArea { get; set; }

        [Column("estadoLinea")]
        public int EstadoLinea { get; set; }

        [Required]
        [StringLength(50)]
        [Column("codigoQR")]
        public string CodigoQR { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("Section")]
        public string Section { get; set; } = string.Empty;

        [Column("created_by")]
        public int CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("update_by")]
        public int UpdatedBy { get; set; }

        [Column("update_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("BuId")]
        public int BuId { get; set; }

        [Column("KindOfLine")]
        public int? KindOfLine { get; set; }

        [Column("ShowQrCode")]
        public int? ShowQrCode { get; set; }

        [Column("ADAIdentifier")]
        public string? AdaIdentifier { get; set; }

        [Column("is_automatic")]
        public int? IsAutomatic { get; set; }
    }
}
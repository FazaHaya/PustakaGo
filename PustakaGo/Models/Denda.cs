using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("denda")]
    public class Denda
    {
        [Key]
        [Column("id_denda")]
        public int IdDenda { get; set; }

        [Required]
        [Column("id_pengembalian")]
        public int IdPengembalian { get; set; }

        [Required]
        [Column("jenis_denda")]
        [StringLength(100)]
        public string JenisDenda { get; set; }

        [Column("nominal", TypeName = "decimal(18,2)")]
        public decimal Nominal { get; set; } = 0;

        [Required]
        [Column("status_bayar")]
        [StringLength(20)]
        public string StatusBayar { get; set; } = "Belum Lunas";

        [Column("tanggal_bayar")]
        public DateTime? TanggalBayar { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("IdPengembalian")]
        public Pengembalian Pengembalian { get; set; }
    }
}
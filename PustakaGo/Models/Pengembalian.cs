using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("pengembalian")]
    public class Pengembalian
    {
        [Key]
        [Column("id_pengembalian")]
        public int IdPengembalian { get; set; }

        [Column("id_peminjaman")]
        public int IdPeminjaman { get; set; }

        [Column("tanggal_dikembalikan")]
        public DateTime? TanggalDikembalikan { get; set; }

        [Column("denda")]
        public decimal Denda { get; set; }

        [ForeignKey("IdPeminjaman")]
        public Peminjaman? Peminjaman { get; set; }

        public ICollection<Denda>? Dendas { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("peminjaman")]
    public class Peminjaman
    {
        [Key]
        [Column("id_peminjaman")]
        public int IdPeminjaman { get; set; }

        [Column("id_user")]
        public int IdUser { get; set; }

        [Column("tanggal_pinjam")]
        public DateTime? TanggalPinjam { get; set; }

        [Column("tanggal_kembali")]
        public DateTime? TanggalKembali { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("batas_kembali")]
        public DateTime? BatasKembali { get; set; }

        [ForeignKey("IdUser")]
        public User? User { get; set; }

        public ICollection<DetailPeminjaman>? DetailPeminjamans { get; set; }

        public Pengembalian? Pengembalian { get; set; }
    }
}
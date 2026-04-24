using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("detail_peminjaman")]
    public class DetailPeminjaman
    {
        [Key]
        [Column("id_detail")]
        public int IdDetail { get; set; }

        [Column("id_peminjaman")]
        public int IdPeminjaman { get; set; }

        [Column("id_buku")]
        public int IdBuku { get; set; }

        [Column("jumlah")]
        public int Jumlah { get; set; }

        [ForeignKey("IdPeminjaman")]
        public Peminjaman? Peminjaman { get; set; }

        [ForeignKey("IdBuku")]
        public Buku? Buku { get; set; }
    }
}
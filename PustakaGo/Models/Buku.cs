using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("buku")]
    public class Buku
    {
        [Key]
        [Column("id_buku")]
        public int IdBuku { get; set; }

        [Column("judul")]
        public string? Judul { get; set; }

        [Column("penulis")]
        public string? Penulis { get; set; }

        [Column("penerbit")]
        public string? Penerbit { get; set; }

        [Column("tahun_terbit")]
        public int? TahunTerbit { get; set; }

        [Column("stok")]
        public int Stok { get; set; }

        [Column("id_kategori")]
        public int? IdKategori { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("cover")]
        public string? Cover { get; set; }

        [Column("kode_buku")]
        public string? KodeBuku { get; set; }

        [Column("deskripsi")]
        public string? Deskripsi { get; set; }

        [ForeignKey("IdKategori")]
        public Kategori? Kategori { get; set; }

        public ICollection<DetailPeminjaman>? DetailPeminjamans { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("kategori")]
    public class Kategori
    {
        [Key]
        [Column("id_kategori")]
        public int IdKategori { get; set; }

        [Column("nama_kategori")]
        public string? NamaKategori { get; set; }

        public ICollection<Buku>? Bukus { get; set; }
    }
}
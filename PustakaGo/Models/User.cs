using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PustakaGo.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id_user")]
        public int IdUser { get; set; }

        [Required]
        [Column("nama")]
        public string Nama { get; set; } = "";

        [Required]
        [Column("email")]
        public string Email { get; set; } = "";

        [Required]
        [Column("username")]
        public string Username { get; set; } = "";

        [Required]
        [Column("password")]
        public string Password { get; set; } = "";

        [Required]
        [Column("role")]
        public string Role { get; set; } = "";

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        public ICollection<Peminjaman>? Peminjamans { get; set; }
    }
}
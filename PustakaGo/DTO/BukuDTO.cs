namespace PustakaGo.DTO
{
    public class BukuRequest
    {
        public string Judul { get; set; } = "";
        public string Penulis { get; set; } = "";
        public string Penerbit { get; set; } = "";
        public int TahunTerbit { get; set; }
        public int Stok { get; set; }
        public int IdKategori { get; set; }
        public string KodeBuku { get; set; } = "";
        public string Cover { get; set; } = "";
        public string Deskripsi { get; set; } = "";
    }

    public class BukuResponse
    {
        public int IdBuku { get; set; }
        public string Judul { get; set; } = "";
        public string Penulis { get; set; } = "";
        public string Penerbit { get; set; } = "";
        public int TahunTerbit { get; set; }
        public int Stok { get; set; }
        public string Kategori { get; set; } = "";
        public string Cover { get; set; } = "";
        public string Deskripsi { get; set; } = "";
    }
}
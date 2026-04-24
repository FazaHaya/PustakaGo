namespace PustakaGo.DTO
{
    public class KategoriDTO
    {
        public int IdKategori { get; set; }
        public string NamaKategori { get; set; } = string.Empty;
        public int TotalAlat { get; set; }
        //public ICollection<Alat> Alats { get; set; }.
    }
    public class KategoriRequest
    {
        public string NamaKategori { get; set; } = "";
    }

    public class KategoriResponse
    {
        public int IdKategori { get; set; }
        public string NamaKategori { get; set; } = "";
    }
}
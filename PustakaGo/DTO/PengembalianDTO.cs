namespace PustakaGo.DTO
{
    public class KembalikanRequest
    {
        public int IdPeminjaman { get; set; }
    }

    public class VerifikasiKembaliRequest
    {
        public int IdPeminjaman { get; set; }
        public bool Rusak { get; set; }
        public decimal DendaRusak { get; set; }
    }
}
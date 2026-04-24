namespace PustakaGo.DTO
{
    public class PinjamRequest
    {
        public int IdUser { get; set; }
        public List<int> IdBuku { get; set; } = new();
        public int Jumlah { get; set; }
        public int LamaHari { get; set; }
    }

    public class ApprovePinjamRequest
    {
        public int IdPeminjaman { get; set; }
    }

    public class TolakPinjamRequest
    {
        public int IdPeminjaman { get; set; }
        public string Catatan { get; set; } = "";
    }

    public class RiwayatPinjamResponse
    {
        public int IdPeminjaman { get; set; }
        public string NamaBuku { get; set; } = "";
        public DateTime TanggalPinjam { get; set; }
        public DateTime BatasKembali { get; set; }
        public string Status { get; set; } = "";
    }
}
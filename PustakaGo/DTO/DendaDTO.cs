namespace PustakaGo.DTO
{
    public class BayarDendaRequest
    {
        public int IdDenda { get; set; }
    }

    public class DendaResponse
    {
        public int IdDenda { get; set; }
        public int IdPengembalian { get; set; }
        public string JenisDenda { get; set; } = "";
        public decimal Nominal { get; set; }
        public string StatusBayar { get; set; } = "";
        public DateTime? TanggalBayar { get; set; }
    }
}
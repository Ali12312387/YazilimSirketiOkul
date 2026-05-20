namespace takvim.Models
{
    public class EtkinlikFilterViewModel
    {
        public List<Etkinlik> Etkinlikler { get; set; } = new();
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public string? Kategori { get; set; }
        public string? AramaMetni { get; set; }
        public List<string> Kategoriler { get; set; } = new();
    }
}

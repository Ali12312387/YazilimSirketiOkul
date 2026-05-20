namespace takvim.Models
{
    public class Etkinlik
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public string Konum { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string? ResimUrl { get; set; }
        public decimal? Fiyat { get; set; }
        public string? IletisimTelefon { get; set; }
        public string? WebSitesi { get; set; }
        public bool AktifMi { get; set; } = true;
    }
}

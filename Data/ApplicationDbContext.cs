using Microsoft.EntityFrameworkCore;
using takvim.Models;

namespace takvim.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etkinlik> Etkinlikler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data - başlangıç verileri
            modelBuilder.Entity<Etkinlik>().HasData(
                new Etkinlik
                {
                    Id = 1,
                    Baslik = "Tekirdağ Kiraz Festivali",
                    Aciklama = "Tekirdağ'ın ünlü kirazlarını kutlayan geleneksel festival. Kiraz toplama yarışmaları, kiraz yemekleri ve eğlenceli aktiviteler.",
                    BaslangicTarihi = new DateTime(2026, 6, 15, 10, 0, 0),
                    BitisTarihi = new DateTime(2026, 6, 17, 22, 0, 0),
                    Konum = "Şarköy Meydanı",
                    Kategori = "Festival",
                    Fiyat = 0,
                    IletisimTelefon = "0282 123 45 67",
                    AktifMi = true
                },
                new Etkinlik
                {
                    Id = 2,
                    Baslik = "Tekirdağ Rakı Müzesi Turu",
                    Aciklama = "Türkiye'nin ilk rakı müzesinde rehberli tur. Rakı yapım süreci ve tarihi hakkında bilgi.",
                    BaslangicTarihi = new DateTime(2026, 5, 10, 14, 0, 0),
                    BitisTarihi = new DateTime(2026, 5, 10, 16, 0, 0),
                    Konum = "Tekirdağ Rakı Müzesi, Merkez",
                    Kategori = "Kültür",
                    Fiyat = 50,
                    IletisimTelefon = "0282 234 56 78",
                    WebSitesi = "https://www.tekirdag.bel.tr",
                    AktifMi = true
                },
                new Etkinlik
                {
                    Id = 3,
                    Baslik = "Malkara Canlı Müzik Gecesi",
                    Aciklama = "Yerel sanatçıların sahne alacağı canlı müzik etkinliği. Türk halk müziği ve pop müzik.",
                    BaslangicTarihi = new DateTime(2026, 5, 20, 20, 0, 0),
                    BitisTarihi = new DateTime(2026, 5, 20, 23, 30, 0),
                    Konum = "Malkara Kültür Merkezi",
                    Kategori = "Müzik",
                    Fiyat = 100,
                    IletisimTelefon = "0282 345 67 89",
                    AktifMi = true
                },
                new Etkinlik
                {
                    Id = 4,
                    Baslik = "Çorlu Kitap Fuarı",
                    Aciklama = "Yazar söyleşileri, imza günleri ve çocuk etkinlikleri ile dolu kitap fuarı.",
                    BaslangicTarihi = new DateTime(2026, 5, 25, 10, 0, 0),
                    BitisTarihi = new DateTime(2026, 5, 30, 20, 0, 0),
                    Konum = "Çorlu Fuar Alanı",
                    Kategori = "Kültür",
                    Fiyat = 0,
                    IletisimTelefon = "0282 456 78 90",
                    AktifMi = true
                }
            );
        }
    }
}

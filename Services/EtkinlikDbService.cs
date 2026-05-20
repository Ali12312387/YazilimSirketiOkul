using Microsoft.EntityFrameworkCore;
using takvim.Data;
using takvim.Models;

namespace takvim.Services
{
    public class EtkinlikDbService : IEtkinlikService
    {
        private readonly ApplicationDbContext _context;

        public EtkinlikDbService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Etkinlik> TumEtkinlikleriGetir()
        {
            return _context.Etkinlikler
                .Where(e => e.AktifMi)
                .OrderBy(e => e.BaslangicTarihi)
                .ToList();
        }

        public Etkinlik? EtkinlikGetir(int id)
        {
            return _context.Etkinlikler
                .FirstOrDefault(e => e.Id == id && e.AktifMi);
        }

        public List<Etkinlik> EtkinlikFiltrele(DateTime? baslangic, DateTime? bitis, string? kategori, string? aramaMetni)
        {
            var query = _context.Etkinlikler.Where(e => e.AktifMi).AsQueryable();

            if (baslangic.HasValue)
            {
                query = query.Where(e => e.BaslangicTarihi >= baslangic.Value);
            }

            if (bitis.HasValue)
            {
                query = query.Where(e => e.BitisTarihi <= bitis.Value.AddDays(1).AddSeconds(-1));
            }

            if (!string.IsNullOrWhiteSpace(kategori))
            {
                query = query.Where(e => e.Kategori == kategori);
            }

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                query = query.Where(e =>
                    e.Baslik.Contains(aramaMetni) ||
                    e.Aciklama.Contains(aramaMetni) ||
                    e.Konum.Contains(aramaMetni)
                );
            }

            return query.OrderBy(e => e.BaslangicTarihi).ToList();
        }

        public List<string> KategorileriGetir()
        {
            return _context.Etkinlikler
                .Where(e => e.AktifMi)
                .Select(e => e.Kategori)
                .Distinct()
                .OrderBy(k => k)
                .ToList();
        }

        public void EtkinlikEkle(Etkinlik etkinlik)
        {
            _context.Etkinlikler.Add(etkinlik);
            _context.SaveChanges();
        }

        public void EtkinlikGuncelle(Etkinlik etkinlik)
        {
            _context.Etkinlikler.Update(etkinlik);
            _context.SaveChanges();
        }

        public void EtkinlikSil(int id)
        {
            var etkinlik = _context.Etkinlikler.Find(id);
            if (etkinlik != null)
            {
                etkinlik.AktifMi = false; // Soft delete
                _context.SaveChanges();
            }
        }

        public void EtkinlikKaliciSil(int id)
        {
            var etkinlik = _context.Etkinlikler.Find(id);
            if (etkinlik != null)
            {
                _context.Etkinlikler.Remove(etkinlik);
                _context.SaveChanges();
            }
        }
    }
}

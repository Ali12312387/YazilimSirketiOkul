using takvim.Models;

namespace takvim.Services
{
    public interface IEtkinlikService
    {
        List<Etkinlik> TumEtkinlikleriGetir();
        Etkinlik? EtkinlikGetir(int id);
        List<Etkinlik> EtkinlikFiltrele(DateTime? baslangic, DateTime? bitis, string? kategori, string? aramaMetni);
        List<string> KategorileriGetir();
        void EtkinlikEkle(Etkinlik etkinlik);
        void EtkinlikGuncelle(Etkinlik etkinlik);
        void EtkinlikSil(int id);
        void EtkinlikKaliciSil(int id);
    }
}

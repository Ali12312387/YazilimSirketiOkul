# Tekirdağ Etkinlik Rehberi

Tekirdağ'daki tüm etkinlikleri listeleyen, tarih bazlı filtreleme yapabilen ve admin paneli ile yönetilebilen ASP.NET Core MVC uygulaması.

## 🎯 Özellikler

### Kullanıcı Tarafı
- ✅ Etkinlik listesi görüntüleme
- ✅ Tarih bazlı filtreleme (başlangıç/bitiş tarihi)
- ✅ Kategori bazlı filtreleme
- ✅ Metin bazlı arama (başlık, açıklama, konum)
- ✅ Etkinlik detay sayfası
- ✅ Responsive tasarım (mobil uyumlu)
- ✅ Bootstrap 5 ve Bootstrap Icons

### Admin Paneli
- ✅ Yeni etkinlik ekleme
- ✅ Etkinlik düzenleme
- ✅ Etkinlik silme (soft delete)
- ✅ Etkinlik listesi yönetimi
- ✅ Tüm CRUD işlemleri

### Teknik Özellikler
- ✅ ASP.NET Core 8.0 MVC
- ✅ Entity Framework Core 8.0
- ✅ SQL Server LocalDB
- ✅ Code-First yaklaşımı
- ✅ Migration desteği
- ✅ Dependency Injection
- ✅ Repository Pattern

## 🚀 Kurulum

### Gereksinimler
- .NET 8.0 SDK
- SQL Server LocalDB (Visual Studio ile birlikte gelir)

### Adımlar

1. **Projeyi klonlayın veya indirin**

2. **Veritabanını oluşturun**
   ```bash
   cd takvim
   dotnet ef database update
   ```

3. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```

4. **Tarayıcıda açın**
   ```
   http://localhost:5000
   ```

## 📁 Proje Yapısı

```
takvim/
├── Controllers/
│   ├── HomeController.cs       # Ana sayfa ve genel sayfalar
│   ├── EtkinlikController.cs   # Etkinlik listeleme ve detay
│   └── AdminController.cs      # Admin panel CRUD işlemleri
├── Models/
│   ├── Etkinlik.cs            # Etkinlik modeli
│   └── EtkinlikFilterViewModel.cs
├── Views/
│   ├── Home/                  # Ana sayfa, Hakkımızda, Gizlilik
│   ├── Etkinlik/              # Etkinlik listesi ve detay
│   ├── Admin/                 # Admin panel sayfaları
│   └── Shared/                # Layout ve ortak bileşenler
├── Data/
│   └── ApplicationDbContext.cs # EF Core DbContext
├── Services/
│   ├── IEtkinlikService.cs    # Servis interface
│   └── EtkinlikDbService.cs   # Veritabanı servisi
└── Migrations/                # EF Core migrations

```

## 🎨 Sayfalar

### Kullanıcı Sayfaları
- **Ana Sayfa** (`/`) - Hoş geldiniz sayfası ve özellikler
- **Etkinlikler** (`/Etkinlik`) - Filtrelenebilir etkinlik listesi
- **Etkinlik Detay** (`/Etkinlik/Detay/{id}`) - Tek etkinlik detayı
- **Hakkımızda** (`/Home/Hakkimizda`) - Platform hakkında bilgi
- **Gizlilik** (`/Home/Privacy`) - Gizlilik politikası

### Admin Sayfaları
- **Admin Panel** (`/Admin`) - Etkinlik yönetimi ana sayfa
- **Yeni Etkinlik** (`/Admin/Ekle`) - Etkinlik ekleme formu
- **Etkinlik Düzenle** (`/Admin/Duzenle/{id}`) - Etkinlik düzenleme formu

## 💾 Veritabanı

### Connection String
```json
"Server=(localdb)\\mssqllocaldb;Database=TekirdagEtkinlikDb;Trusted_Connection=true;MultipleActiveResultSets=true"
```

### Etkinlik Tablosu (Etkinlikler)
- `Id` - Primary Key (int, auto-increment)
- `Baslik` - Etkinlik başlığı (string, required)
- `Aciklama` - Etkinlik açıklaması (string, required)
- `BaslangicTarihi` - Başlangıç tarihi ve saati (DateTime, required)
- `BitisTarihi` - Bitiş tarihi ve saati (DateTime, required)
- `Konum` - Etkinlik konumu (string, required)
- `Kategori` - Etkinlik kategorisi (string, required)
- `ResimUrl` - Etkinlik resmi URL (string, nullable)
- `Fiyat` - Etkinlik fiyatı (decimal, nullable)
- `IletisimTelefon` - İletişim telefonu (string, nullable)
- `WebSitesi` - Web sitesi URL (string, nullable)
- `AktifMi` - Aktif/Pasif durumu (bool, default: true)

### Seed Data
Uygulama ilk çalıştırıldığında 4 örnek etkinlik otomatik olarak eklenir:
1. Tekirdağ Kiraz Festivali
2. Tekirdağ Rakı Müzesi Turu
3. Malkara Canlı Müzik Gecesi
4. Çorlu Kitap Fuarı

## 🔧 Yeni Migration Ekleme

```bash
# Yeni migration oluştur
dotnet ef migrations add MigrationAdi

# Veritabanını güncelle
dotnet ef database update

# Son migration'ı geri al
dotnet ef migrations remove
```

## 📝 Kullanım Örnekleri

### Etkinlik Ekleme (Admin)
1. `/Admin` adresine gidin
2. "Yeni Etkinlik Ekle" butonuna tıklayın
3. Formu doldurun
4. "Etkinliği Kaydet" butonuna tıklayın

### Etkinlik Filtreleme (Kullanıcı)
1. `/Etkinlik` adresine gidin
2. Filtreleme formunu kullanın:
   - Başlangıç/Bitiş tarihi seçin
   - Kategori seçin
   - Arama metni girin
3. "Filtrele" butonuna tıklayın

## 🎯 Kategoriler

- Festival
- Kültür
- Müzik
- Spor
- Tiyatro
- Sergi
- Konferans
- Diğer

## 🔐 Güvenlik Notları

⚠️ **ÖNEMLİ**: Bu uygulama demo amaçlıdır. Canlı ortamda kullanmadan önce:
- Admin paneline authentication/authorization ekleyin
- HTTPS kullanın
- Input validation güçlendirin
- SQL injection koruması kontrol edin (EF Core zaten korur)
- XSS koruması ekleyin

## 📞 İletişim

Sorularınız için: info@tekirdag-etkinlik.com

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

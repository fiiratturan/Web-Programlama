# Hayvan Sahiplenme Sitesi

ASP.NET Core 5 MVC ile geliştirilmiş, sahiplendirilecek hayvanlar için ilan verilen bir web uygulaması. Sakarya Üniversitesi 2021-2022 Güz dönemi Web Programlama dersi proje ödevidir.

## Ne Yapar?

- **Üyelik ve giriş**: ASP.NET Core Identity ile kayıt olma, giriş ve hesap yönetimi. Kullanıcı modeli (`Kullanici`) `IdentityUser`'ı ad, soyad, TC kimlik no, telefon ve adres alanlarıyla genişletir.
- **İlanlar**: Kullanıcılar hayvan adı, cins, cinsiyet, yaş, aşı durumu, açıklama ve fotoğraf içeren sahiplendirme ilanı oluşturur, düzenler, siler ve listeler. Yüklenen fotoğraflar `wwwroot/Image/` altına dosya adına zaman damgası eklenerek kaydedilir.
- **Tür ve cins yönetimi**: Hayvan türleri (`Tur`, ör. kedi, köpek) ve bunlara bağlı cinsler (`Cins`) için CRUD sayfaları. Tür sayfaları `[Authorize(Roles = "Admin")]` ile yalnızca yöneticilere açıktır; menüde Tür ve Cins bağlantıları sadece Admin rolüne gösterilir.
- **Çok dilli içerik**: İlan, tür ve cins kayıtlarında Türkçe alanların yanında İngilizce karşılıklar (`...Ing` alanları, ör. `TurAdIng`, `AciklamaIng`) tutulur.

> Not: `docs/rapor.docx` içindeki ekran görüntülerinde anlatılan ana sayfada son 20 ilan, kedi/köpek ilanı filtreleri ve "İlanlarım" sayfası bu repodaki kod sürümünde bulunmuyor.

## Kullanılan Teknolojiler

- ASP.NET Core 5 MVC, C#
- Entity Framework Core 5 (Code First, migration'lar)
- ASP.NET Core Identity (Razor Pages UI)
- SQL Server LocalDB
- Bootstrap, jQuery, jQuery Validation

## Veritabanı Modeli

| Tablo | Alanlar | İlişki |
|---|---|---|
| `Tur` | `TurId`, `TurAd`, `TurAdIng` | Bir türün birden çok cinsi olur |
| `Cins` | `CinsId`, `CinsAd`, `CinsAdIng`, `TurId` | Her cins bir türe bağlıdır |
| `Ilans` | `IlanId`, `Tarih`, `İlanBaslik(Ing)`, `HayvanAd`, `Cinsiyet(Ing)`, `Yas`, `AsiDurumu(Ing)`, `Aciklama(Ing)`, `Fotograf`, `CinsId`, `UserId` | Her ilan bir cinse ve bir kullanıcıya bağlıdır |
| `AspNetUsers` (`Kullanici`) | Identity alanları + `Ad`, `Soyad`, `TcNo`, `TelNo`, `Adress` | Bir kullanıcının birden çok ilanı olur |

## Klasör Yapısı

```
HayvanSahiplenme/
├── Controllers/          # Home, Ilans, Turs, Cins
├── Models/               # Tur, Cins, Ilan, Kullanici, HayvanContext
├── Data/
│   ├── ApplicationDbContext.cs
│   └── Migrations/       # Identity şeması ve AllDB migration'ı
├── Areas/Identity/       # Özelleştirilmiş Login, Register, Manage sayfaları
├── Views/                # Ilans, Turs, Cins, Home, Shared
├── wwwroot/              # CSS, JS, kütüphaneler, yüklenen ilan fotoğrafları (Image/)
├── Startup.cs, Program.cs
├── appsettings.json      # Veritabanı bağlantı dizesi
└── HayvanSahiplenme.sln
docs/
├── proje-tanimi.pdf      # Ders proje ödevi tanımı
└── rapor.docx            # Proje raporu (ekran görüntüleriyle)
```

## Derleme ve Çalıştırma

Gereksinimler: [.NET 5 SDK](https://dotnet.microsoft.com/download/dotnet/5.0) ve SQL Server LocalDB (Visual Studio ile gelir). Bağlantı dizesi `appsettings.json` içindeki `DefaultConnection`'dır; başka bir SQL Server kullanacaksanız onu değiştirin.

### Visual Studio

1. `HayvanSahiplenme/HayvanSahiplenme.sln` dosyasını açın.
2. **Package Manager Console**'da `Update-Database` çalıştırın.
3. `F5` ile başlatın.

### Komut satırı

```bash
cd HayvanSahiplenme
dotnet tool install --global dotnet-ef --version 5.0.*
dotnet ef database update
dotnet run
```

Uygulama `https://localhost:5001` adresinde açılır.

### Admin kullanıcısı

Tür ve cins sayfaları `Admin` rolü ister. Uygulama rolleri otomatik oluşturmaz: önce siteye kayıt olun, sonra veritabanında `AspNetRoles` tablosuna `Admin` rolünü ekleyip `AspNetUserRoles` tablosunda kullanıcınızla eşleştirin.

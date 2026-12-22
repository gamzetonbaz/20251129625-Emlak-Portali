# Gamze Emlak - Emlak Portalı

İnternet Programcılığı I dersi final projesi.

| | |
|---|---|
| **Öğrenci** | Gamze Tonbaz |
| **Numara** | 20251129625 |
| **Konu** | Emlak Portalı (numaranın son rakamı 5) |
| **Tanıtım videosu** | [YouTube'da izle](https://youtu.be/B2eGgXD0_iw) |

![Ana sayfa](docs/anasayfa.jpg)

## Proje Hakkında

Gamze Emlak, Antalya merkezli bir emlak ofisi için hazırlanmış bir ilan portalıdır. Ziyaretçiler satılık ve kiralık daire, villa, müstakil ev, arsa ve işyeri ilanlarını inceler; üye olanlar ilanları favorilerine ekler ve emlakçıyla site üzerinden yazışır. Emlakçı ise ilanları, mesajları, ev gösterme randevularını ve üyeleri yönetim panelinden yönetir.

Projede iki ayrı arayüz vardır:

- **Genel arayüz:** Ziyaretçilerin ve üyelerin kullandığı site
- **Yönetim paneli:** Sadece yönetici rolündeki kullanıcıların girebildiği bölüm

Sitede başlangıç verisi olarak 5 kategoride 15 ilan bulunur. İlanların 8'i Antalya'dadır. Diğer şehirlerdeki ilanlarda, ilanın anlaşmalı ofis aracılığıyla gösterildiği belirtilir.

## Tanıtım Videosu

Sitenin kullanımını gösteren video: **https://youtu.be/B2eGgXD0_iw**

## Site Tanıtımı

### İlanlar ve detaylı filtre

![İlanlar](docs/ilanlar.jpg)

İlanlar; kategori, satılık/kiralık, il/ilçe, fiyat aralığı, metrekare aralığı, bina yaşı, oda sayısı, ısıtma, otopark, eşya durumu, asansör, balkon ve site içi olma durumuna göre süzülür. Birden fazla seçenek aynı anda işaretlenebilir. Sonuçlar AJAX ile geldiği için sayfa yenilenmez.

### İlan detayı

![İlan detayı](docs/ilan-detay.jpg)

Her ilanın fotoğraf galerisi, açıklaması ve ayrıntılı özellik listesi vardır. Üyeler kalp düğmesiyle ilanı favorilerine ekler, aynı sayfadan emlakçıya mesaj gönderir.

### Üye ile emlakçı arasında mesajlaşma

![Mesajlaşma](docs/mesajlasma.jpg)

Üye ve emlakçı bir ilan hakkında karşılıklı yazışır. Mesajlar SignalR ile karşı tarafa anında ulaşır, sayfayı yenilemek gerekmez. Üye sadece kendi yazışmalarını görebilir.

### Üye sayfaları

- **Profilim:** Ad soyad, e-posta, telefon ve profil fotoğrafı güncelleme
- **Favorilerim:** Kaydedilen ilanlar
- **Mesajlarım:** Emlakçıyla yapılan yazışmalar ve okunmamış mesaj sayısı
- **Parola Değiştir**

### Yönetim paneli

![Yönetim paneli](docs/yonetim-paneli.jpg)

Panelde ilan, kullanıcı, favori ve okunmamış mesaj sayıları, son mesajlaşmalar ve en çok görüntülenen ilanlar yer alır. Yeni bir mesaj, üyelik veya favori olduğunda bildirim SignalR ile anında ekrana düşer.

![İlan yönetimi](docs/ilan-yonetimi.jpg)

- **İlanlar:** Ekleme, düzenleme, silme, galeriye fotoğraf yükleme, canlı arama, aktif/pasif yapma
- **Kategoriler:** Ekleme, düzenleme, silme, aktif/pasif yapma
- **Mesajlar:** Üyelerle yazışma
- **Kullanıcılar:** Ekleme, düzenleme, silme, rol atama, hesap kilitleme ve açma
- **Roller:** Rol ekleme, düzenleme, silme

![Randevular](docs/randevular.jpg)

- **Randevular:** Ev gösterme randevuları. Listeleme, ekleme, düzenleme ve silme işlemlerinin tamamı tek sayfada AJAX ile yapılır.

## Kullanılan Teknolojiler

| Teknoloji | Ne için kullanıldı |
|---|---|
| ASP.NET Core MVC (.NET 8) | Projenin temel yapısı |
| Entity Framework Core (Code-First) | Tabloların C# sınıflarından oluşturulması |
| SQL Server | Veritabanı |
| Repository deseni | Veritabanı işlemlerinin tek yerde toplanması |
| ASP.NET Core Identity | Üyelik, parola güvenliği, roller ve cookie bazlı oturum |
| SignalR | Anlık mesajlaşma ve yönetim paneli bildirimleri |
| jQuery AJAX | Sayfa yenilenmeden yapılan işlemler |
| AutoMapper | Model ile ViewModel arasında veri aktarımı |
| Notyf | Ekrandaki bilgi ve hata bildirimleri |
| Bootstrap 5 | Genel arayüz tasarımı |
| SB Admin 2 (Bootstrap 4) | Yönetim paneli şablonu |

## Projenin Yapısı

Bir istek şu sırayla işlenir:

```mermaid
flowchart LR
    A[Tarayıcı] --> B[Controller]
    B --> C[Repository]
    C --> D[AppDbContext]
    D --> E[(SQL Server)]
    B --> F[ViewModel]
    F --> G[View]
    G --> A
```

| Klasör | Görevi |
|---|---|
| `Models` | Veritabanı tablolarının sınıfları, `AppDbContext` ve başlangıç verileri |
| `ViewModels` | Sayfalara ve formlara taşınan veriler, zorunlu alan kuralları |
| `Repositories` | `GenericRepository` ortak işlemleri yapar, diğerleri ondan türer |
| `Controllers` | İstekleri karşılar, repository ile çalışır, sayfayı veya JSON cevabını döndürür |
| `Views` | Sayfalar |
| `Hubs` | SignalR bağlantısı (`EmlakHub`) |
| `Mapping` | AutoMapper eşleştirmeleri |
| `Localisation` | Identity hata mesajlarının Türkçeleri |
| `Migrations` | Veritabanı değişikliklerinin kayıtları |
| `wwwroot` | Fotoğraflar, stil ve JavaScript dosyaları |

## Veritabanı

Tablolar Code-First yaklaşımıyla oluşturulmuştur. Bunlara ek olarak ASP.NET Core Identity'nin kendi tabloları bulunur.

```mermaid
erDiagram
    Categories ||--o{ Listings : "içerir"
    Listings ||--o{ ListingPhotos : "fotoğrafları"
    Listings ||--o{ Favorites : "favorilenir"
    Listings ||--o{ Conversations : "hakkında"
    Listings ||--o{ Appointments : "randevusu"
    AspNetUsers ||--o{ Favorites : "ekler"
    AspNetUsers ||--o{ Conversations : "başlatır"
    Conversations ||--o{ Messages : "içerir"
    AspNetUsers ||--o{ Messages : "gönderir"
```

## AJAX Kullanılan Yerler

| Bölüm | İşlem | Metot |
|---|---|---|
| Randevular (yönetim) | Listeleme, getirme, ekleme/güncelleme, silme | `AppointmentController`: `List`, `GetById`, `AddUpdate`, `Delete` |
| İlanlar (yönetim) | Canlı arama, aktif/pasif, galeri fotoğrafı silme | `ListingController`: `Search`, `ChangeStatus`, `DeletePhoto` |
| Kategoriler (yönetim) | Aktif/pasif | `CategoryController`: `ChangeStatus` |
| Kullanıcılar (yönetim) | Hesap kilitleme/açma | `UserController`: `ToggleLock` |
| Mesajlar | Mesaj gönderme, okundu yapma | `MessageController` ve `ProfileController`: `SendMessage`, `MarkRead` |
| İlanlar (genel) | Detaylı filtreleme | `HomeController`: `GetListings` |
| İlan detayı (genel) | Favori ekleme/çıkarma, mesajlaşma başlatma | `HomeController`: `ToggleFavorite`, `StartConversation` |

## Güvenlik ve Yetkilendirme

- Yönetim sayfalarına sadece `Admin` rolündeki kullanıcılar girebilir. Diğer üyeler yetkisiz erişim sayfasına yönlendirilir.
- Parolalar Identity tarafından özetlenerek (hash) saklanır.
- Arka arkaya 3 hatalı girişte hesap 3 dakika kilitlenir.
- Sistemde en az bir yönetici kalması zorunludur, son yönetici silinemez.

## Yönerge İş Paketleri

| İş Paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/` |
| Model ve ViewModeller | `Models/`, `ViewModels/` |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Models/AppDbContext.cs`, `Migrations/` |
| Repository yapısı | `Repositories/` |
| Yönetici paneli tasarımı | `Views/Shared/_LayoutAdmin.cshtml` |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs`, `HomeController` (Login, Logout, Register) |
| Yönetici sayfaları | `AdminController`, `ListingController`, `CategoryController`, `AppointmentController`, `MessageController`, `UserController`, `RoleController` |
| AJAX | Yukarıdaki tabloda listelenmiştir |
| Kullanıcı arayüzü ve sayfaları | `HomeController`, `ProfileController`, `Views/Home`, `Views/Profile` |
| Yönetici panelinde SignalR | `Hubs/EmlakHub.cs`, `wwwroot/js/adminHub.js`, `wwwroot/js/userHub.js` |
| ASP.NET Identity | `Models/AppUser.cs`, `Models/AppRole.cs`, `Program.cs` |
| Rol yönetimi | `RoleController`, `UserController` |

## Çalıştırma

1. `EmlakPortali.sln` dosyasını Visual Studio 2022 ile açın.
2. F5 ile çalıştırın. Veritabanı, tablolar ve örnek veriler ilk çalıştırmada otomatik oluşturulur.

Bağlantı cümlesi `appsettings.json` dosyasındadır ve bilgisayardaki SQL Server'ı kullanır (`Server=.`). Bilgisayarda yalnızca LocalDB varsa `Server=.` yerine `Server=(localdb)\\MSSQLLocalDB` yazılmalıdır.

## Deneme Hesapları

| Kullanıcı Adı | Parola | Rol |
|---|---|---|
| admin | Admin123 | Yönetici |
| uye | Uye123 | Üye |
| ayse | Ayse123 | Üye |
| resul | Resul123 | Üye |
| funda | Funda123 | Üye |
| asya | Asya123 | Üye |

İlan fotoğrafları Pexels'ten alınmıştır (ücretsiz lisans). İlanlar, kişiler ve iletişim bilgileri örnek veridir.

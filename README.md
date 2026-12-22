# Gamze Emlak - Emlak Portalı

Merhaba, ben Gamze Tonbaz. Bu proje, İnternet Programcılığı I dersi final projem.

| | |
|---|---|
| **Öğrenci** | Gamze Tonbaz |
| **Numara** | 20251129625 |
| **Konu** | Emlak Portalı (numaranın son rakamı 5) |
| **Tanıtım videosu** | [YouTube'da izle](https://youtu.be/B2eGgXD0_iw) |

![Ana sayfa](docs/anasayfa.jpg)

## Projem Hakkında

Öğrenci numaramın son rakamı 5 olduğu için konum Emlak Portalı oldu. Sitemi Antalya'da çalışan bir emlakçının kendi sitesi gibi düşündüm ve adını **Gamze Emlak** koydum. İlanları emlakçı ekliyor, ziyaretçiler de bu ilanlara bakıyor. Üye olanlar beğendikleri ilanı favorilerine ekleyip emlakçıyla site üzerinden yazışabiliyor.

Sitemde iki ayrı bölüm var:

- **Genel site:** Ziyaretçilerin ve üyelerin gezdiği bölüm
- **Yönetim paneli:** Sadece yöneticinin girebildiği bölüm. İlanlar, mesajlar, randevular ve üyeler buradan yönetiliyor.

## Projeyi Hazırlarken Düşündüklerim

- **Ana sayfa ile ilanlar ayrı olsun istedim.** İkisi başta birbirine çok benziyordu. Ana sayfayı tanıtım sayfası, İlanlar'ı da arama yapılan sayfa olarak ayırdım.
- **Fotoğraflar aynı evden olsun istedim.** Bir ilanda birbiriyle alakasız evlerin fotoğrafını görmek güven vermiyor. Bu yüzden her ilanın galerisinde aynı yere ait fotoğraflar var ve açıklamalar da fotoğraflara uygun.
- **Ev ararken önemli olan bilgiler yazsın istedim.** Isıtma, bina yaşı, otopark, asansör, eşyalı mı eşyasız mı gibi bilgiler ev seçerken çok önemli. Bunları hem ilan sayfasına hem filtreye koydum.
- **Filtrede "fark etmez" yazısını sevmedim.** Diğer emlak sitelerindeki gibi işaret kutuları kullandım. Kutu işaretlenmezse bütün ilanlar geliyor.
- **Mesajlaşma karşılıklı olsun istedim.** İlk halinde üye mesaj atıyordu ama emlakçı site içinden cevap veremiyordu. Bunu, iki tarafın da yazabildiği bir sohbet ekranına çevirdim.
- **İlanların çoğu Antalya'da olsun istedim.** Antalya'daki bir emlakçı başka şehirdeki evi nasıl gösterecek diye düşündüm. Bu yüzden 15 ilanın 8'i Antalya'da. Diğer şehirlerdeki ilanlarda da evin anlaşmalı ofis aracılığıyla gösterildiği yazıyor.

## Tanıtım Videosu

Sitemi nasıl kullandığımı anlattığım video: **https://youtu.be/B2eGgXD0_iw**

## Site Tanıtımı

### İlanlar ve detaylı filtre

![İlanlar](docs/ilanlar.jpg)

İlanları kategoriye, satılık veya kiralık olmasına, il ve ilçeye, fiyata, metrekareye, bina yaşına, oda sayısına, ısıtmaya, otoparka, eşya durumuna, asansöre, balkona ve site içinde olmasına göre süzebiliyoruz. Birden fazla kutu aynı anda işaretlenebiliyor. Sonuçlar AJAX ile geldiği için sayfa yenilenmiyor.

### İlan detayı

![İlan detayı](docs/ilan-detay.jpg)

Her ilanın fotoğraf galerisi, açıklaması ve özellik listesi var. Üyeler kalp düğmesine basarak ilanı favorilerine ekliyor, aynı sayfadan emlakçıya mesaj da gönderebiliyor.

### Üye ile emlakçı arasında mesajlaşma

![Mesajlaşma](docs/mesajlasma.jpg)

Üye ve emlakçı bir ilan hakkında karşılıklı yazışıyor. SignalR kullandığım için mesaj karşı tarafa anında düşüyor, sayfayı yenilemek gerekmiyor. Her üye sadece kendi mesajlarını görebiliyor.

### Üye sayfaları

- **Profilim:** Ad soyad, e-posta, telefon ve profil fotoğrafı güncelleme
- **Favorilerim:** Kaydedilen ilanlar
- **Mesajlarım:** Emlakçıyla yapılan yazışmalar ve okunmamış mesaj sayısı
- **Parola Değiştir**

### Yönetim paneli

![Yönetim paneli](docs/yonetim-paneli.jpg)

Panelin girişinde ilan, kullanıcı, favori ve okunmamış mesaj sayıları, son mesajlaşmalar ve en çok bakılan ilanlar var. Biri mesaj attığında, üye olduğunda ya da bir ilanı favorisine eklediğinde bildirim SignalR ile anında ekrana düşüyor.

![İlan yönetimi](docs/ilan-yonetimi.jpg)

- **İlanlar:** Ekleme, düzenleme, silme, galeriye fotoğraf yükleme, canlı arama, aktif/pasif yapma
- **Kategoriler:** Ekleme, düzenleme, silme, aktif/pasif yapma
- **Mesajlar:** Üyelerle yazışma
- **Kullanıcılar:** Ekleme, düzenleme, silme, rol atama, hesap kilitleme ve açma
- **Roller:** Rol ekleme, düzenleme, silme

![Randevular](docs/randevular.jpg)

- **Randevular:** Ev gösterme randevuları. Derste gördüğümüz Todo örneğindeki yapıyı kullandım; listeleme, ekleme, düzenleme ve silme tek sayfada AJAX ile yapılıyor.

## Kullandığım Teknolojiler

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

Kullanıcı bir sayfaya girdiğinde işlemler şu sırayla ilerliyor:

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

Code-First yöntemini kullandım. Yani tablolar elle açılmadı, C# sınıflarından migration ile oluştu. Bunların yanında ASP.NET Core Identity'nin kendi tabloları da var.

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

## AJAX Kullandığım Yerler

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

İlan fotoğraflarını Pexels'ten aldım (ücretsiz lisans). İlanlar, kişiler ve iletişim bilgileri örnektir, gerçek değildir.

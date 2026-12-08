# Gamze Emlak - Emlak Portalı

İnternet Programcılığı I dersi proje ödevi (Final).

- **Öğrenci:** Gamze Tonbaz - 20251129625
- **Konu:** Emlak Portalı (numara son rakamı 5)

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 8)
- SQL Server (LocalDB) - Entity Framework Core Code-First
- Repository deseni (GenericRepository)
- ASP.NET Core Identity (üyelik, rol yönetimi, cookie bazlı oturum)
- SignalR (yönetim panelinde canlı bildirimler)
- AutoMapper, AspNetCoreHero.ToastNotification (Notyf)
- Bootstrap 5 (genel arayüz), SB Admin 2 (yönetim paneli)
- jQuery AJAX

## İş Paketleri

| İş Paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/` (Listing, ListingPhoto, Category, Conversation, Message, Favorite, AppUser, AppRole) |
| Model ve ViewModeller | `Models/`, `ViewModels/` |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Models/AppDbContext.cs`, `Migrations/` (Ilk, Final) |
| Repository yapısı | `Repositories/` |
| Yönetici paneli tasarımı | `Views/Shared/_LayoutAdmin.cshtml` |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (AddIdentity, ConfigureApplicationCookie), `HomeController` (Login / Logout / Register) |
| Yönetici sayfaları | `ListingController`, `CategoryController`, `MessageController`, `UserController`, `RoleController`, `AdminController` |
| AJAX | Randevular (List, GetById, AddUpdate, Delete), detaylı ilan filtreleme, mesajlaşma, favori, admin ilan arama, ilan ve kategori aktif/pasif, kullanıcı kilitleme, galeri fotoğrafı silme |
| Kullanıcı arayüzü | `Views/Home`, `Views/Shared/_Layout.cshtml` |
| Kullanıcı sayfaları | `ProfileController` (Profilim, Favorilerim, Mesajlarım, Mesajlaşma, Parola Değiştir) |
| SignalR | `Hubs/EmlakHub.cs`, `wwwroot/js/adminHub.js`, `wwwroot/js/userHub.js` (üye ile emlakçı arasında anlık mesajlaşma, yeni üye ve favori bildirimi) |
| ASP.NET Identity | `Models/AppUser.cs`, `Models/AppRole.cs`, `Localisation/ErrorDescription.cs` |
| Rol yönetimi | `RoleController`, `UserController` (kullanıcıya rol atama) |

## Tanıtım Videosu

YouTube: (link eklenecek)

## Çalıştırma

1. Projeyi Visual Studio 2022 ile açın.
2. Projeyi çalıştırın (F5). Veritabanı ilk çalıştırmada otomatik oluşturulur.
   Bağlantı cümlesi (`appsettings.json`) yerel SQL Server'ı kullanır: `Server=.;Database=GamzeEmlakDB;Trusted_Connection=True`.
   Bilgisayarda yalnızca LocalDB varsa `Server=.` yerine `Server=(localdb)\\MSSQLLocalDB` yazılabilir.
   İsterseniz önce Package Manager Console'da `Update-Database` komutunu çalıştırabilirsiniz.

## Giriş Bilgileri

| Kullanıcı Adı | Parola | Rol |
|---|---|---|
| admin | Admin123 | Admin |
| uye | Uye123 | Uye |
| ayse | Ayse123 | Uye |
| resul | Resul123 | Uye |
| funda | Funda123 | Uye |
| asya | Asya123 | Uye |

## Öne Çıkan Özellikler

- Her ilanda aynı mülke ait fotoğraf galerisi
- İlan ayrıntıları: bina yaşı, kat, banyo sayısı, ısıtma, otopark, asansör, eşyalı/eşyasız, balkon, site içi
- Detaylı filtreleme: fiyat ve metrekare aralığı, oda sayısı, bina yaşı, ısıtma, otopark, asansör, eşya durumu, balkon, site
- Üye ile emlakçı arasında karşılıklı, anlık mesajlaşma (SignalR)

İlan fotoğrafları: Pexels (ücretsiz lisans).

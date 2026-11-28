# Emlak Portalı

İnternet Programcılığı I dersi proje ödevi (Ara Sınav).

- **Öğrenci:** Gamze Tonbaz - 20251129625
- **Konu:** Emlak Portalı (numara son rakamı 5)

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 8)
- SQL Server (LocalDB) - Entity Framework Core Code-First
- Repository deseni (GenericRepository)
- Cookie bazlı oturum açma ve yetkilendirme (Admin / Uye rolleri)
- AutoMapper, AspNetCoreHero.ToastNotification (Notyf)
- Bootstrap 5 (genel arayüz), SB Admin 2 (yönetim paneli)
- jQuery AJAX

## Vize İş Paketleri

| İş Paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/` (Listing, Category, User, Message) |
| Model ve ViewModeller | `Models/`, `ViewModels/` |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Models/AppDbContext.cs`, `Migrations/` |
| Repository yapısı | `Repositories/` |
| Yönetici paneli tasarımı | `Views/Shared/_LayoutAdmin.cshtml` |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs`, `HomeController` (Login / Logout / Register) |
| Yönetici sayfaları | `ListingController`, `CategoryController`, `MessageController`, `UserController`, `AdminController` |
| AJAX | Ana sayfa ilan filtreleme, ilan detayda mesaj gönderme, admin ilan aktif/pasif yapma |

## Çalıştırma

1. Projeyi Visual Studio ile açın.
2. Package Manager Console: `Update-Database`
3. Projeyi çalıştırın.

## Giriş Bilgileri

| Kullanıcı Adı | Parola | Rol |
|---|---|---|
| admin | admin123 | Admin |
| uye | uye123 | Uye |

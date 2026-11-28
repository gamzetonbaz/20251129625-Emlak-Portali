using Microsoft.EntityFrameworkCore;

namespace EmlakPortali.Models
{
    public static class SeedData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            var tarih = new DateTime(2026, 11, 28);

            modelBuilder.Entity<Category>().HasData(
                new Category() { Id = 1, Name = "Daire", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 2, Name = "Müstakil Ev", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 3, Name = "Villa", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 4, Name = "Arsa", IsActive = true, Created = tarih, Updated = tarih },
                new Category() { Id = 5, Name = "İşyeri", IsActive = true, Created = tarih, Updated = tarih }
            );

            modelBuilder.Entity<Listing>().HasData(
                new Listing() { Id = 1, Title = "Kadıköy'de Satılık 3+1 Daire", Description = "Metroya 5 dakika yürüme mesafesinde, asansörlü, doğalgazlı, bakımlı daire.", Price = 4500000, ListingType = "Satılık", RoomCount = "3+1", SquareMeter = 120, City = "İstanbul", District = "Kadıköy", PhotoUrl = "ev1.svg", CategoryId = 1, IsActive = true, Created = tarih, Updated = tarih },
                new Listing() { Id = 2, Title = "Çankaya'da Kiralık 2+1", Description = "Öğrenciye ve memura uygun, eşyasız, merkezi konumda kiralık daire.", Price = 18000, ListingType = "Kiralık", RoomCount = "2+1", SquareMeter = 90, City = "Ankara", District = "Çankaya", PhotoUrl = "ev2.svg", CategoryId = 1, IsActive = true, Created = tarih, Updated = tarih },
                new Listing() { Id = 3, Title = "Bornova'da Satılık Arsa", Description = "İmarlı, yola cepheli, yatırımlık arsa.", Price = 2100000, ListingType = "Satılık", RoomCount = "-", SquareMeter = 500, City = "İzmir", District = "Bornova", PhotoUrl = "ev3.svg", CategoryId = 4, IsActive = true, Created = tarih, Updated = tarih },
                new Listing() { Id = 4, Title = "Bodrum'da Havuzlu Villa", Description = "Deniz manzaralı, özel havuzlu, bahçeli lüks villa.", Price = 15000000, ListingType = "Satılık", RoomCount = "5+2", SquareMeter = 300, City = "Muğla", District = "Bodrum", PhotoUrl = "ev4.svg", CategoryId = 3, IsActive = true, Created = tarih, Updated = tarih },
                new Listing() { Id = 5, Title = "Nilüfer'de Müstakil Ev", Description = "Bahçeli, iki katlı, aileye uygun müstakil ev.", Price = 25000, ListingType = "Kiralık", RoomCount = "4+1", SquareMeter = 180, City = "Bursa", District = "Nilüfer", PhotoUrl = "ev5.svg", CategoryId = 2, IsActive = true, Created = tarih, Updated = tarih },
                new Listing() { Id = 6, Title = "Merkezde Kiralık Dükkan", Description = "Ana cadde üzerinde, işlek konumda kiralık dükkan.", Price = 30000, ListingType = "Kiralık", RoomCount = "-", SquareMeter = 75, City = "Konya", District = "Selçuklu", PhotoUrl = "ev6.svg", CategoryId = 5, IsActive = false, Created = tarih, Updated = tarih }
            );

            // admin şifresi: admin123 , uye şifresi: uye123 (MD5 + salt ile kayıtlı)
            modelBuilder.Entity<User>().HasData(
                new User() { Id = 1, FullName = "Gamze Tonbaz", UserName = "admin", Email = "admin@emlakportal.com", Password = "4CA6C1C0C794650A5A9339C0857D0B76", Role = "Admin", PhotoUrl = "admin.png", IsActive = true, Created = tarih, Updated = tarih },
                new User() { Id = 2, FullName = "Deneme Üye", UserName = "uye", Email = "uye@emlakportal.com", Password = "BFA35B698C5D04DB9715C9C199AC941A", Role = "Uye", PhotoUrl = "no-img.png", IsActive = true, Created = tarih, Updated = tarih }
            );

            modelBuilder.Entity<Message>().HasData(
                new Message() { Id = 1, FullName = "Ali Yılmaz", Email = "ali@mail.com", Phone = "05551112233", Text = "Merhaba, daire hala satılık mı? Görmek istiyorum.", ListingId = 1, IsRead = false, IsActive = true, Created = tarih, Updated = tarih },
                new Message() { Id = 2, FullName = "Ayşe Demir", Email = "ayse@mail.com", Phone = "05324445566", Text = "Kira fiyatında pazarlık payı var mı?", ListingId = 2, IsRead = true, IsActive = true, Created = tarih, Updated = tarih }
            );
        }
    }
}

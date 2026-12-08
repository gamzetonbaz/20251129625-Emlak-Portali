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
                new Listing()
                {
                    Id = 1, Title = "Kadıköy'de Eşyalı Satılık 3+1 Daire", ListingType = "Satılık", Price = 4500000, CategoryId = 1,
                    Description = "Moda'ya yürüme mesafesinde, 8 yıllık binada 3. kat daire. Yemek alanlı geniş salon, petrol yeşili duvar detaylı ebeveyn yatak odası, iki ayrı oda, ankastre mutfak ve iki modern banyo. Daire eşyalı olarak satılıktır.",
                    RoomCount = "3+1", SquareMeter = 120, City = "İstanbul", District = "Kadıköy", PhotoUrl = "ilan1-1.jpg",
                    BuildingAge = 8, Floor = "3", BathroomCount = 2, HeatingType = "Kombi (Doğalgaz)", ParkingType = "Kapalı Otopark",
                    HasElevator = true, IsFurnished = true, HasBalcony = true, InSite = false,
                    IsActive = true, Created = tarih, Updated = tarih
                },
                new Listing()
                {
                    Id = 2, Title = "Çankaya'da Eşyasız Kiralık 2+1 Daire", ListingType = "Kiralık", Price = 18000, CategoryId = 1,
                    Description = "Yeni teslim edilmiş binada, hiç oturulmamış eşyasız 2+1 daire. Salona açılan Amerikan mutfak, iki oda, geniş koridor ve küvetli banyo. Laminat parke, panel radyatör ve kombi mevcuttur. Site içinde, açık otoparklı.",
                    RoomCount = "2+1", SquareMeter = 90, City = "Ankara", District = "Çankaya", PhotoUrl = "ilan2-1.jpg",
                    BuildingAge = 0, Floor = "2", BathroomCount = 1, HeatingType = "Kombi (Doğalgaz)", ParkingType = "Açık Otopark",
                    HasElevator = true, IsFurnished = false, HasBalcony = false, InSite = true,
                    IsActive = true, Created = tarih, Updated = tarih
                },
                new Listing()
                {
                    Id = 3, Title = "Bornova'da Satılık Yola Cepheli Arsa", ListingType = "Satılık", Price = 2100000, CategoryId = 4,
                    Description = "Bornova'nın köy tarafında, yerleşim alanına yakın, yola cepheli 500 m² arsa. Düz ve verimli toprak, elektrik ve su hattına yakın. İmarlı, yatırımlık.",
                    RoomCount = "-", SquareMeter = 500, City = "İzmir", District = "Bornova", PhotoUrl = "ilan3-1.jpg",
                    BuildingAge = 0, Floor = "-", BathroomCount = 0, HeatingType = "Yok", ParkingType = "Yok",
                    HasElevator = false, IsFurnished = false, HasBalcony = false, InSite = false,
                    IsActive = true, Created = tarih, Updated = tarih
                },
                new Listing()
                {
                    Id = 4, Title = "Bodrum'da Sonsuzluk Havuzlu Taş Villa", ListingType = "Satılık", Price = 15000000, CategoryId = 3,
                    Description = "Deniz ve gün batımı manzaralı, sonsuzluk havuzlu taş villa. Havuza açılan teras, adalı modern mutfak, cam tavanlı ebeveyn yatak odası dahil 5 yatak odası ve 4 banyo. Villa eşyalı olarak satılıktır.",
                    RoomCount = "5+2", SquareMeter = 300, City = "Muğla", District = "Bodrum", PhotoUrl = "ilan4-1.jpg",
                    BuildingAge = 2, Floor = "Villa (2 Katlı)", BathroomCount = 4, HeatingType = "Yerden Isıtma", ParkingType = "Açık Otopark",
                    HasElevator = false, IsFurnished = true, HasBalcony = true, InSite = false,
                    IsActive = true, Created = tarih, Updated = tarih
                },
                new Listing()
                {
                    Id = 5, Title = "Nilüfer'de Bahçeli Kiralık Müstakil Ev", ListingType = "Kiralık", Price = 25000, CategoryId = 2,
                    Description = "Yeni yapılmış, hiç oturulmamış iki katlı müstakil ev. Geniş çim bahçe, kapalı veranda, şömineli salon, granit tezgahlı mutfak, 4 yatak odası ve 3 banyo. Eşyasız kiralıktır.",
                    RoomCount = "4+1", SquareMeter = 180, City = "Bursa", District = "Nilüfer", PhotoUrl = "ilan5-1.jpg",
                    BuildingAge = 0, Floor = "Müstakil (2 Katlı)", BathroomCount = 3, HeatingType = "Kombi (Doğalgaz)", ParkingType = "Açık Otopark",
                    HasElevator = false, IsFurnished = false, HasBalcony = true, InSite = false,
                    IsActive = true, Created = tarih, Updated = tarih
                },
                new Listing()
                {
                    Id = 6, Title = "Selçuklu'da Devren Kiralık Butik Mağaza", ListingType = "Kiralık", Price = 30000, CategoryId = 5,
                    Description = "Ana cadde üzerinde, zemin katta 75 m² butik mağaza. Beyaz konseptli dekorasyon, askılık ve raf sistemleri hazırdır. Mağaza demirbaşlarıyla birlikte devren kiralıktır.",
                    RoomCount = "-", SquareMeter = 75, City = "Konya", District = "Selçuklu", PhotoUrl = "ilan6-1.jpg",
                    BuildingAge = 12, Floor = "Zemin Kat", BathroomCount = 1, HeatingType = "Klima", ParkingType = "Yok",
                    HasElevator = false, IsFurnished = true, HasBalcony = false, InSite = false,
                    IsActive = true, Created = tarih, Updated = tarih
                },
                new Listing()
                {
                    Id = 7, Title = "Lapseki'de Deniz Manzaralı Eşyalı 2+1 Daire", ListingType = "Satılık", Price = 4000000, CategoryId = 1,
                    Description = "Denize sıfır sitede, sıfır binada eşyalı 2+1 daire. Salon ve yatak odasından deniz manzarası, geniş balkon, mutfak köşesi ve küvetli banyo. Yazlık veya oturum için uygundur.",
                    RoomCount = "2+1", SquareMeter = 75, City = "Çanakkale", District = "Lapseki", PhotoUrl = "ilan7-1.jpg",
                    BuildingAge = 0, Floor = "4", BathroomCount = 1, HeatingType = "Klima", ParkingType = "Açık Otopark",
                    HasElevator = true, IsFurnished = true, HasBalcony = true, InSite = true,
                    IsActive = true, Created = tarih, Updated = tarih
                }
            );

            var photoCounts = new Dictionary<int, int> { { 1, 8 }, { 2, 8 }, { 3, 7 }, { 4, 9 }, { 5, 8 }, { 6, 6 }, { 7, 8 } };
            var photos = new List<ListingPhoto>();
            var photoId = 1;
            foreach (var item in photoCounts)
            {
                for (int no = 1; no <= item.Value; no++)
                {
                    photos.Add(new ListingPhoto() { Id = photoId, ListingId = item.Key, PhotoUrl = "ilan" + item.Key + "-" + no + ".jpg", IsActive = true, Created = tarih, Updated = tarih });
                    photoId++;
                }
            }
            modelBuilder.Entity<ListingPhoto>().HasData(photos);
        }
    }
}

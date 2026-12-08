using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class AntalyaIlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "BathroomCount", "BuildingAge", "CategoryId", "City", "Created", "Description", "District", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsActive", "IsFurnished", "ListingType", "ParkingType", "PhotoUrl", "Price", "RoomCount", "SquareMeter", "Title", "Updated", "ViewCount" },
                values: new object[,]
                {
                    { 8, 3, 4, 3, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kaş'ta Akdeniz ve dağ manzaralı, sonsuzluk havuzlu taş villa. Ahşap tavanlı salon, odada jakuzili ebeveyn yatak odası, havuz başında kameriye ve gölgelikli oturma alanı. Villa eşyalı olarak satılıktır.", "Kaş", "Villa (2 Katlı)", true, false, "Klima", false, true, true, "Satılık", "Açık Otopark", "ilan8-1.jpg", 18500000m, "4+1", 220, "Kaş'ta Jakuzili Taş Villa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 9, 4, 2, 3, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kalkan'da tüm odalardan deniz görünen modern villa. Sonsuzluk havuzu, geniş teras, açık mutfaklı salon, deniz manzaralı yatak odaları ve banyolar. Eşyalı satılıktır.", "Kaş", "Villa (2 Katlı)", true, false, "Yerden Isıtma", false, true, true, "Satılık", "Açık Otopark", "ilan9-1.jpg", 21000000m, "4+1", 250, "Kalkan'da Deniz Manzaralı Modern Villa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 10, 3, 5, 3, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kalkan koyuna bakan, ortak havuzlu villa sitesinde 3+1 villa. Gün batımı manzaralı teraslar, jakuzi, havuz başı oturma alanı. Eşyalı kiralıktır.", "Kaş", "Villa (3 Katlı)", true, false, "Klima", true, true, true, "Kiralık", "Açık Otopark", "ilan10-1.jpg", 85000m, "3+1", 160, "Kalkan'da Kiralık Havuzlu Villa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 11, 1, 3, 1, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Konyaaltı sahiline yürüme mesafesinde, site içinde 5. kat daire. Geniş ve aydınlık salon, iki yatak odası, balkondan gün batımı manzarası. Daire eşyalı olarak satılıktır.", "Konyaaltı", "5", true, true, "Kombi (Doğalgaz)", true, true, true, "Satılık", "Kapalı Otopark", "ilan11-1.jpg", 6750000m, "2+1", 110, "Konyaaltı'nda Eşyalı Satılık 2+1 Daire", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 12, 3, 1, 1, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Lara'da yeni binada, çatı katı dubleks daire. Açık mutfaklı geniş salon, kemer pencereli yatak odaları, mermer kaplı küvetli banyolar ve gömme dolaplar. Hiç oturulmamış, eşyasız.", "Muratpaşa", "Çatı Dubleksi", true, true, "Yerden Isıtma", true, true, false, "Satılık", "Kapalı Otopark", "ilan12-1.jpg", 14900000m, "4+1", 210, "Lara'da Eşyasız Satılık 4+1 Dubleks", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 13, 1, 40, 2, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Demre'de restore edilmiş geleneksel taş ev. Ahşap detaylı oturma odası, sedir köşesi, mavi pencereli yatak odası ve rustik mutfak. Ev mevcut eşyalarıyla birlikte satılıktır.", "Demre", "Müstakil (Tek Katlı)", false, false, "Soba", false, true, true, "Satılık", "Yok", "ilan13-1.jpg", 5200000m, "3+1", 140, "Demre'de Restore Edilmiş Taş Ev", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 14, 2, 6, 3, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Kaş'ta özel havuzlu, bahçeli villa. Havuza açılan salon, renkli dekorasyonlu yatak odası ve havuz başında şezlonglar. Eşyalı kiralıktır.", "Kaş", "Villa (Tek Katlı)", false, false, "Klima", false, true, true, "Kiralık", "Açık Otopark", "ilan14-1.jpg", 75000m, "3+1", 180, "Kaş'ta Kiralık Havuzlu Villa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 15, 0, 0, 4, "Antalya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Elmalı Gömbe yaylasında, çam ormanı ve dağ manzaralı 2.000 m² arsa. Düz ve ulaşımı kolay, yayla evi yapmaya uygun.", "Elmalı", "-", false, false, "Yok", false, true, false, "Satılık", "Yok", "ilan15-1.jpg", 1850000m, "-", 2000, "Elmalı Gömbe'de Satılık Arsa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
                });

            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "Created", "IsActive", "ListingId", "PhotoUrl", "Updated" },
                values: new object[,]
                {
                    { 55, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 56, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 57, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 58, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 59, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 60, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 61, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 62, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 63, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 8, "ilan8-9.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 64, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 65, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 66, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 67, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 68, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 69, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 70, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 71, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 72, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-9.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 73, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 9, "ilan9-10.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 74, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 75, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 76, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 77, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 78, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 79, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 80, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 81, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 82, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 10, "ilan10-9.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 83, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 84, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 85, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 86, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 87, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 88, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 89, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 90, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 11, "ilan11-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 91, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 92, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 93, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 94, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 95, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 96, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 97, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 98, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 12, "ilan12-9.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 100, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 101, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 102, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 103, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 104, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 105, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 106, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 107, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 108, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 13, "ilan13-9.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 109, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 14, "ilan14-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 110, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 14, "ilan14-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 111, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 14, "ilan14-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 112, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 14, "ilan14-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 113, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 14, "ilan14-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 114, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 15, "ilan15-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 115, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 15, "ilan15-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 116, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 15, "ilan15-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 117, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 15, "ilan15-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}

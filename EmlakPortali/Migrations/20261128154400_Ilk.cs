using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class Ilk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Listings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ListingType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomCount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SquareMeter = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    District = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ViewCount = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Listings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Listings_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ListingId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Daire", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Müstakil Ev", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Villa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Arsa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "İşyeri", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@emlakportal.com", "Gamze Tonbaz", true, "4CA6C1C0C794650A5A9339C0857D0B76", "admin.png", "Admin", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "uye@emlakportal.com", "Deneme Üye", true, "BFA35B698C5D04DB9715C9C199AC941A", "no-img.png", "Uye", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "uye" }
                });

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "CategoryId", "City", "Created", "Description", "District", "IsActive", "ListingType", "PhotoUrl", "Price", "RoomCount", "SquareMeter", "Title", "Updated", "ViewCount" },
                values: new object[,]
                {
                    { 1, 1, "İstanbul", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Metroya 5 dakika yürüme mesafesinde, asansörlü, doğalgazlı, bakımlı daire.", "Kadıköy", true, "Satılık", "ev1.svg", 4500000m, "3+1", 120, "Kadıköy'de Satılık 3+1 Daire", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 2, 1, "Ankara", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Öğrenciye ve memura uygun, eşyasız, merkezi konumda kiralık daire.", "Çankaya", true, "Kiralık", "ev2.svg", 18000m, "2+1", 90, "Çankaya'da Kiralık 2+1", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 3, 4, "İzmir", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "İmarlı, yola cepheli, yatırımlık arsa.", "Bornova", true, "Satılık", "ev3.svg", 2100000m, "-", 500, "Bornova'da Satılık Arsa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 4, 3, "Muğla", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Deniz manzaralı, özel havuzlu, bahçeli lüks villa.", "Bodrum", true, "Satılık", "ev4.svg", 15000000m, "5+2", 300, "Bodrum'da Havuzlu Villa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 5, 2, "Bursa", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bahçeli, iki katlı, aileye uygun müstakil ev.", "Nilüfer", true, "Kiralık", "ev5.svg", 25000m, "4+1", 180, "Nilüfer'de Müstakil Ev", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 },
                    { 6, 5, "Konya", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ana cadde üzerinde, işlek konumda kiralık dükkan.", "Selçuklu", false, "Kiralık", "ev6.svg", 30000m, "-", 75, "Merkezde Kiralık Dükkan", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 }
                });

            migrationBuilder.InsertData(
                table: "Messages",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "IsRead", "ListingId", "Phone", "Text", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "ali@mail.com", "Ali Yılmaz", true, false, 1, "05551112233", "Merhaba, daire hala satılık mı? Görmek istiyorum.", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayse@mail.com", "Ayşe Demir", true, true, 2, "05324445566", "Kira fiyatında pazarlık payı var mı?", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CategoryId",
                table: "Listings",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ListingId",
                table: "Messages",
                column: "ListingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Listings");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

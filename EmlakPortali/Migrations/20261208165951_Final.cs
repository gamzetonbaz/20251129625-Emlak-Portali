using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class Final : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Listings_ListingId",
                table: "Messages");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ListingId",
                table: "Messages");

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Messages",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "ListingId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "Messages");

            migrationBuilder.AddColumn<int>(
                name: "ConversationId",
                table: "Messages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "FromAgent",
                table: "Messages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SenderId",
                table: "Messages",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BathroomCount",
                table: "Listings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BuildingAge",
                table: "Listings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Floor",
                table: "Listings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasBalcony",
                table: "Listings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasElevator",
                table: "Listings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "HeatingType",
                table: "Listings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "InSite",
                table: "Listings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsFurnished",
                table: "Listings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ParkingType",
                table: "Listings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ListingPhotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingPhotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingPhotos_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Conversations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    LastMessageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Conversations_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "Created", "IsActive", "ListingId", "PhotoUrl", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, "ilan1-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, "ilan2-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 3, "ilan3-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 29, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 4, "ilan4-9.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 33, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 35, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 37, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 38, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 39, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 5, "ilan5-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 41, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "ilan6-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 42, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "ilan6-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 43, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "ilan6-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 44, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "ilan6-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 45, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "ilan6-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 46, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 6, "ilan6-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BathroomCount", "BuildingAge", "Description", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsFurnished", "ParkingType", "PhotoUrl", "Title" },
                values: new object[] { 2, 8, "Moda'ya yürüme mesafesinde, 8 yıllık binada 3. kat daire. Yemek alanlı geniş salon, petrol yeşili duvar detaylı ebeveyn yatak odası, iki ayrı oda, ankastre mutfak ve iki modern banyo. Daire eşyalı olarak satılıktır.", "3", true, true, "Kombi (Doğalgaz)", false, true, "Kapalı Otopark", "ilan1-1.jpg", "Kadıköy'de Eşyalı Satılık 3+1 Daire" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BathroomCount", "BuildingAge", "Description", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsFurnished", "ParkingType", "PhotoUrl", "Title" },
                values: new object[] { 1, 0, "Yeni teslim edilmiş binada, hiç oturulmamış eşyasız 2+1 daire. Salona açılan Amerikan mutfak, iki oda, geniş koridor ve küvetli banyo. Laminat parke, panel radyatör ve kombi mevcuttur. Site içinde, açık otoparklı.", "2", false, true, "Kombi (Doğalgaz)", true, false, "Açık Otopark", "ilan2-1.jpg", "Çankaya'da Eşyasız Kiralık 2+1 Daire" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BathroomCount", "BuildingAge", "Description", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsFurnished", "ParkingType", "PhotoUrl", "Title" },
                values: new object[] { 0, 0, "Bornova'nın köy tarafında, yerleşim alanına yakın, yola cepheli 500 m² arsa. Düz ve verimli toprak, elektrik ve su hattına yakın. İmarlı, yatırımlık.", "-", false, false, "Yok", false, false, "Yok", "ilan3-1.jpg", "Bornova'da Satılık Yola Cepheli Arsa" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BathroomCount", "BuildingAge", "Description", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsFurnished", "ParkingType", "PhotoUrl", "Title" },
                values: new object[] { 4, 2, "Deniz ve gün batımı manzaralı, sonsuzluk havuzlu taş villa. Havuza açılan teras, adalı modern mutfak, cam tavanlı ebeveyn yatak odası dahil 5 yatak odası ve 4 banyo. Villa eşyalı olarak satılıktır.", "Villa (2 Katlı)", true, false, "Yerden Isıtma", false, true, "Açık Otopark", "ilan4-1.jpg", "Bodrum'da Sonsuzluk Havuzlu Taş Villa" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BathroomCount", "BuildingAge", "Description", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsFurnished", "ParkingType", "PhotoUrl", "Title" },
                values: new object[] { 3, 0, "Yeni yapılmış, hiç oturulmamış iki katlı müstakil ev. Geniş çim bahçe, kapalı veranda, şömineli salon, granit tezgahlı mutfak, 4 yatak odası ve 3 banyo. Eşyasız kiralıktır.", "Müstakil (2 Katlı)", true, false, "Kombi (Doğalgaz)", false, false, "Açık Otopark", "ilan5-1.jpg", "Nilüfer'de Bahçeli Kiralık Müstakil Ev" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BathroomCount", "BuildingAge", "Description", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsActive", "IsFurnished", "ParkingType", "PhotoUrl", "Title" },
                values: new object[] { 1, 12, "Ana cadde üzerinde, zemin katta 75 m² butik mağaza. Beyaz konseptli dekorasyon, askılık ve raf sistemleri hazırdır. Mağaza demirbaşlarıyla birlikte devren kiralıktır.", "Zemin Kat", false, false, "Klima", false, true, true, "Yok", "ilan6-1.jpg", "Selçuklu'da Devren Kiralık Butik Mağaza" });

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "BathroomCount", "BuildingAge", "CategoryId", "City", "Created", "Description", "District", "Floor", "HasBalcony", "HasElevator", "HeatingType", "InSite", "IsActive", "IsFurnished", "ListingType", "ParkingType", "PhotoUrl", "Price", "RoomCount", "SquareMeter", "Title", "Updated", "ViewCount" },
                values: new object[] { 7, 1, 0, 1, "Çanakkale", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Denize sıfır sitede, sıfır binada eşyalı 2+1 daire. Salon ve yatak odasından deniz manzarası, geniş balkon, mutfak köşesi ve küvetli banyo. Yazlık veya oturum için uygundur.", "Lapseki", "4", true, true, "Klima", true, true, true, "Satılık", "Açık Otopark", "ilan7-1.jpg", 4000000m, "2+1", 75, "Lapseki'de Deniz Manzaralı Eşyalı 2+1 Daire", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 0 });

            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "Created", "IsActive", "ListingId", "PhotoUrl", "Updated" },
                values: new object[,]
                {
                    { 47, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-1.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 48, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-2.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 49, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-3.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 50, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-4.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 51, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-5.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 52, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-6.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 53, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-7.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 54, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 7, "ilan7-8.jpg", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_ListingId",
                table: "Conversations",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversations_UserId",
                table: "Conversations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ListingId",
                table: "Favorites",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPhotos_ListingId",
                table: "ListingPhotos",
                column: "ListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_AspNetUsers_SenderId",
                table: "Messages",
                column: "SenderId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Conversations_ConversationId",
                table: "Messages",
                column: "ConversationId",
                principalTable: "Conversations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_AspNetUsers_SenderId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Conversations_ConversationId",
                table: "Messages");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Conversations");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "ListingPhotos");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_SenderId",
                table: "Messages");

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "ConversationId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "FromAgent",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "SenderId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "BathroomCount",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "BuildingAge",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "HasBalcony",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "HasElevator",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "HeatingType",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "InSite",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "IsFurnished",
                table: "Listings");

            migrationBuilder.DropColumn(
                name: "ParkingType",
                table: "Listings");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ListingId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "Messages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "PhotoUrl", "Title" },
                values: new object[] { "Metroya 5 dakika yürüme mesafesinde, asansörlü, doğalgazlı, bakımlı daire.", "ev1.svg", "Kadıköy'de Satılık 3+1 Daire" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "PhotoUrl", "Title" },
                values: new object[] { "Öğrenciye ve memura uygun, eşyasız, merkezi konumda kiralık daire.", "ev2.svg", "Çankaya'da Kiralık 2+1" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "PhotoUrl", "Title" },
                values: new object[] { "İmarlı, yola cepheli, yatırımlık arsa.", "ev3.svg", "Bornova'da Satılık Arsa" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Description", "PhotoUrl", "Title" },
                values: new object[] { "Deniz manzaralı, özel havuzlu, bahçeli lüks villa.", "ev4.svg", "Bodrum'da Havuzlu Villa" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Description", "PhotoUrl", "Title" },
                values: new object[] { "Bahçeli, iki katlı, aileye uygun müstakil ev.", "ev5.svg", "Nilüfer'de Müstakil Ev" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Description", "IsActive", "PhotoUrl", "Title" },
                values: new object[] { "Ana cadde üzerinde, işlek konumda kiralık dükkan.", false, "ev6.svg", "Merkezde Kiralık Dükkan" });

            migrationBuilder.InsertData(
                table: "Messages",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "IsRead", "ListingId", "Phone", "Text", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "ali@mail.com", "Ali Yılmaz", true, false, 1, "05551112233", "Merhaba, daire hala satılık mı? Görmek istiyorum.", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "ayse@mail.com", "Ayşe Demir", true, true, 2, "05324445566", "Kira fiyatında pazarlık payı var mı?", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@emlakportal.com", "Gamze Tonbaz", true, "4CA6C1C0C794650A5A9339C0857D0B76", "admin.png", "Admin", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin" },
                    { 2, new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "uye@emlakportal.com", "Deneme Üye", true, "BFA35B698C5D04DB9715C9C199AC941A", "no-img.png", "Uye", new DateTime(2026, 11, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "uye" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ListingId",
                table: "Messages",
                column: "ListingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Listings_ListingId",
                table: "Messages",
                column: "ListingId",
                principalTable: "Listings",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}

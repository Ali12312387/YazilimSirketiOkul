using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace takvim.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Etkinlikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Konum = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Kategori = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResimUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    IletisimTelefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebSitesi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etkinlikler", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Etkinlikler",
                columns: new[] { "Id", "Aciklama", "AktifMi", "BaslangicTarihi", "Baslik", "BitisTarihi", "Fiyat", "IletisimTelefon", "Kategori", "Konum", "ResimUrl", "WebSitesi" },
                values: new object[,]
                {
                    { 1, "Tekirdağ'ın ünlü kirazlarını kutlayan geleneksel festival. Kiraz toplama yarışmaları, kiraz yemekleri ve eğlenceli aktiviteler.", true, new DateTime(2026, 6, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Tekirdağ Kiraz Festivali", new DateTime(2026, 6, 17, 22, 0, 0, 0, DateTimeKind.Unspecified), 0m, "0282 123 45 67", "Festival", "Şarköy Meydanı", null, null },
                    { 2, "Türkiye'nin ilk rakı müzesinde rehberli tur. Rakı yapım süreci ve tarihi hakkında bilgi.", true, new DateTime(2026, 5, 10, 14, 0, 0, 0, DateTimeKind.Unspecified), "Tekirdağ Rakı Müzesi Turu", new DateTime(2026, 5, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), 50m, "0282 234 56 78", "Kültür", "Tekirdağ Rakı Müzesi, Merkez", null, "https://www.tekirdag.bel.tr" },
                    { 3, "Yerel sanatçıların sahne alacağı canlı müzik etkinliği. Türk halk müziği ve pop müzik.", true, new DateTime(2026, 5, 20, 20, 0, 0, 0, DateTimeKind.Unspecified), "Malkara Canlı Müzik Gecesi", new DateTime(2026, 5, 20, 23, 30, 0, 0, DateTimeKind.Unspecified), 100m, "0282 345 67 89", "Müzik", "Malkara Kültür Merkezi", null, null },
                    { 4, "Yazar söyleşileri, imza günleri ve çocuk etkinlikleri ile dolu kitap fuarı.", true, new DateTime(2026, 5, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), "Çorlu Kitap Fuarı", new DateTime(2026, 5, 30, 20, 0, 0, 0, DateTimeKind.Unspecified), 0m, "0282 456 78 90", "Kültür", "Çorlu Fuar Alanı", null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Etkinlikler");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MusicStore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Albums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ArtistId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Albums", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Albums_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "Country", "Name" },
                values: new object[,]
                {
                    { 1, "Велика Британія", "Queen" },
                    { 2, "Україна", "Океан Ельзи" },
                    { 3, "Велика Британія", "Pink Floyd" }
                });

            migrationBuilder.InsertData(
                table: "Albums",
                columns: new[] { "Id", "ArtistId", "Genre", "Price", "Title", "Year" },
                values: new object[,]
                {
                    { 1, 1, "Рок", 650m, "A Night at the Opera", 1975 },
                    { 2, 1, "Рок", 580m, "The Game", 1980 },
                    { 3, 1, "Рок", 620m, "Innuendo", 1991 },
                    { 4, 2, "Рок", 450m, "Суперсиметрія", 2003 },
                    { 5, 2, "Рок", 480m, "Gloria", 2005 },
                    { 6, 2, "Рок", 520m, "Земля", 2013 },
                    { 7, 2, "Рок", 500m, "Без меж", 2016 },
                    { 8, 3, "Прогресивний рок", 750m, "The Dark Side of the Moon", 1973 },
                    { 9, 3, "Прогресивний рок", 720m, "Wish You Were Here", 1975 },
                    { 10, 3, "Прогресивний рок", 800m, "The Wall", 1979 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Albums_ArtistId",
                table: "Albums",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Albums_Title_ArtistId",
                table: "Albums",
                columns: new[] { "Title", "ArtistId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Albums");

            migrationBuilder.DropTable(
                name: "Artists");
        }
    }
}

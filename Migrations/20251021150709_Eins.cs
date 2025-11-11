using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 

namespace ZSK.Migrations
{

    public partial class Eins : Migration
    {

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tiere",
                columns: table => new
                {
                    TierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WertInEuro = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tiere", x => x.TierId);
                });

            migrationBuilder.InsertData(
                table: "Tiere",
                columns: new[] { "TierId", "Name", "WertInEuro" },
                values: new object[,]
                {
                    { 1, "Kuh", 2800m },
                    { 2, "Schaf", 650m },
                    { 3, "Ziege", 500m },
                    { 4, "Kleine Ziege", 50m }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tiere");
        }
    }
}

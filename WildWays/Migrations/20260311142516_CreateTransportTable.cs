using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WildWays.Migrations
{
    /// <inheritdoc />
    public partial class CreateTransportTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Transport",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WagonType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxPunten = table.Column<int>(type: "int", nullable: false),
                    Experimenteel = table.Column<bool>(type: "bit", nullable: false),
                    Aangemaakt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Locatie = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transport", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Transport");
        }
    }
}

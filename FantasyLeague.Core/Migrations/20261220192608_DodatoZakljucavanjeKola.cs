using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FantasyLeague.Core.Migrations
{
    /// <inheritdoc />
    public partial class DodatoZakljucavanjeKola : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Zakljucano",
                table: "Kola",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Zakljucano",
                table: "Kola");
        }
    }
}

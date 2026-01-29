using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaWeb.Migrations
{
    public partial class AddCodigoToInmueble : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Codigo",
                table: "Inmuebles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Codigo",
                table: "Inmuebles");
        }
    }
}

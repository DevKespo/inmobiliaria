using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaWeb.Migrations
{
    public partial class RemoveEstadoFromInmueble : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Inmuebles");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Inmuebles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}

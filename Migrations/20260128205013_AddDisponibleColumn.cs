using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaWeb.Migrations
{
    public partial class AddDisponibleColumn : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Disponible",
                table: "Inmuebles",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Disponible",
                table: "Inmuebles");
        }
    }
}

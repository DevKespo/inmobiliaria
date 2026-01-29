using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaWeb.Migrations
{
    public partial class AddImagenNombreToCliente : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagenNombre",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagenNombre",
                table: "Clientes");
        }
    }
}

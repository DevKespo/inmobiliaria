using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaWeb.Migrations
{
    public partial class AddInmuebleClienteRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClienteInmueble",
                columns: table => new
                {
                    ClientesId = table.Column<int>(type: "int", nullable: false),
                    InmueblesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteInmueble", x => new { x.ClientesId, x.InmueblesId });
                    table.ForeignKey(
                        name: "FK_ClienteInmueble_Clientes_ClientesId",
                        column: x => x.ClientesId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClienteInmueble_Inmuebles_InmueblesId",
                        column: x => x.InmueblesId,
                        principalTable: "Inmuebles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClienteInmueble_InmueblesId",
                table: "ClienteInmueble",
                column: "InmueblesId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClienteInmueble");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InmobiliariaWeb.Migrations
{
    public partial class RefactorToExplicitRelation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*migrationBuilder.DropTable(
                name: "ClienteInmueble");*/

            /*migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Clientes");*/

            migrationBuilder.CreateTable(
                name: "InmuebleClientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InmuebleId = table.Column<int>(type: "int", nullable: false),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InmuebleClientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InmuebleClientes_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InmuebleClientes_Inmuebles_InmuebleId",
                        column: x => x.InmuebleId,
                        principalTable: "Inmuebles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InmuebleClientes_ClienteId",
                table: "InmuebleClientes",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_InmuebleClientes_InmuebleId",
                table: "InmuebleClientes",
                column: "InmuebleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InmuebleClientes");

            migrationBuilder.AddColumn<string>(
                name: "Tipo",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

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
    }
}

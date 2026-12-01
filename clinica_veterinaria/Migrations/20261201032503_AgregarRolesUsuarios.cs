using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace clinica_veterinaria.Migrations
{
    /// <inheritdoc />
    public partial class AgregarRolesUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdPropietario",
                table: "Usuarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdVeterinario",
                table: "Usuarios",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rol",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdPropietario",
                table: "Usuarios",
                column: "IdPropietario",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdVeterinario",
                table: "Usuarios",
                column: "IdVeterinario",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Propietarios_IdPropietario",
                table: "Usuarios",
                column: "IdPropietario",
                principalTable: "Propietarios",
                principalColumn: "IdPropietario",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Veterinarios_IdVeterinario",
                table: "Usuarios",
                column: "IdVeterinario",
                principalTable: "Veterinarios",
                principalColumn: "IdVeterinario",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Propietarios_IdPropietario",
                table: "Usuarios");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Veterinarios_IdVeterinario",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_IdPropietario",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_IdVeterinario",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "IdPropietario",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "IdVeterinario",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Rol",
                table: "Usuarios");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITSCGestionProfesores.BD.Migrations
{
    /// <inheritdoc />
    public partial class NuevosAtributos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Apellido",
                table: "Alumnos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Nombre",
                table: "Alumnos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Apellido",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "Nombre",
                table: "Alumnos");
        }
    }
}

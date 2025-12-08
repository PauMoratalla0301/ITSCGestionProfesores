using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITSCGestionProfesores.BD.Migrations
{
    /// <inheritdoc />
    public partial class ActualizoAlumno : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "Alumnos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "Alumnos",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "Alumnos");
        }
    }
}

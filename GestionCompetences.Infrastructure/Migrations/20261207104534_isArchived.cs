using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionCompetences.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class isArchived : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateArchivage",
                table: "Competence_Utilisateur",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotifArchivage",
                table: "Competence_Utilisateur",
                type: "NVARCHAR(250)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "isArchived",
                table: "Competence_Utilisateur",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateArchivage",
                table: "Competence_Utilisateur");

            migrationBuilder.DropColumn(
                name: "MotifArchivage",
                table: "Competence_Utilisateur");

            migrationBuilder.DropColumn(
                name: "isArchived",
                table: "Competence_Utilisateur");
        }
    }
}

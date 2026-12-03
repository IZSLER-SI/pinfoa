using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "ASP_NET_ROLES");

            migrationBuilder.RenameColumn(
                name: "NormalizedName",
                table: "ASP_NET_ROLES",
                newName: "RUOLONORMALIZZATO");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ASP_NET_ROLES",
                newName: "RUOLO");

            migrationBuilder.AddColumn<bool>(
                name: "Attivo",
                table: "ASP_NET_ROLES",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DtInsertimento",
                table: "ASP_NET_ROLES",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "ASP_NET_ROLES",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSelezionabile",
                table: "ASP_NET_ROLES",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "ASP_NET_ROLES",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "ASP_NET_ROLES",
                column: "RUOLONORMALIZZATO",
                unique: true,
                filter: "[RUOLONORMALIZZATO] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "ASP_NET_ROLES");

            migrationBuilder.DropColumn(
                name: "Attivo",
                table: "ASP_NET_ROLES");

            migrationBuilder.DropColumn(
                name: "DtInsertimento",
                table: "ASP_NET_ROLES");

            migrationBuilder.DropColumn(
                name: "DtUltimoAggiornamento",
                table: "ASP_NET_ROLES");

            migrationBuilder.DropColumn(
                name: "IsSelezionabile",
                table: "ASP_NET_ROLES");

            migrationBuilder.DropColumn(
                name: "UtenteUltimoAggironamento",
                table: "ASP_NET_ROLES");

            migrationBuilder.RenameColumn(
                name: "RUOLONORMALIZZATO",
                table: "ASP_NET_ROLES",
                newName: "NormalizedName");

            migrationBuilder.RenameColumn(
                name: "RUOLO",
                table: "ASP_NET_ROLES",
                newName: "Name");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "ASP_NET_ROLES",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");
        }
    }
}

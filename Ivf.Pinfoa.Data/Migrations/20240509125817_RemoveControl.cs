using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveControl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ENTI_FORMATORI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.AlterColumn<string>(
                name: "NOTE_STATO",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "FLG_RIDUZIONE_ORARIO_30",
                table: "PROGRAMMI_FORMATIVI",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "FLG_RIDUZIONE_ORARIO_20",
                table: "PROGRAMMI_FORMATIVI",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_PRESENTAZIONE",
                table: "PROGRAMMI_FORMATIVI",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ENTI_FORMATORI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ENTE_FORMATORE",
                principalTable: "ENTI_FORMATORI",
                principalColumn: "ID_ENTE_FORMATORE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ENTI_FORMATORI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.AlterColumn<string>(
                name: "NOTE_STATO",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "FLG_RIDUZIONE_ORARIO_30",
                table: "PROGRAMMI_FORMATIVI",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "FLG_RIDUZIONE_ORARIO_20",
                table: "PROGRAMMI_FORMATIVI",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_PRESENTAZIONE",
                table: "PROGRAMMI_FORMATIVI",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ENTI_FORMATORI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ENTE_FORMATORE",
                principalTable: "ENTI_FORMATORI",
                principalColumn: "ID_ENTE_FORMATORE",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

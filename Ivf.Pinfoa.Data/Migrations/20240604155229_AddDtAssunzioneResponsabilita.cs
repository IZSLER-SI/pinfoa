using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDtAssunzioneResponsabilita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DT_ASS_RESP_RISP_DM",
                table: "EDIZIONI_STORICO",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DT_ASS_RESP_RISP_DM",
                table: "EDIZIONI",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DT_ASS_RESP_RISP_DM",
                table: "EDIZIONI_STORICO");

            migrationBuilder.DropColumn(
                name: "DT_ASS_RESP_RISP_DM",
                table: "EDIZIONI");

        }
    }
}

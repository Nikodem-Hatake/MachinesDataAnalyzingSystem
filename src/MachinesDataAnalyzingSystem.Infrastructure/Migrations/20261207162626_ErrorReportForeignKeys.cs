using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MachinesDataAnalyzingSystem.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261207162626_ErrorReportForeignKeys : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "ErrorReports",
            type: "character varying(2500)",
            maxLength: 2500,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "text");

        migrationBuilder.CreateIndex(
            name: "IX_ErrorReports_MachineId",
            table: "ErrorReports",
            column: "MachineId");

        migrationBuilder.CreateIndex(
            name: "IX_ErrorReports_UserId",
            table: "ErrorReports",
            column: "UserId");

        migrationBuilder.AddForeignKey(
            name: "FK_ErrorReports_AspNetUsers_UserId",
            table: "ErrorReports",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.NoAction);

        migrationBuilder.AddForeignKey(
            name: "FK_ErrorReports_Machines_MachineId",
            table: "ErrorReports",
            column: "MachineId",
            principalTable: "Machines",
            principalColumn: "Id",
            onDelete: ReferentialAction.NoAction);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ErrorReports_AspNetUsers_UserId",
            table: "ErrorReports");

        migrationBuilder.DropForeignKey(
            name: "FK_ErrorReports_Machines_MachineId",
            table: "ErrorReports");

        migrationBuilder.DropIndex(
            name: "IX_ErrorReports_MachineId",
            table: "ErrorReports");

        migrationBuilder.DropIndex(
            name: "IX_ErrorReports_UserId",
            table: "ErrorReports");

        migrationBuilder.AlterColumn<string>(
            name: "Description",
            table: "ErrorReports",
            type: "text",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(2500)",
            oldMaxLength: 2500);
    }
}

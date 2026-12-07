using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MachinesDataAnalyzingSystem.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261207105611_ErrorReports : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ErrorReports",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AdminId = table.Column<Guid>(type: "uuid", nullable: true),
                Description = table.Column<string>(type: "text", nullable: false),
                ErrorReportStatus = table.Column<int>(type: "integer", nullable: false),
                MachineId = table.Column<Guid>(type: "uuid", nullable: false),
                MessageSendedBack = table.Column<string>(type: "character varying(2500)", maxLength: 2500, nullable: true),
                UserId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ErrorReports", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ErrorReports");
    }
}

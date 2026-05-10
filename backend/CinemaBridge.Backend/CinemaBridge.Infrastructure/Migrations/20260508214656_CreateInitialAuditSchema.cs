using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CinemaBridge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CreateInitialAuditSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SearchAuditEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestedTitle = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    SelectedApi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RequestedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResultCount = table.Column<int>(type: "int", nullable: false),
                    ServedFromCache = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SearchAuditEntries", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SearchAuditEntries_RequestedAtUtc",
                table: "SearchAuditEntries",
                column: "RequestedAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_SearchAuditEntries_RequestedTitle_SelectedApi",
                table: "SearchAuditEntries",
                columns: new[] { "RequestedTitle", "SelectedApi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SearchAuditEntries");
        }
    }
}

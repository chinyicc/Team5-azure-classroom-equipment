using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Team5.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedSimulationRoom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Resources",
                columns: new[] { "Id", "Capacity", "CreatedAt", "Description", "IsDeleted", "Name", "Specifications", "Status", "Type" },
                values: new object[] { 501, 12, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Floor 2, Simulation room B-220", false, "Simulation Room A", null, 0, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Resources",
                keyColumn: "Id",
                keyValue: 501);
        }
    }
}

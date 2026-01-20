using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDiaryEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "CreationDate", "Title" },
                values: new object[,]
                {
                    { 1, "Went hiking with joe", new DateTime(2026, 1, 19, 8, 53, 15, 623, DateTimeKind.Local).AddTicks(6034), "Went Hiking" },
                    { 2, "Waling with joe", new DateTime(2026, 1, 19, 8, 53, 15, 623, DateTimeKind.Local).AddTicks(6186), "Walking" },
                    { 3, "Shopping with kaan", new DateTime(2026, 1, 19, 8, 53, 15, 623, DateTimeKind.Local).AddTicks(6187), "Went Shopping" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}

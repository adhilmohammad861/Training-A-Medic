using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TrainingAMedic.Exam.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedDevStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "Id", "BatchId", "CompletedAt", "CreatedAt", "EndDate", "StartDate", "Status", "StudentId", "TestId" },
                values: new object[] { new Guid("aaaaaaaa-dddd-0000-0000-000000000003"), null, new DateTime(2026, 4, 8, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Completed", new Guid("eeeeeeee-0000-0000-0000-000000000001"), new Guid("85cb0767-f713-402d-8bd8-9c4a005550a9") });

            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "Id", "BatchId", "CompletedAt", "CreatedAt", "EndDate", "StartDate", "StudentId", "TestId" },
                values: new object[] { new Guid("aaaaaaaa-dddd-0000-0000-000000000004"), null, null, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("eeeeeeee-0000-0000-0000-000000000002"), new Guid("086f1e99-e73a-43e7-a7da-fb1e1a619eb3") });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Email", "Name", "TrainingCenterId" },
                values: new object[] { new Guid("eeeeeeee-0000-0000-0000-000000000005"), "student@local.dev", "Dev Student", new Guid("cccccccc-0000-0000-0000-000000000001") });

            migrationBuilder.InsertData(
                table: "Assignments",
                columns: new[] { "Id", "BatchId", "CompletedAt", "CreatedAt", "EndDate", "StartDate", "StudentId", "TestId" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-dddd-0000-0000-000000000001"), null, null, new DateTime(2026, 4, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 5, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 4, 25, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("eeeeeeee-0000-0000-0000-000000000005"), new Guid("086f1e99-e73a-43e7-a7da-fb1e1a619eb3") },
                    { new Guid("aaaaaaaa-dddd-0000-0000-000000000002"), null, null, new DateTime(2026, 4, 24, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("eeeeeeee-0000-0000-0000-000000000005"), new Guid("85cb0767-f713-402d-8bd8-9c4a005550a9") }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Assignments",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-dddd-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000005"));
        }
    }
}

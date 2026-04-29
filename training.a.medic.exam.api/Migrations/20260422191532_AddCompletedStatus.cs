using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingAMedic.Exam.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCompletedStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "alice@example.com", "Alice Johnson" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000002"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "bob@example.com", "Bob Smith" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000003"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "clara@example.com", "Clara Davis" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000004"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "david@example.com", "David Martinez" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000001"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "layla@example.com", "Layla Hassan" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000002"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "omar@example.com", "Omar Khalid" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000003"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "fatima@example.com", "Fatima Noor" });

            migrationBuilder.UpdateData(
                table: "Students",
                keyColumn: "Id",
                keyValue: new Guid("eeeeeeee-0000-0000-0000-000000000004"),
                columns: new[] { "Email", "Name" },
                values: new object[] { "ahmed@example.com", "Ahmed Siddiqui" });
        }
    }
}

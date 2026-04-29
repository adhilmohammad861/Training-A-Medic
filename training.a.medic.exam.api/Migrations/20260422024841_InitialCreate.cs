using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TrainingAMedic.Exam.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Topic = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    OptionA = table.Column<string>(type: "text", nullable: false),
                    OptionB = table.Column<string>(type: "text", nullable: false),
                    OptionC = table.Column<string>(type: "text", nullable: false),
                    OptionD = table.Column<string>(type: "text", nullable: false),
                    CorrectAnswer = table.Column<string>(type: "text", nullable: false),
                    TimerSeconds = table.Column<int>(type: "integer", nullable: false, defaultValue: 120)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false, defaultValue: "Draft"),
                    TrainingCenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TestQuestions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TestId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    OrderIndex = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TestQuestions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TestQuestions_Tests_TestId",
                        column: x => x.TestId,
                        principalTable: "Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "TimerSeconds", "Topic" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000001"), "B", "23", "5", "Error", "2+3", "What is the output of Console.WriteLine(2 + 3) in C#?", 120, "C# Basics" },
                    { new Guid("11111111-0000-0000-0000-000000000002"), "C", "abstract", "class", "interface", "virtual", "Which keyword is used to define an interface in C#?", 120, "C# OOP" },
                    { new Guid("11111111-0000-0000-0000-000000000003"), "B", "Remote Execution State Transfer", "Representational State Transfer", "Resource State Transition", "Remote State Transaction", "What does REST stand for?", 120, "Web APIs" },
                    { new Guid("11111111-0000-0000-0000-000000000004"), "C", "POST", "PUT", "PATCH", "GET", "Which HTTP method is used to update a resource partially?", 120, "Web APIs" },
                    { new Guid("11111111-0000-0000-0000-000000000005"), "A", "Ensures column values are unique and not null", "Allows duplicate values", "References another table", "Indexes the column for search", "What is the primary key constraint in a relational database?", 120, "Databases" },
                    { new Guid("11111111-0000-0000-0000-000000000006"), "C", "Runs code on multiple threads simultaneously", "Makes synchronous code look asynchronous", "Allows non-blocking asynchronous code execution", "Locks the current thread", "What does async/await do in .NET?", 120, ".NET Async" },
                    { new Guid("11111111-0000-0000-0000-000000000007"), "B", "WHERE", "HAVING", "GROUP BY", "ORDER BY", "Which SQL clause is used to filter grouped results?", 120, "Databases" },
                    { new Guid("11111111-0000-0000-0000-000000000008"), "B", "A way to inject HTML into views", "A design pattern to supply dependencies from outside a class", "A method of calling external APIs", "A security mechanism", "What is Dependency Injection in ASP.NET Core?", 120, "ASP.NET Core" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestions_QuestionId",
                table: "TestQuestions",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TestQuestions_TestId_QuestionId",
                table: "TestQuestions",
                columns: new[] { "TestId", "QuestionId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TestQuestions");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Tests");
        }
    }
}

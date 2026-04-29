using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingAMedic.Exam.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedMedicalQuestions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000001"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "Left anterior descending artery", "Right coronary artery", "Left circumflex artery", "Left main coronary artery", "A 55-year-old male presents with crushing chest pain radiating to the left arm, diaphoresis, and nausea. ECG shows ST-elevation in leads II, III, and aVF. Which artery is most likely occluded?", "Cardiology" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000002"),
                columns: new[] { "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "B", "Aspirin and nitrates", "Beta-blockers and long-acting nitrates", "Calcium channel blockers only", "ACE inhibitors and diuretics", "Which of the following is the first-line treatment for stable angina pectoris?", "Cardiology" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000003"),
                columns: new[] { "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "C", "Vitamin C", "Vitamin D", "Vitamin K", "Vitamin B12", "A patient is prescribed warfarin for atrial fibrillation. Which vitamin does warfarin antagonize to exert its anticoagulant effect?", "Pharmacology" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000004"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "Erythromycin", "Ciprofloxacin", "Amoxicillin", "Doxycycline", "Which of the following antibiotics inhibits cell wall synthesis by binding to penicillin-binding proteins (PBPs)?", "Pharmacology" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000005"),
                columns: new[] { "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "B", "Aspirin 300 mg immediately", "IV alteplase (tPA) if within 4.5 hours of symptom onset and no contraindications", "Heparin infusion", "Observation and MRI in 24 hours", "A 70-year-old patient suddenly develops left-sided weakness and facial drooping. CT head shows no hemorrhage. What is the most appropriate immediate management?", "Neurology" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000006"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "Serotonin", "Acetylcholine", "Dopamine", "GABA", "Which neurotransmitter is primarily deficient in Parkinson's disease?", "Neurology" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000007"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "100% O2 via non-rebreather mask", "SpO2 88–92% via controlled low-flow oxygen", "SpO2 >98% via high-flow nasal cannula", "No supplemental oxygen until ABG confirmed", "A patient with COPD exacerbation has a PaO2 of 50 mmHg and PaCO2 of 60 mmHg on room air. What is the most appropriate initial oxygen therapy target?", "Respiratory Medicine" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000008"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "Ileum", "Ascending colon taenia coli (tenia libera)", "Sigmoid colon", "Descending colon", "During appendectomy, the surgeon identifies the appendix by tracing which anatomical landmark to its base?", "Anatomy" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000001"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "23", "5", "Error", "2+3", "What is the output of Console.WriteLine(2 + 3) in C#?", "C# Basics" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000002"),
                columns: new[] { "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "C", "abstract", "class", "interface", "virtual", "Which keyword is used to define an interface in C#?", "C# OOP" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000003"),
                columns: new[] { "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "B", "Remote Execution State Transfer", "Representational State Transfer", "Resource State Transition", "Remote State Transaction", "What does REST stand for?", "Web APIs" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000004"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "POST", "PUT", "PATCH", "GET", "Which HTTP method is used to update a resource partially?", "Web APIs" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000005"),
                columns: new[] { "CorrectAnswer", "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "A", "Ensures column values are unique and not null", "Allows duplicate values", "References another table", "Indexes the column for search", "What is the primary key constraint in a relational database?", "Databases" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000006"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "Runs code on multiple threads simultaneously", "Makes synchronous code look asynchronous", "Allows non-blocking asynchronous code execution", "Locks the current thread", "What does async/await do in .NET?", ".NET Async" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000007"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "WHERE", "HAVING", "GROUP BY", "ORDER BY", "Which SQL clause is used to filter grouped results?", "Databases" });

            migrationBuilder.UpdateData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000008"),
                columns: new[] { "OptionA", "OptionB", "OptionC", "OptionD", "Text", "Topic" },
                values: new object[] { "A way to inject HTML into views", "A design pattern to supply dependencies from outside a class", "A method of calling external APIs", "A security mechanism", "What is Dependency Injection in ASP.NET Core?", "ASP.NET Core" });
        }
    }
}

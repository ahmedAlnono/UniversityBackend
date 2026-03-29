using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace University.Migrations
{
    /// <inheritdoc />
    public partial class SecondMigrate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Programms_ProgramModelId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_ProgramModelId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ProgramModelId",
                table: "Students");

            migrationBuilder.AddColumn<int>(
                name: "ProgramId",
                table: "Students",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "LetterGrade",
                table: "Enrollments",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "MinPersentage",
                table: "Departments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ExamAnswer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExamQuestionId = table.Column<int>(type: "integer", nullable: false),
                    Answer = table.Column<int>(type: "integer", nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false),
                    ExamResultId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamAnswer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamAnswer_ExamQuestions_ExamQuestionId",
                        column: x => x.ExamQuestionId,
                        principalTable: "ExamQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamAnswer_ExamResults_ExamResultId",
                        column: x => x.ExamResultId,
                        principalTable: "ExamResults",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_ProgramId",
                table: "Students",
                column: "ProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamAnswer_ExamQuestionId",
                table: "ExamAnswer",
                column: "ExamQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamAnswer_ExamResultId",
                table: "ExamAnswer",
                column: "ExamResultId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Programms_ProgramId",
                table: "Students",
                column: "ProgramId",
                principalTable: "Programms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Programms_ProgramId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "ExamAnswer");

            migrationBuilder.DropIndex(
                name: "IX_Students_ProgramId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ProgramId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "MinPersentage",
                table: "Departments");

            migrationBuilder.AddColumn<int>(
                name: "ProgramModelId",
                table: "Students",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LetterGrade",
                table: "Enrollments",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_ProgramModelId",
                table: "Students",
                column: "ProgramModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Programms_ProgramModelId",
                table: "Students",
                column: "ProgramModelId",
                principalTable: "Programms",
                principalColumn: "Id");
        }
    }
}

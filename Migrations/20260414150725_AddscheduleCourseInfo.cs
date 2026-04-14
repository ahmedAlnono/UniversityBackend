using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace University.Migrations
{
    /// <inheritdoc />
    public partial class AddscheduleCourseInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Programms_Departments_DepartmentId",
                table: "Programms");

            migrationBuilder.AddColumn<string>(
                name: "CourseCode",
                table: "Schedules",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CourseName",
                table: "Schedules",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Programms",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Programms_Departments_DepartmentId",
                table: "Programms",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Programms_Departments_DepartmentId",
                table: "Programms");

            migrationBuilder.DropColumn(
                name: "CourseCode",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "CourseName",
                table: "Schedules");

            migrationBuilder.AlterColumn<int>(
                name: "DepartmentId",
                table: "Programms",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Programms_Departments_DepartmentId",
                table: "Programms",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id");
        }
    }
}

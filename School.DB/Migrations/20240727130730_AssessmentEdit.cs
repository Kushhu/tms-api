using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class AssessmentEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "AssessmentSubjectLink",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "AssessmentSubjectLink",
                newName: "EndTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "AssessmentSubjectLink",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "AssessmentSubjectLink",
                newName: "EndDate");
        }
    }
}

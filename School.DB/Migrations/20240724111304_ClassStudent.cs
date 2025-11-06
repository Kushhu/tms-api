using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class ClassStudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClassFee",
                table: "ClassStudentLinkHistory");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "ClassStudentLinkHistory");

            migrationBuilder.DropColumn(
                name: "ClassStudentLinkId",
                table: "ClassStudentLinkHistory");

            migrationBuilder.DropColumn(
                name: "FeeDiscount",
                table: "ClassStudentLinkHistory");

            migrationBuilder.DropColumn(
                name: "ClassFee",
                table: "ClassStudentLink");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "ClassStudentLink");

            migrationBuilder.DropColumn(
                name: "FeeDiscount",
                table: "ClassStudentLink");

            migrationBuilder.DropColumn(
                name: "FeeDuration",
                table: "ClassStudentLink");

            migrationBuilder.RenameColumn(
                name: "EducationYearId",
                table: "ClassStudentLinkHistory",
                newName: "ClassStudentId");

            migrationBuilder.RenameColumn(
                name: "EducationYearId",
                table: "ClassStudentLink",
                newName: "ClassStudentId");

            migrationBuilder.CreateTable(
                name: "ClassStudent",
                columns: table => new
                {
                    Uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EducationYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassStudent", x => x.Uid);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassStudent");

            migrationBuilder.RenameColumn(
                name: "ClassStudentId",
                table: "ClassStudentLinkHistory",
                newName: "EducationYearId");

            migrationBuilder.RenameColumn(
                name: "ClassStudentId",
                table: "ClassStudentLink",
                newName: "EducationYearId");

            migrationBuilder.AddColumn<decimal>(
                name: "ClassFee",
                table: "ClassStudentLinkHistory",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "ClassId",
                table: "ClassStudentLinkHistory",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ClassStudentLinkId",
                table: "ClassStudentLinkHistory",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<decimal>(
                name: "FeeDiscount",
                table: "ClassStudentLinkHistory",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ClassFee",
                table: "ClassStudentLink",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "ClassId",
                table: "ClassStudentLink",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<decimal>(
                name: "FeeDiscount",
                table: "ClassStudentLink",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "FeeDuration",
                table: "ClassStudentLink",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class ClassShiftLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ClassShiftId",
                table: "ClassStudentLinkHistory",
                newName: "ClassShiftLinkId");

            migrationBuilder.RenameColumn(
                name: "ClassShiftId",
                table: "ClassStudentLink",
                newName: "ClassShiftLinkId");

            migrationBuilder.RenameColumn(
                name: "ClassShiftId",
                table: "ClassStudent",
                newName: "ClassShiftLinkId");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassShiftLinkId",
                table: "StudentFee",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ClassShiftLinkId",
                table: "ClassSubject",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ClassShiftLinkId",
                table: "ClassFee",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClassShiftLinkId",
                table: "StudentFee");

            migrationBuilder.DropColumn(
                name: "ClassShiftLinkId",
                table: "ClassSubject");

            migrationBuilder.DropColumn(
                name: "ClassShiftLinkId",
                table: "ClassFee");

            migrationBuilder.RenameColumn(
                name: "ClassShiftLinkId",
                table: "ClassStudentLinkHistory",
                newName: "ClassShiftId");

            migrationBuilder.RenameColumn(
                name: "ClassShiftLinkId",
                table: "ClassStudentLink",
                newName: "ClassShiftId");

            migrationBuilder.RenameColumn(
                name: "ClassShiftLinkId",
                table: "ClassStudent",
                newName: "ClassShiftId");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class StudentAttendanceEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "StudentAttendance");

            migrationBuilder.AddColumn<string>(
                name: "InfoCode",
                table: "StudentAttendance",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InfoId",
                table: "StudentAttendance",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));          
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
           
            migrationBuilder.DropColumn(
                name: "InfoCode",
                table: "StudentAttendance");

            migrationBuilder.DropColumn(
                name: "InfoId",
                table: "StudentAttendance");

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                table: "StudentAttendance",
                type: "uniqueidentifier",
                nullable: true);            
        }
    }
}

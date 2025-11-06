using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class StudentReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MotherTongue",
                table: "StudentDocument");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "StudentDocument");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "StudentDocument");

            migrationBuilder.AddColumn<string>(
                name: "MotherTongue",
                table: "Student",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "Student",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reference",
                table: "Student",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropColumn(
                name: "MotherTongue",
                table: "Student");

            migrationBuilder.DropColumn(
                name: "Nationality",
                table: "Student");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "Student");

            migrationBuilder.AddColumn<string>(
                name: "MotherTongue",
                table: "StudentDocument",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nationality",
                table: "StudentDocument",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reference",
                table: "StudentDocument",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}

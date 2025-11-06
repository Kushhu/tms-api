using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class ClassSubjectEdit_19_03_25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.AddColumn<Guid>(
                name: "SectionId",
                table: "ClassSubject",
                type: "uniqueidentifier",
                nullable: true);

           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            
            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "ClassSubject");

            
        }
    }
}

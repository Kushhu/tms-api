using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class AssessmentEdit_ExamTypeId_01_04_25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {      
            migrationBuilder.AddColumn<Guid>(
                name: "ExamTypeId",
                table: "Assessment",
                type: "uniqueidentifier",
                nullable: true);        
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {          
            migrationBuilder.DropColumn(
                name: "ExamTypeId",
                table: "Assessment");           
        }
    }
}

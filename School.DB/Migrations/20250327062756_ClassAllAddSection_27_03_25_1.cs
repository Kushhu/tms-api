using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class ClassAllAddSection_27_03_25_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "SectionId",
            //    table: "StudentFee");

            migrationBuilder.DropColumn(
                name: "SectionId",
                table: "ClassSubject");

            //migrationBuilder.DropColumn(
            //    name: "SectionId",
            //    table: "ClassStudentLink");

            //migrationBuilder.DropColumn(
            //    name: "SectionId",
            //    table: "ClassStudent");           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<Guid>(
            //    name: "SectionId",
            //    table: "StudentFee",
            //    type: "uniqueidentifier",
            //    nullable: true);
          
            migrationBuilder.AddColumn<Guid>(
                name: "SectionId",
                table: "ClassSubject",
                type: "uniqueidentifier",
                nullable: true);

            //migrationBuilder.AddColumn<Guid>(
            //    name: "SectionId",
            //    table: "ClassStudentLink",
            //    type: "uniqueidentifier",
            //    nullable: true);

            //migrationBuilder.AddColumn<Guid>(
            //    name: "SectionId",
            //    table: "ClassStudent",
            //    type: "uniqueidentifier",
            //    nullable: true);
        }
    }
}

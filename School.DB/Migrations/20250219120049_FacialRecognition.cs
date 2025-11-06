using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class FacialRecognition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RootUrl",
                table: "SchoolBiometric",
                newName: "KeyName");

            migrationBuilder.AddColumn<decimal>(
                name: "DetProbThreshold",
                table: "SchoolBiometric",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "FaceRecognitionApiUrl",
                table: "SchoolBiometric",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Limit",
                table: "SchoolBiometric",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SimilarityThreshold",
                table: "SchoolBiometric",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DetProbThreshold",
                table: "SchoolBiometric");

            migrationBuilder.DropColumn(
                name: "FaceRecognitionApiUrl",
                table: "SchoolBiometric");

            migrationBuilder.DropColumn(
                name: "Limit",
                table: "SchoolBiometric");

            migrationBuilder.DropColumn(
                name: "SimilarityThreshold",
                table: "SchoolBiometric");

            migrationBuilder.RenameColumn(
                name: "KeyName",
                table: "SchoolBiometric",
                newName: "RootUrl");
        }
    }
}

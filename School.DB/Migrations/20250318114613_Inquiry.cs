using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class Inquiry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inquiry",
                columns: table => new
                {
                    Uid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PreviousSchool = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PreviousClass = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EducationYearId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentAddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentAddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrentCountry = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CurrentState = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CurrentDistrict = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CurrentCity = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    CurrentPin = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    IsCurrentIsPermanent = table.Column<bool>(type: "bit", nullable: false),
                    PermanentAddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentAddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentCountry = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PermanentState = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PermanentDistrict = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PermanentCity = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    PermanentPin = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GenderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_Inquiry", x => x.Uid);
                });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inquiry");

        }
    }
}

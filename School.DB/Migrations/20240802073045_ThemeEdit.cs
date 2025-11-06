using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class ThemeEdit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsBoolean",
                table: "Themes",
                newName: "IsDefault");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsDefault",
                table: "Themes",
                newName: "IsBoolean");
        }
    }
}

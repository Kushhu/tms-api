using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace School.DB.Migrations
{
    /// <inheritdoc />
    public partial class TemplateComponentPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MenuTemplatePageLink",
                table: "MenuTemplateComponentPermission",
                newName: "MenuTemplatePageLinkId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MenuTemplatePageLinkId",
                table: "MenuTemplateComponentPermission",
                newName: "MenuTemplatePageLink");
        }
    }
}

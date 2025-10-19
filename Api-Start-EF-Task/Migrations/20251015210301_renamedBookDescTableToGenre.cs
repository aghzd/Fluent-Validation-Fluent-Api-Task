using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api_Start_EF_Task.Migrations
{
    /// <inheritdoc />
    public partial class renamedBookDescTableToGenre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Desc",
                table: "Books",
                newName: "Genre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Genre",
                table: "Books",
                newName: "Desc");
        }
    }
}

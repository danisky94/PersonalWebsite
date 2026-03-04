using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EternalPhoto.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddVisibilidadePaginas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "MostrarBlog",
                table: "ConfiguracoesSite",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MostrarPrecos",
                table: "ConfiguracoesSite",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MostrarReservas",
                table: "ConfiguracoesSite",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MostrarBlog",
                table: "ConfiguracoesSite");

            migrationBuilder.DropColumn(
                name: "MostrarPrecos",
                table: "ConfiguracoesSite");

            migrationBuilder.DropColumn(
                name: "MostrarReservas",
                table: "ConfiguracoesSite");
        }
    }
}

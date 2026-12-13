using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManagement.Library.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RenameCategoryRecipeForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryRecipe_Categories_CategoriesId",
                table: "CategoryRecipe");

            migrationBuilder.RenameColumn(
                name: "CategoriesId",
                table: "CategoryRecipe",
                newName: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryRecipe_Categories_CategoryId",
                table: "CategoryRecipe",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryRecipe_Categories_CategoryId",
                table: "CategoryRecipe");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "CategoryRecipe",
                newName: "CategoriesId");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryRecipe_Categories_CategoriesId",
                table: "CategoryRecipe",
                column: "CategoriesId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

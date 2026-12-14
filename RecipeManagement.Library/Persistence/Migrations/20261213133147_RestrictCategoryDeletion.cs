using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManagement.Library.Persistence.Migrations;

/// <inheritdoc />
public partial class RestrictCategoryDeletion : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: "CategoryRecipe");

        migrationBuilder.DropForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: "RecipeIngredient");

        migrationBuilder.AddForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: "CategoryRecipe",
            column: "CategoriesId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: "RecipeIngredient",
            column: "IngredientId",
            principalTable: "Ingredients",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: "CategoryRecipe");

        migrationBuilder.DropForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: "RecipeIngredient");

        migrationBuilder.AddForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: "CategoryRecipe",
            column: "CategoriesId",
            principalTable: "Categories",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: "RecipeIngredient",
            column: "IngredientId",
            principalTable: "Ingredients",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}

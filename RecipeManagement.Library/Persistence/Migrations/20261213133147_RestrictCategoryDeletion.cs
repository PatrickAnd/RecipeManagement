using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManagement.Library.Persistence.Migrations;

/// <inheritdoc />
public partial class RestrictCategoryDeletion : Migration
{
    private const string CategoryRecipeTable = "CategoryRecipe";
    private const string RecipeIngredientTable = "RecipeIngredient";
    private const string CategoryTable = "Categories";
    private const string IngredientsTable = "Ingredients";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: CategoryRecipeTable);

        migrationBuilder.DropForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: RecipeIngredientTable);

        migrationBuilder.AddForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: CategoryRecipeTable,
            column: "CategoriesId",
            principalTable: CategoryTable,
            principalColumn: Constants.Identifier,
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: RecipeIngredientTable,
            column: "IngredientId",
            principalTable: IngredientsTable,
            principalColumn: Constants.Identifier,
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: CategoryRecipeTable);

        migrationBuilder.DropForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: RecipeIngredientTable);

        migrationBuilder.AddForeignKey(
            name: "FK_CategoryRecipe_Categories_CategoriesId",
            table: CategoryRecipeTable,
            column: "CategoriesId",
            principalTable: CategoryTable,
            principalColumn: Constants.Identifier,
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_RecipeIngredient_Ingredients_IngredientId",
            table: RecipeIngredientTable,
            column: "IngredientId",
            principalTable: IngredientsTable,
            principalColumn: Constants.Identifier,
            onDelete: ReferentialAction.Cascade);
    }
}

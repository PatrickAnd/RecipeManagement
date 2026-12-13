using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManagement.Library.Persistence.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    private const string IngredientsTable = "Ingredients";
    private const string UsersTable = "Users";
    private const string CategoriesTable = "Categories";
    private const string RecipesTable = "Recipes";
    private const string CategoryRecipeTable = "CategoryRecipe";
    private const string RecipeIngredientTable = "RecipeIngredient";
    private const string Collation = "NOCASE";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: IngredientsTable,
            columns: table => new
            {
                Id = table.Column<Guid>(type: Constants.TextType, nullable: false),
                Name = table.Column<string>(type: Constants.TextType, nullable: false, collation: Collation),
                Description = table.Column<string>(type: Constants.TextType, nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Ingredients", x => x.Id));

        migrationBuilder.CreateTable(
            name: UsersTable,
            columns: table => new
            {
                Id = table.Column<Guid>(type: Constants.TextType, nullable: false),
                Username = table.Column<string>(type: Constants.TextType, nullable: false, collation: Collation)
            },
            constraints: table => table.PrimaryKey("PK_Users", x => x.Id));

        migrationBuilder.CreateTable(
            name: CategoriesTable,
            columns: table => new
            {
                Id = table.Column<Guid>(type: Constants.TextType, nullable: false),
                UserId = table.Column<Guid>(type: Constants.TextType, nullable: false),
                Name = table.Column<string>(type: Constants.TextType, nullable: false, collation: Collation),
                Description = table.Column<string>(type: Constants.TextType, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
                table.ForeignKey(
                    name: "FK_Categories_Users_UserId",
                    column: x => x.UserId,
                    principalTable: UsersTable,
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: RecipesTable,
            columns: table => new
            {
                Id = table.Column<Guid>(type: Constants.TextType, nullable: false),
                UserId = table.Column<Guid>(type: Constants.TextType, nullable: false),
                Name = table.Column<string>(type: Constants.TextType, nullable: false, collation: Collation),
                Description = table.Column<string>(type: Constants.TextType, nullable: false),
                PreparationSteps = table.Column<string>(type: Constants.TextType, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recipes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Recipes_Users_UserId",
                    column: x => x.UserId,
                    principalTable: UsersTable,
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: CategoryRecipeTable,
            columns: table => new
            {
                CategoriesId = table.Column<Guid>(type: Constants.TextType, nullable: false),
                RecipeId = table.Column<Guid>(type: Constants.TextType, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CategoryRecipe", x => new { x.CategoriesId, x.RecipeId });
                table.ForeignKey(
                    name: "FK_CategoryRecipe_Categories_CategoriesId",
                    column: x => x.CategoriesId,
                    principalTable: CategoriesTable,
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CategoryRecipe_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: RecipesTable,
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: RecipeIngredientTable,
            columns: table => new
            {
                Id = table.Column<Guid>(type: Constants.TextType, nullable: false),
                IngredientId = table.Column<Guid>(type: Constants.TextType, nullable: false),
                Quantity = table.Column<decimal>(type: Constants.TextType, nullable: false),
                Unit = table.Column<int>(type: "INTEGER", nullable: false),
                RecipeId = table.Column<Guid>(type: Constants.TextType, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RecipeIngredient", x => x.Id);
                table.ForeignKey(
                    name: "FK_RecipeIngredient_Ingredients_IngredientId",
                    column: x => x.IngredientId,
                    principalTable: IngredientsTable,
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RecipeIngredient_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: RecipesTable,
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Name",
            table: CategoriesTable,
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Categories_UserId",
            table: CategoriesTable,
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_CategoryRecipe_RecipeId",
            table: CategoryRecipeTable,
            column: "RecipeId");

        migrationBuilder.CreateIndex(
            name: "IX_Ingredients_Name",
            table: IngredientsTable,
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_IngredientId",
            table: RecipeIngredientTable,
            column: "IngredientId");

        migrationBuilder.CreateIndex(
            name: "IX_RecipeIngredient_RecipeId",
            table: RecipeIngredientTable,
            column: "RecipeId");

        migrationBuilder.CreateIndex(
            name: "IX_Recipes_Name",
            table: RecipesTable,
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Recipes_UserId",
            table: RecipesTable,
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: UsersTable,
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: CategoryRecipeTable);

        migrationBuilder.DropTable(name: RecipeIngredientTable);

        migrationBuilder.DropTable(name: CategoriesTable);

        migrationBuilder.DropTable(name: IngredientsTable);

        migrationBuilder.DropTable(name: RecipesTable);

        migrationBuilder.DropTable(name: UsersTable);
    }
}

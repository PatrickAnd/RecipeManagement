using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManagement.Library.Persistence.Migrations;

/// <inheritdoc />
public partial class RecipeFavorites : Migration
{
    private const string TableName = "FavoriteRecipes";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: TableName,
            columns: table => new
            {
                Id = table.Column<Guid>(type: Constants.TextType, nullable: false),
                UserId = table.Column<Guid>(type: Constants.TextType, nullable: false),
                RecipeId = table.Column<Guid>(type: Constants.TextType, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FavoriteRecipes", x => x.Id);
                table.ForeignKey(
                    name: "FK_FavoriteRecipes_Recipes_RecipeId",
                    column: x => x.RecipeId,
                    principalTable: "Recipes",
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_FavoriteRecipes_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: Constants.Identifier,
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_FavoriteRecipes_RecipeId",
            table: TableName,
            column: "RecipeId");

        migrationBuilder.CreateIndex(
            name: "IX_FavoriteRecipes_UserId_RecipeId",
            table: TableName,
            columns: ["UserId", "RecipeId"],
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: TableName);
}

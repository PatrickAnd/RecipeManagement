using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecipeManagement.Library.Persistence.Migrations;

/// <inheritdoc />
public partial class AdminAccount : Migration
{
    private const string TableName = "Users";
    private const string PropertyName = "IsSystemAccount";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: PropertyName,
            table: TableName,
            type: "INTEGER",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder) => 
        migrationBuilder.DropColumn(
            name: PropertyName,
            table: TableName);
}

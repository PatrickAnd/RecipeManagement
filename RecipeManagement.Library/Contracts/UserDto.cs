namespace RecipeManagement.Library.Contracts;

public class UserDto
{
    public Guid Id { get; internal set; }
    public string Username { get; internal set; } = string.Empty;
}

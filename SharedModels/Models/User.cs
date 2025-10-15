namespace SharedModels.Models;

public class User
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public string Email { get; set; } = string.Empty;

}
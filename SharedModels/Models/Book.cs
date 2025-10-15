using SharedModels.Models.Enums;
namespace SharedModels.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<Author> Authors { get; set; } = [];
    public Category Category { get; set; } = new();
    public BookColor Color { get; set; }
}

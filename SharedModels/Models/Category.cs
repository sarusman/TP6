using System.Text.Json.Serialization;

namespace SharedModels.Models;

public class Category
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
    
    [JsonIgnore]
    public List<Book> Books { get; set; } = new();
}

namespace DTO;

public class AuthorBookDTO
{
    public int AuthorId { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<BookDTO> Books { get; set; } = [];
}

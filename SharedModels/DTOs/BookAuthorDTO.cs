namespace DTO;

public class BookAuthorDTO
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;

    public List<AuthorDTO> Authors { get; set; } = [];
}

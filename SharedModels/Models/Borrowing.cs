namespace SharedModels.Models;

public class Borrowing
{
    public int Id { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public required Book Book { get; set; }
    public required User User { get; set; }
}


using BiblioWebAPI2.Data;
using SharedModels.Models;

namespace BiblioWebAPI2.Services;

public class BorrowingSimulator
{
    private readonly LibraryContext _context;
    private readonly ILogger<BorrowingSimulator> _logger;
    private readonly object _lock = new();

    public BorrowingSimulator(LibraryContext context, ILogger<BorrowingSimulator> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Simule des emprunts concurrents (10 tâches en parallèle) avec verrouillage du contexte.
    /// </summary>
    public async Task SimulateConcurrentBorrowings()
    {
        var tasks = new List<Task>();
        var random = new Random();

        var books = _context.Books.ToList();
        var users = _context.Users.ToList();

        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                lock (_lock)
                {
                    var book = books[random.Next(books.Count)];
                    var user = users[random.Next(users.Count)];

                    var borrowing = new Borrowing
                    {
                        Book = book,
                        User = user,
                        BorrowDate = DateTime.Now
                    };

                    try
                    {
                        _context.Borrowings.Add(borrowing);
                        _context.SaveChanges();
                        _logger.LogInformation($"{user.Name} emprunte « {book.Title} »");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Erreur : {ex.Message}");
                    }
                }
            }));
        }

        await Task.WhenAll(tasks);
        _logger.LogInformation("Simulation d’emprunts concurrents terminer.");
    }
}

namespace BiblioWebAPI2.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioWebAPI2.Data;
using SharedModels.Models;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retourne tous les livres.
    /// </summary>
    /// <returns>Liste des livres.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetAll()
    {
        var books = _context.Books
            .Include(b => b.Category)
            .Include(b => b.Authors)
            .ToList();
        return Ok(books);
    }

    /// <summary>
    /// Retourne un livre par son ID.
    /// </summary>
    /// <param name="id">ID du livre.</param>
    /// <returns>Le livre trouvé ou NotFound.</returns>
    [HttpGet("{id}")]
    public ActionResult<Book> Get(int id)
    {
        var book = _context.Books
            .Include(b => b.Category)
            .Include(b => b.Authors)
            .FirstOrDefault(b => b.Id == id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    /// <summary>
    /// Ajoute un livre.
    /// </summary>
    /// <param name="book">Livre à ajouter.</param>
    /// <returns>Le livre ajouté.</returns>
    [HttpPost]
    public ActionResult<Book> Create(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }

    /// <summary>
    /// Modifie un livre existant.
    /// </summary>
    /// <param name="id">ID du livre.</param>
    /// <param name="book">Nouvelles données du livre.</param>
    /// <returns>NoContent ou NotFound.</returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, Book book)
    {
        var existing = _context.Books.Find(id);
        if (existing == null) return NotFound();

        existing.Title = book.Title;
        existing.Color = book.Color;
        existing.Category = book.Category;
        existing.Authors = book.Authors;
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    /// Supprime un livre.
    /// </summary>
    /// <param name="id">ID du livre.</param>
    /// <returns>NoContent ou NotFound.</returns>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null) return NotFound();

        _context.Books.Remove(book);
        _context.SaveChanges();
        return NoContent();
    }
}



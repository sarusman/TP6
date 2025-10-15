using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioWebAPI2.Data;
using SharedModels.Models;

namespace BiblioWebAPI2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryContext _context;

    public AuthorsController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Liste les auteurs.
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<Author>> GetAll()
    {
        return Ok(_context.Authors.ToList());
    }

    /// <summary>
    /// Auteur par ID.
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<Author> Get(int id)
    {
        var author = _context.Authors
            .Include(a => a.Books)
            .FirstOrDefault(a => a.Id == id);

        if (author == null) return NotFound();
        return Ok(author);
    }

    /// <summary>
    /// Ajoute un auteur.
    /// </summary>
    [HttpPost]
    public ActionResult<Author> Create(Author author)
    {
        _context.Authors.Add(author);
        _context.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = author.Id }, author);
    }

    /// <summary>
    /// Modifie un auteur.
    /// </summary>
    [HttpPut("{id}")]
    public IActionResult Update(int id, Author author)
    {
        var existing = _context.Authors.Find(id);
        if (existing == null) return NotFound();

        existing.Name = author.Name;
        _context.SaveChanges();
        return NoContent();
    }

    /// <summary>
    /// Supprime un auteur.
    /// </summary>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var author = _context.Authors.Find(id);
        if (author == null) return NotFound();

        _context.Authors.Remove(author);
        _context.SaveChanges();
        return NoContent();
    }
}

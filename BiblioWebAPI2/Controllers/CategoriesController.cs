using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioWebAPI2.Data;
using SharedModels.Models;

namespace BiblioWebAPI2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly LibraryContext _context;

    public CategoriesController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Récupère la liste de toutes les catégories.
    /// </summary>
    /// <returns>Une liste de toutes les catégories disponibles.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<Category>> GetAll()
    {
        return Ok(_context.Categories.ToList());
    }

    /// <summary>
    /// Récupère une catégorie spécifique par son identifiant.
    /// </summary>
    /// <param name="id">Identifiant unique de la catégorie.</param>
    /// <returns>La catégorie correspondante ou 404 si elle n’existe pas.</returns>
    [HttpGet("{id}")]
    public ActionResult<Category> Get(int id)
    {
        var category = _context.Categories
            .Include(c => c.Books)
            .FirstOrDefault(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return Ok(category);
    }

    /// <summary>
    /// Crée une nouvelle catégorie.
    /// </summary>
    /// <param name="category">Objet <see cref="Category"/> à ajouter.</param>
    /// <returns>La catégorie créée avec son identifiant généré.</returns>
    [HttpPost]
    public ActionResult<Category> Create(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();

        return CreatedAtAction(nameof(Get), new { id = category.Id }, category);
    }

    /// <summary>
    /// Met à jour une catégorie existante.
    /// </summary>
    /// <param name="id">Identifiant de la catégorie à modifier.</param>
    /// <param name="category">Nouvelle version de la catégorie.</param>
    /// <returns>Code 204 si la mise à jour réussit ou 404 si non trouvée.</returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, Category category)
    {
        var existing = _context.Categories.Find(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Label = category.Label;
        _context.SaveChanges();

        return NoContent();
    }

    /// <summary>
    /// Supprime une catégorie existante.
    /// </summary>
    /// <param name="id">Identifiant de la catégorie à supprimer.</param>
    /// <returns>Code 204 si la suppression réussit ou 404 si non trouvée.</returns>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var category = _context.Categories.Find(id);
        if (category == null)
            return NotFound();

        _context.Categories.Remove(category);
        _context.SaveChanges();

        return NoContent();
    }
}




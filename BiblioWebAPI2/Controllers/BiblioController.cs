namespace BiblioWebAPI2.Controllers;

using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioWebAPI2.Data;

/// <summary>
/// Contrôleur principal pour interagir avec les entités de la bibliothèque.
/// Permet de récupérer les livres, catégories et auteurs.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BiblioController(LibraryContext leContext, ILogger<BiblioController> leLogger) : ControllerBase
{
    private readonly LibraryContext context = leContext;
    private readonly ILogger<BiblioController> logger = leLogger;

    /// <summary>
    /// Récupère tous les livres disponibles dans la bibliothèque.
    /// </summary>
    /// <returns>Liste de tous les livres.</returns>
    [HttpGet("books")]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await context.Books.ToListAsync();
        return Ok(books);
    }

    /// <summary>
    /// Récupère toutes les catégories de livres.
    /// </summary>
    /// <returns>Liste de toutes les catégories.</returns>
    [HttpGet("categories")]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await context.Categories.ToListAsync();
        return Ok(categories);
    }

    /// <summary>
    /// Récupère tous les auteurs enregistrés.
    /// </summary>
    /// <returns>Liste de tous les auteurs.</returns>
    [HttpGet("authors")]
    public async Task<IActionResult> GetAllAuthors()
    {
        var authors = await context.Authors.ToListAsync();
        return Ok(authors);
    }
    
}

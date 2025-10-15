using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioWebAPI2.Data;
using SharedModels.Models;

namespace BiblioWebAPI2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly LibraryContext _context;

    public UsersController(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Récupère la liste de tous les utilisateurs.
    /// </summary>
    /// <returns>Liste de tous les utilisateurs.</returns>
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        var users = _context.Users.ToList();
        return Ok(users);
    }

    /// <summary>
    /// Récupère un utilisateur par son identifiant.
    /// </summary>
    /// <param name="id">Identifiant de l’utilisateur.</param>
    /// <returns>L’utilisateur correspondant ou 404 si introuvable.</returns>
    [HttpGet("{id}")]
    public ActionResult<User> GetById(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null)
            return NotFound();

        return Ok(user);
    }

    /// <summary>
    /// Crée un nouvel utilisateur.
    /// </summary>
    /// <param name="user">Données du nouvel utilisateur.</param>
    /// <returns>L’utilisateur créé avec son identifiant.</returns>
    [HttpPost]
    public ActionResult<User> Create(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    /// <summary>
    /// Met à jour les informations d’un utilisateur existant.
    /// </summary>
    /// <param name="id">Identifiant de l’utilisateur à modifier.</param>
    /// <param name="user">Nouvelles données de l’utilisateur.</param>
    /// <returns>Code 204 si réussi ou 404 si introuvable.</returns>
    [HttpPut("{id}")]
    public IActionResult Update(int id, User user)
    {
        var existing = _context.Users.Find(id);
        if (existing == null)
            return NotFound();

        existing.Name = user.Name;
        existing.Email = user.Email;

        _context.SaveChanges();
        return NoContent();
    }

    

    /// <summary>
    /// Supprime un utilisateur.
    /// </summary>
    /// <param name="id">Identifiant de l’utilisateur à supprimer.</param>
    /// <returns>Code 204 si réussi ou 404 si introuvable.</returns>
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null)
            return NotFound();

        _context.Users.Remove(user);
        _context.SaveChanges();
        return NoContent();
    }
}




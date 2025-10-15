using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BiblioWebAPI2.Data;
using SharedModels.Models;
using System.Text.Json;

namespace BiblioWebAPI2.Services;

public class BorrowingService
{
    private readonly LibraryContext _context;

    public BorrowingService(LibraryContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Crée un nouvel emprunt.
    /// </summary>
    /// <param name="bookId">Identifiant du livre à emprunter.</param>
    /// <param name="userId">Identifiant de l’utilisateur emprunteur.</param>
    /// <returns>L’emprunt créé ou un message d’erreur.</returns>
    public ActionResult<Borrowing> CreerEmprunt(int bookId, int userId)
    {
        var book = _context.Books.Find(bookId);
        var user = _context.Users.Find(userId);

        if (book == null || user == null)
            return new NotFoundObjectResult("Livre ou utilisateur introuvable.");

        var alreadyBorrowed = _context.Borrowings
            .Any(b => b.Book.Id == bookId && b.ReturnDate == null);

        if (alreadyBorrowed)
            return new ConflictObjectResult("Ce livre est déjà emprunter");

        var borrowing = new Borrowing
        {
            Book = book,
            User = user,
            BorrowDate = DateTime.UtcNow
        };

        _context.Borrowings.Add(borrowing);
        _context.SaveChanges();

        return new CreatedAtActionResult(nameof(ListerEmprunts), "Borrowings", new { id = borrowing.Id }, borrowing);
    }

    /// <summary>
    /// Retourne un livre emprunté.
    /// </summary>
    /// <param name="id">Identifiant de l’emprunt à clôturer.</param>
    /// <returns>Aucune valeur si réussi, sinon une erreur.</returns>
    public IActionResult RetournerLivre(int id)
    {
        var borrowing = _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.User)
            .FirstOrDefault(b => b.Id == id);

        if (borrowing == null)
            return new NotFoundResult();

        if (borrowing.ReturnDate != null)
            return new BadRequestObjectResult("Le livre est déjà retourné");

        borrowing.ReturnDate = DateTime.UtcNow;
        _context.SaveChanges();

        return new NoContentResult();
    }

    /// <summary>
    /// Liste tous les emprunts avec filtres optionnels (auteur, période).
    /// </summary>
    /// <param name="author">Nom de l’auteur pour filtrer.</param>
    /// <param name="startDate">Date de début de la période.</param>
    /// <param name="endDate">Date de fin de la période.</param>
    /// <returns>La liste filtrée des emprunts.</returns>
    public IEnumerable<Borrowing> ListerEmprunts(string? author, DateTime? startDate, DateTime? endDate)
    {
        return _context.Borrowings
            .Include(b => b.Book)
            .ThenInclude(b => b.Authors)
            .ToList();
    }

    /// <summary>
    /// Liste des livres les plus empruntés.
    /// </summary>
    /// <returns>Une liste avec le nombre d’emprunts par livre.</returns>
    public IEnumerable<object> LivresLesPlusEmprunte()
    {
        return _context.Borrowings
            .Include(b => b.Book)
            .GroupBy(b => b.Book.Title)
            .Select(a => new
            {
                Livre = a.Key,
                NombreEmprunts = a.Count()
            })
            .OrderByDescending(x => x.NombreEmprunts)
            .ToList();
    }

    /// <summary>
    /// Calcule la durée moyenne d’emprunt par catégorie.
    /// </summary>
    /// <returns>Une liste de catégories et leur durée moyenne d’emprunt.</returns>
    public IEnumerable<object> DureeMoyenneParCategorie()
    {
        return _context.Borrowings
            .Include(b => b.Book)
            .ThenInclude(b => b.Category)
            .Where(b => b.ReturnDate != null)
            .GroupBy(b => b.Book.Category.Label)
            .Select(g => new
            {
                Categorie = g.Key,
                DureeMoyenne = g.Average(b => (b.ReturnDate!.Value - b.BorrowDate).TotalDays)
            })
            .OrderByDescending(x => x.DureeMoyenne)
            .ToList();
    }

    /// <summary>
    /// Liste les utilisateurs ayant emprunté plus d’un certain nombre de livres.
    /// </summary>
    /// <param name="minBook">Nombre minimal d’emprunts pour apparaître.</param>
    /// <returns>Les utilisateurs avec leur nombre d’emprunts.</returns>
    public IEnumerable<object> UtilisateursActifs(int min)
    {
        return _context.Borrowings
            .Include(b => b.User)
            .GroupBy(b => b.User.Name)
            .Select(g => new
            {
                Utilisateur = g.Key,
                NombreEmprunts = g.Count()
            })
            .Where(x => x.NombreEmprunts > min)
            .OrderByDescending(x => x.NombreEmprunts)
            .ToList();
    }

    /// <summary>
    /// Regroupe les emprunts par mois.
    /// </summary>
    /// <returns>Le nombre d’emprunts par mois et année.</returns>
    public IEnumerable<object> EmpruntsParMois()
    {
        return _context.Borrowings
            .AsEnumerable()
            .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
            .Select(g => new
            {
                Annee = g.Key.Year,
                Mois = g.Key.Month,
                NombreEmprunts = g.Count()
            })
            .OrderBy(x => x.Annee)
            .ThenBy(x => x.Mois)
            .ToList();
    }

    /// <summary>
    /// Exporte la liste complète des emprunts en fichier JSON.
    /// </summary>
    /// <returns>Un fichier JSON contenant les emprunts.</returns>
    public byte[] ExporterEnJson()
    {
        var borrowings = _context.Borrowings
            .Include(b => b.Book)
            .Include(b => b.User)
            .Select(b => new
            {
                b.Id,
                Livre = b.Book.Title,
                Utilisateur = b.User.Name,
                b.BorrowDate,
                b.ReturnDate
            })
            .ToList();

        var json = JsonSerializer.Serialize(borrowings, new JsonSerializerOptions { WriteIndented = true });
        return System.Text.Encoding.UTF8.GetBytes(json);
    }

    /// <summary>
    /// Affiche les emprunts paginés et triés par date décroissante.
    /// </summary>
    /// <param name="page">Numéro de la page</param>
    /// <param name="taille">Nombre d’éléments par page (5 par défaut).</param>
    /// <returns>Une page d’emprunts triés.</returns>
    public IEnumerable<Borrowing> ListerEmpruntsPagine(int page = 1, int taille = 5)
    {
        return _context.Borrowings
            .OrderByDescending(b => b.BorrowDate)
            .Skip((page - 1) * taille)
            .Take(taille)
            .ToList();
    }
}

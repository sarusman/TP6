using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using BiblioWebAPI2.Data;
using BiblioWebAPI2.Services;
using SharedModels.Models;
using Microsoft.AspNetCore.Authorization;

namespace BiblioWebAPI2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowingsController : ControllerBase
{
    private readonly BorrowingService _service;
    private readonly LibraryContext _context;

    /// <summary>
    /// Initialise un nouveau contrôleur de gestion des emprunts.
    /// </summary>
    /// <param name="context">Contexte de la base de données de la bibliothèque.</param>
    public BorrowingsController(LibraryContext context)
    {
        _context = context;
        _service = new BorrowingService(context);
    }

    /// <summary>
    /// Crée un nouvel emprunt pour un utilisateur donné et un livre donné.
    /// Accessible uniquement aux utilisateurs ayant le rôle <b>Emprunteur</b>.
    /// </summary>
    /// <param name="bookId">Identifiant du livre à emprunter.</param>
    /// <param name="userId">Identifiant de l’utilisateur emprunteur.</param>
    /// <returns>Retourne l’emprunt créé.</returns>
    /// 
    [HttpPost]
    [Authorize(Roles = "Emprunteur")] 
    public ActionResult<Borrowing> CreerEmprunt(int bookId, int userId)
        => _service.CreerEmprunt(bookId, userId);

    /// <summary>
    /// Marque un emprunt comme retourné à partir de son identifiant.
    /// </summary>
    /// <param name="id">Identifiant de l’emprunt à clôturer.</param>
    /// <returns>Retourne un message de confirmation ou une erreur si l’emprunt n’existe pas.</returns>
    [HttpPut("{id}/return")]
    public IActionResult RetournerLivre(int id)
        => _service.RetournerLivre(id);




    /// <summary>
    /// Liste les emprunts existants avec possibilité de filtrer par auteur et par dates.
    /// Accessible uniquement aux utilisateurs ayant le rôle <b>Admin</b>.
    /// </summary>
    /// <param name="author">Nom de l’auteur (facultatif).</param>
    /// <param name="startDate">Date de début du filtre (facultatif).</param>
    /// <param name="endDate">Date de fin du filtre (facultatif).</param>
    /// <returns>Retourne une liste d’emprunts correspondant aux filtres.</returns>
    [HttpGet]
    [Authorize(Roles = "Admin")] 
    public ActionResult ListerEmprunts([FromQuery] string? author, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
        => Ok(_service.ListerEmprunts(author, startDate, endDate));

    /// <summary>
    /// Retourne les livres les plus empruntés.
    /// </summary>
    /// <returns>Liste des livres les plus empruntés.</returns>
    [HttpGet("most-borrowed")]
    public ActionResult LivresLesPlusEmprunte()
        => Ok(_service.LivresLesPlusEmprunte());

    /// <summary>
    /// Calcule la durée moyenne des emprunts par catégorie de livre.
    /// </summary>
    /// <returns>Durée moyenne des emprunts par catégorie.</returns>
    [HttpGet("avg")]
    public ActionResult DureeMoyenneParCategorie()
        => Ok(_service.DureeMoyenneParCategorie());

    /// <summary>
    /// Liste les utilisateurs actifs ayant effectué un nombre minimal d’emprunts.
    /// </summary>
    /// <param name="min">Nombre minimal d’emprunts pour être considéré comme actif.</param>
    /// <returns>Liste des utilisateurs actifs.</returns>
    [HttpGet("borrowed")]
    public ActionResult UtilisateursActifs([FromQuery] int min)
        => Ok(_service.UtilisateursActifs(min));

    /// <summary>
    /// Retourne le nombre d’emprunts effectués par mois.
    /// </summary>
    /// <returns>Statistiques des emprunts groupées par mois.</returns>
    [HttpGet("by-month")]
    public ActionResult EmpruntsParMois()
        => Ok(_service.EmpruntsParMois());

    /// <summary>
    /// Exporte tous les emprunts au format JSON.
    /// </summary>
    /// <returns>Fichier JSON contenant la liste des emprunts.</returns>
    [HttpGet("export")]
    public IActionResult ExporterEnJson()
    {
        var data = _service.ExporterEnJson();
        var nomFichier = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";
        return File(data, "application/json", nomFichier);
    }

    /// <summary>
    /// Retourne une liste paginée des emprunts.
    /// </summary>
    /// <param name="page">Numéro de la page à afficher (par défaut : 1).</param>
    /// <param name="taille">Nombre d’éléments par page (par défaut : 5).</param>
    /// <returns>Liste paginée des emprunts.</returns>
    [HttpGet("paginate")]
    public ActionResult ListerEmpruntsPagine(int page = 1, int taille = 5)
        => Ok(_service.ListerEmpruntsPagine(page, taille));

    /// <summary>
    /// Lance une simulation d’emprunts
    /// </summary>
    /// <returns>Message confirmant la fin de la simulation.</returns>
    [HttpPost("run")]
    public async Task<IActionResult> Run()
    {
        using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());
        var logger = loggerFactory.CreateLogger<BorrowingSimulator>();
        var simulator = new BorrowingSimulator(_context, logger);

        await simulator.SimulateConcurrentBorrowings();

        return Ok(new { message = "Simulation terminée avec 10 tâches." });
    }
}




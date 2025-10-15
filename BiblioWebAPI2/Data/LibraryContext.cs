namespace BiblioWebAPI2.Data;
 
using Microsoft.EntityFrameworkCore;
using SharedModels.Models;
 
/// <summary>
/// définit le contexte Entity Framework Core pour une bibliothèque, en configurant une base de données en mémoire nommée BiblioDb
/// </summary>
/// <param name="options"></param>
public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();
 
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("BiblioDb");
    }
 
    /// <summary>
    /// Crée la relation entre les différents modèles.
    /// Par exemple dans notre exemple :  un livre peut être écrit par plusieurs auteurs, et un auteurs peut écrire plusieurs livres.
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .HasMany(b => b.Authors)
            .WithMany(a => a.Books)
            .UsingEntity(j => j.ToTable("BookAuthors"));
    }
}


 
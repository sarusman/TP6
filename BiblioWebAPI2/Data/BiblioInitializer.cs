namespace BiblioWebAPI2.Data;
 
using SharedModels.Models;
using BiblioWebAPI2.Data;
using System;
using System.Linq;
 
public static class BiblioInitializer
{
    public static void Initialize(LibraryContext context)
    {
        context.Database.EnsureCreated();
 
        if (context.Books.Any())
        {
            return;
        }
 
        var categories = new Category[]
        {
            new () {Label="Science Fiction"},
            new () {Label="Fantasy"},
            new () {Label="Mystery"},
        };
        context.Categories.AddRange(categories);
        context.SaveChanges();
 
        var authors = new Author[]
        {
            new (){Name="Isaac Asimov"},
            new (){Name="J.R.R. Tolkien"},
            new (){Name="Agatha Christie"},
        };
        context.Authors.AddRange(authors);
        context.SaveChanges();
 
        var books = new Book[]
        {
            new () {Title="Foundation", Category=categories[0], Authors=new List<Author>{authors[0]}},
            new () {Title="The Hobbit", Category=categories[1], Authors=new List<Author>{authors[1]}},
            new () {Title="Murder on the Orient Express", Category=categories[2], Authors=new List<Author>{authors[2]}},
            new () {Title="The Caves of Steel", Category=categories[0], Authors=new List<Author>{authors[0]}},
            new () {Title="The Lord of the Rings", Category=categories[1], Authors=new List<Author>{authors[1]}},
            new () {Title="And Then There Were None", Category=categories[2], Authors=new List<Author>{authors[2]}},
        };
        context.Books.AddRange(books);
        context.SaveChanges();
 
        var users = new User[]
        {
            new () {Id=1, Name="John Doe", Email="john.doe@example.com"},
            new () {Id=2, Name="Jane Smith", Email="jane.smith@example.com"},
            new () {Id=3, Name="Peter Jones", Email="peter.jones@example.com"},
            new () {Id=4, Name="Mary Williams", Email="mary.williams@example.com"},
            new () {Id=5, Name="David Brown", Email="david.brown@example.com"},
            new () {Id=6, Name="Susan Davis", Email="susan.davis@example.com"},
            new () {Id=7, Name="Robert Miller", Email="robert.miller@example.com"},
            new () {Id=8, Name="Linda Wilson", Email="linda.wilson@example.com"},
            new () {Id=9, Name="Michael Moore", Email="michael.moore@example.com"},
            new () {Id=10, Name="Patricia Taylor", Email="patricia.taylor@example.com"},
        };
        context.Users.AddRange(users);
        context.SaveChanges();
 
        var borrowings = new Borrowing[]
        {
            new () {Book=books[0], User=users[1], BorrowDate=new DateTime(2024, 1, 10), ReturnDate=new DateTime(2024, 1, 24)},
            new () {Book=books[1], User=users[1], BorrowDate=new DateTime(2024, 1, 12), ReturnDate=new DateTime(2024, 1, 26)},
            new () {Book=books[2], User=users[2], BorrowDate=new DateTime(2024, 2, 5), ReturnDate=null},
            new () {Book=books[3], User=users[1], BorrowDate=new DateTime(2024, 2, 8), ReturnDate=new DateTime(2024, 2, 22)},
            new () {Book=books[4], User=users[4], BorrowDate=new DateTime(2024, 3, 1), ReturnDate=null},
            new () {Book=books[5], User=users[2], BorrowDate=new DateTime(2024, 3, 15), ReturnDate=new DateTime(2024, 3, 29)},
            new () {Book=books[0], User=users[6], BorrowDate=new DateTime(2024, 4, 2), ReturnDate=null},
            new () {Book=books[1], User=users[2], BorrowDate=new DateTime(2024, 4, 5), ReturnDate=new DateTime(2024, 4, 19)},
            new () {Book=books[2], User=users[8], BorrowDate=new DateTime(2024, 5, 10), ReturnDate=null},
            new () {Book=books[3], User=users[2], BorrowDate=new DateTime(2024, 5, 12), ReturnDate=new DateTime(2024, 5, 26)},
            new () {Book=books[4], User=users[0], BorrowDate=new DateTime(2024, 6, 1), ReturnDate=null},
            new () {Book=books[5], User=users[1], BorrowDate=new DateTime(2024, 6, 3), ReturnDate=new DateTime(2024, 6, 17)},
            new () {Book=books[0], User=users[2], BorrowDate=new DateTime(2024, 7, 7), ReturnDate=null},
            new () {Book=books[1], User=users[3], BorrowDate=new DateTime(2024, 7, 9), ReturnDate=new DateTime(2024, 7, 23)},
            new () {Book=books[2], User=users[4], BorrowDate=new DateTime(2024, 8, 11), ReturnDate=null},
            new () {Book=books[3], User=users[5], BorrowDate=new DateTime(2024, 8, 14), ReturnDate=new DateTime(2024, 8, 28)},
            new () {Book=books[4], User=users[6], BorrowDate=new DateTime(2024, 9, 16), ReturnDate=null},
            new () {Book=books[5], User=users[7], BorrowDate=new DateTime(2024, 9, 18), ReturnDate=new DateTime(2024, 10, 2)},
            new () {Book=books[0], User=users[8], BorrowDate=new DateTime(2024, 10, 20), ReturnDate=null},
            new () {Book=books[1], User=users[9], BorrowDate=new DateTime(2024, 10, 22), ReturnDate=new DateTime(2024, 11, 5)},
        };
        context.Borrowings.AddRange(borrowings);
        context.SaveChanges();
    }
}
 
 
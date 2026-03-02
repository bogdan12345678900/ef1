using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp
{
    public class Author
    {
        public int AuthorId { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<Book> Books { get; set; }
    }

    public class Book
    {
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public ICollection<Loan> Loans { get; set; }
    }

    public class Member
    {
        public int MemberId { get; set; }

        [Required]
        public string FullName { get; set; }

        public string Email { get; set; }

        public ICollection<Loan> Loans { get; set; }
    }

    public class Loan
    {
        public int LoanId { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
    public class LibraryContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Loan> Loans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=LibraryDB;Trusted_Connection=True;");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            using (var context = new LibraryContext())
            {
                context.Database.EnsureCreated();
                var author = new Author { Name = "Іван Франко" };
                var book = new Book { Title = "Захар Беркут", Author = author };
                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();
                Console.WriteLine("База створена і додано автора з книгою.");
            }
        }
    }
}
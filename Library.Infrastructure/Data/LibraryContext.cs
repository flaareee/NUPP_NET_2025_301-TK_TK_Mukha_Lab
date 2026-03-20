using Microsoft.EntityFrameworkCore;
using Library.Infrastructure.Models;

namespace Library.Infrastructure.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<BookModel> Books { get; set; }
        public DbSet<AuthorModel> Authors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            [cite_start]// Використовуємо SQLite, файл буде в корені проекту [cite: 65]
            optionsBuilder.UseSqlite("Data Source=Library.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            [cite_start]// Налаштування зв'язку один-до-багатьох через Fluent API [cite: 62, 97]
            modelBuilder.Entity<AuthorModel>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId);
        }
    }
}
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "library.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Book
            modelBuilder.Entity<Book>(e => {
                e.HasKey(b => b.Id);
                e.Property(b => b.Title).IsRequired().HasMaxLength(200);
                e.Property(b => b.ISBN).IsRequired().HasMaxLength(20);
                e.HasOne(b => b.Author)
                 .WithMany(a => a.Books)
                 .HasForeignKey(b => b.AuthorId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(b => b.Genre)
                 .WithMany(g => g.Books)
                 .HasForeignKey(b => b.GenreId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // Author
            modelBuilder.Entity<Author>(e => {
                e.HasKey(a => a.Id);
                e.Property(a => a.FirstName).IsRequired().HasMaxLength(100);
                e.Property(a => a.LastName).IsRequired().HasMaxLength(100);
                e.Property(a => a.Country).HasMaxLength(100);
            });

            // Genre
            modelBuilder.Entity<Genre>(e => {
                e.HasKey(g => g.Id);
                e.Property(g => g.Name).IsRequired().HasMaxLength(100);
                e.Property(g => g.Description).HasMaxLength(500);
            });
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using EF_01_BOOKSTORE.Models;

namespace EF_01_BOOKSTORE
{
    public class BookStoreDbContext: DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=BookStoreDb;Trusted_Connection=True; TrustServerCertificate=True;");
        }
    }
}

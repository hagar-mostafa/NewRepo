using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace EF_01_BOOKSTORE.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string ?Title { get; set; }
        public string ?ISBN { get; set; }
        public int NumberOfPages { get; set; }
        public int YearPublished { get; set; }
        public bool InStock { get; set; }

        public int AuthorId { get; set; }      // foreign key
        public Author? Author { get; set; }     // navigation

        public int CategoryId { get; set; }
        public Category ?Category { get; set; }
    }
}

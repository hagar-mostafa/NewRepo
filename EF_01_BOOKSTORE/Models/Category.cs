using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_01_BOOKSTORE.Models
{
    public class Category
    {

        public int Id { get; set; }
        public string ?FirstName { get; set; }
        public string ?LastName { get; set; }
        public string ?Email { get; set; }
        public string? Description { get; set; }
        public bool InActive { get; set; }

        // Between books and category, there is a one-to-many relationship. So we need this list to hold all the books that belong to this category.
        public List<Book> Books { get; set; } = new();
    }
}

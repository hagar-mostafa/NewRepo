using System;
using System.Collections.Generic;
using System.Text;

namespace EF_01_BOOKSTORE.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string ?FirstName { get; set; }
        public string ?LastName { get; set; }
        public string ?Email { get; set; }
        public string ?Biography { get; set; }
        public DateTime ?DateOfBirth { get; set; }

        // Between books and authors, there is a one-to-many relationship. So we need this list to hold all the books that belong to this author.
        public List<Book> Books { get; set; } = new();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.EfClasses
{
    public class BookAuthor
    {
        public int BookId { get; set; }
        public int AuthorId { get; set; }
        public byte Order { get; set; }

        //-------------------------------
        //Relationships

        public Book Book { get; set; } = null!;
        public Author Author { get; set; } = null!;
    }
}

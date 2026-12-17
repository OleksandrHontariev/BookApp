using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.EfClasses
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; } = null!;
        //-------------------------------
        //Relationships

        public ICollection<BookAuthor> BookLink { get; set; } = null!;
    }
}

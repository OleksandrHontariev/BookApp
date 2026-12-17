using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.EfClasses
{
    public class Tag
    {
        public string TagId { get; set; } = null!;
        public ICollection<Book> Books { get; set; } = null!;
    }
}

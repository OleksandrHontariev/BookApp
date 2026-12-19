using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.EfClasses
{
    public class Book
    {
        public int BookId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime PublishedOn { get; set; }
        public string? Publisher { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
        public bool SoftDeleted { get; set; }

        //-----------------------------------
        //relationships

        /*
            Колекційні навігаційні властивості майже ніколи не роблять nullable.
            Їх ініціалізують порожньою колекцією: 
        */
        public PriceOffer Promotion { get; set; } = null!;
        public ICollection<Review> Reviews { get; set; } = [];
        public ICollection<Tag> Tags { get; set; } = [];
        public ICollection<BookAuthor> AuthorLink { get; set; } = [];
    }
}

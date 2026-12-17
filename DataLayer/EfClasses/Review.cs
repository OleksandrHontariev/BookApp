using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.EfClasses
{
    public class Review
    {
        public int ReviewId { get; set; }
        public string? VoterName { get; set; }
        public int NumStars { get; set; }
        public string? Comment { get; set; }

        //---------------------------------
        //Relationsips
        public int BookId { get; set; }
    }
}

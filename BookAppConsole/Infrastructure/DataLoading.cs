using DataLayer.EfCode;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using DataLayer.EfClasses;
using Microsoft.Data.SqlClient;

namespace BookAppConsole.Infrastructure
{
    public static class DataLoading
    {
        // 1. Imidiate loading
        public static void ImidiateLoading (EfCoreContext context)
        {
            var book = context.Books
                .Include(b => b.Reviews)
                .OrderByDescending(b => b.Reviews.Count())
                .FirstOrDefault();

            if (book == null)
            {
                Console.WriteLine("Book is null!");
                return;
            }

            Console.WriteLine("*************** Book ***************");
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"PublishedOn: {book.PublishedOn}");
            Console.WriteLine("**************** Reviews ****************");

            foreach (var review in book.Reviews ?? Enumerable.Empty<Review>())
            {
                Console.WriteLine("Voter name: {0}", review.VoterName);
                Console.WriteLine("Voter comment: {0}", review.Comment);
                Console.WriteLine("Num stars: {0}", review.NumStars);
                Console.WriteLine("**********************************");
            }
        }

        // 2. Explicit loading
        public static void ExplicitLoading (EfCoreContext context)
        {
            var book = context.Books.First();
            context.Entry(book)
                .Collection(book => book.AuthorLink).Load();

            Console.WriteLine("************** Book **************");
            Console.WriteLine("Title: {0}", book.Title);
            Console.WriteLine("PublishedOn: {0}", book.PublishedOn);

            Console.WriteLine("Author links:");
            foreach (var authorLink in book.AuthorLink)
            {
                context.Entry(authorLink).Reference(a => a.Author).Load();
            }
            foreach (var authorLink in book.AuthorLink)
            {
                Console.WriteLine(authorLink.Order);
                Console.WriteLine(authorLink.Author.Name);
            }

            // Count of reviews
            var reviewsCount = context.Entry(book).Collection(book => book.Reviews).Query().Count();
            Console.WriteLine("Reviews count is: {0}", reviewsCount);

            // star ratings
            var starRatings = context.Entry(book)
                .Collection(book => book.Reviews)
                .Query()
                .Select(book => book.NumStars)
                .ToList();

            foreach(var numStar in starRatings)
            {
                Console.WriteLine("->{0}", numStar);
            }
        }

        // 3. Selective loading
        public static void SelectiveLoading (EfCoreContext context)
        {
            var data = context.Books.Select(book => new
            {
                book.Title,
                book.PublishedOn,
                ReivewCount = book.Reviews.Count
            }).FirstOrDefault();

            Console.WriteLine("title: {0}", data.Title);
            Console.WriteLine("publishedOn: {0}", data.PublishedOn);
            Console.WriteLine("reviewCount: {0}", data.ReivewCount);
        }
    }
}

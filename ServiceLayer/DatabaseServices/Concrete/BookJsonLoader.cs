using DataLayer.EfClasses;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ServiceLayer.DatabaseServices.Concrete
{
    public static class BookJsonLoader
    {
        public static IEnumerable<Book> LoadBooks (string fileDir, string fileSearchString)
        {
            var filePath = GetJsonFilePath(fileDir, fileSearchString);
            var jsonDecoded = JsonSerializer.Deserialize<ICollection<BookInfoJson>>(File.ReadAllText(filePath)) ?? [];

            var authorDict = new Dictionary<string, Author>();
            var tagsDict = new Dictionary<string, Tag>();

            foreach (var bookInfoJson in jsonDecoded)
            {
                foreach (var author in bookInfoJson.authors ?? [])
                {
                    if (!authorDict.ContainsKey(author))
                        authorDict[author] = new Author { Name = author };
                }
                foreach (var category in bookInfoJson.categories ?? [])
                {
                    if (!tagsDict.ContainsKey(category))
                        tagsDict[category] = new Tag { TagId = category };
                }
            }
            return (jsonDecoded ?? Enumerable.Empty<BookInfoJson>()).Select(j => CreateBookWithRrefs(j, authorDict, tagsDict));
        }

        private static Book CreateBookWithRrefs(BookInfoJson bookInfoJson,
            Dictionary<string, Author> authorDict, Dictionary<string, Tag> tagsDict)
        {
            var book = new Book
            {
                Title = bookInfoJson.title,
                Description = bookInfoJson.description,
                PublishedOn = DecodePublishedDate(bookInfoJson.publishedDate),
                Publisher = bookInfoJson.publisher,
                Price = (decimal)(bookInfoJson.saleInfoListPriceAmount ?? -1),
                ImageUrl = bookInfoJson.imageLinksThumbnail
            };

            byte i = 0;
            book.AuthorLinks = new List<BookAuthor>();
            foreach (var author in bookInfoJson.authors)
            {
                book.AuthorLinks.Add(
                    new BookAuthor
                    {
                        Book = book,
                        Author = authorDict[author],
                        Order = i++
                    });
            }

            book.Tags = new List<Tag>();
            foreach (var category in bookInfoJson.categories ?? Enumerable.Empty<string>())
            {
                book.Tags.Add(tagsDict[category]);
            }

            if (bookInfoJson.averageRating != null)
                book.Reviews = CalculateReviewsToMatch((double)bookInfoJson.averageRating, (int) (bookInfoJson.ratingsCount ?? 0));

            return book;
        }

        private static IList<Review> CalculateReviewsToMatch(double averageRating, int ratingsCount)
        {
            var reviews = new List<Review>();
            var currentAve = averageRating;
            for (int i = 0; i < ratingsCount; i++)
            {
                reviews.Add(new Review
                {
                    VoterName = "anonymous",
                    NumStars = (int) (currentAve > averageRating
                                    ? Math.Truncate(averageRating)
                                    : Math.Ceiling(averageRating))
                });
                currentAve = reviews.Average(x => x.NumStars);
            }
            return reviews;
        }

        private static DateTime DecodePublishedDate(string publishedDate)
        {
            var split = publishedDate.Split("-");
            switch (split.Length)
            {
                case 1:
                    return new DateTime(int.Parse(split[0]), 1, 1);
                case 2:
                    return new DateTime(int.Parse(split[0]), int.Parse(split[1]), 1);
                case 3:
                    return new DateTime(int.Parse(split[0]), int.Parse(split[1]), int.Parse(split[2]));
            }
            throw new InvalidOperationException($"The json publishedDate failed to decode: string was {publishedDate}");

        }

        private static string GetJsonFilePath(string fileDir, string searchPattern)
        {
            var fileList = Directory.GetFiles(fileDir, searchPattern);

            if (fileList.Length == 0)
                throw new FileNotFoundException(
                    $"Could not find a file with the search name of {searchPattern} in directory {fileDir}");

            return fileList.ToList().OrderBy(x => x).Last();
        }
    }
}

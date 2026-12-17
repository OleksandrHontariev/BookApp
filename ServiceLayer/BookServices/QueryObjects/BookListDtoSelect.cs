using System;
using DataLayer.EfClasses;

namespace ServiceLayer.BookServices.QueryObjects
{
    public static class BookListDtoSelect
    {
        public static IQueryable<BookListDto>
            MapBookToDto (this IQueryable<Book> books)
        {
            return books.Select(book => new BookListDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Price = book.Price,
                PublishedOn = book.PublishedOn,
                ActualPrice = book.Promotion == null
                    ? book.Price
                    : book.Promotion.NewPrice,
                PromotionPromotionalText = book.Promotion == null
                    ? null
                    : book.Promotion.PromotionalText,
                AuthorsOrdered = string.Join(", ",
                    book.AuthorLinks
                        .OrderBy(ba => ba.Order)
                        .Select(ba => ba.Author.Name)),
                ReviewsCount = (book.Reviews ?? Enumerable.Empty<Review>()).Count(),
                ReviewsAverageVotes =
                    (book.Reviews ?? Enumerable.Empty<Review>()).Select(review =>
                    (double?) review.NumStars).Average(),
                TagStrings = (book.Tags ?? Enumerable.Empty<Tag>())
                    .Select(x => x.TagId).ToArray()
            });
        }
    }
}

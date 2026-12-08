using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQModule.Library
{
    public class LibraryQueries
    {
        // 1. Знайти книги за жанром
        public static List<Book> FindByGenre(
            List<Book> books, string genre)
        {
            return books
                .Where(b => b.Genre == genre)
                .ToList();
        }

        // 2. Знайти книги дорожчі за задану ціну
        public static List<Book> FindExpensive(
            List<Book> books, decimal price)
        {
            return books
                .Where(b => b.Price > price)
                .ToList();
        }

        // 3. Сортувати книги за роком видання
        public static List<Book> SortByYear(List<Book> books)
        {
            return books
                .OrderBy(b => b.Year)
                .ToList();
        }

        // 4. Знайти три найдорожчі книги
        public static List<Book> TopThreeExpensive(
            List<Book> books)
        {
            return books
                .OrderByDescending(b => b.Price)
                .Take(3)
                .ToList();
        }

        // 5. Порахувати кількість книг
        public static int CountBooks(List<Book> books)
        {
            return books.Count();
        }

        // 6. Знайти середню ціну книг
        public static decimal AveragePrice(List<Book> books)
        {
            if (books.Count == 0)
                return 0;

            return books.Average(b => b.Price);
        }

        // 7. Згрупувати книги за жанрами
        public static List<string> GroupByGenre(
            List<Book> books)
        {
            return books
                .GroupBy(b => b.Genre)
                .Select(g => g.Key + ": " + g.Count())
                .ToList();
        }

        // 8. Знайти книги разом з авторами
        public static List<string> BooksWithAuthors(
            List<Book> books, List<Author> authors)
        {
            return books
                .Join(authors,
                    b => b.AuthorId,
                    a => a.Id,
                    (b, a) => b.Title + " - " + a.Name)
                .ToList();
        }
    }
}

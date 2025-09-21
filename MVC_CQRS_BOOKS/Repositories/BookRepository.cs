using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Repositories
{
    public class BookRepository : IBook
    {
        private readonly List<Book> _books = new();

        public Task<Book?> GetByIdAsync(Guid id) =>
            Task.FromResult(_books.FirstOrDefault(b => b.Id == id));

        public Task<List<Book>> GetAllAsync() =>
            Task.FromResult(_books.ToList());

        public Task AddAsync(Book book)
        {
            _books.Add(book);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Book book)
        {
            var existing = _books.FirstOrDefault(b => b.Id == book.Id);
            if (existing != null)
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.Year = book.Year;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            _books.RemoveAll(b => b.Id == id);
            return Task.CompletedTask;
        }
    }

}

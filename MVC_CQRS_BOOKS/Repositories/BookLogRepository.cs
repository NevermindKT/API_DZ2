using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Repositories
{
    public class InMemoryBookChangeLogRepository : IBookChangeLog
    {
        private readonly List<BookChangeLog> _logs = new();

        public Task AddLogAsync(BookChangeLog log)
        {
            _logs.Add(log);
            return Task.CompletedTask;
        }

        public Task<List<BookChangeLog>> GetLogsByBookIdAsync(Guid bookId) =>
            Task.FromResult(_logs.Where(l => l.BookId == bookId).ToList());
    }

}

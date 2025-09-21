using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Interfaces
{
    public interface IBookChangeLog
    {
        Task AddLogAsync(BookChangeLog log);
        Task<List<BookChangeLog>> GetLogsByBookIdAsync(Guid bookId);
    }
}

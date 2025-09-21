using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Interfaces
{
    public interface IBook
    {
        Task<Book?> GetByIdAsync(Guid id);
        Task<List<Book>> GetAllAsync();
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(Guid id);
    }
}

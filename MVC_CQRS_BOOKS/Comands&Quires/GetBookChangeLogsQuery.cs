using MediatR;
using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Comands_Quires
{
    public record GetBookChangeLogsQuery(Guid BookId) : IRequest<List<BookChangeLog>>;
}

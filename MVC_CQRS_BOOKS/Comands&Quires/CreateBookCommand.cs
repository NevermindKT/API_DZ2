using MediatR;

namespace MVC_CQRS_BOOKS.Comands_Quires
{
    public record CreateBookCommand(string Title, string Author, int Year) : IRequest<Guid>;
}

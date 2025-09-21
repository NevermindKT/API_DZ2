using MediatR;

namespace MVC_CQRS_BOOKS.Comands_Quires
{
    public record UpdateBookCommand(Guid Id, string Title, string Author, int Year) : IRequest<bool>;
}

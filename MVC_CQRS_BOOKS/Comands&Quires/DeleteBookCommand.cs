using MediatR;

namespace MVC_CQRS_BOOKS.Comands_Quires
{
    public record DeleteBookCommand(Guid Id) : IRequest<bool>;
}

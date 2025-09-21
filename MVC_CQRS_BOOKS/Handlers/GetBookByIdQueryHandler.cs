using MediatR;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;
using MVC_CQRS_BOOKS.Repositories;

namespace MVC_CQRS_BOOKS.Handlers
{
    public class GetBookByIdQueryHandler : IRequestHandler<GetBookByIdQuery, Book?>
    {
        private readonly IBook _repository;

        public GetBookByIdQueryHandler(IBook repository) => _repository = repository;

        public async Task<Book?> Handle(GetBookByIdQuery request, CancellationToken cancellationToken) =>
            await _repository.GetByIdAsync(request.Id);
    }
}

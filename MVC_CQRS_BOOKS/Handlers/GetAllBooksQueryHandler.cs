using MediatR;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;
using MVC_CQRS_BOOKS.Repositories;

namespace MVC_CQRS_BOOKS.Handlers
{
    public class GetAllBooksQueryHandler : IRequestHandler<GetAllBooksQuery, List<Book>>
    {
        private readonly IBook _repository;

        public GetAllBooksQueryHandler(IBook repository) => _repository = repository;

        public async Task<List<Book>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken) =>
            await _repository.GetAllAsync();
    }
}

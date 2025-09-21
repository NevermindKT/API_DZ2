using MediatR;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;
using MVC_CQRS_BOOKS.Repositories;

namespace MVC_CQRS_BOOKS.Handlers
{
    public class CreateBookCommandHandler : IRequestHandler<CreateBookCommand, Guid>
    {
        private readonly IBook _repository;

        public CreateBookCommandHandler(IBook repository) => _repository = repository;

        public async Task<Guid> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var book = new Book
            {
                Title = request.Title,
                Author = request.Author,
                Year = request.Year
            };

            await _repository.AddAsync(book);
            return book.Id;
        }
    }
}

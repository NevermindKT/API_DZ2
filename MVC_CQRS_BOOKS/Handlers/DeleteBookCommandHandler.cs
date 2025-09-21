using MediatR;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Repositories;

namespace MVC_CQRS_BOOKS.Handlers
{
    public class DeleteBookCommandHandler : IRequestHandler<DeleteBookCommand, bool>
    {
        private readonly IBook _repository;

        public DeleteBookCommandHandler(IBook repository) => _repository = repository;

        public async Task<bool> Handle(DeleteBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetByIdAsync(request.Id);
            if (book is null) return false;

            if (book.IsLocked) return false;

            book.IsLocked = true;
            await _repository.UpdateAsync(book);

            try
            {
                await _repository.DeleteAsync(book.Id);
                return true;
            }
            finally
            {

            }
        }
    }

}

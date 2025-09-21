using MediatR;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;
using MVC_CQRS_BOOKS.Repositories;

namespace MVC_CQRS_BOOKS.Handlers
{
    public class UpdateBookCommandHandler : IRequestHandler<UpdateBookCommand, bool>
    {
        private readonly IBook _repository;
        private readonly IBookChangeLog _logRepository;

        public UpdateBookCommandHandler(IBook repository, IBookChangeLog logRepository)
        {
            _repository = repository;
            _logRepository = logRepository;
        }

        public async Task<bool> Handle(UpdateBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _repository.GetByIdAsync(request.Id);
            if (book is null) return false;

            if (book.IsLocked) return false;

            try
            {
                book.IsLocked = true;
                await _repository.UpdateAsync(book);

                if (book.Title != request.Title)
                {
                    await _logRepository.AddLogAsync(new BookChangeLog
                    {
                        BookId = book.Id,
                        PropertyName = nameof(book.Title),
                        OldValue = book.Title,
                        NewValue = request.Title
                    });
                    book.Title = request.Title;
                }

                if (book.Author != request.Author)
                {
                    await _logRepository.AddLogAsync(new BookChangeLog
                    {
                        BookId = book.Id,
                        PropertyName = nameof(book.Author),
                        OldValue = book.Author,
                        NewValue = request.Author
                    });
                    book.Author = request.Author;
                }

                if (book.Year != request.Year)
                {
                    await _logRepository.AddLogAsync(new BookChangeLog
                    {
                        BookId = book.Id,
                        PropertyName = nameof(book.Year),
                        OldValue = book.Year.ToString(),
                        NewValue = request.Year.ToString()
                    });
                    book.Year = request.Year;
                }

                await _repository.UpdateAsync(book);
                return true;
            }
            finally
            {
                book.IsLocked = false;
                await _repository.UpdateAsync(book);
            }
        }
    }

}

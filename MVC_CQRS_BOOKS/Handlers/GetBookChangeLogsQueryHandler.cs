using MediatR;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Interfaces;
using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Handlers
{
    public class GetBookChangeLogsQueryHandler : IRequestHandler<GetBookChangeLogsQuery, List<BookChangeLog>>
    {
        private readonly IBookChangeLog _logRepository;

        public GetBookChangeLogsQueryHandler(IBookChangeLog logRepository) => _logRepository = logRepository;

        public async Task<List<BookChangeLog>> Handle(GetBookChangeLogsQuery request, CancellationToken cancellationToken) =>
            await _logRepository.GetLogsByBookIdAsync(request.BookId);
    }
}

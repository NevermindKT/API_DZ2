using MediatR;
using Microsoft.AspNetCore.Mvc;
using MVC_CQRS_BOOKS.Comands_Quires;
using MVC_CQRS_BOOKS.Models;

namespace MVC_CQRS_BOOKS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BooksController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetAll() =>
            await _mediator.Send(new GetAllBooksQuery());

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Book?>> GetById(Guid id)
        {
            var book = await _mediator.Send(new GetBookByIdQuery(id));
            return book is null ? NotFound() : Ok(book);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> Create(CreateBookCommand command)
        {
            var id = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id }, id);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult> Update(Guid id, UpdateBookCommand command)
        {
            if (id != command.Id) return BadRequest();

            var success = await _mediator.Send(command);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var success = await _mediator.Send(new DeleteBookCommand(id));
            return success ? NoContent() : NotFound();
        }

        [HttpGet("{id:guid}/logs")]
        public async Task<ActionResult<List<BookChangeLog>>> GetLogs(Guid id)
        {
            var logs = await _mediator.Send(new GetBookChangeLogsQuery(id));
            return Ok(logs);
        }

    }
}

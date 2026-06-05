using MediatR;
using Microsoft.AspNetCore.Mvc;
using TodoMediatR.CommonForPagination;
using TodoMediatR.Features.Todos.Commands;
using TodoMediatR.Features.Todos.Queries;

namespace TodoMediatR.Controllers;
public record CreateTodoRequest(string Title);

[ApiController]
[Route("todos")]
public class TodoController : ControllerBase
{
    private readonly IMediator _mediator; 
    public TodoController(IMediator mediator)
    {
        _mediator=mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CrateTodo(CreateTodoCommand Request)
    {
        var id = await _mediator.Send(new CreateTodoCommand(Request.Title));
        return Ok(new { id });
    }


    [HttpGet]
    public async Task<IActionResult> GetAllTodo([FromQuery]PaginationParams req)
    {
      var allTodo=await _mediator.Send(new GetAllTodosQuery(req));

      return Ok(allTodo); 
    }


    
    [HttpDelete]
    public async Task<IActionResult> DeleteTodo(int Id)
    {
      var result=await _mediator.Send(new DeleteTodoCommand(Id));

      return result ? Ok("deleted") : NotFound();
    }
}

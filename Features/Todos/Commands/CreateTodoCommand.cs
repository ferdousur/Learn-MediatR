using MediatR;
using TodoMediatR.Data;
using TodoMediatR.Models;

namespace TodoMediatR.Features.Todos.Commands;

public record CreateTodoCommand(string Title) : IRequest<int>;

public class CreateTodoHandler : IRequestHandler<CreateTodoCommand, int>
{
    private readonly AppDbContext _db;

    public CreateTodoHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<int> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo= new TodoItem
        {
            Title= request.Title
        };

        await _db.AddAsync(todo); 
        await _db.SaveChangesAsync(); 

        return todo.Id; 
    }
}

using MediatR;
using TodoMediatR.Data;

namespace TodoMediatR.Features.Todos.Commands;

public record DeleteTodoCommand(int Id) : IRequest<bool>;


public class DeleteTodoHandler : IRequestHandler<DeleteTodoCommand, bool>
{
    private readonly AppDbContext _db;
    public DeleteTodoHandler(AppDbContext db)
    {
        _db=db; 
    }

    public async Task<bool> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _db.Todos.FindAsync(request.Id);
        if(todo !=null)
        {
            _db.Remove(todo);  
            await _db.SaveChangesAsync(); 
            return true; 
        }
        return false; 
    }
}
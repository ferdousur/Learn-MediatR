
using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoMediatR.Data;
using TodoMediatR.Models;

namespace TodoMediatR.Features.Todos.Queries;

public record GetAllTodosQuery() : IRequest<List<TodoItem>>;


public class GetTodoHandler : IRequestHandler<GetAllTodosQuery, List<TodoItem>>
{
    private readonly AppDbContext _db;

    public GetTodoHandler(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<TodoItem>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
    {
        return await _db.Todos.ToListAsync();
    }
}
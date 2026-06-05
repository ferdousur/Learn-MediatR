
using System.Linq.Expressions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoMediatR.CommonForPagination;
using TodoMediatR.Data;
using TodoMediatR.Extensions;
using TodoMediatR.Models;

namespace TodoMediatR.Features.Todos.Queries;

public record GetAllTodosQuery(PaginationParams Params) : IRequest<PagedResult<TodoItem>>;

public class GetTodoHandler : IRequestHandler<GetAllTodosQuery, PagedResult<TodoItem>>
{
    private readonly AppDbContext _db;
    private readonly DbSet<TodoItem> _dbSet;

    public GetTodoHandler(AppDbContext db)
    {
        _db = db;
        _dbSet = db.Todos;
    }
    public async Task<PagedResult<TodoItem>> Handle(GetAllTodosQuery request, 
        CancellationToken cancellationToken)
    {
        IQueryable<TodoItem> query = _dbSet; 
        query=query.AsNoTracking();
        return await query.ToPagedResultAsync(request.Params.PageNumber, request.Params.PageSize);
         
    }
}
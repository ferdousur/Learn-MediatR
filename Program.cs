using Microsoft.EntityFrameworkCore;
using TodoMediatR.Data;
using TodoMediatR.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>

    options.UseInMemoryDatabase("TodoDb")
);

builder.Services.AddMediatR(cfg =>
{
   cfg.RegisterServicesFromAssemblyContaining<Program>(); 
});

builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();


using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

db.Todos.AddRange(
    new TodoItem { Title = "বাজার করো" },
    new TodoItem { Title = "ঘর পরিষ্কার করো" },
    new TodoItem { Title = "কোড লেখো" }
);
await db.SaveChangesAsync();

app.Run();


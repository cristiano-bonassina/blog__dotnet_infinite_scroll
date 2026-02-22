using blog__dotnet_infinite_scroll;
using blog__dotnet_infinite_scroll.Extensions;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddValidation();

var app = builder.Build();

app.MapGet("/people", async (AppDbContext db, [AsParameters] PageRequest request) =>
{
    var people = await db.People.GetPageAsync(request);
    var response = new PageResponse<Person>(Data: people);
    return response;
});

app.Run();
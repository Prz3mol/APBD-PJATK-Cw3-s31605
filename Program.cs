using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

var roomlist = new List<Rooms>
{
    new Rooms { Id = 1, Name = "Room 1", Capacity = 2, Price = 100, Description = "This is room 1" },
    new Rooms { Id = 2, Name = "Room 2", Capacity = 4, Price = 200, Description = "This is room 2" }
};
app.MapGet("/api/roomlist/{id:int}", (int id) =>
{
    var book = roomlist.FirstOrDefault(b => b.Id == id);
    return book is null ? Results.NotFound() : Results.Ok(book);
});


app.Run();
/*using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();*/

using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

// 1. Rejestracja usług
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Konieczne dla Swaggera
builder.Services.AddSwaggerGen();           // Generuje dokumentację

var app = builder.Build();

// 2. Konfiguracja Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();   // Generuje plik swagger.json
    app.UseSwaggerUI(); // Tworzy interfejs graficzny pod /swagger
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
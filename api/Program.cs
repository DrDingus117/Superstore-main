using api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// SQL service only
builder.Services.AddScoped<IDatabaseService, SQLDatabaseService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
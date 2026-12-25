using FlagFlow.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register framework services
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Register database services
builder.Services.AddDatabaseServices(
    builder.Configuration);

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
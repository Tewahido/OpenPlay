using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Application.Constants;
using OpenPlay_API.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsEnvironment(Environments.Testing))
{
    builder.Services.AddDbContext<OpenPlayDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DbCon")));

    builder.Configuration.AddUserSecrets<Program>(optional: true);
}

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

app.Run();

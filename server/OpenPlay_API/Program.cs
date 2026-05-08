using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Application.Config;
using OpenPlay_API.Infrastructure.Data;
using Environment = OpenPlay_API.Application.Constants.Environment;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsEnvironment(Environment.Testing))
{
    builder.Services.AddDbContext<OpenPlayDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString(ConnectionStringsOptions.OpenPlayDbCon)));

    builder.Configuration.AddUserSecrets<Program>(optional: true);
}

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

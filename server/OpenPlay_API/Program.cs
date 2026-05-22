using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Application.Config;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Extensions;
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

builder.Services.AddEndpointsApiExplorer();

var appMetadata = builder.Configuration.GetSection(AppMetadataOptions.AppMetadataSectionName).Get<AppMetadataOptions>()!;

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(appMetadata.Version, new()
    {
        Title = appMetadata.Title,
        Version = appMetadata.Version
    });
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapEndpoints();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

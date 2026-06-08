using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Application.Config;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions;
using OpenPlay_API.Infrastructure.Extensions;
using OpenPlay_API.Infrastructure.Logging;
using Environment = OpenPlay_API.Application.Constants.Environment;

var builder = WebApplication.CreateBuilder(args);

if (!builder.Environment.IsEnvironment(Environment.Testing))
{
    builder.Configuration.AddUserSecrets<Program>(optional: true);

    builder.Services.AddDbContext<OpenPlayDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString(ConnectionStringsOptions.OpenPlayDbCon)));
}

builder.Services.AddProblemDetails();

builder.Services.AddMediatR(typeof(Program).Assembly);

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));

builder.Services.AddAuthorization();

builder.Services.AddEndpointsApiExplorer();

var appMetadata = builder.Configuration.GetSection(AppMetadataOptions.AppMetadataSectionName).Get<AppMetadataOptions>()!;

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(appMetadata.Version, new()
    {
        Title = appMetadata.Title,
        Version = appMetadata.Version
    });

    options.EnableAnnotations();
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapEndpoints();

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.Run();

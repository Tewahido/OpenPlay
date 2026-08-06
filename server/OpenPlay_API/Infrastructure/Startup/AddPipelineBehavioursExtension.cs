using FluentValidation;
using MediatR;
using OpenPlay_API.Infrastructure.Logging;
using OpenPlay_API.Infrastructure.Middleware;

namespace OpenPlay_API.Infrastructure.Startup;

public static class AddPipelineBehavioursExtension
{
    public static WebApplicationBuilder AddPipelineBehaviours(this WebApplicationBuilder builder)
    {
        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));

        builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehaviour<,>));

        return builder;
    }
}

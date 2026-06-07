using OpenPlay_API.Domain.Interfaces;
using System.Reflection;

namespace OpenPlay_API.Infrastructure.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var endpointGroups = assembly.GetTypes()
            .Where(type => typeof(IEndpointMapper)
            .IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface);

        foreach (var type in endpointGroups)
        {
            var instance = (IEndpointMapper)Activator.CreateInstance(type)!;

            var routePrefix = instance.RoutePrefix;

            var group = app.MapGroup($"/api/{routePrefix}");

            group.WithTags(type.Name.Replace("Endpoints", ""));

            instance.Map(group);
        }

        return app;
    }
}
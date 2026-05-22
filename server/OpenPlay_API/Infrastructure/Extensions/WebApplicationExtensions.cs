using OpenPlay_API.Domain.Interfaces;
using System.Reflection;

namespace OpenPlay_API.Infrastructure.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app)
    {
        var assembly = Assembly.GetExecutingAssembly();

        var endpointGroups = assembly.GetTypes()
            .Where(type => typeof(IEndpointGroup)
            .IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface);

        foreach (var type in endpointGroups)
        {
            var instance = (IEndpointGroup)Activator.CreateInstance(type)!;

            var routePrefix = type.GetProperty(nameof(IEndpointGroup.RoutePrefix))!
                .GetValue(null) as string;

            var group = app.MapGroup($"/api/{routePrefix}");

            group.WithTags(type.Name.Replace("Endpoints", ""));

            instance.Map(group);
        }

        return app;
    }
}
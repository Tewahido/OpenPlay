using OpenPlay_API.Application.Config;

namespace OpenPlay_API.Infrastructure.Startup;
public static class SwaggerExtension
{
    public static WebApplicationBuilder AddSwaggerServices(this WebApplicationBuilder builder)
    {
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

        return builder;
    }
}

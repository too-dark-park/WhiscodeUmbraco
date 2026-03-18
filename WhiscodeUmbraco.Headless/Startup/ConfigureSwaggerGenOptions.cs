using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

using Swashbuckle.AspNetCore.SwaggerGen;

namespace WhiscodeUmbraco.Headless.Startup;

internal class ConfigureSwaggerGenOptions : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        options.SwaggerDoc(
            "whiscodeumbraco-starter",
            new OpenApiInfo
            {
                Title = "WhiscodeUmbraco starter kit",
                Version = "Latest",
                Description = "Contains headless endpoints for search, dictionaries and forms"
            });

    }
}
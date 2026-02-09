using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MyFruits.API.Swagger;

public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider)
    {
        _provider = provider;
    }

    public void Configure(SwaggerGenOptions options)
    {
        var openApiInfoType = Type.GetType("Microsoft.OpenApi.Models.OpenApiInfo, Microsoft.OpenApi");
        var securitySchemeType = Type.GetType("Microsoft.OpenApi.Models.OpenApiSecurityScheme, Microsoft.OpenApi");
        var securityRequirementType = Type.GetType("Microsoft.OpenApi.Models.OpenApiSecurityRequirement, Microsoft.OpenApi");
        var securitySchemeTypeEnum = Type.GetType("Microsoft.OpenApi.Models.SecuritySchemeType, Microsoft.OpenApi");
        var parameterLocationType = Type.GetType("Microsoft.OpenApi.Models.ParameterLocation, Microsoft.OpenApi");

        if (openApiInfoType is null || securitySchemeType is null || securityRequirementType is null ||
            securitySchemeTypeEnum is null || parameterLocationType is null)
        {
            // If OpenAPI types are not available (e.g., during lightweight test hosts), skip Swagger setup.
            return;
        }

        var swaggerDocMethod = typeof(SwaggerGenOptions).GetMethod("SwaggerDoc", new[] { typeof(string), openApiInfoType });
        var addSecurityDefinitionMethod = typeof(SwaggerGenOptions).GetMethod("AddSecurityDefinition",
            new[] { typeof(string), securitySchemeType });
        var addSecurityRequirementMethod = typeof(SwaggerGenOptions).GetMethod("AddSecurityRequirement",
            new[] { securityRequirementType });

        foreach (var description in _provider.ApiVersionDescriptions)
        {
            dynamic info = Activator.CreateInstance(openApiInfoType)!;
            info.Title = $"MyFruits API {description.ApiVersion}";
            info.Version = description.ApiVersion.ToString();
            info.Description = "Modern Web API with DDD, JWT, multi-database and structured logging.";

            swaggerDocMethod?.Invoke(options, new object[] { description.GroupName, info });
        }

        dynamic securityScheme = Activator.CreateInstance(securitySchemeType)!;
        securityScheme.Name = "Authorization";
        securityScheme.Type = Enum.Parse(securitySchemeTypeEnum, "Http");
        securityScheme.Scheme = JwtBearerDefaults.AuthenticationScheme;
        securityScheme.BearerFormat = "JWT";
        securityScheme.In = Enum.Parse(parameterLocationType, "Header");
        securityScheme.Description = "Enter 'Bearer' [space] and then your valid token.";

        addSecurityDefinitionMethod?.Invoke(options, new[] { JwtBearerDefaults.AuthenticationScheme, securityScheme });
        dynamic requirement = Activator.CreateInstance(securityRequirementType)!;
        requirement.Add((object)securityScheme, Array.Empty<string>());
        addSecurityRequirementMethod?.Invoke(options, new object[] { requirement });

        options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
    }
}

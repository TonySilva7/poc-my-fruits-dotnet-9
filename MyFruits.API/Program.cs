using Microsoft.AspNetCore.Mvc.ApiExplorer;
using MyFruits.API.Extensions;
using Serilog;

public partial class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Host.UseSerilog((context, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext();
        });

        builder.Services.AddPresentation(builder.Configuration);

        var app = builder.Build();

        var apiVersionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        app.UsePresentation(apiVersionProvider);

        app.Run();
    }
}

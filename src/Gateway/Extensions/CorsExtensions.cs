namespace Gateway.Extensions;

// CORS : autorise le front Angular à appeler la Gateway (fait dans UF-42)
public static class CorsExtensions
{
    public const string FrontPolicy = "front-angular";

    public static IServiceCollection AddFrontCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origine = configuration["Cors:FrontOrigin"] ?? "http://localhost:4200";

        services.AddCors(options =>
            options.AddPolicy(FrontPolicy, policy => policy
                .WithOrigins(origine)
                .AllowAnyHeader()
                .AllowAnyMethod()));

        return services;
    }
}

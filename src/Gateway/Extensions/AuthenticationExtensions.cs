using System.Text;
using Gateway.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Gateway.Extensions;

// Authentification : la Gateway vérifie le JWT reçu dans l'en-tête « Authorization: Bearer ... ».
// Jeton absent, faux ou expiré → 401.
public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Options pattern : on lit la section « Jwt » et on la vérifie dès le démarrage
        services.AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(s => !string.IsNullOrWhiteSpace(s.Issuer), "Jwt__Issuer manquant dans le fichier .env")
            .Validate(s => !string.IsNullOrWhiteSpace(s.Audience), "Jwt__Audience manquant dans le fichier .env")
            .Validate(s => s.Key.Length >= 32, "Jwt__Key manquant ou trop court (32 caractères minimum) dans le fichier .env")
            .ValidateOnStart();

        // 2. Le schéma « Bearer » : c'est lui qui lit et vérifie le jeton
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // 3. Ses paramètres viennent de JwtSettings (injection de dépendances)
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((options, settings) =>
            {
                var jwt = settings.Value;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        return services;
    }
}

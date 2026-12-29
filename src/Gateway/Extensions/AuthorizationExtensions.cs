using Gateway.Security;

namespace Gateway.Extensions;

// Autorisation : chaque route YARP choisit sa règle (AuthorizationPolicy dans appsettings.json).
// Jeton valide mais rôle insuffisant → 403.
public static class AuthorizationExtensions
{
    public static IServiceCollection AddGatewayAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Authentifie, policy => policy
                .RequireAuthenticatedUser())
            .AddPolicy(Policies.Administrateur, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(Roles.Administrateur));

        return services;
    }
}

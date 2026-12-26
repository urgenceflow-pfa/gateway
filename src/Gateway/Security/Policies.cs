namespace Gateway.Security;

// Noms des règles d'accès, utilisés dans appsettings.json (AuthorizationPolicy de chaque route)
public static class Policies
{
    public const string Authentifie = "authentifie";        // jeton valide, n'importe quel rôle
    public const string Administrateur = "administrateur";  // jeton valide + rôle ADMINISTRATEUR (RG23)
}

// Rôles écrits par auth-service dans le jeton (voir DbSeeder.Roles)
public static class Roles
{
    public const string Administrateur = "ADMINISTRATEUR";
}

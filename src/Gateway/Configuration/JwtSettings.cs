namespace Gateway.Configuration;

// Options pattern : les réglages du JWT regroupés dans un seul objet.
// Les valeurs viennent du fichier .env (Jwt__Key, Jwt__Issuer, Jwt__Audience)
// et doivent être IDENTIQUES à celles d'auth-service.
public sealed class JwtSettings
{
    public const string Section = "Jwt";

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
}

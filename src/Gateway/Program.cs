using DotNetEnv;
using Gateway.Extensions;

// Charge le fichier .env (secrets locaux, jamais envoyés sur GitHub).
// Dans Docker, il n'y a pas de .env : les valeurs viennent du docker-compose.
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Services (chaque méthode est dans son propre fichier, dossier Extensions/)
builder.Services.AddFrontCors(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddGatewayAuthorization();
builder.Services
    .AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

// Pipeline : l'ordre compte (CORS → qui es-tu ? → as-tu le droit ? → routes)
app.UseCors(CorsExtensions.FrontPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => new { status = "ok", service = "gateway" }).AllowAnonymous();
app.MapReverseProxy();

app.Run();

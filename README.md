# Gateway — UrgenceFlow

Point d'entrée unique de l'API UrgenceFlow : reverse proxy construit avec **ASP.NET Core (.NET 10)** et **YARP**.
Le front Angular n'appelle que la Gateway, qui transmet chaque requête au bon microservice selon le chemin de l'URL.

```
Navigateur (Angular) → Gateway → auth-service (et plus tard les autres services)
```

## Technologies

- ASP.NET Core .NET 10 (Minimal API)
- Yarp.ReverseProxy 2.3.0
- Microsoft.AspNetCore.Authentication.JwtBearer (vérification du JWT)
- DotNetEnv (lecture du fichier `.env`)

## Lancer en local

1. Copier `.env.example` en `.env` à la racine du dépôt (mêmes valeurs JWT que le `.env` d'auth-service).
2. Lancer :

```bash
cd src/Gateway
dotnet run --launch-profile https
```

La Gateway écoute sur **https://localhost:7193** et **http://localhost:5084**.

## Lancer avec Docker

Depuis le dépôt `urgenceflow-infra` : `docker compose up -d --build`.
La Gateway est alors sur **http://localhost:5084**.

## Routes

| Chemin | Destination | Accès (policy) |
|---|---|---|
| `/health` | la Gateway elle-même | ouvert |
| `/api/v1/auth/login` | auth-service | ouvert (`anonymous`) |
| `/api/v1/auth/**` (me, déconnexion, mot de passe) | auth-service | jeton valide (`authentifie`) |
| `/api/v1/users/**` | auth-service | rôle `ADMINISTRATEUR` (`administrateur`, RG23) |

Les routes et les clusters sont dans `src/Gateway/appsettings.json`, section `ReverseProxy`.
Dans Docker, l'adresse d'auth-service est remplacée par `http://auth-service:8080/` (variable d'environnement du docker-compose).

## Sécurité (UF-47)

- **401** : jeton absent, faux ou expiré (la Gateway vérifie la signature, l'émetteur `urgenceflow-auth`, l'audience `urgenceflow` et l'expiration).
- **403** : jeton valide, mais rôle insuffisant (ex. un infirmier sur `/api/v1/users`).
- Les secrets (`Jwt__Key`) sont dans `.env`, jamais sur GitHub. Seul `.env.example` (valeurs de développement) est publié.

## CORS

Origine autorisée : `http://localhost:4200` (front Angular), politique `front-angular`.

## Organisation du code

```
src/Gateway/
├── Program.cs                         pipeline : CORS → authentification → autorisation → routes
├── Configuration/JwtSettings.cs       réglages du JWT (Options pattern)
├── Security/Policies.cs               noms des policies et des rôles
└── Extensions/                        une responsabilité par fichier
    ├── CorsExtensions.cs
    ├── AuthenticationExtensions.cs
    └── AuthorizationExtensions.cs
```

## Principes et patterns

| Principe / pattern | Où |
|---|---|
| **API Gateway / Reverse Proxy** | toute la Gateway : un seul point d'entrée vers les microservices |
| **Chain of Responsibility** | le pipeline de middlewares (`UseCors` → `UseAuthentication` → `UseAuthorization`) |
| **Options pattern** | `JwtSettings`, lu depuis la configuration et validé au démarrage |
| **Strategy** | chaque route choisit sa policy d'accès (`anonymous`, `authentifie`, `administrateur`) |
| **SOLID — S** | une classe d'extension par responsabilité (CORS, authentification, autorisation) |
| **SOLID — O** | nouvelle route ou nouvelle règle : on ajoute une entrée, sans modifier le code existant |
| **SOLID — D** | injection de dépendances : `JwtBearerOptions` reçoit `IOptions<JwtSettings>` |

## Liens

- Jira : UF-42 (fondations), UF-47 (sécurité)
- Confluence : page « Mission 1 — Auth + Gateway » et « Contrat de l'API Auth »
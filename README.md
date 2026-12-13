# Gateway — UrgenceFlow

Point d'entrée unique de l'API UrgenceFlow : reverse proxy construit avec **ASP.NET Core (.NET 10)** et **YARP**.
Le front Angular n'appelle que la Gateway, qui transmet chaque requête au bon microservice selon le chemin de l'URL.

```
Navigateur (Angular) → Gateway → auth-service (et plus tard les autres services)
```

## Technologies

- ASP.NET Core .NET 10 (Minimal API)
- Yarp.ReverseProxy 2.3.0

## Lancer en local

```bash
cd src/Gateway
dotnet run --launch-profile https
```

La Gateway écoute sur **https://localhost:7193**.

## Routes

| Chemin | Destination | Rôle |
|---|---|---|
| `/health` | la Gateway elle-même | vérifier qu'elle tourne → `{"status":"ok","service":"gateway"}` |
| `/api/v1/auth/**` | auth-service (`cluster-auth`) | connexion, jeton, profil |
| `/api/v1/users/**` | auth-service (`cluster-auth`) | gestion des comptes (administrateur) |

Les routes et les clusters sont dans `src/Gateway/appsettings.json`, section `ReverseProxy`.
⚠️ L'adresse d'auth-service (`http://localhost:5001/`) est provisoire, en attente du port fixé par l'équipe Auth.

## CORS

Origine autorisée : `http://localhost:4200` (front Angular), politique `front-angular`.

## À venir (UF-47)

- Vérification du JWT et des rôles avant de transmettre les requêtes.
- Dockerfile et intégration dans `docker-compose` (urgenceflow-infra).

## Liens

- Jira : UF-42 (fondations), UF-47 (sécurité)
- Confluence : page « Mission 1 — Auth + Gateway » et « Contrat de l'API Auth »
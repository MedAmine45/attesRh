# ATTESTRH - Portail des Attestations RH

## Description

ATTESTRH est un portail web permettant aux collaborateurs de générer en autonomie leurs attestations RH (employeur, lieu de travail, mutuelle, ORIAS, etc.) avec un module d'administration pour les gestionnaires RH.

## Architecture

### Backend (.NET Core 8)
- **ATTESTRH.API** : API REST avec authentification JWT
- **ATTESTRH.Core** : Entités, DTOs et interfaces
- **ATTESTRH.Infrastructure** : Repositories, services et DbContext
- **ATTESTRH.Tests** : Tests unitaires avec xUnit et Moq

### Frontend (Angular 18)
- **Components** : Login, Dashboard (collaborateur), Admin
- **Services** : Auth, Attestation, Statistics, User
- **Guards** : Authentication et autorisation admin
- **Interceptors** : JWT et gestion d'erreurs

## Fonctionnalités

### Pour les Collaborateurs
- Connexion sécurisée par matricule
- Consultation des attestations disponibles
- Génération et téléchargement d'attestations PDF
- Historique personnel des attestations

### Pour les Administrateurs (EDS 3270, 3252, 2250, 2254, 3259)
- Toutes les fonctionnalités collaborateurs
- Génération d'attestations pour n'importe quel collaborateur
- Statistiques d'accès (nombre d'accès, utilisateurs uniques)
- Statistiques des attestations avec graphiques
- Recherche historique par collaborateur
- Export Excel des statistiques
- Regroupement des types ORIAS (80-86)

## Technologies

### Backend
- .NET Core 8
- Entity Framework Core
- SQL Server
- JWT Authentication
- iText7 (génération PDF)
- ClosedXML (export Excel)
- Swagger/OpenAPI

### Frontend
- Angular 18 (Standalone Components)
- PrimeNG 17
- Chart.js
- RxJS
- TypeScript

## Installation

### Prérequis
- .NET 8 SDK
- Node.js 18+
- SQL Server
- Visual Studio 2022 ou VS Code

### Backend

1. Configurez la chaîne de connexion dans `appsettings.json` :
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ATTESTRH;Trusted_Connection=True;"
  }
}
```

2. Créez la base de données :
```bash
cd ATTESTRH.Backend/ATTESTRH.API
dotnet ef migrations add InitialCreate --project ../ATTESTRH.Infrastructure
dotnet ef database update
```

3. Lancez l'API :
```bash
dotnet run
```

L'API sera accessible sur `https://localhost:7001`

### Frontend

1. Installez les dépendances :
```bash
cd ATTESTRH.Frontend
npm install
```

2. Configurez l'URL de l'API dans `src/environments/environment.ts` :
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api'
};
```

3. Lancez l'application :
```bash
npm start
```

L'application sera accessible sur `http://localhost:4200`

## Configuration

### JWT
Modifiez la clé secrète dans `appsettings.json` :
```json
{
  "Jwt": {
    "SecretKey": "VotreCleSecrete_MinimumTrente2Caracteres_PourSHA256!!",
    "Issuer": "ATTESTRH",
    "Audience": "ATTESTRH",
    "ExpirationMinutes": "480"
  }
}
```

### Rôles et EDS
Les administrateurs sont définis par les EDS suivants :
- 3270
- 3252
- 2250
- 2254 (nouveau)
- 3259 (nouveau)

## Sécurité

- Authentification JWT avec expiration de 8 heures
- Validation côté serveur et client
- CORS configuré pour Angular
- Gestion d'erreurs globale
- Protection RGPD : accès en mode intégré uniquement
- Logs d'accès et d'audit

## Tests

### Backend
```bash
cd ATTESTRH.Backend/ATTESTRH.Tests
dotnet test
```

### Frontend
```bash
cd ATTESTRH.Frontend
npm test
```

## API Documentation

Une fois l'API lancée, accédez à Swagger UI :
```
https://localhost:7001/swagger
```

### Endpoints principaux

#### Authentication
- `POST /api/auth/login` - Connexion
- `POST /api/auth/validate` - Validation de token

#### Attestations
- `GET /api/attestations/templates` - Liste des modèles
- `POST /api/attestations/generate` - Générer une attestation
- `GET /api/attestations/history` - Historique personnel
- `POST /api/attestations/search` - Recherche (admin)

#### Statistics (Admin)
- `POST /api/statistics/access` - Statistiques d'accès
- `POST /api/statistics/attestations` - Statistiques des attestations
- `POST /api/statistics/export` - Export Excel

#### Users
- `GET /api/users/profile` - Profil utilisateur
- `GET /api/users/{matricule}` - Détails utilisateur (admin)
- `GET /api/users/is-admin` - Vérifier le rôle admin

## Structure des Données

### Données d'identification
- Matricule, Nom, Prénom
- Civilité, Date/Lieu/Département/Pays de naissance

### Données liées au poste
- Poste, UO, Direction
- Lieu de travail
- Ancienneté CR et Groupe
- Date d'affiliation mutuelle
- Historique des contrats et affectations
- Temps de travail

### Données personnelles
- Adresse postale

### Données de formation
- Formations et diplômes obtenus
- Dates et lieux d'obtention

## Évolutions (ODIN n°1625)

### Profil Administrateur
- Prévisualisation des attestations pour le matricule concerné uniquement
- Prise en compte des nouveaux EDS 2254 et 3259

### Statistiques
- Sélection de période personnalisée (1 semaine à 1 an)
- Graphiques avec sélection de période
- Regroupement ORIAS (types 80-86)
- Recherche historique par collaborateur (piste d'audit)
- Export CSV remplacé par export Excel

## Bonnes Pratiques Implémentées

- Architecture en couches (Clean Architecture)
- Repository Pattern avec Unit of Work
- Dependency Injection
- DTOs pour la séparation des préoccupations
- Validation des données
- Gestion d'erreurs globale
- Logging
- Tests unitaires
- Standalone Components Angular
- Intercepteurs HTTP
- Guards de route
- Services réutilisables

## Support

Pour toute question ou problème, contactez l'équipe DRH.

## Licence

© 2024 - Caisse Régionale - Usage interne uniquement

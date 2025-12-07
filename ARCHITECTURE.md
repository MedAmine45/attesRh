# Architecture ATTESTRH

## Vue d'Ensemble

ATTESTRH suit une architecture en couches (Clean Architecture) avec séparation claire entre le frontend et le backend.

```
┌─────────────────────────────────────────────────────────────┐
│                    Frontend (Angular 18)                     │
│  ┌─────────────┐  ┌─────────────┐  ┌──────────────────┐   │
│  │ Components  │  │  Services   │  │ Guards/Intercept │   │
│  │ - Login     │  │ - Auth      │  │ - JWT Auth       │   │
│  │ - Dashboard │  │ - Attestat. │  │ - Error Handler  │   │
│  │ - Admin     │  │ - Stats     │  │                  │   │
│  └─────────────┘  └─────────────┘  └──────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                           │ HTTP/REST + JWT
                           ▼
┌─────────────────────────────────────────────────────────────┐
│                 Backend (.NET Core 8 API)                    │
│  ┌──────────────────────────────────────────────────────┐  │
│  │              API Layer (Controllers)                  │  │
│  │  - AuthController                                     │  │
│  │  - AttestationsController                            │  │
│  │  - StatisticsController                              │  │
│  │  - UsersController                                   │  │
│  └──────────────────────────────────────────────────────┘  │
│                           │                                  │
│  ┌──────────────────────────────────────────────────────┐  │
│  │           Business Logic Layer (Services)             │  │
│  │  - AuthService (JWT, Login, Access Logs)             │  │
│  │  - AttestationService (Generation PDF, History)      │  │
│  │  - StatisticsService (Analytics, Excel Export)       │  │
│  │  - UserService (Profile, Roles)                      │  │
│  └──────────────────────────────────────────────────────┘  │
│                           │                                  │
│  ┌──────────────────────────────────────────────────────┐  │
│  │        Data Access Layer (Repositories)               │  │
│  │  - Unit of Work Pattern                              │  │
│  │  - Generic Repository<T>                             │  │
│  │  - Entity Framework Core                             │  │
│  └──────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
                           │
                           ▼
┌─────────────────────────────────────────────────────────────┐
│                   Database (SQL Server)                      │
│  - Users, Roles, UserRoles                                  │
│  - AttestationTemplates, AttestationHistory                 │
│  - ContractHistory, Formations                              │
│  - AccessLogs                                               │
└─────────────────────────────────────────────────────────────┘
```

## Couches Backend

### 1. API Layer (ATTESTRH.API)

**Responsabilité** : Point d'entrée HTTP, validation des requêtes, retour des réponses

**Composants** :
- **Controllers** : Gèrent les endpoints REST
  - `AuthController` : Authentification et validation de tokens
  - `AttestationsController` : CRUD attestations et génération PDF
  - `StatisticsController` : Statistiques et exports (admin uniquement)
  - `UsersController` : Gestion des profils utilisateurs

- **Middleware** :
  - `GlobalExceptionHandler` : Gestion centralisée des erreurs
  - JWT Authentication : Validation des tokens

- **Configuration** :
  - `Program.cs` : Configuration DI, middleware, CORS, JWT
  - `appsettings.json` : Paramètres DB, JWT, logging

### 2. Core Layer (ATTESTRH.Core)

**Responsabilité** : Logique métier pure, entités, interfaces

**Composants** :
- **Entities** : Modèles de données
  - `User`, `Role`, `UserRole`
  - `AttestationTemplate`, `AttestationHistory`
  - `ContractHistory`, `Formation`
  - `AccessLog`

- **DTOs** : Data Transfer Objects
  - `AuthDtos` : Login, Token validation
  - `AttestationDtos` : Templates, génération, recherche
  - `StatisticsDtos` : Analytics, exports
  - `UserDtos` : Profile, informations utilisateur

- **Interfaces** :
  - `IAuthService`, `IAttestationService`, `IStatisticsService`, `IUserService`
  - `IJwtService`
  - `IGenericRepository<T>`, `IUnitOfWork`

### 3. Infrastructure Layer (ATTESTRH.Infrastructure)

**Responsabilité** : Implémentation concrète, accès données, services externes

**Composants** :
- **Data** :
  - `ApplicationDbContext` : Configuration EF Core
  - Migrations de base de données

- **Repositories** :
  - `GenericRepository<T>` : Opérations CRUD génériques
  - `UnitOfWork` : Pattern Unit of Work pour transactions

- **Services** :
  - `JwtService` : Génération et validation JWT
  - `AuthService` : Logique d'authentification
  - `AttestationService` : Génération PDF (iText7), historique
  - `StatisticsService` : Analytics, export Excel (ClosedXML)
  - `UserService` : Gestion des utilisateurs et rôles

### 4. Tests Layer (ATTESTRH.Tests)

**Responsabilité** : Tests unitaires

**Composants** :
- Tests des services avec Moq
- Tests d'intégration (à compléter)

## Architecture Frontend

### Structure Angular 18

```
src/app/
├── components/
│   ├── login/              # Authentification
│   ├── dashboard/          # Vue collaborateur
│   └── admin/              # Vue administrateur
├── services/
│   ├── auth.service.ts     # Gestion auth et tokens
│   ├── attestation.service.ts
│   ├── statistics.service.ts
│   └── user.service.ts
├── guards/
│   ├── auth.guard.ts       # Protection routes authentifiées
│   └── admin.guard.ts      # Protection routes admin
├── interceptors/
│   ├── auth.interceptor.ts # Ajout automatique JWT
│   └── error.interceptor.ts # Gestion erreurs HTTP
├── models/
│   ├── auth.model.ts
│   ├── attestation.model.ts
│   ├── statistics.model.ts
│   └── user.model.ts
├── app.config.ts           # Configuration app
├── app.routes.ts           # Routing
└── app.component.ts
```

### Flux d'Authentification

```
1. User enter matricule
         ▼
2. LoginComponent → AuthService.login()
         ▼
3. HTTP POST /api/auth/login (Backend)
         ▼
4. AuthService generates JWT
         ▼
5. JWT returned to frontend
         ▼
6. Token stored in localStorage
         ▼
7. AuthInterceptor adds token to all requests
         ▼
8. Backend validates JWT on each request
```

### Flux de Génération d'Attestation

```
1. User clicks "Télécharger" attestation
         ▼
2. AttestationService.generateAttestation()
         ▼
3. HTTP POST /api/attestations/generate
         ▼
4. Backend validates permissions
         ▼
5. AttestationService fetches user data
         ▼
6. Generate HTML from template
         ▼
7. Convert HTML to PDF (iText7)
         ▼
8. Save to AttestationHistory
         ▼
9. Return PDF as Blob
         ▼
10. Frontend downloads PDF
```

## Patterns et Bonnes Pratiques

### Backend

1. **Repository Pattern**
   - Abstraction de l'accès aux données
   - `GenericRepository<T>` pour opérations CRUD réutilisables

2. **Unit of Work Pattern**
   - Gestion des transactions
   - Coordination de plusieurs repositories

3. **Dependency Injection**
   - Inversion de contrôle
   - Facilite les tests unitaires

4. **DTOs**
   - Séparation entre modèle de domaine et transport
   - Validation côté serveur

5. **Global Exception Handling**
   - Middleware centralisé
   - Réponses d'erreur standardisées

### Frontend

1. **Standalone Components**
   - Angular 18 moderne
   - Meilleure performance et tree-shaking

2. **Services**
   - Logique métier séparée des composants
   - Réutilisabilité

3. **Guards**
   - Protection des routes
   - Vérification des permissions

4. **Interceptors**
   - Ajout automatique de headers
   - Gestion centralisée des erreurs

5. **RxJS Observables**
   - Programmation réactive
   - Gestion asynchrone

## Sécurité

### Authentification JWT

```
Token Structure:
{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "nameid": "1",
    "unique_name": "12345",
    "Matricule": "12345",
    "Nom": "Dupont",
    "Prenom": "Jean",
    "role": ["Collaborateur"],
    "EDS": ["3270"],
    "exp": 1234567890
  },
  "signature": "..."
}
```

### Autorisations

- **AllUsers Policy** : Utilisateurs authentifiés
- **AdminOnly Policy** : Rôle "Administrateur" requis
- **EDS Verification** : Vérification des EDS pour actions sensibles

### Protection RGPD

- Accès aux données personnelles en mode intégré uniquement
- Logs d'accès et d'audit
- Pas de stockage permanent des PDFs (génération à la volée)
- Historique des téléchargements avec IP et user-agent

## Scalabilité

### Backend

- **Stateless API** : Pas de session serveur, JWT uniquement
- **Repository Pattern** : Facilite le cache (Redis, etc.)
- **Async/Await** : Opérations non bloquantes
- **Entity Framework** : Support du pooling de connexions

### Frontend

- **Lazy Loading** : Chargement des modules à la demande
- **RxJS** : Opérateurs optimisés (debounceTime, distinctUntilChanged)
- **PrimeNG** : Composants virtualisés pour grandes listes

## Performance

### Backend
- Pagination des résultats
- Index sur colonnes fréquemment recherchées
- Utilisation de projections (DTOs) au lieu d'entités complètes

### Frontend
- Virtual scrolling (PrimeNG)
- OnPush change detection
- Optimisation des bundles

## Monitoring et Logs

### Backend
- Logs structurés (ILogger)
- AccessLogs pour audit
- Exception tracking

### Frontend
- Console errors en développement
- Error interceptor pour logging centralisé

## Évolutions Futures

1. **Cache distribué** (Redis)
2. **Message Queue** (RabbitMQ) pour génération PDF asynchrone
3. **CDN** pour assets statiques
4. **API Gateway** pour load balancing
5. **Health checks** et monitoring (Prometheus)
6. **CI/CD** avec Azure DevOps ou GitHub Actions
7. **Containerisation** (Docker, Kubernetes)

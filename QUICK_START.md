# Guide de Démarrage Rapide - ATTESTRH

## 1. Prérequis

- .NET 8 SDK : https://dotnet.microsoft.com/download/dotnet/8.0
- Node.js 18+ : https://nodejs.org/
- SQL Server (Express ou Developer) : https://www.microsoft.com/sql-server/sql-server-downloads
- Visual Studio 2022 ou VS Code

## 2. Configuration de la Base de Données

### Étape 1 : Créer la base de données

Ouvrez SQL Server Management Studio et exécutez :

```sql
CREATE DATABASE ATTESTRH;
GO
```

### Étape 2 : Modifier la chaîne de connexion

Éditez `ATTESTRH.Backend/ATTESTRH.API/appsettings.json` :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ATTESTRH;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

Adaptez selon votre configuration SQL Server.

### Étape 3 : Appliquer les migrations

```bash
cd ATTESTRH.Backend/ATTESTRH.API
dotnet ef migrations add InitialCreate --project ../ATTESTRH.Infrastructure
dotnet ef database update
```

## 3. Lancement du Backend

```bash
cd ATTESTRH.Backend/ATTESTRH.API
dotnet restore
dotnet run
```

L'API démarre sur : `https://localhost:7001`
Swagger UI : `https://localhost:7001/swagger`

## 4. Lancement du Frontend

### Terminal 1 : Backend en cours d'exécution

### Terminal 2 : Frontend

```bash
cd ATTESTRH.Frontend
npm install
npm start
```

L'application démarre sur : `http://localhost:4200`

## 5. Données de Test

### Créer un utilisateur collaborateur

Insérez dans SQL Server :

```sql
INSERT INTO Users (Matricule, Nom, Prenom, Civilite, DateNaissance, LieuNaissance, DepartementNaissance, PaysNaissance,
                   Poste, UO, Direction, LieuTravail, DateAffiliationMutuelle, AdressePostale,
                   AncienneteCR, AncienneteGroupe, TempsTravail, IsActive, CreatedAt)
VALUES ('12345', 'Dupont', 'Jean', 'M.', '1985-05-15', 'Paris', '75', 'France',
        'Développeur', 'IT-DEV', 'Direction Informatique', 'Paris - Siège', '2020-01-01', '123 Rue de la Paix, 75001 Paris',
        5, 5, 1.0, 1, GETDATE());
GO

-- Assigner le rôle Collaborateur
INSERT INTO UserRoles (UserId, RoleId, EDS, AssignedAt)
SELECT Id, 1, '', GETDATE() FROM Users WHERE Matricule = '12345';
GO
```

### Créer un utilisateur administrateur

```sql
INSERT INTO Users (Matricule, Nom, Prenom, Civilite, DateNaissance, LieuNaissance, DepartementNaissance, PaysNaissance,
                   Poste, UO, Direction, LieuTravail, DateAffiliationMutuelle, AdressePostale,
                   AncienneteCR, AncienneteGroupe, TempsTravail, IsActive, CreatedAt)
VALUES ('ADMIN1', 'Martin', 'Sophie', 'Mme', '1980-08-20', 'Lyon', '69', 'France',
        'Gestionnaire RH', 'RH-ADMIN', 'Direction des Ressources Humaines', 'Lyon - Site 2', '2015-03-01', '456 Avenue des RH, 69001 Lyon',
        10, 10, 1.0, 1, GETDATE());
GO

-- Assigner le rôle Administrateur
INSERT INTO UserRoles (UserId, RoleId, EDS, AssignedAt)
SELECT Id, 2, '3270', GETDATE() FROM Users WHERE Matricule = 'ADMIN1';
GO
```

## 6. Test de l'Application

### Connexion Collaborateur
- URL : http://localhost:4200
- Matricule : `12345`
- Vous serez redirigé vers le Dashboard collaborateur

### Connexion Administrateur
- URL : http://localhost:4200
- Matricule : `ADMIN1`
- Vous serez redirigé vers le Dashboard administrateur

## 7. Fonctionnalités à Tester

### Pour Collaborateur (12345)
1. Voir les attestations disponibles
2. Télécharger une attestation (PDF)
3. Consulter l'historique personnel

### Pour Administrateur (ADMIN1)
1. Toutes les fonctionnalités collaborateur
2. Onglet Statistiques :
   - Voir les graphiques d'accès
   - Voir les graphiques d'attestations
   - Changer la période (semaine, mois, année)
   - Exporter vers Excel
3. Onglet Recherche Historique :
   - Rechercher par matricule
   - Voir l'historique complet d'un collaborateur

## 8. Structure du Projet

```
ATTESTRH/
├── ATTESTRH.Backend/
│   ├── ATTESTRH.API/              # API REST
│   │   ├── Controllers/           # Endpoints API
│   │   ├── Middleware/            # Gestion d'erreurs
│   │   ├── Program.cs             # Configuration
│   │   └── appsettings.json       # Configuration JWT/DB
│   ├── ATTESTRH.Core/             # Domaine
│   │   ├── Entities/              # Entités métier
│   │   ├── DTOs/                  # Data Transfer Objects
│   │   └── Interfaces/            # Contrats de service
│   ├── ATTESTRH.Infrastructure/   # Infrastructure
│   │   ├── Data/                  # DbContext
│   │   ├── Repositories/          # Accès données
│   │   └── Services/              # Logique métier
│   └── ATTESTRH.Tests/            # Tests unitaires
│       └── Services/
├── ATTESTRH.Frontend/
│   └── src/
│       └── app/
│           ├── components/        # Composants UI
│           │   ├── login/
│           │   ├── dashboard/
│           │   └── admin/
│           ├── services/          # Services Angular
│           ├── guards/            # Protection de routes
│           ├── interceptors/      # HTTP intercepteurs
│           └── models/            # TypeScript models
└── README.md
```

## 9. URLs Importantes

- **Frontend** : http://localhost:4200
- **Backend API** : https://localhost:7001/api
- **Swagger** : https://localhost:7001/swagger
- **SQL Server** : localhost (port par défaut 1433)

## 10. Dépannage

### Erreur de connexion à SQL Server
- Vérifiez que SQL Server est démarré
- Vérifiez la chaîne de connexion dans appsettings.json
- Utilisez SQL Server Management Studio pour tester la connexion

### Erreur CORS
- Vérifiez que l'URL du frontend dans Program.cs correspond : `http://localhost:4200`
- Redémarrez l'API si vous avez modifié la configuration CORS

### Erreur 401 Unauthorized
- Vérifiez que le token JWT n'a pas expiré (8 heures par défaut)
- Reconnectez-vous pour obtenir un nouveau token
- Vérifiez que la clé secrète JWT est identique dans appsettings.json

### Les migrations EF Core échouent
```bash
# Supprimer les migrations existantes
dotnet ef migrations remove --project ATTESTRH.Infrastructure

# Recréer la migration
dotnet ef migrations add InitialCreate --project ATTESTRH.Infrastructure

# Appliquer
dotnet ef database update
```

### Port déjà utilisé (Angular)
```bash
# Utiliser un port différent
ng serve --port 4201
```

### Port déjà utilisé (.NET)
Modifiez `launchSettings.json` dans ATTESTRH.API/Properties

## 11. Commandes Utiles

### Backend
```bash
# Restaurer les packages
dotnet restore

# Build
dotnet build

# Run
dotnet run

# Tests
dotnet test

# Créer une migration
dotnet ef migrations add MigrationName --project ATTESTRH.Infrastructure

# Appliquer les migrations
dotnet ef database update
```

### Frontend
```bash
# Installer les dépendances
npm install

# Démarrer en mode développement
npm start

# Build de production
npm run build

# Tests
npm test

# Linter
ng lint
```

## 12. Prochaines Étapes

1. Personnaliser les modèles d'attestations HTML
2. Configurer l'intégration avec HR4You
3. Mettre en place les sauvegardes de base de données
4. Configurer les logs applicatifs
5. Déployer en production

## Support

Pour toute question, consultez le README.md principal ou contactez l'équipe technique.

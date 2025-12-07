# Exemples d'Utilisation de l'API ATTESTRH

## Base URL
```
https://localhost:7001/api
```

## Authentication

### 1. Login

**Endpoint:** `POST /api/auth/login`

**Request:**
```json
{
  "matricule": "12345"
}
```

**Response:** (200 OK)
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "matricule": "12345",
  "nom": "Dupont",
  "prenom": "Jean",
  "roles": ["Collaborateur"],
  "eds": [],
  "expiresAt": "2024-12-09T10:30:00Z"
}
```

**cURL Example:**
```bash
curl -X POST https://localhost:7001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"matricule":"12345"}'
```

### 2. Validate Token

**Endpoint:** `POST /api/auth/validate`

**Request:**
```json
"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

**Response:** (200 OK)
```json
{
  "isValid": true,
  "matricule": "12345",
  "roles": ["Collaborateur"]
}
```

## Attestations

### 3. Get Available Templates

**Endpoint:** `GET /api/attestations/templates`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response:** (200 OK)
```json
[
  {
    "id": 1,
    "code": "EMPLOYEUR",
    "nom": "Attestation Employeur",
    "description": "Attestation d'emploi",
    "isActive": true
  },
  {
    "id": 2,
    "code": "LIEU_TRAVAIL",
    "nom": "Attestation Lieu de Travail",
    "description": "Attestation de lieu de travail",
    "isActive": true
  },
  {
    "id": 3,
    "code": "MUTUELLE",
    "nom": "Attestation Mutuelle",
    "description": "Attestation d'affiliation mutuelle",
    "isActive": true
  },
  {
    "id": 4,
    "code": "ORIAS",
    "nom": "Attestation ORIAS",
    "description": "Attestation ORIAS (types 80-86 regroupés)",
    "isActive": true
  }
]
```

**cURL Example:**
```bash
curl -X GET https://localhost:7001/api/attestations/templates \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### 4. Generate Attestation (Self)

**Endpoint:** `POST /api/attestations/generate`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json
```

**Request:**
```json
{
  "attestationCode": "EMPLOYEUR"
}
```

**Response:** (200 OK)
- Content-Type: `application/pdf`
- File download

**cURL Example:**
```bash
curl -X POST https://localhost:7001/api/attestations/generate \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{"attestationCode":"EMPLOYEUR"}' \
  --output attestation.pdf
```

### 5. Generate Attestation for Another User (Admin Only)

**Endpoint:** `POST /api/attestations/generate`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json
```

**Request:**
```json
{
  "attestationCode": "EMPLOYEUR",
  "matriculeTarget": "67890"
}
```

**Response:** (200 OK)
- PDF file for user 67890

### 6. Get Personal History

**Endpoint:** `GET /api/attestations/history?limit=10`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response:** (200 OK)
```json
[
  {
    "id": 1,
    "matricule": "12345",
    "nomCollaborateur": "Dupont",
    "prenomCollaborateur": "Jean",
    "attestationNom": "Attestation Employeur",
    "attestationCode": "EMPLOYEUR",
    "generatedAt": "2024-12-08T14:30:00Z",
    "generatedBy": null,
    "ipAddress": "192.168.1.100"
  }
]
```

**cURL Example:**
```bash
curl -X GET "https://localhost:7001/api/attestations/history?limit=10" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### 7. Search History (Admin Only)

**Endpoint:** `POST /api/attestations/search`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json
```

**Request:**
```json
{
  "matricule": "12345",
  "startDate": "2024-01-01T00:00:00Z",
  "endDate": "2024-12-31T23:59:59Z",
  "pageNumber": 1,
  "pageSize": 20
}
```

**Response:** (200 OK)
```json
{
  "items": [
    {
      "id": 1,
      "matricule": "12345",
      "nomCollaborateur": "Dupont",
      "prenomCollaborateur": "Jean",
      "attestationNom": "Attestation Employeur",
      "attestationCode": "EMPLOYEUR",
      "generatedAt": "2024-12-08T14:30:00Z",
      "generatedBy": "ADMIN1",
      "ipAddress": "192.168.1.100"
    }
  ],
  "totalCount": 15,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 1
}
```

## Statistics (Admin Only)

### 8. Get Access Statistics

**Endpoint:** `POST /api/statistics/access`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json
```

**Request:**
```json
{
  "startDate": "2024-11-01T00:00:00Z",
  "endDate": "2024-11-30T23:59:59Z",
  "period": 3
}
```

**Period Values:**
- 1: Week
- 2: Two Weeks
- 3: Month
- 4: Two Months
- 5: Three Months
- 6: Six Months
- 7: Year

**Response:** (200 OK)
```json
{
  "totalAccess": 250,
  "uniqueUsers": 45,
  "startDate": "2024-11-01T00:00:00Z",
  "endDate": "2024-11-30T23:59:59Z",
  "dailyAccess": [
    {
      "date": "2024-11-01T00:00:00Z",
      "count": 12
    },
    {
      "date": "2024-11-02T00:00:00Z",
      "count": 15
    }
  ]
}
```

**cURL Example:**
```bash
curl -X POST https://localhost:7001/api/statistics/access \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "startDate": "2024-11-01T00:00:00Z",
    "endDate": "2024-11-30T23:59:59Z",
    "period": 3
  }'
```

### 9. Get Attestation Statistics

**Endpoint:** `POST /api/statistics/attestations`

**Request:**
```json
{
  "startDate": "2024-11-01T00:00:00Z",
  "endDate": "2024-11-30T23:59:59Z",
  "period": 3
}
```

**Response:** (200 OK)
```json
{
  "startDate": "2024-11-01T00:00:00Z",
  "endDate": "2024-11-30T23:59:59Z",
  "totalGenerated": 180,
  "byType": [
    {
      "attestationCode": "EMPLOYEUR",
      "attestationNom": "Attestation Employeur",
      "count": 75,
      "isGrouped": false
    },
    {
      "attestationCode": "ORIAS",
      "attestationNom": "ORIAS (Types 80-86)",
      "count": 45,
      "isGrouped": true
    },
    {
      "attestationCode": "MUTUELLE",
      "attestationNom": "Attestation Mutuelle",
      "count": 35,
      "isGrouped": false
    },
    {
      "attestationCode": "LIEU_TRAVAIL",
      "attestationNom": "Attestation Lieu de Travail",
      "count": 25,
      "isGrouped": false
    }
  ],
  "dailyData": [
    {
      "date": "2024-11-01T00:00:00Z",
      "countByType": {
        "EMPLOYEUR": 5,
        "ORIAS": 3,
        "MUTUELLE": 2,
        "LIEU_TRAVAIL": 1
      }
    }
  ]
}
```

### 10. Export Statistics to Excel

**Endpoint:** `POST /api/statistics/export`

**Request:**
```json
{
  "startDate": "2024-11-01T00:00:00Z",
  "endDate": "2024-11-30T23:59:59Z",
  "period": 3
}
```

**Response:** (200 OK)
- Content-Type: `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`
- File download: `Statistiques_ATTESTRH_20241101_20241130.xlsx`

**cURL Example:**
```bash
curl -X POST https://localhost:7001/api/statistics/export \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "startDate": "2024-11-01T00:00:00Z",
    "endDate": "2024-11-30T23:59:59Z",
    "period": 3
  }' \
  --output statistiques.xlsx
```

## Users

### 11. Get Current User Profile

**Endpoint:** `GET /api/users/profile`

**Headers:**
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response:** (200 OK)
```json
{
  "matricule": "12345",
  "nom": "Dupont",
  "prenom": "Jean",
  "nomComplet": "Jean Dupont",
  "poste": "Développeur",
  "lieuTravail": "Paris - Siège",
  "contractHistory": [
    {
      "typeContrat": "CDI",
      "dateDebut": "2020-01-01T00:00:00Z",
      "dateFin": null,
      "poste": "Développeur",
      "uo": "IT-DEV",
      "direction": "Direction Informatique"
    }
  ],
  "formations": [
    {
      "nom": "Master Informatique",
      "diplome": "Master",
      "dateObtention": "2019-06-30T00:00:00Z",
      "lieuObtention": "Université Paris"
    }
  ]
}
```

**cURL Example:**
```bash
curl -X GET https://localhost:7001/api/users/profile \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### 12. Get User by Matricule (Admin Only)

**Endpoint:** `GET /api/users/{matricule}`

**Example:** `GET /api/users/12345`

**Response:** (200 OK)
```json
{
  "id": 1,
  "matricule": "12345",
  "nom": "Dupont",
  "prenom": "Jean",
  "civilite": "M.",
  "dateNaissance": "1985-05-15T00:00:00Z",
  "lieuNaissance": "Paris",
  "poste": "Développeur",
  "uo": "IT-DEV",
  "direction": "Direction Informatique",
  "lieuTravail": "Paris - Siège",
  "dateAffiliationMutuelle": "2020-01-01T00:00:00Z",
  "adressePostale": "123 Rue de la Paix, 75001 Paris",
  "ancienneteCR": 5,
  "ancienneteGroupe": 5,
  "tempsTravail": 1.0,
  "isActive": true,
  "roles": ["Collaborateur"]
}
```

### 13. Check if User is Admin

**Endpoint:** `GET /api/users/is-admin`

**Response:** (200 OK)
```json
true
```

## Error Responses

### 400 Bad Request
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Erreur de validation",
  "status": 400,
  "detail": "Le matricule est requis",
  "instance": "/api/auth/login"
}
```

### 401 Unauthorized
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Accès non autorisé",
  "status": 401,
  "detail": "Matricule invalide ou utilisateur inactif",
  "instance": "/api/auth/login"
}
```

### 403 Forbidden
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
  "title": "Accès refusé",
  "status": 403,
  "detail": "Seuls les administrateurs peuvent accéder à cette ressource",
  "instance": "/api/statistics/access"
}
```

### 404 Not Found
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Ressource non trouvée",
  "status": 404,
  "detail": "Utilisateur '99999' non trouvé",
  "instance": "/api/users/99999"
}
```

### 500 Internal Server Error
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "Erreur interne du serveur",
  "status": 500,
  "detail": "Une erreur s'est produite lors du traitement de votre demande.",
  "instance": "/api/attestations/generate"
}
```

## Postman Collection

Importez cette collection dans Postman pour tester facilement l'API :

```json
{
  "info": {
    "name": "ATTESTRH API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "auth": {
    "type": "bearer",
    "bearer": [
      {
        "key": "token",
        "value": "{{jwt_token}}",
        "type": "string"
      }
    ]
  },
  "variable": [
    {
      "key": "base_url",
      "value": "https://localhost:7001/api"
    },
    {
      "key": "jwt_token",
      "value": ""
    }
  ]
}
```

## Notes Importantes

1. **Tous les endpoints (sauf login)** requièrent un token JWT valide dans le header Authorization
2. **Les dates** doivent être au format ISO 8601 (exemple: `2024-12-08T14:30:00Z`)
3. **Les endpoints admin** retournent 403 Forbidden si l'utilisateur n'a pas le rôle Administrateur
4. **Le token JWT** expire après 8 heures (configurable dans appsettings.json)
5. **Les fichiers PDF** sont générés à la volée et ne sont pas stockés côté serveur
6. **L'historique** enregistre chaque téléchargement pour l'audit

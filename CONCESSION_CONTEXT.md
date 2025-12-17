# CONCESSION_CONTEXT

## Architecture Choisie
- Application web ASP.NET Core Razor Pages.
- Couche d'accès aux données dédiée (`Data/LibraryDataAccess.cs`) utilisant le connecteur MySQL (`MySqlConnector`) et uniquement des procédures stockées.
- Pages Razor séparées pour Livres, Clients et Emprunts reposant sur des DTOs dans `Models`.

## Dépendances Client-Side
- Bootstrap 5 (layout, composants responsives).
- jQuery (manipulation DOM, appels AJAX ciblés pour Emprunts et Rapports).

## Chaîne de Connexion
```json
"ConnectionStrings": {
  "LibraryDBConnection": "Server=YOUR_MYSQL_HOST;Port=3306;Database=LibraryDB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TreatTinyAsBoolean=true"
}
```
*Fichier à modifier :* `src/LibraryManagement/appsettings.json`. Remplacez `YOUR_MYSQL_HOST`, `YOUR_USER` et `YOUR_PASSWORD` par vos identifiants MySQL. Aucun secret n'est hardcodé ailleurs.

## Procédures Stockées
| Nom | Rôle |
| --- | --- |
| `PS_Livres_Upsert` | Créer ou mettre à jour un livre en garantissant l'unicité de l'ISBN (MySQL). |
| `PS_Livres_GetAll` | Retourner la liste complète des livres avec leur statut d'emprunt. |
| `PS_Clients_Upsert` | Créer ou mettre à jour un client. |
| `PS_Clients_GetAll` | Retourner l'ensemble des clients. |
| `PS_CreerEmprunt` | Enregistrer un emprunt, marquer le livre comme emprunté (avec `SIGNAL` MySQL si indisponible). |
| `PS_RetournerLivre` | Enregistrer le retour, marquer le livre comme disponible. |
| `PS_Emprunts_GetActifs` | Retourner la liste des emprunts non clôturés pour suivi administratif. |
| `PS_GetRapportClient` | Rapport détaillé sur les emprunts et retards d'un client. |
| `PS_GetStatutLivre` | Détails sur le statut d'un livre et l'emprunteur courant. |

## Absence d'ORM
L'accès aux données repose exclusivement sur des procédures stockées afin de respecter une gouvernance SQL stricte, faciliter l'audit des accès, limiter les requêtes ad hoc générées par un ORM et optimiser les performances via des plans pré-compilés. Le code C# utilise `MySqlCommand` pour exécuter ces procédures avec des paramètres, aucun ORM n'est introduit.

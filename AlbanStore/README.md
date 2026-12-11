# AlbanStore — Blazor (.NET 11) + SQL Server

Store e-commerce b l-3arabiya (RTL), b login, système de points, notifications, w tickets b chat live.

## Tchghil (run)

```powershell
cd AlbanStore
dotnet run --launch-profile http
```

Mn b3d: http://localhost:5136

Database (`AlbanStoreDb`) katcreya automatiquement f `.\SQLEXPRESS03` (migrations + seed).
Bach tbddl serveur SQL: `appsettings.json` → `ConnectionStrings:DefaultConnection`.

## Comptes de test (seed)

| Rôle | Email | Password |
|---|---|---|
| Owner (super admin) | owner@alban.local | Owner@12345 |
| Manager | manager@alban.local | Manager@12345 |
| Client | client@alban.local | Client@12345 |

⚠️ Bddl had les mots de passe (f `appsettings.json` → `SeedAccounts`) 9bel ma tdir l-site en ligne.

## Paramètres (appsettings.json → Store)

- `Name`, `Currency`, `WhatsApp`, `Phone`
- `PointsPerOrder` (default 1) — ch7al mn point f kol commande confirmée
- `RewardThreshold` (default 10) — ch7al mn point bach ywsl l-hdiya

## Les rôles

- **Owner**: kolchi — commandes, affectation dyal tickets, points, récompenses, produits, équipe, codes.
- **Manager**: confirmer les commandes + chat m3a clients f tickets li t-affectaw lih.
- **Customer**: chra (b login), points, notifications, tickets.

## Kifach khdam l-real-time

Blazor Server kaykhdem b SignalR (connexion wa7da l kol onglet). `Services/LiveEvents.cs` howa broker:
mli kaytzad message / commande / notification, kaytsifet event, w ga3 les pages m7loulin kayt-updateaw directement.

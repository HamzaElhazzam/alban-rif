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

- **Owner**: kolchi — kol les commandes mn ga3 l-mohafadat, affectation dyal tickets, points, récompenses, produits, équipe (w ykhtar l-mohafada dyal kol manager).
- **Manager**: mklef b **mohafada wa7da** (kaykhtarha l-Owner f `/admin/staff`). Kayched w kay-confirmi ghir les commandes dyal dik l-mohafada + chat m3a clients f tickets li t-affectaw lih. Bla mohafada = ma kayban lih walou.
- **Customer**: chra (b login) w khtiar l-mohafada f checkout, points, notifications, tickets.

L-commande kat-mchi automatiquement l manager dyal l-mohafada li khtar l-client (`Order.Governorate` = `ApplicationUser.ManagedGovernorate`).

## Kifach khdam l-real-time

Blazor Server kaykhdem b SignalR (connexion wa7da l kol onglet). `Services/LiveEvents.cs` howa broker:
mli kaytzad message / commande / notification, kaytsifet event, w ga3 les pages m7loulin kayt-updateaw directement.

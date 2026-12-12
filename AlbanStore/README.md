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

## Login b Google / Facebook

L-client y9der ydkhl b Google wla Facebook (bla password). Mn awel mra, kayban lih formulaire li kay-tlb mno
l-ma3lomat l-nａa9sa (smiya, téléphone, adresse optionnelle) w kaytcreya lih compte b role Customer.
Mn b3d kaydkhl direct. Ila l-email mskjjel déjà b password, kaytb3t l login b password (ma kat-linkiwch automatiquement, l-amane).

Had l-boutons **ma kayban-ouch** 7tta tzid l-mafatih (les clés), w ma kat-committich-hom f Git:

```powershell
cd AlbanStore
dotnet user-secrets set "Authentication:Google:ClientId" "xxxx.apps.googleusercontent.com"
dotnet user-secrets set "Authentication:Google:ClientSecret" "xxxx"
dotnet user-secrets set "Authentication:Facebook:AppId" "xxxx"
dotnet user-secrets set "Authentication:Facebook:AppSecret" "xxxx"
```

- **Google**: https://console.cloud.google.com → APIs & Services → Credentials → *OAuth client ID* (Web application).
  *Authorized redirect URI*: `https://localhost:7171/signin-google` (w `http://localhost:5136/signin-google` l-test).
- **Facebook**: https://developers.facebook.com → Create App → *Facebook Login*.
  *Valid OAuth Redirect URI*: `https://localhost:7171/signin-facebook`. Zid l-permission `email`.
- F production: bddl l-domaine (`https://tonsite.com/signin-google`, `/signin-facebook`) w 7ett l-mafatih f environment variables
  (`Authentication__Google__ClientId`...), machi f `appsettings.json`.

## Les rôles

- **Owner**: kolchi — kol les commandes mn ga3 l-mohafadat, affectation dyal tickets, points, récompenses, produits, équipe (w ykhtar l-mohafadat dyal kol manager).
- **Manager**: mklef b **mohafada wa7da wla bzaf** (kaykhtarhom l-Owner f `/admin/staff`, "تعديل المحافظات"). Kayched w kay-confirmi ghir les commandes dyal dok l-mohafadat + chat m3a clients f tickets li t-affectaw lih. Bla mohafada = ma kayban lih walou.
- **Customer**: points, notifications, tickets (khassou compte).
- **Zayer (bla login)**: i9dr ychri w ykhtar l-mohafada f checkout, walakin **bla points**. Kayched rabit privé (`/order/{token}`) bach ytab3 l-commande. Points w récompenses ghir l-members.

L-commande kat-mchi automatiquement l manager dyal l-mohafada li khtar l-client (`Order.Governorate` ∈ `ManagerGovernorates`).

## Les commandes b les jours

F `/admin/orders` kayb9a l-default **lyoum**. Kayn: l-jour li 9bel/ba3d, date picker, "lyoum / lbarh / kolchi", w 7 ayam lli akhrin m3a 3adad d les commandes dyal kol nhar.

## Kifach khdam l-real-time

Blazor Server kaykhdem b SignalR (connexion wa7da l kol onglet). `Services/LiveEvents.cs` howa broker:
mli kaytzad message / commande / notification, kaytsifet event, w ga3 les pages m7loulin kayt-updateaw directement.

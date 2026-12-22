# Hosting dyal l-site (VPS + Docker + deploy tlqaiy)

Chno ghadi ykon 3ndk f lkhir: l-site 3la `https://domaine-dyalk`, w kol mra tdir `git push` l `main`, l-site kaytjadded wa7do f 2-3 d9ay9.
Tbdilat dyal l-prix/produits/slides/talabiyat kaydiro mn l-admin f nafs l-lahza (ma-bghat 7ta deploy).

## 1. Ach khassk
1. **VPS Linux** (Ubuntu 22.04/24.04), 2 GB RAM 3la l-a9all (SQL Server khass 2 GB). Mtlan Hetzner, Contabo, OVH (~5€/chhr).
2. **Domaine** (mtlan 3la Namecheap/GoDaddy/OVH).
3. Compte **GitHub** (deja 3ndk: `HamzaElhazzam/alban-rif`).

## 2. Jhhz l-VPS (mra wa7da)
Dkhl l-VPS b SSH (`ssh root@IP`), mn b3d:

```bash
# Docker
curl -fsSL https://get.docker.com | sh

# User dyal deploy (machi root)
adduser --disabled-password --gecos "" deploy
usermod -aG docker deploy

# Firewall: ghir SSH + web
ufw allow OpenSSH && ufw allow 80 && ufw allow 443 && ufw --force enable

# Folder dyal l-site
mkdir -p /opt/alban && chown deploy:deploy /opt/alban
```

## 3. Rbt l-domaine
F l-DNS dyal l-domaine zid **A record**: `@` → IP dyal l-VPS (w `www` → nafs l-IP ila bghiti). Tsnna chi 10 d9ay9.

## 4. Sawb `.env` 3la l-VPS
```bash
su - deploy
cd /opt/alban
nano .env          # 7ot fih l-qiyam (l-model f .env.example)
chmod 600 .env
```
Copy mn `.env.example` w 3mmer:
- `DOMAIN` = l-domaine (bla `https://`).
- `DB_PASSWORD` = password tawil w 9awi (bla `;` wla `=`).
- `OWNER_EMAIL` / `OWNER_PASSWORD` = **dkhoul dyalk f l-admin**. L-app **kat-rfd t-bda** ila khallit `owner@alban.local` wla `Owner@12345`.
- `STORE_WHATSAPP`, `STORE_PHONE`.
- Google / Facebook / Anthropic: ikhtiyari (chouf 7).

`APP_IMAGE` kaybddlo l-workflow wa7do.

## 5. Siyyb l-SSH key l-GitHub
3la l-PC dyalk (PowerShell):
```powershell
ssh-keygen -t ed25519 -f $HOME\.ssh\alban_deploy -N '""'
type $HOME\.ssh\alban_deploy.pub
```
Copy l-**pub** (l-s6r li kaybda b `ssh-ed25519`) l `/home/deploy/.ssh/authorized_keys` 3la l-VPS:
```bash
mkdir -p ~/.ssh && nano ~/.ssh/authorized_keys && chmod 700 ~/.ssh && chmod 600 ~/.ssh/authorized_keys
```
L-fichier **private** (`alban_deploy` bla `.pub`) hiya li ghadi t7wto l GitHub (l-khtoua jaya). Ma-t-3tih l-ta ahad.

## 6. Secrets f GitHub
Repo → **Settings → Secrets and variables → Actions → New repository secret**:

| Smiya | L-qima |
|---|---|
| `SSH_HOST` | IP dyal l-VPS |
| `SSH_USER` | `deploy` |
| `SSH_KEY` | l-mohtawa kamel dyal l-fichier **private** `alban_deploy` |
| `DEPLOY_PATH` | `/opt/alban` |
| `GHCR_PULL_TOKEN` | Personal Access Token (classic) b sala7iya `read:packages` (GitHub → Settings → Developer settings → Tokens) |

Mn b3d: tab **Actions** → "Build and deploy" → **Run workflow** (wla ghir dir `git push`). L-marra l-ola kat-akhod 5-8 d9ay9.
Ila l-package b9a private, hiya normal; l-token kayqrah.

## 7. Google / Facebook login (ikhtiyari)
Redirect URIs li khassk t-zidhom:
- Google Console → Credentials → OAuth client → Authorized redirect URI: `https://DOMAINE/signin-google`
- Facebook Developers → Facebook Login → Valid OAuth Redirect URIs: `https://DOMAINE/signin-facebook`

Mn b3d 7ot l-keys f `.env` w `docker compose up -d`.
Bach ay wa7d ydkhl b Facebook (machi ghir testers), khass t-dir l-app **Live**: Privacy Policy URL, Data Deletion URL, icon w category. **Bddl l-App Secret** (hiya tkteb f chat 9bl) mn Meta 9bl ma t7otha f `.env`.

## 8. Backup yawmi (mohimm)
```bash
chmod +x /opt/alban/deploy/backup.sh
( crontab -l 2>/dev/null; echo "30 3 * * * /opt/alban/deploy/backup.sh >> /opt/alban/backups/cron.log 2>&1" ) | crontab -
```
Kaydir copie kol lil f 3:30 (DB + tsawer) f `/opt/alban/backups`, w kaybqa 14 akhrin. **Hado f nafs l-VPS**: bach ykono f aman, sir t-t-lli chi merra l-`backups` l PC wla l-cloud:
```powershell
scp -r deploy@IP:/opt/alban/backups C:\Backups\alban
```
Restore: `docker compose cp backups/db-XXXX.bak db:/var/opt/mssql/r.bak` w RESTORE DATABASE (swlni w n-3awnk).

## 9. L-khdma l-yawmiya
| Bghiti | Chno t-dir |
|---|---|
| Tbdl prix / produit / slide / sora | Mn l-admin, f nafs l-lahza |
| Tbdl design / feature | Tbdl l-code → `git push` → l-site kaytjadded |
| Tchouf chno kaywqa3 | `cd /opt/alban && docker compose logs -f app` |
| Restart | `docker compose restart app` |
| Rj3 l-version qdima | 7ot `APP_IMAGE` l-qdima f `.env` (tchoufha f `docker images`) w `docker compose up -d` |

## 10. Test m7alli (ikhtiyari, 3and-k Docker Desktop)
```powershell
copy .env.example .env      # 3mmer DB_PASSWORD, OWNER_*, w DOMAIN=localhost
docker build -t alban-local .
# APP_IMAGE=alban-local f .env, mn b3d:
docker compose up -d
```
Mn b3d `https://localhost` (certificat m7alli, dir "continue").

## Tbyin
- **Ma-t-hosti-ch l-site bla HTTPS**: l-login w l-cookies khassom.
- Production **ma-kay-zid-ch** products/reviews demo wla comptes test. L-owner kay-zid l-produits mn `/admin/products`. L-slides l-asasiya kaytzadou mra wa7da w mn b3d kat-tl3b bihom mn l-admin.
- Ila b9a "فيوتشر" w l-aqsam: kaytzadou f l-seed (mchi demo), l-prix 0 w "غير متوفر" ta t-dkhl l-prix l-7a9i9iya.

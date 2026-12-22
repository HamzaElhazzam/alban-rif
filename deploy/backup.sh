#!/usr/bin/env bash
# Database + uploaded pictures backup. Run from the deploy folder (where docker-compose.yml is).
# Keeps the last 14 copies in ./backups. Also run daily by cron (see DEPLOY.md).
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p backups
stamp=$(date +%Y%m%d-%H%M%S)
set -a; . ./.env; set +a

# Database (BACKUP inside the SQL Server container, then copy the file out)
docker compose exec -T db /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "$DB_PASSWORD" \
  -Q "BACKUP DATABASE [AlbanStoreDb] TO DISK = N'/var/opt/mssql/backup-$stamp.bak' WITH INIT, COMPRESSION"
docker compose cp "db:/var/opt/mssql/backup-$stamp.bak" "backups/db-$stamp.bak"
docker compose exec -T db rm -f "/var/opt/mssql/backup-$stamp.bak"

# Uploaded pictures
docker compose exec -T app tar -C /app/wwwroot -czf - uploads > "backups/uploads-$stamp.tar.gz"

# Keep only the newest 14 of each
ls -1t backups/db-*.bak 2>/dev/null | tail -n +15 | xargs -r rm -f
ls -1t backups/uploads-*.tar.gz 2>/dev/null | tail -n +15 | xargs -r rm -f
echo "Backup done: backups/db-$stamp.bak"

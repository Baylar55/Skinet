#!/usr/bin/env bash
# Daily Postgres dump into ./backups, keeps 7 days.
# Cron: 0 3 * * * ~/skinet/backup.sh >> ~/skinet/backups/backup.log 2>&1
# Restore: gunzip -c backups/FILE.sql.gz | docker compose -f compose.yml exec -T db psql -U skinet skinet
set -euo pipefail
cd "$(dirname "$0")"
mkdir -p backups
f="backups/skinet-$(date +%F-%H%M).sql.gz"
trap 'rm -f "$f.tmp"' EXIT
docker compose -f compose.yml exec -T db pg_dump -U skinet --clean --if-exists skinet | gzip > "$f.tmp"
mv "$f.tmp" "$f"
find backups -name 'skinet-*.sql.gz' -mtime +7 -delete
echo "$(date -Is) ok $f ($(du -h "$f" | cut -f1))"

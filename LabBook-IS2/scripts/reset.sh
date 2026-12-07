#!/usr/bin/env bash
# Șterge și volumul bazei de date; la următorul up se recreează schema și datele demo.
set -e
cd "$(dirname "$0")/.."
docker compose down -v

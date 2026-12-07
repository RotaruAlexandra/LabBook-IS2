#!/usr/bin/env bash
set -e
cd "$(dirname "$0")/.."
[ -f .env ] || { cp .env.example .env; echo "Creat .env din .env.example"; }
docker compose up -d --build
echo "LabBook: http://localhost:$(grep -E '^WEB_PORT=' .env | cut -d= -f2)"

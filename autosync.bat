@echo off
cd /d "%~dp0"
title GitHub Auto-Sync (Active)

echo ====================================================
echo   AUTOSYNC ACTIVE
echo   Every 60s: commit, pull and push to cloud.
echo ====================================================

:loop
git add -A

git commit -m "auto-save: %date% %time:~0,8%  [skip ci]" >nul 2>&1

git pull --rebase

git push

echo [%time:~0,8%] Sync check done. Waiting 60s...
echo ----------------------------------------------------
timeout /t 60 /nobreak >nul
goto loop
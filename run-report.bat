@echo off
title Allure Report Launcher
cd /d "%~dp0"
powershell -ExecutionPolicy Bypass -NoProfile -File "%~dp0run-report.ps1"
if %errorlevel% neq 0 pause
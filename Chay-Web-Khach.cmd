@echo off
cd /d "%~dp0"
py -3 ClientMobile\serve.py
if errorlevel 1 pause

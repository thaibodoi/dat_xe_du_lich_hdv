@echo off
cd /d "%~dp0"
py -3 --version >nul 2>&1
if not errorlevel 1 (
    py -3 ClientMobile\serve.py
    if errorlevel 1 pause
    exit /b
)
python -c "import sys; sys.exit(sys.version_info.major != 3)" >nul 2>&1
if not errorlevel 1 (
    python ClientMobile\serve.py
    if errorlevel 1 pause
    exit /b
)
echo Khong tim thay Python 3. Cai Python cho Windows tai https://www.python.org/downloads/windows/
echo Khi cai, chon Add python.exe to PATH, sau do mo lai file nay.
pause
exit /b 1

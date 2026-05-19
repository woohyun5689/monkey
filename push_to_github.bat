@echo off
setlocal
cd /d "%~dp0"

echo Unity project GitHub upload
echo Repository: https://github.com/woohyun5689/monkey.git
echo.

git -c safe.directory="%CD:\=/%" status --short
if errorlevel 1 goto error

git -c safe.directory="%CD:\=/%" remote get-url origin >nul 2>nul
if errorlevel 1 (
  git -c safe.directory="%CD:\=/%" remote add origin https://github.com/woohyun5689/monkey.git
) else (
  git -c safe.directory="%CD:\=/%" remote set-url origin https://github.com/woohyun5689/monkey.git
)

git -c safe.directory="%CD:\=/%" branch -M main
if errorlevel 1 goto error

git -c safe.directory="%CD:\=/%" push -u origin main
if errorlevel 1 goto error

echo.
echo Upload complete.
pause
exit /b 0

:error
echo.
echo Upload failed. If GitHub asks you to sign in, complete the sign-in and run this file again.
pause
exit /b 1

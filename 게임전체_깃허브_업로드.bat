@echo off
setlocal
cd /d "%~dp0"

echo ==================================================
echo Monkey Unity game full GitHub upload
echo Project: %CD%
echo Repository: https://github.com/woohyun5689/monkey.git
echo ==================================================
echo.

where git >nul 2>nul
if errorlevel 1 (
  echo Git was not found on this PC.
  echo Install Git for Windows, then run this file again.
  pause
  exit /b 1
)

git -c safe.directory="%CD:\=/%" init
if errorlevel 1 goto error

git -c safe.directory="%CD:\=/%" remote get-url origin >nul 2>nul
if errorlevel 1 (
  git -c safe.directory="%CD:\=/%" remote add origin https://github.com/woohyun5689/monkey.git
) else (
  git -c safe.directory="%CD:\=/%" remote set-url origin https://github.com/woohyun5689/monkey.git
)
if errorlevel 1 goto error

git -c safe.directory="%CD:\=/%" branch -M main
if errorlevel 1 goto error

echo.
echo Adding the whole Unity project...
git -c safe.directory="%CD:\=/%" add -A
if errorlevel 1 goto error

git -c safe.directory="%CD:\=/%" diff --cached --quiet
if errorlevel 1 (
  git -c safe.directory="%CD:\=/%" commit -m "Update Unity game project"
  if errorlevel 1 goto error
) else (
  echo No new local changes to commit.
)

echo.
echo Uploading to GitHub...
git -c safe.directory="%CD:\=/%" push -u origin main
if errorlevel 1 goto push_error

echo.
echo ==================================================
echo Upload complete.
echo GitHub: https://github.com/woohyun5689/monkey
echo ==================================================
pause
exit /b 0

:push_error
echo.
echo ==================================================
echo Upload failed.
echo.
echo If it says "Repository not found", Git is logged in with
echo a GitHub account that cannot access woohyun5689/monkey.
echo.
echo Fix:
echo 1. Sign in to the correct GitHub account when the login window appears.
echo 2. If no login window appears, open Windows "Credential Manager"
echo    and remove saved github.com credentials, then run this file again.
echo ==================================================
pause
exit /b 1

:error
echo.
echo Upload setup failed.
pause
exit /b 1

@echo off
set "UNITY=%ProgramFiles%\Unity\Hub\Editor\2021.3.38f1\Editor\Unity.exe"
if not exist "%UNITY%" (
  echo Unity 2021.3.38f1 not found. Install it in Unity Hub.
  pause
  exit /b 1
)
echo Building, please wait. It can take a long time...
"%UNITY%" -batchmode -quit -projectPath "%~dp0." -executeMethod BuildScript.BuildWindows -logFile "%~dp0build_log.txt"
if errorlevel 1 (echo FAILED. Send build_log.txt) else (echo DONE. Game is in the Build folder)
pause

@echo off
set serviceExePath=%~dp0Publish\MailService.exe
set scriptPath=%~dp0install-mailservice.ps1
PowerShell.exe -ExecutionPolicy Bypass -File "%scriptPath%" -serviceExePath "%serviceExePath%"
pause
# TRON WinUI 3 App

Native Windows application for TRON assistant.

## Prerequisites
- .NET 8 SDK or later
- Windows 10 SDK (10.0.19041.0 or later)
- Visual Studio 2022 (recommended) or VS Code with C# Dev Kit

## Build

PowerShell:

```powershell
cd src/Tron.App
dotnet restore
dotnet build
```

## Run (Development)

```powershell
dotnet run
```

## Build Release Package (MSIX)

```powershell
dotnet publish -c Release -p:Platform=x64 -p:AppxPackageDir=..\..\publish\
```

The packaged MSIX will be in `publish/` directory. Install it by running the .msix file or using:

```powershell
Add-AppxPackage -Path .\publish\Tron.App_1.0.0.0_x64.msix
```

## Shortcuts (Global Hotkeys)
- F9 — Push-to-talk (hold to speak)
- Ctrl+Alt+T — Open chat window
- Ctrl+Alt+V — Toggle Vision
- Ctrl+Alt+C — Toggle Control

## Next Steps
- Wire IPC client to services/computer-use microservice
- Implement Whisper local STT
- Implement Gemini LLM + TTS preview
- Add tray icon with H.NotifyIcon.WinUI
- Implement autostart toggle
- Add Settings page

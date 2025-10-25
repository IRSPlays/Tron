# TRON

Windows-native AI assistant with a TRON aesthetic that can speak, see, and safely operate your PC.

## Status
- Planning in progress. See `docs/` for requirements, architecture, and UI.

## Quick Links
- Requirements: `docs/requirements.md`
- Architecture: `docs/architecture.md`
- Stack options: `docs/stack-options.md`
- TRON style: `docs/ui-style.md`
- UI components: `docs/ui-components.md`
- Windows-Use integration: `docs/integration-windows-use.md`

## Dev Notes
- Shell: C# (.NET) WinUI 3 with tray, chat, and Settings (autostart toggle).
- Computer control: Python microservice wrapping [Windows-Use](https://github.com/CursorTouch/Windows-Use) via IPC.
- Voice: Whisper local (STT) + Gemini 2.5 Flash (text + TTS).

## Secrets
- Do not commit API keys. Provide `GOOGLE_API_KEY` via environment variables during local dev; the app will store credentials securely (DPAPI/Credential Locker) at runtime.

## Safety
- No continuous capture by default. Permissioned actions with confirmations and an audit log. Status indicators for mic, vision, and control.

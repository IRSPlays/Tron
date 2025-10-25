# Copilot Instructions — TRON

Goal: Help AI coding agents be immediately productive in this repository.

## Big picture
- TRON is a Windows-native AI assistant with a TRON (film) aesthetic that speaks, sees (webcam/screen), and can safely operate the PC.
- Target stack (see docs): C# (.NET) WinUI 3 (or WPF) for the shell; optional Python microservice to integrate a selected "computer use" repository for vision/automation; LLM: Gemini 2.5 Flash (text + TTS preview); STT: Whisper local or Google STT.
- Start here for context: `docs/requirements.md`, `docs/architecture.md`, `docs/stack-options.md`, `docs/ui-style.md`, `docs/ui-components.md`.

## Repository state & first tasks
- This repo is in planning: docs are present; app scaffolding is not yet created.
- When creating code, use this structure:
  - `src/Tron.App/` — Windows app (WinUI 3 recommended) with tray, chat, settings, autostart toggle.
  - `services/computer-use/` — Local service wrapping the chosen "computer use" repo (likely Python) exposed over gRPC/WebSocket.
  - `assets/` — Icons, SFX, and theme resources following `docs/ui-style.md`.
  - `docs/` — Architecture, requirements, and UI references (already present).

## Architecture essentials
- Shell orchestrates: mic → VAD → STT → Gemini (with optional image context) → Gemini TTS → audio out.
- Computer use service handles: window enumeration, OCR/screen reads, and safe actions (click, type, focus, screenshot).
- IPC: prefer gRPC for typed contracts; WebSocket/HTTP JSON is acceptable for MVP. Data shapes are outlined in `docs/architecture.md` (Transcription, Prompt Context, Action Proposal/Result, Audit Entry).

## Safety & permissions
- Default interaction: push-to-talk; wake word optional.
- All OS-control actions must pass through a permission layer with confirmations for risky operations and an audit trail. Follow the boundaries in `docs/architecture.md`.
- Privacy: no continuous capture by default; provide toggles and status indicators in the UI.

## Build & run (guidance for agents)
- App: initialize a .NET (7/8) WinUI 3 project in `src/Tron.App`; include a system tray, chat window, and Settings page. Implement an autostart toggle via StartupTask/registry or Task Scheduler.
- Service: if the selected repo is Python, create a venv in `services/computer-use` and expose capabilities over gRPC/WebSocket with a health endpoint.
- Secrets: do not commit keys. Store Gemini credentials using Windows DPAPI/Credential Locker from the C# side; use environment variables for local dev during bring-up.

## UI style
- Use the TRON theme tokens and patterns in `docs/ui-style.md` and component layout in `docs/ui-components.md` (neon cyan/blue on deep black, accessible contrast, optional reduced effects).

## Integration points
- Gemini (text + TTS preview): requires API access; the key should be retrieved securely at runtime.
- STT: start with Whisper local for MVP unless `docs/requirements.md` changes; keep the engine behind an interface to allow swapping.
- "Computer use" repository: selection is pending—verify Windows support and license, then wrap as a local service.

## What to avoid
- Inventing new conventions not grounded in `docs/*` without updating the docs.
- Committing secrets or relying on always-on screen/camera capture without opt-in and UI indicators.

---
Questions for maintainers (to refine these rules):
- Which exact "computer use" GitHub repository should we integrate?
- WinUI 3 or WPF for the shell?
- Preferred STT choice for MVP (Whisper vs Google STT)?
